using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LF;

internal static class Shortcut
{
	public const int Start = 119;

	public const int Stop = 120;

	public static int Pack(Keys data)
	{
		return (int)((uint)(data & Keys.KeyCode) | (uint)(((data & Keys.Alt) != Keys.None) ? 256 : 0) | (uint)(((data & Keys.Control) != Keys.None) ? 512 : 0)) | (((data & Keys.Shift) != Keys.None) ? 1024 : 0);
	}

	public static bool Valid(int value)
	{
		int vk = value & 0xFF;
		if (value > 0 && value < 2048 && vk != 123 && vk != 27)
		{
			return KeyCatalog.All.Any((KeySpec k) => k.Code == vk);
		}
		return false;
	}

	public static string Label(int value)
	{
		int vk = value & 0xFF;
		KeySpec keySpec = KeyCatalog.All.Find((KeySpec k) => k.Code == vk);
		return (((value & 0x200) != 0) ? "Ctrl+" : "") + (((value & 0x100) != 0) ? "Alt+" : "") + (((value & 0x400) != 0) ? "Shift+" : "") + ((keySpec == null) ? "?" : keySpec.Label);
	}

	public static bool Matches(int value, int code)
	{
		return (value & 0xFF) == (code & 0xFF);
	}

	public static bool Reserved(int code, int start, int stop)
	{
		if (!Matches(start, code))
		{
			return Matches(stop, code);
		}
		return true;
	}

	public static List<KeySpec> Filter(IEnumerable<KeySpec> keys, int start, int stop)
	{
		return keys.Where((KeySpec k) => !Reserved(k.Code, start, stop)).ToList();
	}
}
