using System.Drawing;
using System.Drawing.Drawing2D;

namespace LF;

internal static class Brand
{
	internal static void Draw(Graphics g, Rectangle bounds)
	{
		GraphicsState gstate = g.Save();
		g.SmoothingMode = SmoothingMode.AntiAlias;
		g.TranslateTransform(bounds.X, bounds.Y);
		g.ScaleTransform((float)bounds.Width / 100f, (float)bounds.Height / 100f);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddArc(2, 2, 44, 44, 180f, 90f);
			graphicsPath.AddArc(54, 2, 44, 44, 270f, 90f);
			graphicsPath.AddArc(54, 54, 44, 44, 0f, 90f);
			graphicsPath.AddArc(2, 54, 44, 44, 90f, 90f);
			graphicsPath.CloseFigure();
			using (LinearGradientBrush brush = new LinearGradientBrush(new Point(23, 0), new Point(79, 98), Color.FromArgb(112, 255, 220), Color.FromArgb(13, 182, 241)))
			{
				g.FillPath(brush, graphicsPath);
			}
			using Pen pen = new Pen(Color.FromArgb(125, 255, 255, 255), 2f);
			g.DrawPath(pen, graphicsPath);
		}
		using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(7, 22, 40)))
		{
			g.FillPolygon(brush2, new Point[7]
			{
				new Point(50, 16),
				new Point(78, 16),
				new Point(56, 44),
				new Point(80, 44),
				new Point(32, 88),
				new Point(44, 56),
				new Point(25, 56)
			});
			g.FillPolygon(brush2, new Point[4]
			{
				new Point(20, 31),
				new Point(33, 31),
				new Point(18, 55),
				new Point(5, 55)
			});
		}
		g.Restore(gstate);
	}
}
