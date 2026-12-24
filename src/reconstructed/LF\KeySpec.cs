namespace LF;

internal sealed class KeySpec
{
	public string Name;

	public string Label;

	public int Code;

	public KeySpec(string name, string label, int code)
	{
		Name = name;
		Label = label;
		Code = code;
	}
}
