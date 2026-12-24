using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LF;

internal sealed class SpeedSlider : Control
{
	private const double Range = 500.0;

	public int Value = 100;

	public Action<int> UpdateValue;

	public SpeedSlider()
	{
		DoubleBuffered = true;
		BackColor = UI.C(1186601);
		Cursor = Cursors.Hand;
		base.AccessibleName = "调整连发间隔";
	}

	private void Adjust(int x)
	{
		double num = Math.Min(1.0, Math.Max(0.0, (double)(x - UI.D(10.0)) / (double)(base.Width - UI.D(20.0))));
		int num2 = (int)Math.Round(10.0 * Math.Pow(500.0, num));
		int num3 = ((num2 < 100) ? 1 : ((num2 < 1000) ? 5 : 50));
		UpdateValue((int)Math.Round((double)num2 / (double)num3) * num3);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (base.Enabled && e.Button == MouseButtons.Left)
		{
			base.Capture = true;
			Adjust(e.X);
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (base.Enabled && base.Capture && e.Button == MouseButtons.Left)
		{
			Adjust(e.X);
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.Capture = false;
		base.OnMouseUp(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		double num = 10.0 + (double)((float)base.Width / UI.Scale - 20f) * Math.Log((double)Value / 10.0) / Math.Log(500.0);
		double num2 = (float)base.Height / UI.Scale / 2f;
		UI.Box(graphics, UI.R(9.0, num2 - 2.0, (float)base.Width / UI.Scale - 18f, 5.0), 2, 3162455);
		if (num > 12.0)
		{
			UI.Box(graphics, UI.R(9.0, num2 - 2.0, num - 8.0, 5.0), 2, 5106892, -1, 5752574);
		}
		UI.Dot(graphics, num, num2, 10.0, 5106892, 34);
		UI.Dot(graphics, num, num2, 7.0, 5106892);
		UI.Dot(graphics, num, num2, 3.0, 1197139);
	}
}
