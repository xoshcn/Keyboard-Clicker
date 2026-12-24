using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace LF;

internal sealed class MainForm : Shell
{
	private const int Hero = 1253172;

	private readonly RepeatEngine engine = new RepeatEngine();

	private readonly System.Windows.Forms.Timer pulse = new System.Windows.Forms.Timer
	{
		Interval = 40
	};

	private readonly Stopwatch watch = Stopwatch.StartNew();

	private readonly Signal signal = new Signal();

	private readonly SpeedSlider speed = new SpeedSlider();

	private readonly Dictionary<KeySpec, Tile> caps = new Dictionary<KeySpec, Tile>();

	private readonly TextBox interval;

	private readonly TextBox test;

	private readonly Label hint = new Label();

	internal Mutex LegacyGuard;

	private int legacyTicks;

	private readonly Tile start;

	private readonly Tile stop;

	private readonly Tile configure;

	private readonly Tile all;

	private readonly Tile clear;

	private readonly Tile edit;

	private readonly Tile minus;

	private readonly Tile plus;

	private readonly Tile pin;

	private readonly Tile help;

	private readonly Preferences cfg;

	private readonly bool preview;

	private readonly Icon logo;

	private HashSet<int> held = new HashSet<int>();

	private Bindings bindings;

	private bool active;

	private bool editing;

	private bool closing;

	private int selectedCount;

	private long total;

	private double lastTick;

	private string warning = "";

	private readonly Rectangle stats = UI.R(634.0, 208.0, 471.0, 70.0);

	internal bool Running => active;

	internal Preferences Model => cfg;

