using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

internal static class Backups
{
	internal class Entry
	{
		public string Folder;

		public string Who;

		public string Action;

		public bool Manual;

		public DateTime Time;
	}

	internal static string Clean(string name, int max)
	{
		string text = new string((name ?? "").Select((char c) => (!Path.GetInvalidFileNameChars().Contains(c)) ? c : ' ').ToArray());
		text = string.Join(" ", text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)).Trim(' ', '.');
		if (text.Length > max)
		{
			text = text.Substring(0, max).TrimEnd(' ', '.');
		}
		if (text.Length != 0)
		{
			return text;
		}
		return "Unnamed";
	}

	internal static string Who(string path, byte[] data)
	{
		string name = Directory.GetParent(path).Name.Split(new char[1] { '_' }).Last();
		string name2 = ((data != null && data.Length == 200688) ? (Binary.Name(data, 179200, 50) + " " + Binary.Name(data, 179250, 25)) : "Fighter");
		return Clean(name2, 28) + " - Slot " + Clean(name, 3);
	}

	internal static string Kind(IEnumerable<string> paths)
	{
		string text = string.Join("|", paths).ToLowerInvariant();
		if (text.Contains("cafdata_yz.mpc"))
		{
			return "Shared shorts style";
		}
		if (text.Contains("cafprm.dat") || text.Contains("caflist.dat"))
		{
			return "Fighter edit";
		}
		if (text.Contains("credshop.pac"))
		{
			return "CRED shop";
		}
		if (text.Contains("system.ytx"))
		{
			return "Camp message";
		}
		if (text.Contains("structure.mpc"))
		{
			return "Options menu";
		}
		if (text.Contains("career_background.bin"))
		{
			return "New career";
		}
		if (text.Contains("career_param.bin"))
		{
			return "Career settings";
		}
		return "Game settings";
	}

	internal static string Changes(byte[] a, byte[] b, string donor)
	{
		List<string> list = new List<string>();
		if (!a.Skip(172).Take(22).SequenceEqual(b.Skip(172).Take(22)))
		{
			list.Add("Ratings");
		}
		if (a[119273] != b[119273])
		{
			list.Add("Actions");
		}
		if (!a.Skip(1368).Take(512).SequenceEqual(b.Skip(1368).Take(512)))
		{
			list.Add(string.IsNullOrEmpty(donor) ? "Moves" : ("Moves from " + donor));
		}
		if (!a.Skip(1880).Take(512).SequenceEqual(b.Skip(1880).Take(512)))
		{
			list.Add("Camps");
		}
		if (list.Count != 0)
		{
			return string.Join(" + ", list);
		}
		return "Fighter edit";
	}

	internal static string Create(string root, string who, string action, bool manual)
	{
		string text = Path.Combine(root, "UFC3-Editor-Backups");
		Directory.CreateDirectory(text);
		DateTime now = DateTime.Now;
		who = Clean(who, 43);
		action = Clean(action, 64);
		string name = now.ToString("yyyy-MM-dd HH-mm-ss") + " - " + who + " - Before " + Clean(action, 36);
		int num = (manual ? 162 : 230) - text.Length;
		// Reborn manual snapshots store just the package folders, not the full emulator profile tree.
		if (manual && Binary.Reborn(root)) num = 206 - text.Length;
		else if (manual && num < 75 && Directory.Exists(Binary.Saves(root)))
		{
			int num2 = (from v in Directory.GetFiles(Binary.Saves(root), "*", SearchOption.AllDirectories)
				select v.Length - root.Length).DefaultIfEmpty(90).Max();
			num = 255 - text.Length - num2;
		}
		Binary.Require(num > 25, "Game path is too long for backups.");
		name = Clean(name, Math.Max(24, num - 6));
		for (int i = 1; i < 1000; i++)
		{
			string text2 = Path.Combine(text, name + ((i == 1) ? "" : (" (" + i + ")")));
			if (Directory.Exists(text2) || File.Exists(text2))
			{
				continue;
			}
			Directory.CreateDirectory(text2);
			try
			{
				using FileStream stream = new FileStream(Path.Combine(text2, "details.txt"), FileMode.CreateNew, FileAccess.Write);
				using StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
				streamWriter.WriteLine(now.ToString("o"));
				streamWriter.WriteLine(who);
				streamWriter.WriteLine("Before " + action);
				streamWriter.WriteLine(manual ? "Manual snapshot" : "Editor restore");
				return text2;
			}
			catch (IOException)
			{
				if (File.Exists(Path.Combine(text2, "details.txt")))
				{
					continue;
				}
				throw;
			}
		}
		throw new IOException("Unable to reserve a backup name.");
	}

	internal static Entry Describe(string folder)
	{
		Entry entry = new Entry();
		entry.Folder = folder;
		entry.Time = Directory.GetCreationTime(folder);
		entry.Who = "All careers";
		Entry entry2 = entry;
		entry2.Manual = File.Exists(Path.Combine(folder, "RESTORE.txt"));
		string path = Path.Combine(folder, "backup.txt");
		string path2 = Path.Combine(folder, "details.txt");
		if (!entry2.Manual && (!File.Exists(path) || !File.Exists(Path.Combine(folder, "complete.txt"))))
		{
			return null;
		}
		if (File.Exists(path2))
		{
			string[] array = File.ReadAllLines(path2);
			if (array.Length >= 3 && DateTime.TryParse(array[0], out var result))
			{
				entry2.Time = result;
				entry2.Who = array[1];
				entry2.Action = array[2];
				return entry2;
			}
		}
		string text = Path.GetFileName(folder).Replace("Appearance-", "");
		if (text.Length >= 19 && DateTime.TryParseExact(text.Substring(0, 19), "yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			entry2.Time = result2;
		}
		if (entry2.Manual)
		{
			string text2 = Directory.GetFiles(folder, "CAFPRM.DAT", SearchOption.AllDirectories).FirstOrDefault();
			if (text2 != null)
			{
				entry2.Who = Who(text2, File.ReadAllBytes(text2));
			}
			entry2.Action = "Legacy snapshot";
		}
		else
		{
			string[] array2 = (from x in File.ReadAllLines(path).Skip(1)
				select Encoding.UTF8.GetString(Convert.FromBase64String(x.Split(new char[1] { '\t' })[0]))).ToArray();
			entry2.Action = "Before " + Kind(array2);
			for (int i = 0; i < array2.Length; i++)
			{
				if (Path.GetFileName(array2[i]).Equals("CAFPRM.DAT", StringComparison.OrdinalIgnoreCase))
				{
					entry2.Who = Who(array2[i], Transactions.ReadMaybe(Path.Combine(folder, i + ".bin")));
				}
			}
		}
		return entry2;
	}
}
