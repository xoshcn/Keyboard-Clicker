using System;
using System.Runtime.InteropServices;

namespace LF;

internal static class Native
{
	internal struct MouseInput
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint flags;

		public uint time;

		public UIntPtr extra;
	}

	internal struct KeyboardInput
	{
		public ushort key;

		public ushort scan;

		public uint flags;

		public uint time;

		public UIntPtr extra;
	}

	[StructLayout(LayoutKind.Explicit)]
	internal struct InputUnion
	{
		[FieldOffset(0)]
		public MouseInput mouse;

		[FieldOffset(0)]
		public KeyboardInput keyboard;
	}

	internal struct Input
	{
		public uint type;

		public InputUnion data;
	}

	internal struct HookData
	{
		public uint key;

		public uint scan;

		public uint flags;

		public uint time;

		public UIntPtr extra;
	}

	internal delegate IntPtr HookProc(int code, IntPtr message, IntPtr data);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern uint SendInput(uint count, Input[] inputs, int size);

	[DllImport("user32.dll")]
	internal static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	internal static extern bool SetForegroundWindow(IntPtr window);

	[DllImport("user32.dll")]
	internal static extern short GetAsyncKeyState(int key);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern IntPtr SetWindowsHookEx(int id, HookProc proc, IntPtr module, uint thread);

	[DllImport("user32.dll")]
	internal static extern bool UnhookWindowsHookEx(IntPtr hook);

	[DllImport("user32.dll")]
	internal static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr msg, IntPtr data);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	internal static extern IntPtr GetModuleHandle(string name);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);

	[DllImport("user32.dll")]
	internal static extern bool UnregisterHotKey(IntPtr window, int id);

	[DllImport("user32.dll")]
	internal static extern uint MapVirtualKey(uint key, uint type);

	[DllImport("winmm.dll")]
	internal static extern uint timeBeginPeriod(uint period);

	[DllImport("winmm.dll")]
	internal static extern uint timeEndPeriod(uint period);

	[DllImport("kernel32.dll")]
	internal static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	internal static extern bool PostThreadMessage(uint thread, uint message, UIntPtr wparam, IntPtr lparam);

	internal static int PhysicalCode(HookData data)
	{
		bool flag = (data.flags & 1) != 0;
		if (data.key == 13 && flag)
		{
			return 269;
		}
		if (!flag)
		{
			switch (data.scan)
			{
			case 71u:
				return 103;
			case 72u:
				return 104;
			case 73u:
				return 105;
			case 75u:
				return 100;
			case 76u:
				return 101;
			case 77u:
				return 102;
			case 79u:
				return 97;
			case 80u:
				return 98;
			case 81u:
				return 99;
			case 82u:
				return 96;
			case 83u:
				return 110;
			}
		}
		return (int)data.key;
	}

	internal static bool ModifierDown()
	{
		if ((GetAsyncKeyState(16) & 0x8000) == 0 && (GetAsyncKeyState(17) & 0x8000) == 0 && (GetAsyncKeyState(18) & 0x8000) == 0 && (GetAsyncKeyState(91) & 0x8000) == 0)
		{
			return (GetAsyncKeyState(92) & 0x8000) != 0;
		}
		return true;
	}

	internal static Input MakeKey(int code, bool up)
	{
		bool flag = (code >= 33 && code <= 40) || code == 45 || code == 46 || code == 111 || code == 269;
		code &= 0xFF;
		return new Input
		{
			type = 1u,
			data = new InputUnion
			{
				keyboard = new KeyboardInput
				{
					key = (ushort)code,
					scan = (ushort)MapVirtualKey((uint)code, 0u),
					flags = (uint)((up ? 2 : 0) | (flag ? 1 : 0)),
					extra = new UIntPtr(1279677008u)
				}
			}
		};
	}

	internal static int Tap(int[] codes)
	{
		Input[] array = new Input[codes.Length * 2];
		for (int i = 0; i < codes.Length; i++)
		{
			ref Input reference = ref array[2 * i];
			reference = MakeKey(codes[i], up: false);
			ref Input reference2 = ref array[2 * i + 1];
			reference2 = MakeKey(codes[i], up: true);
		}
		uint num = SendInput((uint)array.Length, array, Marshal.SizeOf(typeof(Input)));
		if (num != array.Length)
		{
			if ((num & 1) != 0)
			{
				Input input = array[num];
				SendInput(1u, new Input[1] { input }, Marshal.SizeOf(typeof(Input)));
			}
			throw new InvalidOperationException("按键发送被系统阻止。若目标以管理员身份运行，请以相同权限运行本工具。");
		}
		return codes.Length;
	}
}
