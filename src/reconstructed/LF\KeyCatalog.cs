using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LF;

internal static class KeyCatalog
{
	public static readonly List<KeySpec> All = Build();

	private static List<KeySpec> Build()
	{
		List<KeySpec> list = new List<KeySpec>();
		for (int i = 1; i <= 12; i++)
		{
			list.Add(new KeySpec("F" + i, "F" + i, 111 + i));
		}
		for (int j = 0; j <= 9; j++)
		{
			list.Add(new KeySpec(j.ToString(), j.ToString(), 48 + j));
		}
		for (int k = 0; k < 26; k++)
		{
			list.Add(new KeySpec(((char)(65 + k)).ToString(), ((char)(65 + k)).ToString(), 65 + k));
		}
		list.AddRange(new KeySpec[26]
		{
			new KeySpec("SPACE", "空格", 32),
			new KeySpec("ENTER", "回车", 13),
			new KeySpec("TAB", "Tab", 9),
			new KeySpec("ESC", "Esc", 27),
			new KeySpec("BACKSPACE", "退格", 8),
			new KeySpec("DELETE", "Delete", 46),
			new KeySpec("INSERT", "Insert", 45),
			new KeySpec("HOME", "Home", 36),
			new KeySpec("END", "End", 35),
			new KeySpec("PAGEUP", "PgUp", 33),
			new KeySpec("PAGEDOWN", "PgDn", 34),
			new KeySpec("UP", "↑", 38),
			new KeySpec("DOWN", "↓", 40),
			new KeySpec("LEFT", "←", 37),
			new KeySpec("RIGHT", "→", 39),
			new KeySpec("MINUS", "-", 189),
			new KeySpec("EQUALS", "=", 187),
			new KeySpec("LBRACKET", "[", 219),
			new KeySpec("RBRACKET", "]", 221),
			new KeySpec("BACKSLASH", "\\", 220),
			new KeySpec("SEMICOLON", ";", 186),
			new KeySpec("QUOTE", "'", 222),
			new KeySpec("COMMA", ",", 188),
			new KeySpec("PERIOD", ".", 190),
			new KeySpec("SLASH", "/", 191),
			new KeySpec("BACKTICK", "`", 192)
		});
		for (int l = 0; l <= 9; l++)
		{
			list.Add(new KeySpec("NUM" + l, "Num" + l, 96 + l));
		}
		list.AddRange(new KeySpec[6]
		{
			new KeySpec("ADD", "Num+", 107),
			new KeySpec("SUBTRACT", "Num-", 109),
			new KeySpec("MULTIPLY", "Num*", 106),
			new KeySpec("DIVIDE", "Num/", 111),
			new KeySpec("DECIMAL", "Num.", 110),
			new KeySpec("NUMENTER", "NumEnter", 269)
		});
		return list;
	}

	public static List<KeySpec> Parse(string text)
	{
		List<KeySpec> list = new List<KeySpec>();
		string[] array = Regex.Split(text.Trim().ToUpperInvariant(), "[\\s,，;；、]+");
		foreach (string text2 in array)
		{
			if (text2.Length != 0)
			{
				string name = text2;
				switch (name)
				{
				case "空格":
				case "SPACEBAR":
					name = "SPACE";
					break;
				case "回车":
				case "RETURN":
					name = "ENTER";
					break;
				case "退格":
				case "BACK":
					name = "BACKSPACE";
					break;
				case "删除":
				case "DEL":
					name = "DELETE";
					break;
				case "PGUP":
					name = "PAGEUP";
					break;
				case "PGDN":
					name = "PAGEDOWN";
					break;
				case "ESCAPE":
					name = "ESC";
					break;
				case "上":
				case "↑":
					name = "UP";
					break;
				case "下":
				case "↓":
					name = "DOWN";
					break;
				case "左":
				case "←":
					name = "LEFT";
					break;
				case "右":
				case "→":
					name = "RIGHT";
					break;
				}
				KeySpec key = All.Find((KeySpec k) => k.Name == name || k.Label.ToUpperInvariant() == name);
				if (key == null)
				{
					throw new ArgumentException("无法识别按键：" + text2 + "。请使用下方按键面板选择。");
				}
				if (!list.Any((KeySpec k) => k.Code == key.Code))
				{
					list.Add(key);
				}
			}
		}
		if (list.Count == 0)
		{
			throw new ArgumentException("请先选择至少一个连发按键。");
		}
		return list;
	}
}
