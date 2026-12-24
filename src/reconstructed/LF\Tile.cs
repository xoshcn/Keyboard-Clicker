using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LF;

internal class Tile : Button
{
	public string Glyph = "";

	public int Fill = 1845563;

	public int Rim = 3162199;

	public int Ink = 15857407;

	public int End = -1;

	public int SizePx = 14;

	public bool Bold;

	public bool Latin;

	public bool Hot;

	public bool Down;

	public bool Primary;

	public bool KeyCap;

	public string ShortcutText;

	public Tile()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.FlatStyle = FlatStyle.Flat;
		base.FlatAppearance.BorderSize = 0;
		Cursor = Cursors.Hand;
		base.UseVisualStyleBackColor = false;
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		Hot = true;
		Invalidate();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		Hot = false;
		Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		Down = true;
		Invalidate();
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		Down = false;
		Invalidate();
		base.OnMouseUp(e);
	}

	protected override void OnMouseCaptureChanged(EventArgs e)
	{
		Down = false;
		base.OnMouseCaptureChanged(e);
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.Clear(BackColor);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		bool flag = Hot && base.Enabled;
		bool flag2 = Down && flag;
		Rectangle clientRectangle = base.ClientRectangle;
		if (KeyCap)
		{
			UI.Box(graphics, clientRectangle, 7, 528153);
			clientRectangle.Height -= UI.D(2.0);
		}
		if (flag2)
		{
			clientRectangle.Y += UI.D(1.0);
			clientRectangle.Height -= UI.D(1.0);
		}
		int num = Fill;
		if (flag && num < 0)
		{
			num = ((Glyph == "close") ? 10237516 : 2306888);
		}
		UI.Box(graphics, clientRectangle, KeyCap ? 7 : 9, num, (flag && Fill >= 0) ? 5106892 : Rim, End, KeyCap ? 90 : 12);
		if (flag && Fill >= 0)
		{
			using GraphicsPath path = UI.Round(clientRectangle, KeyCap ? 7 : 9);
			using SolidBrush brush = new SolidBrush(Color.FromArgb(flag2 ? 38 : 19, Color.White));
			graphics.FillPath(brush, path);
		}
		int color = ((flag && Fill < 0) ? 15857407 : Ink);
		double num2 = (float)clientRectangle.Height / UI.Scale / 2f + (float)clientRectangle.Y / UI.Scale;
		double num3 = (float)base.Width / UI.Scale;
		if (ShortcutText != null)
		{
			int size = ((ShortcutText.Length > 13) ? 12 : 14);
			double num4 = Math.Max(39f, (float)TextRenderer.MeasureText(ShortcutText, UI.FontFor(size, bold: true), Size.Empty, TextFormatFlags.NoPadding).Width / UI.Scale + 16f);
			bool flag3 = num4 + 94.0 > num3;
			if (flag3)
			{
				size = 12;
				num4 = Math.Min(num3 - 68.0, (float)TextRenderer.MeasureText(ShortcutText, UI.FontFor(size, bold: true), Size.Empty, TextFormatFlags.NoPadding).Width / UI.Scale + 12f);
			}
			double num5 = (num3 - num4 - (double)(flag3 ? 48 : 73)) / 2.0;
			if (!flag3)
			{
				UI.Icon(graphics, Glyph, num5, num2 - 10.0, 20.0, color);
			}
			else
			{
				num5 -= 25.0;
			}
			UI.Type(graphics, Text, UI.R(num5 + 26.0, num2 - 18.0, 44.0, 36.0), 18, color, bold: true);
			UI.Box(graphics, UI.R(num5 + 73.0, num2 - 14.0, num4, 28.0), 6, Primary ? 1195333 : 4204344, Primary ? (-1) : 7092811);
			UI.Type(graphics, ShortcutText, UI.R(num5 + 73.0, num2 - 14.0, num4, 28.0), size, Primary ? 5106892 : 16746648, bold: true, center: true);
		}
		else
		{
			if (Glyph != "")
			{
				double num6 = ((Text.Length == 0) ? 19 : 16);
				double num7 = (num3 - num6 - (double)((Text.Length > 0) ? (SizePx * Text.Length + 7) : 0)) / 2.0;
				UI.Icon(graphics, Glyph, num7, num2 - num6 / 2.0, num6, color);
				if (Text.Length > 0)
				{
					clientRectangle.X += UI.D(23.0) / 2;
				}
			}
			if (Text.Length > 0)
			{
				UI.Type(graphics, Text, clientRectangle, SizePx, color, Bold, center: true, Latin);
			}
		}
		if (Focused && ShowFocusCues && base.TabStop)
		{
			Rectangle clientRectangle2 = base.ClientRectangle;
			clientRectangle2.Inflate(-3, -3);
			UI.Box(graphics, clientRectangle2, 6, -1, 5752574);
		}
	}
}
