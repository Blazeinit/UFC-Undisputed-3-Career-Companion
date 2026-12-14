using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace UFC3Editor;

/// <summary>
/// Addresses in the game's own (Xbox 360 "guest") memory. A static recompile keeps the original
/// game's memory layout, so these stay the same in every Recomp release; only the host EXE changes.
/// </summary>
internal static class GuestAddress
{
	/// <summary>Pointer to the active menu scene.</summary>
	internal const long Scene = 0x834458F8;

	/// <summary>Career manager object (the Recomp source names it too).</summary>
	internal const long CareerManager = 0x8335D4A0;

	/// <summary>Career appearance menu table (5420 bytes).</summary>
	internal const long AppearanceMenu = 0x833248C8;

	/// <summary>Pointer to the active career fighter record.</summary>
	internal const long CareerFighter = 0x83577438;

	/// <summary>Guest memory is 4 GB; anything at or above this is not a guest address.</summary>
	internal const long Limit = 0x100000000;
}

/// <summary>
/// Finds the running Recomp game and its guest memory without depending on one exact build.
/// Every feature that reads or writes the live game still validates the data it finds
/// (object types, menu contents, the fighter's name) before writing anything.
/// </summary>
internal static class GameProcess
{
	[DllImport("kernel32.dll")]
	private static extern bool ReadProcessMemory(IntPtr h, long address, byte[] data, long count, out long done);

	/// <summary>The game EXEs the Companion may attach to: the original, or the Arena build it made.</summary>
	internal static IEnumerable<string> GameExes(string root)
	{
		if (GameEdition.Kind(root) == GameKind.Reborn)
		{
			yield return Path.GetFullPath(Path.Combine(root, "Xenia Canary", "xenia_canary.exe"));
			yield break;
		}
		if (GameEdition.Kind(root) == GameKind.Mons)
		{
			string home = GameEdition.MonsProgram(root);
			if (home != null) yield return Path.GetFullPath(Path.Combine(home, "data", "ufc3-original-v48.exe"));
			yield break;
		}
		yield return Path.GetFullPath(Path.Combine(root, "ufc3.exe"));
		yield return Path.GetFullPath(Path.Combine(root, "CareerCompanion", "Native", "ufc3.exe"));
	}

	/// <summary>The running processes of the selected game edition. Callers still check each with <see cref="RequireGame"/>.</summary>
	internal static Process[] Sessions(string root)
	{
		if (!Binary.Reborn(root)) return Process.GetProcessesByName("ufc3");
		string name = GameEdition.IsMons(root) ? "ufc3-original-v48" : "xenia_canary";
		var matches = Process.GetProcessesByName(name);
		Binary.Require(matches.Length != 0, "Start the selected Reborn edition offline and open Career > My Fighter.");
		return matches;
	}

	/// <summary>Throws unless <paramref name="process"/> is the game from the selected folder (and, for Xenia, an offline session).</summary>
	internal static void RequireGame(string root, Process process)
	{
		string running;
		try
		{
			running = process.MainModule.FileName;
		}
		catch (System.ComponentModel.Win32Exception)
		{
			throw new InvalidDataException("Cannot access UFC Undisputed 3. Run the Companion and the game at the same privilege level.");
		}
		foreach (string exe in GameExes(root))
		{
			if (string.Equals(running, exe, StringComparison.OrdinalIgnoreCase))
			{
				if (GameEdition.Kind(root) == GameKind.Reborn)
				{
					Binary.Require(process.MainWindowTitle.IndexOf("5451087D", StringComparison.OrdinalIgnoreCase) >= 0, "Wait for UFC Undisputed 3 to load in Xenia.");
					string log = Path.Combine(root, "Xenia Canary", "xenia-offline.log");
					Binary.Require(File.Exists(log) && File.GetLastWriteTimeUtc(log) >= process.StartTime.ToUniversalTime(), "Start Reborn with Play Offline.cmd.");
					using var file = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using var reader = new StreamReader(file);
					bool ok = false;
					for (int i = 0; i < 1600 && reader.ReadLine() is string line; i++)
						if (line.Contains("Title ID: 5451087D")) { ok = true; break; }
					Binary.Require(ok, "Cannot confirm UFC Undisputed 3 in the offline session.");
				}
				return;
			}
		}
		throw new InvalidDataException("The running game is not from the selected folder:\n" + running + "\nChoose that folder in the Companion, or start the game from " + root + ".");
	}

