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

	/// <summary>Where Reborn's own launcher keeps its folders (tests point this elsewhere).</summary>
	internal static string ClientHome = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	/// <summary>
	/// Reborn 1.2 and later run from their own launcher: saves in %LOCALAPPDATA%\Reborn *\content, game files in the
	/// folder of the default.xex named in launcher.settings. The launcher folder is the game's root, so saves and
	/// backups stay inside it and the game files, which the launcher verifies, stay outside it and are only read.
	/// Returns that game folder, or null when <paramref name="root"/> is not such a launcher folder.
	/// </summary>
	internal static string ClientData(string root)
	{
		try
		{
			string settings = string.IsNullOrEmpty(root) ? null : Path.Combine(root, "launcher.settings");
			if (settings == null || !File.Exists(settings) || !Directory.Exists(Path.Combine(root, "content")))
			{
				return null;
			}
			string xex = File.ReadLines(settings).Take(20).Select((string x) => x.Trim()).FirstOrDefault((string x) => x.EndsWith("default.xex", StringComparison.OrdinalIgnoreCase) && File.Exists(x));
			string data = (xex == null) ? null : Path.GetDirectoryName(xex);
			return (data != null && File.Exists(Path.Combine(data, Catalog))) ? data : null;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return null;
		}
	}

	/// <summary>Reborn launcher folders on this PC, newest first.</summary>
	internal static List<string> Clients()
	{
		try
		{
			return Directory.GetDirectories(ClientHome, "*Reborn*").Where((string x) => ClientData(x) != null).OrderByDescending(Directory.GetLastWriteTimeUtc).ToList();
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			return new List<string>();
		}
	}

	/// <summary>The "UFC Undisputed Reborn x.y" folder inside a game folder, whatever its version.</summary>
	internal static string Inner(string root)
	{
		try
		{
			string found = Directory.Exists(root) ? Directory.GetDirectories(root, "UFC Undisputed Reborn*").Where((string x) => File.Exists(Path.Combine(x, Catalog))).OrderByDescending((string x) => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault() : null;
			return found ?? Path.Combine(root, RebornData);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
		{
			return Path.Combine(root, RebornData);
		}
	}

	/// <summary>"1.2" for a Reborn game, from its game folder's name.</summary>
	internal static string Version(string root)
	{
		var match = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(RebornFolder(root).TrimEnd('\\')), @"\d+(\.\d+)+");
		return match.Success ? match.Value : "";
	}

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
			if (ClientData(root) != null)
			{
				return GameKind.Reborn;
			}
			if (IsMons(root))
			{
				return File.Exists(Path.Combine(root, Catalog)) ? GameKind.Mons : GameKind.None;
			}
			if (Directory.Exists(Path.Combine(Inner(root), "DAT")))
			{
				return (File.Exists(Path.Combine(Inner(root), Catalog)) && Directory.Exists(Path.Combine(root, "Xenia Canary"))) ? GameKind.Reborn : GameKind.None;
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
			GameKind.Reborn => "Reborn " + Version(root) + ((ClientData(root) != null) ? "" : " (Xenia)"),
			GameKind.Mons => "Reborn " + Version(root) + " (UFC3MONS)",
			_ => "Unknown game"
		};
	}

	/// <summary>The folder holding DAT for a Reborn game.</summary>
	internal static string RebornFolder(string root)
	{
		return ClientData(root) ?? (IsMons(root) ? root : Inner(root));
	}

	internal static string Saves(string root)
	{
		if (IsMons(root))
		{
			string path = Path.Combine(MonsHome(root), "user");
			return Newest(path, "Reborn-static-*") ?? Path.Combine(path, "Reborn-static-r9");
		}
		if (ClientData(root) != null)
		{
			return Path.Combine(root, "content");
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
		string picked = Path.GetFullPath(folder).TrimEnd('\\');
		string client = Clients().FirstOrDefault((string x) => (ClientData(x) + "\\").StartsWith(picked + "\\", StringComparison.OrdinalIgnoreCase));
		if (client != null)
		{
			return client;
		}
		List<string> tries = new List<string> { folder, Inner(folder) };
		if (Directory.Exists(folder))
		{
			foreach (string child in Directory.GetDirectories(folder, "Undisputed Reborn*"))
			{
				tries.Add(Inner(child));
				tries.Add(child);
			}
		}
		foreach (string item in tries)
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
		foreach (string item4 in Clients())
		{
			add(item4);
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
					folders.AddRange(Directory.GetDirectories(directory, "Undisputed Reborn*"));
				}
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
		}
		foreach (string item3 in folders.Where((string x) => !string.IsNullOrEmpty(x)))
		{
			add(item3);
			add(Inner(item3));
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
		if (ClientData(root) != null)
		{
			string exe = Path.Combine(root, "Reborn Client.exe");
			Binary.Require(File.Exists(exe), "Start Reborn with its own launcher.");
			return new ProcessStartInfo(exe) { WorkingDirectory = root, UseShellExecute = true };
		}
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
		return text == "ufc3" || text.StartsWith("xenia") || text == "reborn_emulator" || text.StartsWith("ufc3-original") || text.StartsWith("ufc3-launcher") || text.StartsWith("ufc3-reborn") || text.StartsWith("undisputed reborn online");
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
