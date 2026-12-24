using System;
using System.Collections.Generic;
using System.Linq;

namespace LF;

internal sealed class Bindings : IDisposable
{
	private readonly IntPtr window;

	private readonly Dictionary<int, int> ids = new Dictionary<int, int>();

	private int nextId = 100;

	public Bindings(IntPtr handle)
	{
		window = handle;
	}

	public void Clear()
	{
		foreach (int key in ids.Keys)
		{
			Native.UnregisterHotKey(window, key);
		}
		ids.Clear();
	}

	public string Apply(int start, int stop)
	{
		Clear();
		List<string> list = new List<string>();
		foreach (int item in new int[2] { start, stop }.Distinct())
		{
			if (++nextId > 49151)
			{
				nextId = 101;
			}
			if (Shortcut.Valid(item) && Native.RegisterHotKey(window, nextId, (uint)(0x4000 | (item >> 8)), (uint)(item & 0xFF)))
			{
				ids.Add(nextId, item);
			}
			else
			{
				list.Add(Shortcut.Label(item));
			}
		}
		if (list.Count != 0)
		{
			return string.Join("、", list) + " 被占用，请更换快捷键";
		}
		return "";
	}

	public int Lookup(int id)
	{
		if (!ids.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	public void Dispose()
	{
		Clear();
	}
}