	/// <summary>The Recomp version from version.txt beside the launcher, or null when unknown.</summary>
	internal static string RecompVersion(string root)
	{
		try
		{
			string path = Path.Combine(root, "version.txt");
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path).Trim().TrimStart('v', 'V');
				return Regex.IsMatch(text, "^\\d+(\\.\\d+){1,3}$") ? text : null;
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return null;
	}

	/// <summary>
	/// Host address where guest memory starts. Tries the address the game logged at startup, then
	/// every address the SDK can choose (it maps guest memory at the first free power of two
	/// from 4 GB up), and keeps the first one where the game's scene pointer reads back sensibly.
	/// </summary>
	internal static long GuestBase(IntPtr h, string root, DateTime started)
	{
		List<long> candidates = new List<long>();
		long logged = LoggedBase(root, started);
		if (logged != 0)
		{
			candidates.Add(logged);
		}
		for (int n = 32; n <= 46; n++)
		{
			candidates.Add(1L << n);
		}
		foreach (long candidate in candidates)
		{
			if (LooksLikeGuest(h, candidate) && (!Binary.Reborn(root) || Appearance.AtMyFighter(h, candidate)))
			{
				return candidate;
			}
		}
		throw new InvalidDataException("Cannot verify the game layout. Open Career > My Fighter, outside Customize. If it still fails, this build may use different game data.");
	}

	private static bool LooksLikeGuest(IntPtr h, long candidate)
	{
		if (candidate < GuestAddress.Limit || (candidate & 0xFFFF) != 0)
		{
			return false;
		}
		byte[] word = new byte[4];
		if (!ReadProcessMemory(h, candidate + GuestAddress.Scene, word, 4L, out long done) || done != 4)
		{
			return false;
		}
		uint pointer = Binary.U32(word, 0);
		return pointer == 0 || (pointer >= 0x10000 && pointer < 0xFFFFFF00u);
	}

	private static readonly Regex BaseLine = new Regex("guest memory (?:arena )?mapped(?: at|:) virtual base 0x([0-9A-Fa-f]{1,16})", RegexOptions.IgnoreCase);

	/// <summary>The guest base announced on one log line, or 0. Accepts every wording the SDK has used.</summary>
	internal static long ParseBaseLine(string line)
	{
		Match match = BaseLine.Match(line ?? "");
		if (!match.Success)
		{
			return 0;
		}
		try
		{
			return Convert.ToInt64(match.Groups[1].Value, 16);
		}
		catch (OverflowException)
		{
			return 0;
		}
	}

	/// <summary>
	/// The guest base from the newest game log written since <paramref name="started"/>, or 0.
	/// The SDK has worded this line differently over time, so match any of its forms.
	/// </summary>
	private static long LoggedBase(string root, DateTime started)
	{
		DirectoryInfo directory = new DirectoryInfo(Path.Combine(root, "logs"));
		List<FileInfo> logs = new List<FileInfo>();
		try
		{
			if (directory.Exists)
			{
				logs.AddRange(directory.GetFiles("ufc3*.log"));
			}
			FileInfo rootLog = new FileInfo(Path.Combine(root, "ufc3.log"));
			if (rootLog.Exists)
			{
				logs.Add(rootLog);
			}
		}
		catch (IOException)
		{
			return 0;
		}
		catch (UnauthorizedAccessException)
		{
			return 0;
		}
		logs.RemoveAll((FileInfo f) => f.LastWriteTimeUtc < started.AddSeconds(-5.0));
		logs.Sort((FileInfo a, FileInfo b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
		foreach (FileInfo log in logs)
		{
			try
			{
				using StreamReader reader = new StreamReader(new FileStream(log.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
				for (int i = 0; i < 4096 && !reader.EndOfStream; i++)
				{
					long found = ParseBaseLine(reader.ReadLine());
					if (found != 0)
					{
						return found;
					}
				}
			}
			catch (IOException)
			{
			}
		}
		return 0;
	}
}
