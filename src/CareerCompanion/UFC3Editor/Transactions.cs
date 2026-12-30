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
				if (GameEdition.IsGameProcess(process.ProcessName))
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

	/// <summary>Files at least this big are backed up as the chunks that differ from the game's own copy.</summary>
	internal const int DeltaMin = 16777216;

	private const int DeltaChunk = 65536;

	private static readonly byte[] DeltaMagic = Encoding.ASCII.GetBytes("U3DELTA1");

	/// <summary>
	/// A UFC3MONS path in the terms the restore whitelist uses: its game files as the Reborn folder's, its saves as userdata.
	/// </summary>
	private static string KnownLayout(string root, string relative)
	{
		if (!GameEdition.IsMons(root))
		{
			return relative;
		}
		Match match = Regex.Match(relative, "^\\.ufc3mons-[^\\\\]+\\\\user\\\\Reborn-static-[^\\\\]+\\\\(.+)$", RegexOptions.IgnoreCase);
		return match.Success ? ("userdata\\" + match.Groups[1].Value) : (Path.GetFileName(root.TrimEnd('\\')) + "\\" + relative);
	}

	/// <summary>The game's own copy of a game file (mods\X → assets\X; for Reborn, the copy kept before the first edit), or null.</summary>
	private static string GameOriginal(string root, string path)
	{
		if (Binary.Reborn(root))
		{
			return (Path.GetFullPath(path).Equals(Path.GetFullPath(CareerLook.ArchivePath(root)), StringComparison.OrdinalIgnoreCase) && File.Exists(CareerLook.KeptOriginal(root))) ? CareerLook.KeptOriginal(root) : null;
		}
		string text = Path.GetFullPath(Path.Combine(root, "mods")).TrimEnd('\\') + "\\";
		string fullPath = Path.GetFullPath(path);
		if (!fullPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text2 = Path.Combine(root, "assets", fullPath.Substring(text.Length));
		return File.Exists(text2) ? text2 : null;
	}

	/// <summary>
	/// Writes backup entry <paramref name="index"/>: index.bin with the whole file, or, for a big mods file whose
	/// game original is the same size, index.delta with only the 64 KB chunks that differ from that original
	/// (a 390 MB shared skin edit becomes a few MB). The original's hash is kept, so a changed original is refused.
	/// </summary>
	internal static void WriteBackup(string root, string folder, int index, string target, byte[] bytes)
	{
		string text = ((bytes.Length >= DeltaMin) ? GameOriginal(root, target) : null);
		byte[] array = ((text == null) ? null : File.ReadAllBytes(text));
		if (array == null || array.Length != bytes.Length)
		{
			File.WriteAllBytes(Path.Combine(folder, index + ".bin"), bytes);
			return;
		}
		string value = text.Substring(Path.GetFullPath(root).TrimEnd('\\').Length + 1);
		using FileStream output = new FileStream(Path.Combine(folder, index + ".delta"), FileMode.Create, FileAccess.Write);
		using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8);
		binaryWriter.Write(DeltaMagic);
		binaryWriter.Write(bytes.Length);
		binaryWriter.Write(value);
		binaryWriter.Write(Binary.Hex(array));
		for (int i = 0; i < bytes.Length; i += DeltaChunk)
		{
			int num = Math.Min(DeltaChunk, bytes.Length - i);
			bool flag = true;
			for (int j = 0; j < num; j++)
			{
				if (bytes[i + j] != array[i + j])
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				binaryWriter.Write(i);
				binaryWriter.Write(num);
				binaryWriter.Write(bytes, i, num);
			}
		}
		binaryWriter.Write(-1);
	}

	/// <summary>Backup entry <paramref name="index"/> of a backup folder, from index.bin or index.delta; null when neither exists.</summary>
	internal static byte[] ReadBackup(string root, string folder, int index)
	{
		string path = Path.Combine(folder, index + ".bin");
		if (File.Exists(path))
		{
			return File.ReadAllBytes(path);
		}
		string path2 = Path.Combine(folder, index + ".delta");
		if (!File.Exists(path2))
		{
			return null;
		}
		using FileStream input = File.OpenRead(path2);
		using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
		Binary.Require(Binary.Same(binaryReader.ReadBytes(DeltaMagic.Length), DeltaMagic), "Unsupported backup part.");
		int num = binaryReader.ReadInt32();
		string text = SafePath(root, Path.Combine(root, binaryReader.ReadString()));
		string text2 = binaryReader.ReadString();
		Binary.Require(File.Exists(text), "This backup needs the game's original " + Path.GetFileName(text) + ", which is missing.");
		byte[] array = File.ReadAllBytes(text);
		Binary.Require(array.Length == num && Binary.Hex(array) == text2, "The game's original " + Path.GetFileName(text) + " changed since this backup (a game update?), so the backup can't be rebuilt.");
		while (true)
		{
			int num2 = binaryReader.ReadInt32();
			if (num2 < 0)
			{
				break;
			}
			int num3 = binaryReader.ReadInt32();
			Binary.Require(num2 <= num - num3 && num3 > 0 && num3 <= DeltaChunk, "Invalid backup part.");
			Binary.Require(binaryReader.Read(array, num2, num3) == num3, "Truncated backup part.");
		}
		return array;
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
		Binary.Require(GameEdition.ClientData(root) == null || array.All((string p) => Path.GetFullPath(p).StartsWith(Path.GetFullPath(root).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase)), "This Reborn checks its own game files, so the Companion only changes your saves there.");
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
				WriteBackup(root, text2, i, text3, expected[text3]);
			}
			list2.Add(Convert.ToBase64String(Encoding.UTF8.GetBytes(Path.GetFullPath(text3))) + "\t" + ((expected[text3] == null) ? "absent" : Binary.Hex(expected[text3])) + "\t" + ((next[text3] == null) ? "absent" : Binary.Hex(next[text3])));
		}
		File.WriteAllLines(Path.Combine(text2, "backup.txt"), list2);
		for (int j = 0; j < array.Length; j++)
		{
			if (expected[array[j]] != null)
			{
				Binary.Require(Binary.Same(expected[array[j]], ReadBackup(root, text2, j)), "Backup verification failed before writing.");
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
			relative = KnownLayout(root, relative);
			Binary.Require(relative.Equals(Path.GetFileName(GameEdition.Inner(root)) + "\\" + Magazine.Asset, StringComparison.OrdinalIgnoreCase) || relative.Equals("mods\\DAT\\stage\\u3cc-venue.txt", StringComparison.OrdinalIgnoreCase) || League.Packages.Any((string x) => string.Equals(relative, "mods\\" + x, StringComparison.OrdinalIgnoreCase)) || Regex.IsMatch(relative, "^((userdata|content|Xenia Canary\\\\content)\\\\([a-f0-9]+\\\\5451087D\\\\00000001\\\\)?(UFC2012_CAF_\\d{3}\\\\(CAFPRM|CAFTEX)\\.DAT|UFC2012_SYSTEM_DATA\\\\(CAFLIST|CAROLIST|CARO00[0-6])\\.DAT)|(mods|UFC Undisputed Reborn[^\\\\]*)\\\\DAT\\\\caf\\\\cafdata_yz\\.mpc|mods\\\\DAT\\\\stage\\\\0400_00_octlogo\\.tex|mods\\\\DAT\\\\ytx\\\\EN\\\\(career|generic|exhibition|guide|caf|shop)\\.ytx|mods\\\\DAT\\\\menu\\\\Structure\\.mpc|(mods|UFC Undisputed Reborn[^\\\\]*)\\\\DAT\\\\ytx\\\\EN\\\\system\\.ytx|(mods|UFC Undisputed Reborn[^\\\\]*)\\\\DAT\\\\shop\\\\CredShop\\.pac|(mods|UFC Undisputed Reborn[^\\\\]*)\\\\DAT\\\\careermode\\\\career_(background|param)\\.bin|ufc3\\.toml)$", RegexOptions.IgnoreCase), "Unsupported backup target.");
			byte[] array3 = ReadMaybe(text2);
			Binary.Require(((array3 == null) ? "absent" : Binary.Hex(array3)) == array2[2], "This file changed after the edit. Automatic restore stopped to protect newer progress: " + text2);
			dictionary[text2] = array3;
			byte[] array4 = ((array2[1] == "absent") ? null : ReadBackup(root, Path.GetDirectoryName(manifest), i - 1));
			Binary.Require(array2[1] == "absent" || array4 != null, "Backup part missing.");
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
