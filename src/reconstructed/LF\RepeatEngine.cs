using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace LF;

internal sealed class RepeatEngine : IDisposable
{
	private sealed class HeldKey
	{
		internal long Due;

		internal long Order;
	}

	private readonly object gate = new object();

	private readonly Dictionary<int, HeldKey> held = new Dictionary<int, HeldKey>();

	private readonly HashSet<int> physicalDown = new HashSet<int>();

	private readonly ManualResetEvent cancel = new ManualResetEvent(initialState: false);

	private readonly ManualResetEvent hookReady = new ManualResetEvent(initialState: false);

	private readonly Native.HookProc hookProc;

	private readonly Func<IntPtr> foregroundWindow;

	private readonly Func<int[], int> tap;

	private readonly bool installHook;

	private HashSet<int> selected;

	private Thread worker;

	private Thread hookThread;

	private IntPtr hook;

	private IntPtr ownWindow;

	private IntPtr heldWindow;

	private uint hookThreadId;

	private Exception hookError;

	private int interval;

	private long count;

	private long sequence;

	private volatile bool active;

	public volatile bool AllowOwnWindow;

	public bool Active => active;

	public long Count => Interlocked.Read(ref count);

	public int[] HeldKeys
	{
		get
		{
			lock (gate)
			{
				return held.Keys.ToArray();
			}
		}
	}

	public event Action<string> Failed;

	public RepeatEngine()
		: this(Native.GetForegroundWindow, Native.Tap, useHook: true)
	{
	}

	internal RepeatEngine(Func<IntPtr> foreground, Func<int[], int> sender, bool useHook)
	{
		hookProc = OnKeyboard;
		foregroundWindow = foreground;
		tap = sender;
		installHook = useHook;
	}

	public void Start(IntPtr own, int[] codes, int milliseconds)
	{
		Stop();
		if (milliseconds < 10 || milliseconds > 5000)
		{
			throw new ArgumentException("间隔应为 10–5000 毫秒。");
		}
		HashSet<int> supported = new HashSet<int>(KeyCatalog.All.Select((KeySpec k) => k.Code));
		if (codes.Length == 0 || codes.Any((int k) => !supported.Contains(k)))
		{
			throw new ArgumentException("请选择有效的连发按键。");
		}
		selected = new HashSet<int>(codes);
		ownWindow = own;
		interval = milliseconds;
		count = 0L;
		sequence = 0L;
		cancel.Reset();
		hookReady.Reset();
		hookError = null;
		if (installHook)
		{
			hookThread = new Thread(HookLoop);
			hookThread.IsBackground = true;
			hookThread.Name = "LF keyboard listener";
			hookThread.SetApartmentState(ApartmentState.STA);
			hookThread.Start();
			hookReady.WaitOne();
			if (hookError != null)
			{
				Stop();
				throw hookError;
			}
		}
		active = true;
		worker = new Thread(Run);
		worker.IsBackground = true;
		worker.Name = "LF independent key repeat";
		worker.Start();
	}

	private void HookLoop()
	{
		try
		{
			using Control control = new Control();
			_ = control.Handle;
			hookThreadId = Native.GetCurrentThreadId();
			hook = Native.SetWindowsHookEx(13, hookProc, Native.GetModuleHandle(null), 0u);
			if (hook == IntPtr.Zero)
			{
				throw new InvalidOperationException("无法监听键盘。系统错误：" + Marshal.GetLastWin32Error());
			}
			hookReady.Set();
			Application.Run();
		}
		catch (Exception ex)
		{
			hookError = ex;
			hookReady.Set();
		}
		finally
		{
			if (hook != IntPtr.Zero)
			{
				Native.UnhookWindowsHookEx(hook);
				hook = IntPtr.Zero;
			}
		}
	}

	private IntPtr OnKeyboard(int code, IntPtr message, IntPtr data)
	{
		if (code >= 0 && active)
		{
			Native.HookData data2 = (Native.HookData)Marshal.PtrToStructure(data, typeof(Native.HookData));
			bool down = message.ToInt32() == 256 || message.ToInt32() == 260;
			bool up = message.ToInt32() == 257 || message.ToInt32() == 261;
			if (PhysicalKey(Native.PhysicalCode(data2), down, up, (data2.flags & 0x12) != 0))
			{
				return new IntPtr(1);
			}
		}
		return Native.CallNextHookEx(hook, code, message, data);
	}

	internal bool PhysicalKey(int key, bool down, bool up, bool injected = false)
	{
		if (!active || injected || !selected.Contains(key))
		{
			return false;
		}
		lock (gate)
		{
			if (up)
			{
				held.Remove(key);
				physicalDown.Remove(key);
			}
			else if (down)
			{
				IntPtr intPtr = foregroundWindow();
				if (intPtr != IntPtr.Zero && (intPtr != ownWindow || AllowOwnWindow))
				{
					if (heldWindow != intPtr)
					{
						held.Clear();
						heldWindow = intPtr;
					}
					if (!physicalDown.Add(key))
					{
						return true;
					}
					held[key] = new HeldKey
					{
						Due = Stopwatch.GetTimestamp() + interval * Stopwatch.Frequency / 1000,
						Order = sequence++
					};
				}
				else
				{
					held.Remove(key);
				}
			}
		}
		return false;
	}

	private void Run()
	{
		Native.timeBeginPeriod(1u);
		try
		{
			while (!cancel.WaitOne(0))
			{
				IntPtr intPtr;
				int[] array;
				lock (gate)
				{
					intPtr = foregroundWindow();
					if (intPtr != heldWindow || intPtr == IntPtr.Zero || (intPtr == ownWindow && !AllowOwnWindow))
					{
						held.Clear();
					}
					long now = Stopwatch.GetTimestamp();
					array = (from pair in held
						where pair.Value.Due <= now
						orderby pair.Value.Order
						select pair.Key).ToArray();
					int[] array2 = array;
					foreach (int key in array2)
					{
						held[key].Due = now + interval * Stopwatch.Frequency / 1000;
					}
				}
				if (array.Length > 0 && !cancel.WaitOne(0) && foregroundWindow() == intPtr)
				{
					Interlocked.Add(ref count, tap(array));
				}
				if (cancel.WaitOne(Math.Min(5, interval)))
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			active = false;
			this.Failed?.Invoke(ex.Message);
		}
		finally
		{
			active = false;
			Native.timeEndPeriod(1u);
		}
	}

	public void Stop()
	{
		active = false;
		cancel.Set();
		if (hookThread != null)
		{
			if (hookThread.IsAlive)
			{
				Native.PostThreadMessage(hookThreadId, 18u, UIntPtr.Zero, IntPtr.Zero);
			}
			hookThread.Join();
			hookThread = null;
		}
		if (worker != null)
		{
			worker.Join();
			worker = null;
		}
		lock (gate)
		{
			held.Clear();
			physicalDown.Clear();
			heldWindow = IntPtr.Zero;
		}
	}

	public void Dispose()
	{
		Stop();
		cancel.Dispose();
		hookReady.Dispose();
	}
}