	public MainForm(bool demo)
		: base(1144, 756)
	{
		preview = demo;
		cfg = (demo ? new Preferences() : Preferences.Load());
		Text = "LF 连发助手 2.0 修复版";
		base.ShowInTaskbar = true;
		base.StartPosition = FormStartPosition.CenterScreen;
		logo = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		base.Icon = logo;
		SuspendLayout();
		help = AddButton("", UI.R(956.0, 14.0, 38.0, 38.0), delegate
		{
			Open(Page.Help);
		}, "help", "使用说明", bare: true, 725018);
		pin = AddButton("", UI.R(1000.0, 14.0, 38.0, 38.0), TogglePin, "pin", "窗口置顶", bare: true, 725018);
		AddButton("", UI.R(1044.0, 14.0, 38.0, 38.0), delegate
		{
			base.WindowState = FormWindowState.Minimized;
		}, "minus", "最小化", bare: true, 725018);
		AddButton("", UI.R(1088.0, 14.0, 38.0, 38.0), base.Close, "close", "关闭", bare: true, 725018);
		signal.Bounds = UI.R(24.0, 66.0, 1096.0, 122.0);
		base.Controls.Add(signal);
		start = AddButton("启动", UI.R(634.0, 21.0, 211.0, 52.0), Begin, "play", "启动连发", bare: false, 1253172);
		stop = AddButton("停止", UI.R(859.0, 21.0, 211.0, 52.0), Stop, "stop", "停止连发", bare: false, 1253172);
		configure = AddButton("自定义快捷键", UI.R(778.0, 79.0, 148.0, 32.0), delegate
		{
			Open(Page.Shortcuts);
		}, "edit", "设置全局启动和停止快捷键", bare: true, 1253172);
		Tile[] array = new Tile[3] { start, stop, configure };
		foreach (Tile tile in array)
		{
			tile.Parent = signal;
			tile.Ink = 11650265;
		}
		start.Primary = true;
		start.Fill = 5106892;
		start.End = 5823225;
		start.Rim = -1;
		start.Ink = 532266;
		stop.Rim = 6832207;
		stop.Fill = 3417395;
		stop.Ink = 16746648;
		minus = AddButton("", UI.R(178.0, 223.0, 34.0, 38.0), delegate
		{
			Change(-1);
		}, "minus", "减少间隔，按住 Shift 每次减少 10 毫秒", bare: true);
		plus = AddButton("", UI.R(320.0, 223.0, 34.0, 38.0), delegate
		{
			Change(1);
		}, "plus", "增加间隔，按住 Shift 每次增加 10 毫秒", bare: true);
		interval = Field(UI.R(224.0, 229.0, 54.0, 26.0), "连发间隔，10 至 5000 毫秒", 791585, 17);
		interval.ImeMode = ImeMode.Disable;
		interval.TextAlign = HorizontalAlignment.Center;
		interval.MaxLength = 4;
		interval.KeyPress += delegate(object source, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		};
		interval.Leave += delegate
		{
			CommitInterval();
		};
		interval.KeyDown += delegate(object source, KeyEventArgs e)
		{
			if (!active && (e.KeyCode == Keys.Return || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
			{
				e.SuppressKeyPress = true;
				if (e.KeyCode == Keys.Return)
				{
					CommitInterval();
					base.ActiveControl = null;
				}
				else
				{
					Change((e.KeyCode == Keys.Up) ? 1 : (-1));
				}
			}
		};
		interval.TextChanged += delegate
		{
			if (int.TryParse(interval.Text, out var result) && result >= 10 && result <= 5000)
			{
				speed.Value = result;
				speed.Invalidate();
			}
		};
		speed.Bounds = UI.R(373.0, 222.0, 223.0, 40.0);
		speed.UpdateValue = SetInterval;
		base.Controls.Add(speed);
		SetInterval(cfg.Interval);
		tips.SetToolTip(speed, "拖动调节 10～5000 毫秒，也可以在左侧输入数值");
		edit = AddButton("输入按键", UI.R(803.0, 311.0, 112.0, 34.0), delegate
		{
			Open(Page.Names);
		}, "edit");
		all = AddButton("全选", UI.R(925.0, 311.0, 82.0, 34.0), SelectAllKeys, "all");
		clear = AddButton("清空", UI.R(1017.0, 311.0, 82.0, 34.0), ClearKeys, "clear");
		foreach (KeyPosition pos in KeyboardLayout.Positions)
		{
			List<KeySpec> list = KeyCatalog.All;
			Predicate<KeySpec> match = (KeySpec k) => k.Name == pos.Name;
			KeySpec spec = list.Find(match);
			Rectangle bounds = UI.R(46.0 + pos.X * 46.0, 364.0 + (double)pos.Y * 1.08, pos.Width * 46.0 - 6.0, (double)(pos.Height + 4) * 1.08 - 6.0);
			Tile tile2 = AddButton(pos.Label, bounds, delegate
			{
				ToggleKey(spec);
			});
			tile2.TabStop = false;
			tile2.KeyCap = true;
			tile2.Latin = pos.Name != "SPACE";
			tile2.SizePx = ((pos.Label.Length >= 5 && pos.Width < 1.1) ? 11 : ((pos.Label.Length == 1 && !char.IsLetterOrDigit(pos.Label[0])) ? 17 : ((pos.Label.Length > 1) ? 13 : 15)));
			if (spec == null)
			{
				tile2.Rim = 2108734;
				tile2.Fill = 1516082;
				tile2.Ink = 7439000;
				tile2.Enabled = false;
				tile2.Cursor = Cursors.Default;
			}
			else
			{
				caps.Add(spec, tile2);
			}
		}
		test = Field(UI.R(168.0, 701.0, 871.0, 25.0), "试打区", 791585, 16);
		test.ImeMode = ImeMode.Disable;
		test.Multiline = true;
		test.AcceptsReturn = true;
		test.AcceptsTab = true;
		test.WordWrap = false;
		test.SetBounds(UI.D(168.0), UI.D(700.0), UI.D(874.0), UI.D(24.0));
		test.MaxLength = 50000;
		hint.Bounds = test.ClientRectangle;
		hint.Text = "点击这里，启动后按住所选键测试连发";
		hint.ForeColor = UI.C(7701917);
		hint.BackColor = UI.C(791585);
		hint.TextAlign = ContentAlignment.MiddleLeft;
		hint.Cursor = Cursors.IBeam;
		hint.Click += delegate
		{
			test.Focus();
		};
		test.Controls.Add(hint);
		hint.BringToFront();
		test.GotFocus += delegate
		{
			engine.AllowOwnWindow = true;
			RefreshHint();
		};
		test.LostFocus += delegate
		{
			engine.AllowOwnWindow = false;
			RefreshHint();
		};
		test.TextChanged += delegate
		{
			RefreshHint();
		};
		AddButton("", UI.R(1061.0, 693.0, 40.0, 38.0), delegate
		{
			test.Clear();
			test.Focus();
		}, "trash", "清空试打区", bare: true, 791585);
		engine.Failed += delegate(string message)
		{
			if (!closing && base.IsHandleCreated)
			{
				BeginInvoke((Action)delegate
				{
					if (!closing && active && !engine.Active)
					{
						Stop();
						signal.Warning = message;
					}
				});
			}
		};
		pulse.Tick += delegate
		{
			TickFrame();
		};
		ResumeLayout(performLayout: false);
		RefreshView();
		RefreshHint();
		base.Shown += delegate
		{
			base.ActiveControl = null;
			if (!preview)
			{
				ConnectShortcuts();
				pulse.Start();
			}
		};
	}

	private void TogglePin()
	{
		base.TopMost = !base.TopMost;
		pin.Ink = (base.TopMost ? 5106892 : 10267839);
		pin.Invalidate();
		tips.SetToolTip(pin, base.TopMost ? "取消置顶" : "窗口置顶");
	}

	private void RefreshHint()
	{
		hint.Visible = !test.Focused && test.TextLength == 0;
		Invalidate(UI.R(154.0, 691.0, 905.0, 42.0));
	}

	private void SetInterval(int value)
	{
		cfg.Interval = Math.Min(5000, Math.Max(10, value));
		interval.Text = cfg.Interval.ToString();
		speed.Value = cfg.Interval;
		speed.Invalidate();
	}

	private void CommitInterval()
	{
		SetInterval(int.TryParse(interval.Text, out var result) ? result : cfg.Interval);
	}

	private void Change(int sign)
	{
		CommitInterval();
		SetInterval(cfg.Interval + sign * (((Control.ModifierKeys & Keys.Shift) == 0) ? 1 : 10));
	}

	internal string ConnectShortcuts()
	{
		if (bindings == null)
		{
			bindings = new Bindings(base.Handle);
		}
		Bind();
		return warning;
	}

	private void Bind()
	{
		if (LegacyGuard != null)
		{
			warning = "请先关闭旧版连发助手，新版会自动接管快捷键";
		}
		else if (bindings != null)
		{
			warning = bindings.Apply(cfg.Start, cfg.Stop);
		}
		signal.Warning = warning;
		start.Enabled = !active && LegacyGuard == null;
		signal.Invalidate();
	}

	private void Persist()
	{
		if (!preview && !cfg.Save())
		{
			signal.Warning = "无法保存偏好，本次设置仍然有效";
		}
	}

	private void Open(Page page)
	{
		if (active || editing || bindings == null)
		{
			return;
		}
		CommitInterval();
		editing = true;
		bindings.Clear();
		try
		{
			using Editor editor = new Editor(page, cfg, (LegacyGuard == null) ? bindings : null);
			DialogResult dialogResult = editor.ShowDialog(this);
			if (LegacyGuard != null)
			{
				bindings.Clear();
			}
			if (dialogResult == DialogResult.OK && page == Page.Shortcuts && LegacyGuard == null)
			{
				warning = (signal.Warning = "");
			}
			else
			{
				Bind();
			}
			if (dialogResult == DialogResult.OK)
			{
				Persist();
			}
		}
		finally
		{
			editing = false;
			RefreshView();
		}
	}

	private void SelectAllKeys()
	{
		cfg.All = !cfg.All;
		signal.Warning = warning;
		RefreshView();
	}

	private void ClearKeys()
	{
		cfg.All = false;
		cfg.Chosen.Clear();
		signal.Warning = warning;
		RefreshView();
	}

	private void ToggleKey(KeySpec spec)
	{
		if (!active && spec != null && !Shortcut.Reserved(spec.Code, cfg.Start, cfg.Stop))
		{
			if (cfg.All)
			{
				cfg.Chosen = cfg.Effective;
				cfg.All = false;
			}
			if (!cfg.Chosen.Remove(spec))
			{
				cfg.Chosen.Add(spec);
			}
			signal.Warning = warning;
			RefreshView();
		}
	}

	internal void RefreshView()
	{
		List<KeySpec> effective = cfg.Effective;
		selectedCount = effective.Count;
		foreach (KeyValuePair<KeySpec, Tile> cap in caps)
		{
			KeySpec key = cap.Key;
			Tile value = cap.Value;
			bool flag = Shortcut.Reserved(key.Code, cfg.Start, cfg.Stop);
			bool flag2 = effective.Contains(key);
			bool flag3 = held.Contains(key.Code);
			value.Enabled = !active && !flag;
			value.Cursor = (value.Enabled ? Cursors.Hand : Cursors.Default);
			value.Fill = (flag ? 3878951 : (flag3 ? 15466490 : (flag2 ? 5828049 : 2504268)));
			value.End = (flag ? (-1) : (flag3 ? 5106892 : (flag2 ? 3528640 : 1911614)));
			value.Rim = (flag ? 8479035 : (flag3 ? 16777215 : (flag2 ? 8189914 : 3425886)));
			value.Ink = (flag ? 16763769 : (flag2 ? 534570 : 14674423));
			value.Bold = flag2 || flag;
			value.Invalidate();
		}
		Control[] array = new Control[9] { edit, all, clear, speed, minus, plus, configure, start, help };
		foreach (Control control in array)
		{
			control.Enabled = !active;
		}
		interval.ReadOnly = active;
		stop.Enabled = active;
		start.Enabled = !active && LegacyGuard == null;
		all.Text = (cfg.All ? "还原" : "全选");
		all.Ink = (cfg.All ? 5106892 : 15857407);
		configure.Text = (active ? "停止后可改键" : "自定义快捷键");
		start.ShortcutText = Shortcut.Label(cfg.Start);
		stop.ShortcutText = Shortcut.Label(cfg.Stop);
		start.Fill = (active ? 1520443 : 5106892);
		start.End = (active ? (-1) : 5823225);
		start.Ink = (active ? 5106892 : 532266);
		stop.Fill = (active ? 16751014 : 3417395);
		stop.End = (active ? 16742024 : (-1));
		stop.Ink = (active ? 4331561 : 16746648);
		signal.Running = active;
		signal.Held = held.Count;
		signal.Invalidate();
		Invalidate();
	}

	private void Begin()
	{
		if (active || editing || closing || LegacyGuard != null)
		{
			return;
		}
		CommitInterval();
		List<KeySpec> effective = cfg.Effective;
		if (effective.Count == 0)
		{
			signal.Warning = "请先在下方选择连发按键";
			signal.Invalidate();
			return;
		}
		try
		{
			engine.Start(base.Handle, effective.Select((KeySpec k) => k.Code).ToArray(), cfg.Interval);
			total = 0L;
			active = true;
			signal.Warning = warning;
			if (!test.Focused)
			{
				base.ActiveControl = null;
			}
			RefreshView();
			Persist();
		}
		catch (Exception ex)
		{
			Stop();
			signal.Warning = ex.Message;
			signal.Invalidate();
		}
	}

	private void Stop()
	{
		engine.Stop();
		active = false;
		held.Clear();
		total = engine.Count;
		signal.Warning = warning;
		RefreshView();
	}

	internal void Dispatch(int hk)
	{
		if (hk == 0 || editing || closing)
		{
			return;
		}
		if (active)
		{
			if (hk == cfg.Stop)
			{
				Stop();
			}
		}
		else if (hk == cfg.Start)
		{
			Begin();
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && bindings != null)
		{
			Dispatch(bindings.Lookup(m.WParam.ToInt32()));
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	private void TickFrame()
	{
		if (LegacyGuard != null && !editing && ++legacyTicks >= 20)
		{
			legacyTicks = 0;
			bool flag;
			try
			{
				flag = LegacyGuard.WaitOne(0);
			}
			catch (AbandonedMutexException)
			{
				flag = true;
			}
			if (flag)
			{
				LegacyGuard = null;
				Bind();
				RefreshView();
			}
		}
		if (base.WindowState != FormWindowState.Minimized && !editing)
		{
			double totalSeconds = watch.Elapsed.TotalSeconds;
			signal.Time += Math.Min(totalSeconds - lastTick, 0.1) * (active ? 2.2 : 1.0);
			lastTick = totalSeconds;
			RefreshStats();
			signal.Invalidate();
		}
	}

	private void RefreshStats()
	{
		if (active)
		{
			int[] heldKeys = engine.HeldKeys;
			if (!held.SetEquals(heldKeys))
			{
				held = new HashSet<int>(heldKeys);
				RefreshView();
			}
			if (total != engine.Count)
			{
				total = engine.Count;
				Invalidate(stats);
			}
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		closing = true;
		pulse.Stop();
		engine.Stop();
		if (bindings != null)
		{
			bindings.Clear();
		}
		CommitInterval();
		Persist();
		base.OnFormClosing(e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !base.IsDisposed)
		{
			closing = true;
			pulse.Dispose();
			if (bindings != null)
			{
				bindings.Dispose();
			}
			engine.Dispose();
			if (logo != null)
			{
				logo.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		UI.Box(graphics, base.ClientRectangle, 10, -1, 2371909);
		Brand.Draw(graphics, UI.R(25.0, 15.0, 36.0, 36.0));
		UI.Type(graphics, "LF", UI.R(73.0, 12.0, 35.0, 39.0), 23, 15857407, bold: true, center: false, latin: true);
		UI.Type(graphics, "连发助手", UI.R(108.0, 13.0, 100.0, 39.0), 21, 15857407, bold: true);
		UI.Box(graphics, UI.R(207.0, 22.0, 47.0, 23.0), 6, 1454140, 2247511);
		UI.Type(graphics, "v2.0", UI.R(207.0, 21.0, 47.0, 23.0), 13, 5106892, bold: true, center: true, latin: true);
		UI.Line(graphics, 2371909, 944f, 22f, 944f, 44f);
		UI.Box(graphics, UI.R(24.0, 204.0, 1096.0, 76.0), 15, 1186601, 2371909);
		UI.Icon(graphics, "clock", 46.0, 231.0, 22.0, 5106892);
		UI.Type(graphics, "连发间隔", UI.R(79.0, 221.0, 90.0, 41.0), 17, 15857407, bold: true);
		UI.Box(graphics, UI.R(216.0, 223.0, 96.0, 38.0), 8, 791585, 2371909);
		UI.Type(graphics, "ms", UI.R(282.0, 223.0, 30.0, 38.0), 14, 10267839, bold: false, center: false, latin: true);
		UI.Line(graphics, 2371909, 622f, 223f, 622f, 261f);
		UI.Icon(graphics, "board", 651.0, 231.0, 23.0, 5752574);
		UI.Type(graphics, "按住键数", UI.R(685.0, 221.0, 87.0, 41.0), 15, 10267839);
		UI.Type(graphics, held.Count.ToString(), UI.R(775.0, 219.0, 64.0, 43.0), 25, 15857407, bold: true, center: false, latin: true);
		UI.Line(graphics, 2371909, 830f, 223f, 830f, 261f);
		UI.Icon(graphics, "wave", 861.0, 231.0, 22.0, 5106892);
		UI.Type(graphics, "连发次数", UI.R(892.0, 221.0, 80.0, 41.0), 15, 10267839);
		UI.Type(graphics, total.ToString("N0"), UI.R(976.0, 219.0, 128.0, 43.0), (total < 1000000) ? 25 : 18, 15857407, bold: true, center: false, latin: true);
		UI.Box(graphics, UI.R(24.0, 296.0, 1096.0, 365.0), 15, 1186601, 2371909);
		UI.Icon(graphics, "board", 46.0, 316.0, 24.0, 5106892);
		UI.Type(graphics, "连发按键", UI.R(81.0, 305.0, 86.0, 44.0), 18, 15857407, bold: true);
		UI.Box(graphics, UI.R(168.0, 315.0, 77.0, 26.0), 7, 1390133);
		UI.Type(graphics, "已选 " + selectedCount, UI.R(168.0, 314.0, 77.0, 26.0), 14, 5106892, bold: true, center: true);
		UI.Line(graphics, 2371909, 269f, 317f, 269f, 339f);
		int[] array = new int[3] { 5106892, 16763769, 4543851 };
		string[] array2 = new string[3] { "已选", "快捷键", "不可选" };
		int[] array3 = new int[3] { 294, 372, 465 };
		for (int i = 0; i < 3; i++)
		{
			UI.Box(graphics, UI.R(array3[i], 323.0, 11.0, 11.0), 3, array[i]);
			UI.Type(graphics, array2[i], UI.R(array3[i] + 19, 311.0, 68.0, 34.0), 14, 10267839);
		}
		UI.Box(graphics, UI.R(24.0, 678.0, 1096.0, 68.0), 14, 791585, test.Focused ? 3977124 : 2371909);
		UI.Icon(graphics, "test", 46.0, 701.0, 22.0, 5106892);
		UI.Type(graphics, "试打区", UI.R(78.0, 692.0, 62.0, 39.0), 16, 15857407, bold: true);
		UI.Line(graphics, 2371909, 147f, 699f, 147f, 725f);
	}

	internal void PreviewPress()
	{
		active = true;
		signal.Time = 2.4;
		held = new HashSet<int>(new int[2] { 65, 83 });
		total = 128L;
		RefreshView();
	}
}
