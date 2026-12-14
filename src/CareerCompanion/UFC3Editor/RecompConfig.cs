using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UFC3Editor;

/// <summary>
/// The Recomp's own settings file, ufc3.toml beside ufc3.exe. Reads and edits it the same way the
/// Recomp launcher does (one "key = value" line per setting, every other line kept as it is), and
/// detects which settings the installed ufc3.exe understands, so nothing depends on a version number.
/// </summary>
internal static class RecompConfig
{
	internal const string CareerFightsKey = "ufc3_career_fights";

	/// <summary>Career lengths the Recomp's own setting offers.</summary>
	internal static readonly int[] RecompLengths = new int[4] { 48, 96, 144, 192 };

	/// <summary>Above this many fights the Recomp must enlarge the year-award arrays (20 years).</summary>
	internal const int StockAwardFights = 80;

	private static readonly Dictionary<string, bool> supportCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	internal static string TomlPath(string root)
	{
		return Path.Combine(root, "ufc3.toml");
	}

	internal static string[] ReadLines(string root)
	{
		string path = TomlPath(root);
		return File.Exists(path) ? File.ReadAllLines(path) : new string[0];
	}

	private static int Find(IList<string> lines, string key)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string t = lines[i].TrimStart();
			if (!t.StartsWith("#", StringComparison.Ordinal) && t.StartsWith(key, StringComparison.Ordinal) && t.Substring(key.Length).TrimStart().StartsWith("=", StringComparison.Ordinal))
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>A setting's value, unquoted, or null when it isn't set.</summary>
	internal static string Get(IList<string> lines, string key)
	{
		int i = Find(lines, key);
		if (i < 0)
		{
			return null;
		}
		string v = lines[i].Substring(lines[i].IndexOf('=') + 1).Trim();
		int hash = v.IndexOf(" #", StringComparison.Ordinal);
		if (hash >= 0 && !v.StartsWith("\"", StringComparison.Ordinal))
		{
			v = v.Substring(0, hash).Trim();
		}
		if (v.Length >= 2 && v[0] == '"' && v[v.Length - 1] == '"')
		{
			return v.Substring(1, v.Length - 2).Replace("\\\"", "\"").Replace("\\\\", "\\");
		}
		return v.Trim('"');
	}

	/// <summary>
	/// Arguments for starting ufc3.exe directly. Without the launcher the game runs stock unless
	/// mods_enabled is set, and saves made with the mod pack can crash it when a match loads. So
	/// mods are switched on whenever a mods folder exists, unless ufc3.toml turns them off on purpose.
	/// </summary>
	internal static string LaunchArguments(string root, IList<string> lines)
	{
		if (!Directory.Exists(Path.Combine(root, "mods")))
		{
			return "";
		}
		string text = Get(lines, "mods_enabled");
		return string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) ? "" : "--mods_enabled=true";
	}

	/// <summary>The lines with one setting replaced, or appended when absent.</summary>
	internal static string[] Set(IList<string> lines, string key, string rawValue)
	{
		List<string> list = new List<string>(lines);
		int i = Find(list, key);
		string line = key + " = " + rawValue;
		if (i >= 0)
		{
			list[i] = line;
		}
		else
		{
			list.Add(line);
		}
		return list.ToArray();
	}

	/// <summary>File bytes as the launcher writes them: UTF-8 without a BOM, CRLF, trailing newline.</summary>
	internal static byte[] Encode(IList<string> lines)
	{
		return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(string.Join("\r\n", lines) + "\r\n");
	}

	/// <summary>Career length the Recomp applies, normalised the way the game does (48 when unset).</summary>
	internal static int CareerFights(IList<string> lines)
	{
		if (!int.TryParse(Get(lines, CareerFightsKey), out int v) || v <= 48)
		{
			return 48;
		}
		v = (v + 2) / 4 * 4;
		return Math.Min(v, 192);
	}

	/// <summary>True when the installed ufc3.exe has the named setting (its name is compiled into the EXE).</summary>
	internal static bool Supports(string root, string setting)
	{
		string exe = Path.Combine(root, "ufc3.exe");
		try
		{
			FileInfo info = new FileInfo(exe);
			if (!info.Exists)
			{
				return false;
			}
			string key = exe + "|" + info.Length + "|" + info.LastWriteTimeUtc.Ticks + "|" + setting;
			lock (supportCache)
			{
				if (supportCache.TryGetValue(key, out bool cached))
				{
					return cached;
				}
			}
			bool found = Contains(exe, Encoding.ASCII.GetBytes(setting));
			lock (supportCache)
			{
				supportCache[key] = found;
			}
			return found;
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	/// <summary>Streams a file looking for a byte pattern.</summary>
	internal static bool Contains(string path, byte[] pattern)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1 << 16);
		return Contains(stream, pattern);
	}

	internal static bool Contains(Stream stream, byte[] pattern)
	{
		int n = pattern.Length;
		byte[] buffer = new byte[(1 << 20) + n];
		int carry = 0;
		int read;
		while ((read = stream.Read(buffer, carry, buffer.Length - carry)) > 0)
		{
			int total = carry + read;
			for (int i = 0; i + n <= total; i++)
			{
				if (buffer[i] != pattern[0])
				{
					continue;
				}
				int j = 1;
				while (j < n && buffer[i + j] == pattern[j])
				{
					j++;
				}
				if (j == n)
				{
					return true;
				}
			}
			carry = Math.Min(n - 1, total);
			Array.Copy(buffer, total - carry, buffer, 0, carry);
		}
		return false;
	}

	/// <summary>
	/// Folders ufc3.toml moves away from the defaults the Companion uses (userdata, assets, mods
	/// beside ufc3.exe), as "setting: path" lines. Empty when everything is in the default place.
	/// </summary>
	internal static List<string> MovedFolders(string root, IList<string> lines)
	{
		List<string> moved = new List<string>();
		string[][] folders = new string[3][]
		{
			new string[2] { "user_data_root", "userdata" },
			new string[2] { "game_data_root", "assets" },
			new string[2] { "mods_root", "mods" }
		};
		foreach (string[] folder in folders)
		{
			string value = Get(lines, folder[0]);
			if (string.IsNullOrWhiteSpace(value))
			{
				continue;
			}
			try
			{
				string full = Path.GetFullPath(Path.IsPathRooted(value) ? value : Path.Combine(root, value)).TrimEnd('\\', '/');
				string expected = Path.GetFullPath(Path.Combine(root, folder[1])).TrimEnd('\\', '/');
				if (!string.Equals(full, expected, StringComparison.OrdinalIgnoreCase))
				{
					moved.Add(folder[0] + ": " + full);
				}
			}
			catch (ArgumentException)
			{
				moved.Add(folder[0] + ": " + value);
			}
			catch (NotSupportedException)
			{
				moved.Add(folder[0] + ": " + value);
			}
		}
		return moved;
	}
}
