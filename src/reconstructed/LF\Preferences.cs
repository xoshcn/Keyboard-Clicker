using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace LF;

internal sealed class Preferences
{
	private const string RegistryPath = "Software\\LF-KeyRepeater\\2";

	public int Start = 119;

	public int Stop = 120;

	public int Interval = 100;

	public bool All;

	public List<KeySpec> Chosen = KeyCatalog.Parse("SPACE");

	public List<KeySpec> Effective => Shortcut.Filter(All ? KeyCatalog.All : Chosen, Start, Stop);

	public string Names => string.Join(", ", Chosen.Select((KeySpec k) => k.Name));

	internal static Preferences Decode(string[] lines)
	{
		Preferences cfg = new Preferences();
		if (lines.Length > 0 && int.TryParse(lines[0], out var result))
		{
			cfg.Interval = Math.Min(5000, Math.Max(10, result));
		}
		if (lines.Length > 1)
		{
			try
			{
				cfg.Chosen = (string.IsNullOrWhiteSpace(lines[1]) ? new List<KeySpec>() : KeyCatalog.Parse(lines[1]));
			}
			catch (ArgumentException)
			{
				cfg.Chosen.Clear();
			}
		}
		cfg.All = lines.Length > 2 && lines[2] == "all";
		if (lines.Length >= 5)
		{
			if (int.TryParse(lines[3], out result) && Shortcut.Valid(result))
			{
				cfg.Start = result;
			}
			if (int.TryParse(lines[4], out result) && Shortcut.Valid(result))
			{
				cfg.Stop = result;
			}
		}
		else if (cfg.Chosen.Any((KeySpec k) => k.Code == cfg.Stop) || cfg.All)
		{
			cfg.Stop = cfg.Start;
		}
		cfg.Chosen = Shortcut.Filter(cfg.Chosen, cfg.Start, cfg.Stop);
		return cfg;
	}

	internal string[] Encode()
	{
		return new string[5]
		{
			Interval.ToString(),
			Names,
			All ? "all" : "custom",
			Start.ToString(),
			Stop.ToString()
		};
	}

	public static Preferences Load()
	{
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\LF-KeyRepeater\\2"))
			{
				string text = ((registryKey == null) ? null : (registryKey.GetValue("Config") as string));
				if (!string.IsNullOrEmpty(text))
				{
					return Decode(text.Split('\n'));
				}
			}
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LF-KeyRepeater", "settings.txt");
			if (File.Exists(path))
			{
				return Decode(File.ReadAllLines(path, Encoding.UTF8));
			}
		}
		catch (Exception)
		{
		}
		return new Preferences();
	}

	public bool Save()
	{
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\LF-KeyRepeater\\2"))
			{
				registryKey.SetValue("Config", string.Join("\n", Encode()), RegistryValueKind.String);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
