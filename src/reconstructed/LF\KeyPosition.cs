namespace LF;

internal sealed class KeyPosition
{
	public string Name;

	public string Label;

	public double X;

	public double Width;

	public int Y;

	public int Height;

	public KeyPosition(string name, string label, double x, int y, double width, int height)
	{
		Name = name;
		Label = label;
		X = x;
		Y = y;
		Width = width;
		Height = height;
	}
}
