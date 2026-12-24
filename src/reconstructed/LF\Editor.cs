using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace LF;

internal sealed class Editor : Shell
{
	private readonly Page page;

	private readonly Preferences prefs;

	private readonly Bindings bindings;

	private readonly Tile[] fields = new Tile[2];

	private readonly int[] values;

	private readonly TextBox names;

	private int capture = -1;

	private string error = "";

	public Editor(Page mode, Preferences model, Bindings hotkeys)
		: base(542, 366)
	{
		page = mode;
		prefs = model;
		bindings = hotkeys;
		Text = mode switch
		{
			Page.Names => "输入按键", 
			Page.Shortcuts => "自定义快捷键", 
			_ => "使用说明", 
		};
		values = new int[2] { prefs.Start, prefs.Stop };
		AddButton("", UI.R(486.0, 15.0, 36.0, 36.0), base.Close, "close", "关闭", bare: true, 725018);
		Tile tile = AddButton((mode == Page.Help) ? "知道了" : "保存", UI.R(390.0, 298.0, 122.0, 42.0), Save, "", "", bare: false, 725018);
		tile.Fill = 5106892;
		tile.Ink = 725018;
		tile.Rim = -1;
		tile.Bold = true;
		base.AcceptButton = tile;
		if (mode != Page.Help)
		{
			AddButton("取消", UI.R(280.0, 298.0, 94.0, 42.0), base.Close, "", "", bare: false, 725018);
		}
		if (mode == Page.Shortcuts)
		{
			base.ImeMode = ImeMode.Disable;
			for (int i = 0; i < 2; i++)
			{
				int index = i;
				fields[i] = AddButton("", UI.R(30 + i * 248, 136.0, 234.0, 56.0), delegate
				{
					Listen(index);
				}, "", "", bare: false, 725018);
				fields[i].Bold = true;
				fields[i].SizePx = 17;
			}
			AddButton("恢复默认", UI.R(24.0, 298.0, 92.0, 42.0), delegate
			{
				values[0] = 119;
				values[1] = 120;
				Listen(-1);
			}, "", "", bare: true, 725018);
			Listen(-1);
		}
		if (mode == Page.Names)
		{
			names = Field(UI.R(43.0, 115.0, 457.0, 98.0), "按键名称");
			names.Multiline = true;
			names.ScrollBars = ScrollBars.Vertical;
			names.SetBounds(UI.D(43.0), UI.D(115.0), UI.D(457.0), UI.D(98.0));
			names.Text = prefs.Names;
			names.TextChanged += delegate
			{
				error = "";
				Invalidate();
			};
			base.Shown += delegate
			{
				names.Focus();
				names.SelectAll();
			};
		}
	}

	private void Listen(int index)
	{
		capture = index;
		error = "";
		for (int i = 0; i < 2; i++)
		{
			Tile tile = fields[i];
			tile.Text = ((capture == i) ? "按下新快捷键…" : Shortcut.Label(values[i]));
			tile.AccessibleName = ((i == 0) ? "启动" : "停止") + tile.Text;
			tile.Fill = ((capture == i) ? 1127991 : 1186601);
			tile.Rim = ((capture == i) ? 5106892 : 2371909);
			tile.Ink = ((capture == i) ? 5106892 : 15857407);
			tile.Invalidate();
		}
		Invalidate();
	}

	internal void Record(Keys data)
	{
		switch (data & Keys.KeyCode)
		{
		case Keys.Escape:
			Listen(-1);
			return;
		case Keys.ShiftKey:
		case Keys.ControlKey:
		case Keys.Menu:
			return;
		}
		int num = Shortcut.Pack(data);
		if (!Shortcut.Valid(num) || (Native.GetAsyncKeyState(91) & 0x8000) != 0 || (Native.GetAsyncKeyState(92) & 0x8000) != 0)
		{
			error = "此键不可用，请试试 F1～F11、字母、数字或组合键。";
			Invalidate();
		}
		else
		{
			values[capture] = num;
			Listen(-1);
		}
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys data)
	{
		if (capture >= 0)
		{
			Record(data);
			return true;
		}
		if (data == Keys.Escape)
		{
			Close();
			return true;
		}
		return base.ProcessCmdKey(ref msg, data);
	}

