using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace UFC3Editor;

internal enum GameKind
{
	None,

	/// <summary>The native Recomp: ufc3.exe, assets, mods and userdata in one folder.</summary>
	Recomp,

	/// <summary>Undisputed Reborn 1.1 played in the bundled Xenia Canary.</summary>
	Reborn,

	/// <summary>Undisputed Reborn 1.1 played through UFC3MONS, which keeps its own saves.</summary>
	Mons
}

/// <summary>
/// The games the Companion can open and how their folders are laid out. A game is named by its root folder, and
/// each kind has its own root, so saves, backups and settings never mix:
/// Recomp: the folder with ufc3.exe.
/// Reborn: "Undisputed Reborn 1.1" (game files in "UFC Undisputed Reborn 1.1", saves in Xenia Canary\content).
/// Mons: the "UFC Undisputed Reborn 1.1" folder itself, the one UFC3MONS lists as its source (saves in
/// .ufc3mons-*\user\Reborn-static-*). Reborn and Mons share the game files but not the saves.
/// </summary>
internal static class GameEdition
{
	internal const string RebornData = "UFC Undisputed Reborn 1.1";

	private const string Catalog = "DAT\\static_x.mpc";

	/// <summary>UFC3MONS's own folder inside a game folder it has run, or null.</summary>
	private static string MonsHome(string root)
	{
		return Newest(root, ".ufc3mons-*");
	}

	private static string Newest(string folder, string pattern)
	{
		if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
		{
			return null;
		}
		return Directory.GetDirectories(folder, pattern).OrderByDescending(Directory.GetLastWriteTimeUtc).FirstOrDefault();
	}

	internal static bool IsMons(string root)
	{
		return root != null && Directory.Exists(Path.Combine(root, "DAT")) && MonsHome(root) != null;
	}

