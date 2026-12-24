using System.Collections.Generic;

namespace LF;

internal static class KeyboardLayout
{
	public static readonly List<KeyPosition> Positions = Build();

	private static void Key(List<KeyPosition> list, string name, string label, double x, int y, double width = 1.0, int height = 38)
	{
		list.Add(new KeyPosition(name, label, x, y, width, height));
	}

	private static void Row(List<KeyPosition> list, string names, double start, int y)
	{
		string[] array = names.Split(' ');
		foreach (string text in array)
		{
			Key(list, text, text, start, y);
			start += 1.0;
		}
	}

	private static List<KeyPosition> Build()
	{
		List<KeyPosition> list = new List<KeyPosition>();
		Key(list, "ESC", "Esc", 0.0, 0);
		for (int i = 1; i <= 12; i++)
		{
			Key(list, "F" + i, "F" + i, (i <= 4) ? ((double)(i + 1)) : ((i <= 8) ? ((double)i + 1.5) : ((double)(i + 2))), 0);
		}
		Key(list, "PRINTSCREEN", "PrtSc", 15.5, 0);
		Key(list, "SCROLLLOCK", "ScrLk", 16.5, 0);
		Key(list, "PAUSE", "Pause", 17.5, 0);
		Key(list, "BACKTICK", "`  ~", 0.0, 54);
		Row(list, "1 2 3 4 5 6 7 8 9 0", 1.0, 54);
		Key(list, "MINUS", "-  _", 11.0, 54);
		Key(list, "EQUALS", "=  +", 12.0, 54);
		Key(list, "BACKSPACE", "Backspace", 13.0, 54, 2.0);
		Key(list, "TAB", "Tab", 0.0, 96, 1.5);
		Row(list, "Q W E R T Y U I O P", 1.5, 96);
		Key(list, "LBRACKET", "[  {", 11.5, 96);
		Key(list, "RBRACKET", "]  }", 12.5, 96);
		Key(list, "BACKSLASH", "\\  |", 13.5, 96, 1.5);
		Key(list, "CAPSLOCK", "Caps Lock", 0.0, 138, 1.75);
		Row(list, "A S D F G H J K L", 1.75, 138);
		Key(list, "SEMICOLON", ";  :", 10.75, 138);
		Key(list, "QUOTE", "'  \"", 11.75, 138);
		Key(list, "ENTER", "Enter", 12.75, 138, 2.25);
		Key(list, "LSHIFT", "Shift", 0.0, 180, 2.25);
		Row(list, "Z X C V B N M", 2.25, 180);
		Key(list, "COMMA", ",  <", 9.25, 180);
		Key(list, "PERIOD", ".  >", 10.25, 180);
		Key(list, "SLASH", "/  ?", 11.25, 180);
		Key(list, "RSHIFT", "Shift", 12.25, 180, 2.75);
		Key(list, "LCTRL", "Ctrl", 0.0, 222, 1.25);
		Key(list, "LWIN", "Win", 1.25, 222, 1.25);
		Key(list, "LALT", "Alt", 2.5, 222, 1.25);
		Key(list, "SPACE", "Space / 空格", 3.75, 222, 6.25);
		Key(list, "RALT", "Alt", 10.0, 222, 1.25);
		Key(list, "RWIN", "Win", 11.25, 222, 1.25);
		Key(list, "MENU", "Menu", 12.5, 222, 1.25);
		Key(list, "RCTRL", "Ctrl", 13.75, 222, 1.25);
		Key(list, "INSERT", "Ins", 15.5, 54);
		Key(list, "HOME", "Home", 16.5, 54);
		Key(list, "PAGEUP", "PgUp", 17.5, 54);
		Key(list, "DELETE", "Del", 15.5, 96);
		Key(list, "END", "End", 16.5, 96);
		Key(list, "PAGEDOWN", "PgDn", 17.5, 96);
		Key(list, "UP", "↑", 16.5, 180);
		Key(list, "LEFT", "←", 15.5, 222);
		Key(list, "DOWN", "↓", 16.5, 222);
		Key(list, "RIGHT", "→", 17.5, 222);
		Key(list, "NUMLOCK", "NumLk", 19.0, 54);
		Key(list, "DIVIDE", "/", 20.0, 54);
		Key(list, "MULTIPLY", "*", 21.0, 54);
		Key(list, "SUBTRACT", "-", 22.0, 54);
		Key(list, "NUM7", "7", 19.0, 96);
		Key(list, "NUM8", "8", 20.0, 96);
		Key(list, "NUM9", "9", 21.0, 96);
		Key(list, "ADD", "+", 22.0, 96, 1.0, 80);
		Key(list, "NUM4", "4", 19.0, 138);
		Key(list, "NUM5", "5", 20.0, 138);
		Key(list, "NUM6", "6", 21.0, 138);
		Key(list, "NUM1", "1", 19.0, 180);
		Key(list, "NUM2", "2", 20.0, 180);
		Key(list, "NUM3", "3", 21.0, 180);
		Key(list, "NUMENTER", "Enter", 22.0, 180, 1.0, 80);
		Key(list, "NUM0", "0", 19.0, 222, 2.0);
		Key(list, "DECIMAL", ".", 21.0, 222);
		return list;
	}
}