	private void Save()
	{
		if (page == Page.Shortcuts)
		{
			if (capture >= 0)
			{
				error = "请先录入快捷键，或按 Esc 取消录入。";
				Invalidate();
				return;
			}
			error = ((bindings == null) ? "" : bindings.Apply(values[0], values[1]));
			if (error != "")
			{
				bindings.Clear();
				Invalidate();
				return;
			}
			prefs.Start = values[0];
			prefs.Stop = values[1];
			prefs.Chosen = Shortcut.Filter(prefs.Chosen, prefs.Start, prefs.Stop);
		}
		if (page == Page.Names)
		{
			try
			{
				List<KeySpec> list = KeyCatalog.Parse(names.Text);
				KeySpec keySpec = list.FirstOrDefault((KeySpec k) => Shortcut.Reserved(k.Code, prefs.Start, prefs.Stop));
				if (keySpec != null)
				{
					throw new ArgumentException(keySpec.Label + " 已用于快捷键，请删除它或先修改快捷键。");
				}
				prefs.All = false;
				prefs.Chosen = list;
			}
			catch (ArgumentException ex)
			{
				error = ex.Message;
				Invalidate();
				return;
			}
		}
		base.DialogResult = DialogResult.OK;
		Close();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		UI.Box(graphics, base.ClientRectangle, 13, -1, 2371909);
		UI.Type(graphics, Text, UI.R(30.0, 18.0, 400.0, 34.0), 21, 15857407, bold: true);
		if (page == Page.Shortcuts)
		{
			UI.Type(graphics, "点击下方按键，再按单键或 Ctrl、Alt、Shift 组合键。", UI.R(30.0, 60.0, 490.0, 25.0), 14, 10267839);
			UI.Type(graphics, "启动连发", UI.R(31.0, 99.0, 230.0, 28.0), 15, 5106892, bold: true);
			UI.Type(graphics, "停止连发", UI.R(279.0, 99.0, 230.0, 28.0), 15, 16746648, bold: true);
			UI.Type(graphics, (values[0] == values[1]) ? "同一快捷键将交替启动和停止。" : "两项可设为同一快捷键，按一次启动，再按一次停止。", UI.R(30.0, 204.0, 485.0, 24.0), 14, 10267839);
			List<KeySpec> list = prefs.Effective.Where((KeySpec k) => Shortcut.Reserved(k.Code, values[0], values[1])).ToList();
			string text = ((list.Count != 0) ? ("保存后将从连发中移除 " + string.Join("、", list.Select((KeySpec k) => k.Label)) + "。") : "快捷键的主键不参与连发。Esc 取消录入。");
			UI.Type(graphics, (error != "") ? error : text, UI.R(30.0, 234.0, 485.0, 36.0), 14, (error != "" || list.Count > 0) ? 16763769 : 10267839);
			return;
		}
		if (page == Page.Names)
		{
			UI.Type(graphics, "用空格或逗号分隔，例如 A, S, D, 空格, NUM1。", UI.R(30.0, 60.0, 490.0, 25.0), 14, 10267839);
			UI.Box(graphics, UI.R(30.0, 100.0, 482.0, 126.0), 9, 791585, 2371909);
			UI.Type(graphics, (error != "") ? error : "小键盘回车用 NUMENTER，标点键也可以在主界面点选。", UI.R(30.0, 234.0, 485.0, 36.0), 14, (error != "") ? 16763769 : 10267839);
			return;
		}
		string[] array = new string[6]
		{
			"点击键盘选键，设置每个键的连发间隔（10～5000 毫秒）。",
			"点击启动或按 " + Shortcut.Label(prefs.Start) + "，再到目标窗口或试打区按住所选键。",
			"多键独立计时，松开即停。切换窗口后需重新按下。",
			"点击停止或按 " + Shortcut.Label(prefs.Stop) + " 结束。停止后才能修改设置。",
			"暗色键保持原有功能。金色快捷键在其他窗口也会生效。",
			"偏好自动保存，重新打开时始终处于待启动状态。"
		};
		for (int num = 0; num < array.Length; num++)
		{
			UI.Dot(graphics, 35.0, 84 + 34 * num, 2.5, (num < 4) ? 5106892 : 5752574);
			UI.Type(graphics, array[num], UI.R(49.0, 68 + 34 * num, 478.0, 32.0), 14, (num < 4) ? 15857407 : 10267839);
		}
	}
}
