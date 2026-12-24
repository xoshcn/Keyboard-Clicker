using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LF;

internal sealed class Signal : Control
{
	public bool Running;

	public int Held;

	public double Time;

	public string Warning = "";

	public Signal()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = UI.C(725018);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		UI.Box(graphics, base.ClientRectangle, 17, 1191993, 2638422, 1253172);
		GraphicsState gstate = graphics.Save();
		using (GraphicsPath clip = UI.Round(base.ClientRectangle, 17))
		{
			graphics.SetClip(clip);
		}
		graphics.ScaleTransform(UI.Scale, UI.Scale);
		using (SolidBrush brush = new SolidBrush(UI.C(1253172)))
		{
			graphics.FillRectangle(brush, 630, 2, 454, 118);
		}
		using (LinearGradientBrush brush2 = new LinearGradientBrush(new Point(422, 0), new Point(630, 0), Color.FromArgb(0, UI.C(1253172)), UI.C(1253172)))
		{
			graphics.FillRectangle(brush2, 422, 2, 208, 118);
		}
		double time = Time;
		double num = ((Held > 0) ? 1.08 : (Running ? 1.0 : 0.86));
		using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(42, UI.C(5752574))))
		{
			for (int i = 240; i < 620; i += 14)
			{
				for (int j = 10; j < 120; j += 14)
				{
					graphics.FillEllipse(brush3, i, j, 1.3f, 1.3f);
				}
			}
		}
		PointF[] array = new PointF[115];
		using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(199, 0), new Point(630, 0), Color.Transparent, Color.Transparent))
		{
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Positions = new float[6] { 0f, 0.21f, 0.41f, 0.6f, 0.8f, 1f },
				Colors = new Color[6]
				{
					Color.FromArgb(0, UI.C(5106892)),
					Color.FromArgb(62, UI.C(5106892)),
					Color.FromArgb(185, UI.C(5106892)),
					Color.FromArgb(155, UI.C(2541309)),
					Color.FromArgb(110, UI.C(7505919)),
					Color.FromArgb(0, UI.C(7505919))
				}
			};
			using Pen pen = new Pen(linearGradientBrush, 1f);
			for (int k = 0; k < 21; k++)
			{
				double num2 = (double)k / 20.0;
				for (int l = 0; l < array.Length; l++)
				{
					double num3 = (double)l / 114.0;
					double num4 = Math.Sin((num3 * 4.4 - num2 * 0.61) * Math.PI + time * 0.78) * 31.0 + Math.Sin((num3 * 8.1 + num2 * 0.36) * Math.PI - time * 0.61) * 13.0 + Math.Cos(num3 * 5.0 + time * 0.53 + num2) * 9.0 + 30.0 * (num2 - 0.5);
					ref PointF reference = ref array[l];
					reference = new PointF((float)(200.0 + num3 * 429.0), (float)(61.0 + 54.0 * Math.Tanh(num4 * Math.Pow(Math.Sin(Math.PI * num3), 1.65) * num / 54.0)));
				}
				pen.Width = ((k == 0 || k == 20) ? 1.6f : 0.76f);
				graphics.DrawLines(pen, array);
			}
		}
		graphics.Restore(gstate);
		int color = ((Warning != "") ? 16763769 : (Running ? 5106892 : 5752574));
		UI.Dot(graphics, 38.0, 43.0, 13.0 + Math.Sin(time * 2.6) * 2.0, color, 24);
		UI.Dot(graphics, 38.0, 43.0, 9.0, color, 42);
		UI.Dot(graphics, 38.0, 43.0, 5.5, color);
		UI.Type(graphics, (Held > 0) ? "连发中" : (Running ? "已启动" : "待启动"), UI.R(61.0, 20.0, 162.0, 44.0), 27, 15857407, bold: true);
		if (Warning == "")
		{
			UI.Type(graphics, Running ? "按住所选键即可连发，松开即停" : "启动后按住所选键，松开即停", UI.R(27.0, 70.0, 260.0, 28.0), 14, 12374238);
			return;
		}
		UI.Box(graphics, UI.R(20.0, 68.0, 500.0, 34.0), 6, 1451574);
		UI.Type(graphics, Warning, UI.R(28.0, 68.0, 480.0, 34.0), 14, 16763769);
	}
}
