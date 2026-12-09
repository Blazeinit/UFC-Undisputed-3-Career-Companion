using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace UFC3Editor;

public static class Transactions
{
	public static void GameClosed()
	{
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				string text = process.ProcessName.ToLowerInvariant();
				if (text == "ufc3" || text.StartsWith("xenia") || text.StartsWith("ufc3-original") || text == "undisputed reborn online 2.0")
				{
					throw new IOException("Close UFC Undisputed 3 before saving or restoring files.");
				}
			}
		}
	}

	internal static string SafePath(string root, string path)
	{
		string text = Path.GetFullPath(root).TrimEnd(new char[1] { '\\' }) + "\\";
		string fullPath = Path.GetFullPath(path);
		Binary.Require(fullPath.StartsWith(text, StringComparison.OrdinalIgnoreCase), "Backup target is outside the game folder.");
		string text2 = fullPath;
		while (text2.Length >= text.Length)
		{
			if (File.Exists(text2) || Directory.Exists(text2))
			{
				Binary.Require((File.GetAttributes(text2) & FileAttributes.ReparsePoint) == 0, "Linked targets are unsupported. Check " + text2);
			}
			text2 = Path.GetDirectoryName(text2);
		}
		return fullPath;
	}

	public static byte[] ReadMaybe(string p)
	{
		if (!File.Exists(p))
		{
			return null;
		}
		return File.ReadAllBytes(p);
	}

	internal static void WriteAtomic(string p, byte[] bytes)
	{
		if (bytes == null)
		{
			if (File.Exists(p))
			{
				File.Delete(p);
			}
			return;
		}
		Directory.CreateDirectory(Path.GetDirectoryName(p));
		string text = p + ".editor-" + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllBytes(text, bytes);
			if (File.Exists(p))
			{
				File.Replace(text, p, null);
			}
			else
			{
				File.Move(text, p);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public static string Apply(string root, Dictionary<string, byte[]> expected, Dictionary<string, byte[]> next, bool checkGame = true, string reason = null, string owner = null, Action beforeCommit = null)
	{
		if (checkGame)
		{
			GameClosed();
		}
		string[] array = next.Keys.Where((string p) => !Binary.Same(expected[p], next[p])).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		foreach (string key in next.Keys)
		{
			SafePath(root, key);
			Binary.Require(Binary.Same(ReadMaybe(key), expected[key]), "Files changed since loading. Reload before saving: " + key);
		}
		string text = array.FirstOrDefault((string p) => Path.GetFileName(p).Equals("CAFPRM.DAT", StringComparison.OrdinalIgnoreCase));
		string text2 = Backups.Create(root, owner ?? ((text == null) ? "All careers" : Backups.Who(text, expected[text])), reason ?? Backups.Kind(array), manual: false);
		List<string> list = new List<string>();
		list.Add("UFC3-EDITOR-BACKUP-1");
		List<string> list2 = list;
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i];
			if (expected[text3] != null)
			{
				File.WriteAllBytes(Path.Combine(text2, i + ".bin"), expected[text3]);
			}
			list2.Add(Convert.ToBase64String(Encoding.UTF8.GetBytes(Path.GetFullPath(text3))) + "\t" + ((expected[text3] == null) ? "absent" : Binary.Hex(expected[text3])) + "\t" + ((next[text3] == null) ? "absent" : Binary.Hex(next[text3])));
		}
		File.WriteAllLines(Path.Combine(text2, "backup.txt"), list2);
		for (int j = 0; j < array.Length; j++)
		{
			if (expected[array[j]] != null)
			{
				Binary.Require(Binary.Same(expected[array[j]], ReadMaybe(Path.Combine(text2, j + ".bin"))), "Backup verification failed before writing.");
			}
		}
		List<string> list3 = new List<string>();
		try
		{
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				Binary.Require(Binary.Same(ReadMaybe(text4), expected[text4]), "File changed during save: " + text4);
				beforeCommit?.Invoke();
				WriteAtomic(text4, next[text4]);
				list3.Add(text4);
				Binary.Require(Binary.Same(ReadMaybe(text4), next[text4]), "Write verification failed.");
			}
			File.WriteAllText(Path.Combine(text2, "complete.txt"), "Verified complete.");
			return text2;
		}
		catch
		{
			foreach (string item in list3.AsEnumerable().Reverse())
			{
				WriteAtomic(item, expected[item]);
			}
			throw;
		}
	}

	public static string Restore(string root, string manifest, bool checkGame = true)
	{
		string[] array = File.ReadAllLines(manifest);
		Binary.Require(array.Length > 1 && array[0] == "UFC3-EDITOR-BACKUP-1" && File.Exists(Path.Combine(Path.GetDirectoryName(manifest), "complete.txt")), "Not a completed editor backup.");
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		Dictionary<string, byte[]> dictionary2 = new Dictionary<string, byte[]>();
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[1] { '\t' });
			Binary.Require(array2.Length == 3, "Invalid backup manifest.");
			string text = Encoding.UTF8.GetString(Convert.FromBase64String(array2[0]));
			if (string.Equals(root, EditorForm.DefaultRoot, StringComparison.OrdinalIgnoreCase) && text.StartsWith(EditorForm.LegacyRoot + "\\", StringComparison.OrdinalIgnoreCase))
			{
				text = Path.Combine(root, text.Substring(EditorForm.LegacyRoot.Length + 1));
			}
			string text2 = SafePath(root, text);
			string relative = text2.Substring(Path.GetFullPath(root).TrimEnd(new char[1] { '\\' }).Length + 1);
			Binary.Require(relative.Equals("mods\\DAT\\stage\\u3cc-venue.txt", StringComparison.OrdinalIgnoreCase) || League.Packages.Any((string x) => string.Equals(relative, "mods\\" + x, StringComparison.OrdinalIgnoreCase)) || Regex.IsMatch(relative, "^((userdata|Xenia Canary\\\\content)\\\\([a-f0-9]+\\\\5451087D\\\\00000001\\\\)?(UFC2012_CAF_\\d{3}\\\\(CAFPRM|CAFTEX)\\.DAT|UFC2012_SYSTEM_DATA\\\\(CAFLIST|CAROLIST|CARO00[0-6])\\.DAT)|(mods|UFC Undisputed Reborn 1\\.1)\\\\DAT\\\\caf\\\\cafdata_yz\\.mpc|mods\\\\DAT\\\\stage\\\\0400_00_octlogo\\.tex|mods\\\\DAT\\\\ytx\\\\EN\\\\(career|generic|exhibition|guide|caf|shop)\\.ytx|mods\\\\DAT\\\\menu\\\\Structure\\.mpc|(mods|UFC Undisputed Reborn 1\\.1)\\\\DAT\\\\ytx\\\\EN\\\\system\\.ytx|(mods|UFC Undisputed Reborn 1\\.1)\\\\DAT\\\\shop\\\\CredShop\\.pac|(mods|UFC Undisputed Reborn 1\\.1)\\\\DAT\\\\careermode\\\\career_(background|param)\\.bin|ufc3\\.toml)$", RegexOptions.IgnoreCase), "Unsupported backup target.");
			byte[] array3 = ReadMaybe(text2);
			Binary.Require(((array3 == null) ? "absent" : Binary.Hex(array3)) == array2[2], "This file changed after the edit. Automatic restore stopped to protect newer progress: " + text2);
			dictionary[text2] = array3;
			byte[] array4 = ((array2[1] == "absent") ? null : File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(manifest), i - 1 + ".bin")));
			Binary.Require(((array4 == null) ? "absent" : Binary.Hex(array4)) == array2[1], "Backup checksum mismatch.");
			if (text2.EndsWith("DAT\\careermode\\career_param.bin", StringComparison.OrdinalIgnoreCase))
			{
				byte[] b = array4 ?? File.ReadAllBytes(Path.Combine(root, "assets", "DAT\\careermode\\career_param.bin"));
				if (CareerLength.Count(b) > 0 && CareerLength.Count(b) < CareerLength.Count(array3))
				{
					CareerLength.CheckSaves(root, CareerLength.Count(b));
				}
			}
			dictionary2[text2] = array4;
		}
		return Apply(root, dictionary, dictionary2, checkGame, "Restore - " + Backups.Kind(dictionary2.Keys));
	}
}
