using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LF;

internal class Shell : Form
{
	protected readonly ToolTip tips = new ToolTip
	{
		InitialDelay = 340,
		ReshowDelay = 150,
		ShowAlways = true
	};

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr handle, int msg, IntPtr wp, IntPtr lp);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

	protected Shell(int width, int height)
	{
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = UI.C(725018);
		ForeColor = UI.C(15857407);
		base.FormBorderStyle = FormBorderStyle.None;
		base.ClientSize = new Size(UI.D(width), UI.D(height));
		base.StartPosition = FormStartPosition.CenterParent;
		DoubleBuffered = true;
		Font = UI.FontFor(14);
		base.ShowInTaskbar = false;
		base.KeyPreview = true;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		int value = 2;
		int value2 = 4534564;
		DwmSetWindowAttribute(base.Handle, 33, ref value, 4);
		DwmSetWindowAttribute(base.Handle, 34, ref value2, 4);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButtons.Left && e.Y < UI.D(60.0))
		{
			ReleaseCapture();
			SendMessage(base.Handle, 161, new IntPtr(2), IntPtr.Zero);
		}
	}

	protected Tile AddButton(string text, Rectangle bounds, Action click, string glyph = "", string tip = "", bool bare = false, int bg = 1186601)
	{
		Tile tile = new Tile();
		tile.Bounds = bounds;
		tile.Text = text;
		tile.Glyph = glyph;
		tile.BackColor = UI.C(bg);
		tile.AccessibleName = ((tip.Length > 0) ? tip : text);
		Tile tile2 = tile;
		if (bare)
		{
			tile2.Fill = (tile2.Rim = -1);
			tile2.Ink = 10267839;
		}
		if (tip != "")
		{
			tips.SetToolTip(tile2, tip);
		}
		tile2.Click += delegate
		{
			click();
		};
		base.Controls.Add(tile2);
		return tile2;
	}

	protected TextBox Field(Rectangle bounds, string name, int bg = 791585, int size = 15)
	{
		TextBox textBox = new TextBox();
		textBox.Bounds = bounds;
		textBox.Font = UI.FontFor(size);
		textBox.BorderStyle = BorderStyle.None;
		textBox.BackColor = UI.C(bg);
		textBox.ForeColor = UI.C(15857407);
		textBox.AccessibleName = name;
		TextBox textBox2 = textBox;
		base.Controls.Add(textBox2);
		return textBox2;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			tips.Dispose();
		}
		base.Dispose(disposing);
	}
}