	internal static GameKind Kind(string root)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(root))
			{
				return GameKind.None;
			}
			if (IsMons(root))
			{
				return File.Exists(Path.Combine(root, Catalog)) ? GameKind.Mons : GameKind.None;
			}
			if (Directory.Exists(Path.Combine(root, RebornData, "DAT")))
			{
				return (File.Exists(Path.Combine(root, RebornData, Catalog)) && Directory.Exists(Path.Combine(root, "Xenia Canary"))) ? GameKind.Reborn : GameKind.None;
			}
			return (File.Exists(Path.Combine(root, "ufc3.exe")) && File.Exists(Binary.Asset(root, Catalog))) ? GameKind.Recomp : GameKind.None;
		}
		catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is UnauthorizedAccessException)
		{
			return GameKind.None;
		}
	}

	internal static string Name(string root)
	{
		return Kind(root) switch
		{
			GameKind.Recomp => "Recomp" + ((GameProcess.RecompVersion(root) == null) ? "" : (" " + GameProcess.RecompVersion(root))),
			GameKind.Reborn => "Reborn 1.1 (Xenia)",
			GameKind.Mons => "Reborn 1.1 (UFC3MONS)",
			_ => "Unknown game"
		};
	}

	/// <summary>The folder holding DAT for a Reborn game.</summary>
	internal static string RebornFolder(string root)
	{
		return IsMons(root) ? root : Path.Combine(root, RebornData);
	}

	internal static string Saves(string root)
	{
		if (IsMons(root))
		{
			string path = Path.Combine(MonsHome(root), "user");
			return Newest(path, "Reborn-static-*") ?? Path.Combine(path, "Reborn-static-r9");
		}
		return Path.Combine(root, Binary.Reborn(root) ? "Xenia Canary\\content" : "userdata");
	}

	/// <summary>
	/// The game root for a folder the user picked: the folder itself, or the Reborn game inside a UFC3MONS or
	/// Reborn download. Null when there is no game the Companion can open.
	/// </summary>
	internal static string Resolve(string folder)
	{
		if (string.IsNullOrWhiteSpace(folder))
		{
			return null;
		}
		foreach (string item in new string[4]
		{
			folder,
			Path.Combine(folder, "Undisputed Reborn 1.1", RebornData),
			Path.Combine(folder, "Undisputed Reborn 1.1"),
			Path.Combine(folder, RebornData)
		})
		{
			if (Kind(item) != GameKind.None)
			{
				return Path.GetFullPath(item).TrimEnd('\\');
			}
		}
		return null;
	}

	/// <summary>Every game found on this PC: the ones given, UFC3MONS's own source list, and the Recomps library folder.</summary>
	internal static List<string> Detect(string library, IEnumerable<string> known, string monsSettings = null)
	{
		List<string> list = new List<string>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Action<string> add = delegate(string folder)
		{
			if (Kind(folder) != GameKind.None)
			{
				string fullPath = Path.GetFullPath(folder).TrimEnd('\\');
				if (seen.Add(fullPath))
				{
					list.Add(fullPath);
				}
			}
		};
		foreach (string item in known)
		{
			add(item);
		}
		List<string> folders = new List<string>();
		foreach (string item2 in MonsSources(monsSettings))
		{
			add(item2);
			folders.Add(Path.GetDirectoryName(item2));
		}
		try
		{
			if (Directory.Exists(library))
			{
				foreach (string directory in Directory.GetDirectories(library))
				{
					folders.Add(directory);
					folders.Add(Path.Combine(directory, "Undisputed Reborn 1.1"));
				}
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
		}
		foreach (string item3 in folders.Where((string x) => !string.IsNullOrEmpty(x)))
		{
			add(item3);
			add(Path.Combine(item3, RebornData));
		}
		return list.OrderBy((string x) => Kind(x)).ToList();
	}

	/// <summary>Game folders listed in UFC3MONS's settings (%LOCALAPPDATA%\UFC3MONS-*\sources.ini). An ISO source is not a folder and is left out.</summary>
	internal static List<string> MonsSources(string settings = null)
	{
		List<string> list = new List<string>();
		try
		{
			string path = settings ?? Newest(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UFC3MONS-*");
			string path2 = (path == null) ? null : Path.Combine(path, "sources.ini");
			if (path2 != null && File.Exists(path2))
			{
				list.AddRange(from x in File.ReadAllLines(path2)
					where x.StartsWith("path", StringComparison.OrdinalIgnoreCase) && x.Contains("=")
					select x.Substring(x.IndexOf('=') + 1).Trim() into x
					where x.Length > 0 && Directory.Exists(x)
					select x);
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
		{
		}
		return list;
	}

	/// <summary>The UFC3MONS program folder (UFC3.exe beside data\ufc3-launcher-*.exe) above a game folder, or null.</summary>
	internal static string MonsProgram(string root)
	{
		string text = root;
		for (int i = 0; i < 4 && !string.IsNullOrEmpty(text); i++)
		{
			string path = Path.Combine(text, "data");
			if (File.Exists(Path.Combine(text, "UFC3.exe")) && Directory.Exists(path) && Directory.GetFiles(path, "ufc3-launcher-*.exe").Length != 0)
			{
				return text;
			}
			text = Path.GetDirectoryName(text);
		}
		return null;
	}

	/// <summary>How to start a Reborn game.</summary>
	internal static ProcessStartInfo Launch(string root)
	{
		if (IsMons(root))
		{
			string text = MonsProgram(root);
			Binary.Require(text != null, "UFC3.exe wasn't found above this game folder. Start UFC3MONS yourself.");
			return new ProcessStartInfo(Path.Combine(text, "UFC3.exe"))
			{
				WorkingDirectory = text,
				UseShellExecute = false
			};
		}
		string text2 = Directory.GetFiles(root, "Play*Offline.cmd").FirstOrDefault();
		Binary.Require(text2 != null, "The \"Play … Offline.cmd\" file is missing from the Reborn folder.");
		return new ProcessStartInfo(text2)
		{
			WorkingDirectory = root,
			UseShellExecute = true
		};
	}

	/// <summary>True for the process names of every supported game (and the launchers that host it).</summary>
	internal static bool IsGameProcess(string name)
	{
		string text = (name ?? "").ToLowerInvariant();
		return text == "ufc3" || text.StartsWith("xenia") || text.StartsWith("ufc3-original") || text.StartsWith("ufc3-launcher") || text.StartsWith("ufc3-reborn") || text.StartsWith("undisputed reborn online");
	}

	internal static bool Running()
	{
		bool result = false;
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				result |= IsGameProcess(process.ProcessName);
			}
		}
		return result;
	}
}
