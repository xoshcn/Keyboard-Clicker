using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LF;

internal static class SelfTest
{
	private static void Capture(Form form, string directory, string name)
	{
		Application.DoEvents();
		using Bitmap bitmap = new Bitmap(form.Width, form.Height);
		form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
		bitmap.Save(Path.Combine(directory, name + ".png"));
	}

	private static void Pump(int ms)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < ms)
		{
			Application.DoEvents();
			Thread.Sleep(2);
		}
	}

	private static void CheckInterface(string directory, List<string> results)
	{
		Preferences preferences = Preferences.Decode(new string[3] { "10", "Q, W, E", "custom" });
		Check(preferences.Start == 119 && preferences.Stop == 120 && preferences.Interval == 10 && preferences.Effective.Count == 3, "Import v1 settings without rewriting them", results);
		Preferences preferences2 = Preferences.Decode(new string[3] { "100", "F9, A", "custom" });
		Check(preferences2.Start == preferences2.Stop && preferences2.Effective.Count == 2, "Legacy F9 selection remains usable", results);
		preferences.All = true;
		Check(!preferences.Effective.Any((KeySpec k) => k.Code == 119 || k.Code == 120), "Select all excludes both shortcuts", results);
		preferences.Start = Shortcut.Pack(Keys.A | Keys.Shift | Keys.Control);
		preferences.Stop = Shortcut.Pack(Keys.F6 | Keys.Alt);
		Preferences preferences3 = Preferences.Decode(preferences.Encode());
		Check(preferences3.Start == preferences.Start && preferences3.Stop == preferences.Stop && preferences3.All && preferences3.Names == preferences.Names && preferences3.Interval == preferences.Interval, "Preference round trip", results);
		Check(!preferences3.Effective.Any((KeySpec k) => k.Code == 65 || k.Code == 117) && preferences3.Effective.Any((KeySpec k) => k.Code == 119), "Modified shortcuts reserve primary keys and free F8", results);
		Check(Shortcut.Label(preferences3.Start) == "Ctrl+Shift+A" && Shortcut.Label(preferences3.Stop) == "Alt+F6", "Shortcut labels", results);
		Check(!Shortcut.Valid(0) && !Shortcut.Valid(123) && !Shortcut.Valid(16) && !Shortcut.Valid(27), "Reject invalid and reserved shortcuts", results);
		using (MainForm mainForm = new MainForm(demo: true))
		{
			mainForm.Model.Chosen = KeyCatalog.Parse("A,S,D,SPACE");
			mainForm.RefreshView();
			mainForm.Show();
			Pump(50);
			Capture(mainForm, directory, "界面预览");
			Signal signal = mainForm.Controls.OfType<Signal>().Single();
			Tile tile = signal.Controls.OfType<Tile>().Single((Tile x) => x.Text == "启动");
			Tile tile2 = signal.Controls.OfType<Tile>().Single((Tile x) => x.Text == "停止");
			tile.PerformClick();
			Pump(25);
			Check(mainForm.Running && tile2.Enabled && !tile.Enabled, "Start button activates engine and switches controls", results);
			TextBox textBox = mainForm.Controls.OfType<TextBox>().Single((TextBox x) => x.Multiline);
			textBox.Focus();
			Pump(25);
			Check(textBox.Focused && !textBox.Controls[0].Visible && textBox.ImeMode == ImeMode.Disable, "Trial area clears its hint and receives direct keys", results);
			if (Native.GetForegroundWindow() == mainForm.Handle && !Native.ModifierDown())
			{
				Native.Tap(new int[3] { 65, 83, 68 });
				Pump(100);
				Check(textBox.Text.ToUpperInvariant() == "ASD", "Main trial field receives keys without feedback or IME composition", results);
			}
			tile2.PerformClick();
			Check(!mainForm.Running && !tile2.Enabled && tile.Enabled, "Stop button releases engine and restores controls", results);
			textBox.Clear();
			mainForm.ActiveControl = null;
			mainForm.Controls.OfType<Tile>().Single((Tile x) => x.Text == "清空").PerformClick();
			tile.PerformClick();
			Check(!mainForm.Running, "Empty selection cannot start", results);
			mainForm.Controls.OfType<Tile>().Single((Tile x) => x.Text == "全选").PerformClick();
			Check(!mainForm.Controls.OfType<Tile>().Single((Tile x) => x.Text == "F8").Enabled && mainForm.Model.Effective.Count == KeyCatalog.All.Count - 2, "All button respects shortcuts", results);
			mainForm.Controls.OfType<Tile>().Single((Tile x) => x.Text == "还原").PerformClick();
			mainForm.Model.Chosen = KeyCatalog.Parse("A,S,D,SPACE");
			mainForm.RefreshView();
			mainForm.Dispatch(120);
			Check(!mainForm.Running, "Stop cannot start", results);
			mainForm.Dispatch(119);
			mainForm.Dispatch(119);
			Check(mainForm.Running, "Separate start is idempotent", results);
			mainForm.Dispatch(120);
			Check(!mainForm.Running, "Separate stop works", results);
			mainForm.Model.Start = (mainForm.Model.Stop = 117);
			mainForm.Dispatch(117);
			bool running = mainForm.Running;
			mainForm.Dispatch(117);
			Check(running && !mainForm.Running, "Same key toggles both ways", results);
			mainForm.Model.Start = 119;
			mainForm.Model.Stop = 120;
			using (Bindings bindings = new Bindings(mainForm.Handle))
			{
				using Form form = new Form();
				using Bindings bindings2 = new Bindings(form.Handle);
				int num = Shortcut.Pack(Keys.F6 | Keys.Shift | Keys.Control);
				int num2 = Shortcut.Pack(Keys.F7 | Keys.Control);
				Check(bindings.Apply(num, num2) == "", "Register real Windows combination shortcuts", results);
				Check(bindings2.Apply(num, num) != "", "Detect occupied shortcut", results);
				bindings.Clear();
				Check(bindings2.Apply(num, num) == "", "Rebind same key once after release", results);
				bindings2.Clear();
				using (Editor editor = new Editor(Page.Shortcuts, mainForm.Model, bindings))
				{
					editor.Show(mainForm);
					Pump(25);
					Capture(editor, directory, "快捷键");
					Tile[] array = (from c in editor.Controls.OfType<Tile>()
						where c.Text == "F8" || c.Text == "F9"
						orderby c.Left
						select c).ToArray();
					array[0].PerformClick();
					if (Native.GetForegroundWindow() == editor.Handle && !Native.ModifierDown())
					{
						Native.Tap(new int[1] { 117 });
						Pump(80);
						Check(array[0].Text == "F6", "Shortcut editor captures a Windows key event", results);
						array[0].PerformClick();
					}
					editor.Record(Keys.F6 | Keys.Shift | Keys.Control);
					array[1].PerformClick();
					editor.Record(Keys.F7 | Keys.Control);
					editor.Controls.OfType<Tile>().First((Tile c) => c.Text == "保存").PerformClick();
					Check(mainForm.Model.Start == num && mainForm.Model.Stop == num2, "Record and save two independent combinations", results);
				}
				bindings.Clear();
				mainForm.Model.Start = 119;
				mainForm.Model.Stop = 120;
			}
			Page[] array2 = new Page[2]
			{
				Page.Help,
				Page.Names
			};
			foreach (Page page in array2)
			{
				using Editor editor2 = new Editor(page, mainForm.Model, null);
				editor2.Show(mainForm);
				Pump(25);
				Capture(editor2, directory, page.ToString());
				editor2.Close();
			}
			mainForm.Model.Start = 117;
			mainForm.Model.Stop = 118;
			string text = mainForm.ConnectShortcuts();
			Check(text == "", "Bind two test keys to the real main window", results);
			Form form2 = new Form();
			form2.Text = "LF hotkey test";
			form2.ShowInTaskbar = false;
			form2.Width = 200;
			form2.Height = 100;
			using (Form form3 = form2)
			{
				form3.Show(mainForm);
				Native.SetForegroundWindow(form3.Handle);
				Pump(60);
				if (Native.GetForegroundWindow() == form3.Handle && !Native.ModifierDown())
				{
					Native.Tap(new int[1] { 117 });
					Pump(120);
					Check(mainForm.Running, "Windows delivered global Start while another window had focus", results);
					if (Native.GetForegroundWindow() == form3.Handle && !Native.ModifierDown())
					{
						Native.Tap(new int[1] { 118 });
						Pump(120);
						Check(!mainForm.Running, "Windows delivered global Stop while another window had focus", results);
					}
					else
					{
						mainForm.Dispatch(118);
						results.Add("SKIP: Test focus changed before Stop");
					}
				}
				else
				{
					results.Add("SKIP: Cannot focus isolated test window for global shortcut dispatch");
				}
				form3.Close();
			}
			mainForm.Model.Start = 119;
			mainForm.Model.Stop = 120;
			mainForm.PreviewPress();
			Capture(mainForm, directory, "连发状态");
			mainForm.Close();
		}
		float scale = UI.Scale;
		float[] array3 = new float[2] { 0.875f, 1.5f };
		for (int num4 = 0; num4 < array3.Length; num4++)
		{
			float num5 = (UI.Scale = array3[num4]);
			using MainForm mainForm2 = new MainForm(demo: true);
			mainForm2.Model.Start = Shortcut.Pack(Keys.NumPad7 | Keys.Shift | Keys.Control | Keys.Alt);
			mainForm2.Model.Stop = Shortcut.Pack(Keys.Delete | Keys.Shift | Keys.Control);
			mainForm2.RefreshView();
			mainForm2.Show();
			Capture(mainForm2, directory, (num5 < 1f) ? "小屏" : "高分屏");
			mainForm2.Close();
		}
		UI.Scale = scale;
		Check(condition: true, "Render main window, all dialogs, held status, small display and high DPI", results);
	}

	private static void Check(bool condition, string name, List<string> results)
	{
		if (!condition)
		{
			throw new Exception(name);
		}
		results.Add("PASS: " + name);
	}

	internal static void Run(string directory)
	{
		Directory.CreateDirectory(directory);
		List<string> list = new List<string>();
		try
		{
			Check((from k in KeyCatalog.Parse("a, 空格；b A\nF1")
				select k.Name).SequenceEqual(new string[4] { "A", "SPACE", "B", "F1" }), "Aliases and deduplication", list);
			string[] array = new string[2] { "", "A,UNKNOWN" };
			foreach (string text in array)
			{
				bool condition = false;
				try
				{
					KeyCatalog.Parse(text);
				}
				catch (ArgumentException)
				{
					condition = true;
				}
				Check(condition, "Reject invalid/reserved selection: " + text, list);
			}
			Check(KeyCatalog.All.Any((KeySpec k) => k.Code == 119) && KeyCatalog.All.Select((KeySpec k) => k.Code).Distinct().Count() == KeyCatalog.All.Count, "Catalog includes F8 and has unique physical codes", list);
			Check(Marshal.SizeOf(typeof(Native.Input)) == ((IntPtr.Size == 8) ? 40 : 28), "Windows INPUT ABI", list);
			Check(Native.PhysicalCode(new Native.HookData
			{
				key = 13u,
				flags = 1u
			}) == 269 && Native.PhysicalCode(new Native.HookData
			{
				key = 13u
			}) == 13, "Main and numpad Enter are independent", list);
			Check(Native.PhysicalCode(new Native.HookData
			{
				key = 35u,
				scan = 79u
			}) == 97 && Native.PhysicalCode(new Native.HookData
			{
				key = 35u,
				scan = 79u,
				flags = 1u
			}) == 35, "Numpad key identity survives Num Lock changes", list);
			Check(Native.MakeKey(269, up: false).data.keyboard.key == 13 && (Native.MakeKey(269, up: false).data.keyboard.flags & 1) != 0, "Numpad Enter injection uses extended Return", list);
			List<KeyPosition> positions = KeyboardLayout.Positions;
			Check(KeyCatalog.All.All((KeySpec k) => positions.Count((KeyPosition p) => p.Name == k.Name) == 1), "Every selectable key appears once in physical layout", list);
			Check(string.Join("", (from p in positions
				where p.Y == 96 && p.X >= 1.5 && p.X < 11.5
				select p.Name).ToArray()) == "QWERTYUIOP", "QWERTY top letter row", list);
			Check(string.Join("", (from p in positions
				where p.Y == 138 && p.X >= 1.75 && p.X < 10.75
				select p.Name).ToArray()) == "ASDFGHJKL", "Home letter row", list);
			Check(string.Join("", (from p in positions
				where p.Y == 180 && p.X >= 2.25 && p.X < 9.25
				select p.Name).ToArray()) == "ZXCVBNM", "Bottom letter row", list);
			for (int num2 = 0; num2 < positions.Count; num2++)
			{
				for (int num3 = num2 + 1; num3 < positions.Count; num3++)
				{
					KeyPosition keyPosition = positions[num2];
					KeyPosition keyPosition2 = positions[num3];
					RectangleF rectangleF = new RectangleF((float)(keyPosition.X * 43.0), keyPosition.Y, (float)(keyPosition.Width * 43.0 - 4.0), keyPosition.Height);
					RectangleF rect = new RectangleF((float)(keyPosition2.X * 43.0), keyPosition2.Y, (float)(keyPosition2.Width * 43.0 - 4.0), keyPosition2.Height);
					if (rectangleF.IntersectsWith(rect))
					{
						throw new Exception("Keyboard keys overlap: " + keyPosition.Name + "/" + keyPosition2.Name);
					}
				}
			}
			Check(condition: true, "All physical keyboard key bounds are disjoint", list);
			RunEngineTests(list);
			using (RepeatEngine repeatEngine = new RepeatEngine())
			{
				repeatEngine.Start(Native.GetForegroundWindow(), new int[1] { 65 }, 5000);
				Stopwatch stopwatch = Stopwatch.StartNew();
				repeatEngine.Stop();
				Check(stopwatch.ElapsedMilliseconds < 250, "Real keyboard hook starts and stops promptly at 5000 ms interval", list);
			}
			CheckInterface(directory, list);
			RunInputTest(list);
			list.Add("AVAILABLE TESTS PASSED; inspect SKIP lines for environment limits.");
		}
		catch (Exception ex2)
		{
			list.Add("FAILED: " + ex2);
			Environment.ExitCode = 1;
		}
		File.WriteAllLines(Path.Combine(directory, "self-test.txt"), list, Encoding.UTF8);
	}

	private static void RunEngineTests(List<string> results)
	{
		IntPtr foreground = default(IntPtr);
		ref IntPtr reference = ref foreground;
		reference = new IntPtr(42);
		List<int> sent = new List<int>();
		object gate = new object();
		Func<int[], int> sender = delegate(int[] codes)
		{
			lock (gate)
			{
				sent.AddRange(codes);
			}
			return codes.Length;
		};
		Func<int[]> snapshot = delegate
		{
			lock (gate)
			{
				return sent.ToArray();
			}
		};
		Action action = delegate
		{
			lock (gate)
			{
				sent.Clear();
			}
		};
		Func<IntPtr> foreground2 = () => foreground;
		using RepeatEngine repeatEngine = new RepeatEngine(foreground2, sender, useHook: false);
		int[] array = new int[2] { 9, 5001 };
		foreach (int num2 in array)
		{
			bool condition = false;
			try
			{
				repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, num2);
			}
			catch (ArgumentException)
			{
				condition = true;
			}
			Check(condition, "Reject interval: " + num2, results);
		}
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 20);
		Thread.Sleep(75);
		Check(snapshot().Length == 0, "Enabling never generates input without a physical press", results);
		Check(!repeatEngine.PhysicalKey(66, down: true, up: false) && !repeatEngine.PhysicalKey(66, down: true, up: false), "Unselected keys pass through including native repetition", results);
		Thread.Sleep(40);
		Check(snapshot().Length == 0, "Unselected held keys never generate extra input", results);
		Check(!repeatEngine.PhysicalKey(65, down: true, up: false), "Initial press passes through immediately", results);
		Check(repeatEngine.PhysicalKey(65, down: true, up: false), "Native typematic duplicates suppressed for selected key", results);
		Thread.Sleep(85);
		Check(!repeatEngine.PhysicalKey(65, down: false, up: true), "Release passes through", results);
		Thread.Sleep(20);
		int num3 = snapshot().Length;
		Thread.Sleep(50);
		Check(num3 >= 2 && snapshot().Length == num3, "Only held selected key repeats; release stops it", results);
		repeatEngine.Stop();
		action();
		repeatEngine.Start(new IntPtr(1), new int[3] { 65, 83, 68 }, 35);
		repeatEngine.PhysicalKey(68, down: true, up: false);
		repeatEngine.PhysicalKey(83, down: true, up: false);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		Thread.Sleep(150);
		int[] firstBatch = snapshot();
		Check(firstBatch.Distinct().SequenceEqual(new int[3] { 68, 83, 65 }), "Simultaneous output follows actual press order, not selection order", results);
		Check(new int[3] { 68, 83, 65 }.All((int k) => firstBatch.Count((int code) => code == k) >= 3), "D, S and A all repeat concurrently without last-key takeover", results);
		repeatEngine.PhysicalKey(68, down: false, up: true);
		Thread.Sleep(20);
		int[] source = snapshot();
		Thread.Sleep(90);
		int[] source2 = snapshot();
		Check(source2.Count((int k) => k == 68) == source.Count((int k) => k == 68) && source2.Count((int k) => k == 83) > source.Count((int k) => k == 83) && source2.Count((int k) => k == 65) > source.Count((int k) => k == 65), "Releasing D leaves S and A repeating independently", results);
		repeatEngine.Stop();
		int num4 = snapshot().Length;
		Thread.Sleep(60);
		Check(snapshot().Length == num4, "Stop returns with no subsequent output", results);
		action();
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 80);
		bool flag = repeatEngine.PhysicalKey(65, down: true, up: false);
		bool flag2 = repeatEngine.PhysicalKey(65, down: false, up: true);
		Thread.Sleep(110);
		repeatEngine.Stop();
		Check(!flag && !flag2 && snapshot().Length == 0, "Short taps produce no extra press and are not swallowed", results);
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 20);
		repeatEngine.PhysicalKey(65, down: true, up: false, injected: true);
		Thread.Sleep(50);
		Check(snapshot().Length == 0, "Injected key-down cannot start a feedback loop", results);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		repeatEngine.PhysicalKey(65, down: false, up: true, injected: true);
		Thread.Sleep(75);
		repeatEngine.Stop();
		Check(snapshot().Length >= 2, "Injected key-up does not cancel a physical hold", results);
		action();
		repeatEngine.Start(new IntPtr(1), KeyCatalog.All.Select((KeySpec k) => k.Code).ToArray(), 30);
		Check(!repeatEngine.PhysicalKey(17, down: true, up: false), "Modifiers keep their native behavior", results);
		foreach (KeySpec item in KeyCatalog.All)
		{
			repeatEngine.PhysicalKey(item.Code, down: true, up: false);
		}
		Thread.Sleep(110);
		repeatEngine.Stop();
		Check(KeyCatalog.All.All((KeySpec k) => snapshot().Count((int code) => code == k.Code) >= 2), "All supported keys can be held concurrently in software", results);
		action();
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 35);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		foreground = new IntPtr(43);
		Thread.Sleep(70);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		Thread.Sleep(60);
		Check(snapshot().Length == 0, "Focus change clears holds and does not restart from native repeat", results);
		repeatEngine.PhysicalKey(65, down: false, up: true);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		Thread.Sleep(90);
		repeatEngine.Stop();
		Check(snapshot().Length >= 2, "Fresh press works in the new foreground window", results);
		action();
		foreground = new IntPtr(1);
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 15);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		Thread.Sleep(50);
		Check(snapshot().Length == 0, "Own settings controls receive no extra input", results);
		repeatEngine.AllowOwnWindow = true;
		repeatEngine.PhysicalKey(65, down: true, up: false);
		Thread.Sleep(65);
		Check(snapshot().Length >= 2, "Local test area explicitly allows held-key repetition", results);
		repeatEngine.AllowOwnWindow = false;
		Thread.Sleep(20);
		int num5 = snapshot().Length;
		Thread.Sleep(40);
		repeatEngine.Stop();
		Check(snapshot().Length == num5, "Leaving local test area clears active holds", results);
		action();
		repeatEngine.Start(new IntPtr(1), new int[1] { 65 }, 10);
		Thread.Sleep(40);
		repeatEngine.Stop();
		Check(snapshot().Length == 0, "Restart never resumes stale held keys", results);
	}

	private static void RunInputTest(List<string> results)
	{
		Form form = new Form();
		form.Text = "LF isolated input verification";
		form.Width = 420;
		form.Height = 160;
		form.StartPosition = FormStartPosition.CenterScreen;
		using Form form2 = form;
		TextBox textBox = new TextBox();
		textBox.Dock = DockStyle.Fill;
		textBox.Multiline = true;
		textBox.ImeMode = ImeMode.Disable;
		using TextBox textBox2 = textBox;
		using RepeatEngine repeatEngine = new RepeatEngine();
		form2.Controls.Add(textBox2);
		form2.Show();
		Native.SetForegroundWindow(form2.Handle);
		textBox2.Focus();
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < 500 && Native.GetForegroundWindow() != form2.Handle)
		{
			Application.DoEvents();
			Thread.Sleep(5);
		}
		if (Native.GetForegroundWindow() != form2.Handle)
		{
			results.Add("SKIP: Real SendInput integration: execution desktop did not grant foreground focus. No keys sent.");
			form2.Close();
			return;
		}
		repeatEngine.Start(new IntPtr(-1), new int[1] { 65 }, 35);
		repeatEngine.PhysicalKey(65, down: true, up: false);
		stopwatch.Restart();
		while (stopwatch.ElapsedMilliseconds < 155)
		{
			Application.DoEvents();
			Thread.Sleep(3);
		}
		repeatEngine.PhysicalKey(65, down: false, up: true);
		repeatEngine.Stop();
		Application.DoEvents();
		int length = textBox2.Text.Length;
		results.Add("native sent " + repeatEngine.Count + " accepted " + length + ", focused " + textBox2.Focused + ", ime " + textBox2.ImeMode);
		Check(length >= 2 && textBox2.Text.ToLowerInvariant().All((char c) => c == 'a'), "Actual native injection during a simulated physical hold", results);
		stopwatch.Restart();
		while (stopwatch.ElapsedMilliseconds < 80)
		{
			Application.DoEvents();
			Thread.Sleep(3);
		}
		Check(textBox2.Text.Length == length && (Native.GetAsyncKeyState(65) & 0x8000) == 0, "Actual native injection stops and leaves key released", results);
		form2.Close();
	}
}
