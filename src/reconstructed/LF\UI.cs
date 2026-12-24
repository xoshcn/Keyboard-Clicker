using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LF;

internal static class UI
{
	public const int Bg = 725018;

	public const int Card = 1186601;

	public const int Edge = 2371909;

	public const int Text = 15857407;

	public const int Muted = 10267839;

	public const int Faint = 7701917;

	public const int Mint = 5106892;

	public const int Sky = 5752574;

	public const int Coral = 16746648;

	public const int Gold = 16763769;

	public const int Field = 791585;

	public static float Scale = 1f;

	private static Dictionary<string, Font> fonts = new Dictionary<string, Font>();

	public static int D(double x)
	{
		return (int)Math.Round(x * (double)Scale);
	}

	public static Rectangle R(double x, double y, double w, double h)
	{
		return new Rectangle(D(x), D(y), D(x + w) - D(x), D(y + h) - D(y));
	}

	public static Color C(int rgb)
	{
		return Color.FromArgb(-16777216 | rgb);
	}

	public static Font FontFor(int size, bool bold = false, bool latin = false)
	{
		string key = (latin ? "Segoe UI" : "Microsoft YaHei UI") + (bold ? "B" : "R") + D(size);
		if (!fonts.ContainsKey(key))
		{
			fonts[key] = new Font(latin ? "Segoe UI" : "Microsoft YaHei UI", D(size), bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
		}
		return fonts[key];
	}

	public static void Type(Graphics g, string text, Rectangle r, int size, int color, bool bold = false, bool center = false, bool latin = false)
	{
		TextRenderer.DrawText(g, text, FontFor(size, bold, latin), r, C(color), (TextFormatFlags)(0x10008824 | (center ? 1 : 0)));
	}

	public static GraphicsPath Round(Rectangle r, int radius)
	{
		int num = Math.Max(1, Math.Min(D(radius * 2), Math.Min(r.Height - 1, r.Width - 1)));
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(r.Left, r.Top, num, num, 180f, 90f);
		graphicsPath.AddArc(r.Right - 1 - num, r.Top, num, num, 270f, 90f);
		graphicsPath.AddArc(r.Right - 1 - num, r.Bottom - 1 - num, num, num, 0f, 90f);
		graphicsPath.AddArc(r.Left, r.Bottom - 1 - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public static void Box(Graphics g, Rectangle r, int radius, int fill, int border = -1, int end = -1, float angle = 0f)
	{
		using GraphicsPath path = Round(r, radius);
		if (fill >= 0)
		{
			using Brush brush = ((end < 0) ? ((Brush)new SolidBrush(C(fill))) : ((Brush)new LinearGradientBrush(r, C(fill), C(end), angle)));
			g.FillPath(brush, path);
		}
		if (border >= 0)
		{
			using (Pen pen = new Pen(C(border), Math.Max(1f, Scale)))
			{
				g.DrawPath(pen, path);
				return;
			}
		}
	}

	public static void Line(Graphics g, int color, float x, float y, float x2, float y2, float width = 1f)
	{
		using Pen pen = new Pen(C(color), width * Scale);
		g.DrawLine(pen, D(x), D(y), D(x2), D(y2));
	}

	public static void Dot(Graphics g, double x, double y, double r, int color, int opacity = 255)
	{
		using SolidBrush brush = new SolidBrush(Color.FromArgb(opacity, C(color)));
		g.FillEllipse(brush, R(x - r, y - r, 2.0 * r, 2.0 * r));
	}

	public static void Icon(Graphics g, string id, double x, double y, double size, int color)
	{
		GraphicsState gstate = g.Save();
		g.TranslateTransform(D(x), D(y));
		float num = (float)(size * (double)Scale / 24.0);
		g.ScaleTransform(num, num);
		using (Pen pen = new Pen(C(color), 1.8f))
		{
			using SolidBrush brush = new SolidBrush(C(color));
			pen.LineJoin = LineJoin.Round;
			LineCap startCap = (pen.EndCap = LineCap.Round);
			pen.StartCap = startCap;
			switch (id)
			{
			case "play":
				g.FillPolygon(brush, new Point[3]
				{
					new Point(5, 2),
					new Point(21, 12),
					new Point(5, 22)
				});
				break;
			case "stop":
				g.FillRectangle(brush, 4, 4, 16, 16);
				break;
			case "close":
				g.DrawLine(pen, 5, 5, 19, 19);
				g.DrawLine(pen, 5, 19, 19, 5);
				break;
			case "minus":
				g.DrawLine(pen, 4, 12, 20, 12);
				break;
			case "plus":
				g.DrawLine(pen, 4, 12, 20, 12);
				g.DrawLine(pen, 12, 4, 12, 20);
				break;
			case "help":
				g.DrawEllipse(pen, 2, 2, 20, 20);
				g.DrawArc(pen, 9, 6, 6, 6, 190, 250);
				g.DrawLine(pen, 12, 12, 12, 13);
				g.FillEllipse(brush, 10.8f, 16f, 2.4f, 2.4f);
				break;
			case "pin":
				g.DrawPolygon(pen, new Point[8]
				{
					new Point(7, 3),
					new Point(17, 3),
					new Point(16, 5),
					new Point(16, 11),
					new Point(20, 15),
					new Point(4, 15),
					new Point(8, 11),
					new Point(8, 5)
				});
				g.DrawLine(pen, 12, 15, 12, 22);
				break;
			case "edit":
				g.DrawPolygon(pen, new Point[5]
				{
					new Point(3, 21),
					new Point(4, 16),
					new Point(17, 3),
					new Point(21, 7),
					new Point(8, 20)
				});
				g.DrawLine(pen, 14, 6, 18, 10);
				break;
			case "clock":
				g.DrawEllipse(pen, 3, 5, 18, 17);
				g.DrawLine(pen, 9, 2, 15, 2);
				g.DrawLine(pen, 19, 6, 21, 4);
				g.DrawLine(pen, 12, 13, 15, 9);
				break;
			case "board":
			{
				g.DrawRectangle(pen, 1, 5, 22, 15);
				for (int i = 0; i < 5; i++)
				{
					g.FillRectangle(brush, 4f + (float)i * 3.6f, 8f, 1.7f, 1.7f);
					g.FillRectangle(brush, 4f + (float)i * 3.6f, 12f, 1.7f, 1.7f);
				}
				g.DrawLine(pen, 8, 17, 16, 17);
				break;
			}
			case "wave":
				g.DrawLines(pen, new Point[6]
				{
					new Point(1, 12),
					new Point(6, 12),
					new Point(9, 3),
					new Point(14, 21),
					new Point(18, 12),
					new Point(23, 12)
				});
				break;
			case "test":
				g.DrawLines(pen, new Point[3]
				{
					new Point(3, 5),
					new Point(10, 12),
					new Point(3, 19)
				});
				g.DrawLine(pen, 13, 19, 21, 19);
				break;
			case "trash":
				g.DrawLine(pen, 3, 6, 21, 6);
				g.DrawLine(pen, 9, 3, 15, 3);
				g.DrawLines(pen, new Point[4]
				{
					new Point(5, 6),
					new Point(6, 21),
					new Point(18, 21),
					new Point(19, 6)
				});
				g.DrawLine(pen, 10, 10, 10, 17);
				g.DrawLine(pen, 14, 10, 14, 17);
				break;
			case "all":
				g.DrawRectangle(pen, 3, 3, 18, 18);
				g.DrawLines(pen, new Point[3]
				{
					new Point(7, 12),
					new Point(11, 16),
					new Point(17, 9)
				});
				break;
			case "clear":
				g.DrawPolygon(pen, new Point[5]
				{
					new Point(2, 12),
					new Point(8, 5),
					new Point(22, 5),
					new Point(22, 19),
					new Point(8, 19)
				});
				g.DrawLine(pen, 12, 9, 18, 15);
				g.DrawLine(pen, 12, 15, 18, 9);
				break;
			}
		}
		g.Restore(gstate);
	}
}
