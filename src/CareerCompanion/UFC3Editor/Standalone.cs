using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace UFC3Editor;

internal static class Standalone
{
	internal const string Normal = "Current mods";

	private const string Registry = "DAT\\stage\\venues.txt";

	internal static readonly string[] Choices = new string[3] { "Current mods", "Strikeforce", "WEC" };

	private static string Home(string game)
	{
		return Transactions.SafePath(game, Path.Combine(game, "CareerCompanion", "Arenas"));
	}

	private static string Pref(string game)
	{
		return Transactions.SafePath(game, Path.Combine(game, "UFC3-Editor-Settings", "arena-profile.txt"));
	}

	internal static string Active(string game)
	{
		if (string.IsNullOrEmpty(game) || !File.Exists(Pref(game)))
		{
			return "Current mods";
		}
		string text = File.ReadAllText(Pref(game)).Trim();
		Binary.Require(Choices.Contains(text), "Unknown launch profile. Check arena-profile.txt.");
		return text;
	}

	internal static string Folder(string game, string name)
	{
		Binary.Require(name == "Strikeforce" || name == "WEC", "Unknown venue.");
		return Transactions.SafePath(game, Path.Combine(Home(game), name));
	}

	internal static bool Exists(string game, string name)
	{
		return Directory.Exists(Folder(game, name));
	}

	internal static void Select(string game, string name)
	{
		Transactions.GameClosed();
		if (name != "Current mods")
		{
			Verify(game, name);
		}
		Transactions.WriteAtomic(Pref(game), (name == "Current mods") ? null : Encoding.UTF8.GetBytes(name));
	}

	private static IEnumerable<string[]> Entries(string name)
	{
		using StreamReader r = new StreamReader(typeof(Standalone).Assembly.GetManifestResourceStream("venues104.txt"));
		while (true)
		{
			string text;
			string line = (text = r.ReadLine());
			if (text != null)
			{
				string[] row = line.Split(new char[1] { '|' });
				if (!(row[0] != League.ID(name)))
				{
					row[1] = row[1].Replace('/', '\\');
					yield return row;
				}
				continue;
			}
			break;
		}
	}

	private static string Hash(string path)
	{
		using FileStream inputStream = File.OpenRead(path);
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "");
	}

	private static IEnumerable<string> Graphics()
	{
		return League.Tables.Select(League.FileName).Concat(League.Packages).Concat(new string[3] { "DAT\\stage\\0400_00_octlogo.tex", "DAT\\stage\\venues.txt", "DAT\\stage\\u3cc-venue.txt" });
	}

	private static IEnumerable<string> Owned(string name)
	{
		return (from x in (from x in Entries(name)
				select x[1]).Concat(Graphics())
			select Path.Combine("mods", x)).Concat(new string[1] { "arena.sha256" });
	}

	private static byte[] Render(string game, string name, string rel, Bitmap badge)
	{
		string text = League.ID(name);
		if (rel == "DAT\\stage\\venues.txt")
		{
			return Encoding.ASCII.GetBytes((text == "60") ? "60 ufc 6 1 60 STRIKEFORCE\n" : "69 ufc 2 1 69 WEC\n");
		}
		if (rel == "DAT\\stage\\u3cc-venue.txt")
		{
			return Encoding.ASCII.GetBytes("U3CC1/" + text + "\n");
		}
		byte[] array = File.ReadAllBytes(Path.Combine(game, "assets", rel));
		if (rel == "DAT\\stage\\0400_00_octlogo.tex")
		{
			return League.Logo(array, badge);
		}
		if (League.Packages.Contains(rel))
		{
			foreach (League.LogoEntry item in League.GraphicsList.Where((League.LogoEntry x) => x.File == rel))
			{
				item.Stamp(array, badge);
			}
			return array;
		}
		int changes;
		return League.Replace(array, name, out changes);
	}

	private static void Write(string dir, string rel, byte[] bytes)
	{
		string path = Binary.Target(dir, rel);
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		File.WriteAllBytes(path, bytes);
	}

	private static void Check(string dir, string name)
	{
		string path = Transactions.SafePath(dir, Path.Combine(dir, "arena.sha256"));
		Binary.Require(File.Exists(path), "Missing " + name + " library. Import or repair it in Arena library.");
		string[] array = File.ReadAllLines(path);
		string[][] array2 = Entries(name).ToArray();
		string[] array3 = array2.Select((string[] x) => x[1]).Concat(Graphics()).ToArray();
		HashSet<string> hashSet = new HashSet<string>(array3.Select((string x) => Binary.Target(dir, x)), StringComparer.OrdinalIgnoreCase);
		Stack<string> stack = new Stack<string>();
		stack.Push(Transactions.SafePath(dir, Path.Combine(dir, "mods")));
		while (stack.Count > 0)
		{
			string path2 = stack.Pop();
			string[] directories = Directory.GetDirectories(path2);
			foreach (string path3 in directories)
			{
				stack.Push(Transactions.SafePath(dir, path3));
			}
			string[] files = Directory.GetFiles(path2);
			foreach (string text in files)
			{
				Binary.Require(hashSet.Contains(text), "Unexpected override in standalone profile: " + Path.GetFileName(text) + ". Repair " + name + " in Arena library.");
			}
		}
		Binary.Require(array.Length == array3.Length && array2.Length > 0, "Incomplete arena manifest. Repair " + name + ".");
		for (int k = 0; k < array3.Length; k++)
		{
			string path4 = Transactions.SafePath(dir, Binary.Target(dir, array3[k]));
			Binary.Require(File.Exists(path4) && Hash(path4) == ((k < array2.Length) ? array2[k][3] : array[k]), "Missing or changed " + array3[k] + ". Repair " + name + " in Arena library.");
		}
		Binary.Require(League.Current(dir) == name && File.ReadAllText(Binary.Target(dir, "DAT\\stage\\u3cc-venue.txt")).Trim() == "U3CC1/" + League.ID(name), "Incorrect venue route. Repair " + name + ".");
		Bitmap val = League.Badge(dir, name);
		try
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void Verify(string game, string name)
	{
		Check(Folder(game, name), name);
	}

	private static void Clean(string dir, string name, bool partial)
	{
		if (!Directory.Exists(dir))
		{
			return;
		}
		string[] array = Owned(name).ToArray();
		string text = Path.Combine(dir, "arena.sha256");
		string[] array2 = (File.Exists(text) ? File.ReadAllLines(text) : new string[0]);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = Transactions.SafePath(dir, Path.Combine(dir, array[i]));
			if (File.Exists(text2) && (partial || text2 == text || (i < array2.Length && Hash(text2) == array2[i])))
			{
				File.Delete(text2);
			}
		}
		foreach (string item in from x in array.Select((string x) => Path.GetDirectoryName(Path.Combine(dir, x))).Distinct()
			orderby x.Length descending
			select x)
		{
			string text3 = item;
			while (text3.Length >= dir.Length)
			{
				if (Directory.Exists(text3) && !Directory.EnumerateFileSystemEntries(text3).Any())
				{
					Directory.Delete(text3);
				}
				text3 = Path.GetDirectoryName(text3);
			}
		}
	}

	private static string Retire(string dir, string name)
	{
		if (!Directory.Exists(dir))
		{
			return null;
		}
		string path = Transactions.SafePath(dir, Path.Combine(dir, "arena.sha256"));
		Binary.Require(File.Exists(path), "Unrecognised folder. Preserve it under another name first: " + dir);
		string text = dir + ".previous-" + Guid.NewGuid().ToString("N");
		Directory.Move(dir, text);
		return text;
	}

	internal static string Remove(string game, string name)
	{
		Transactions.GameClosed();
		if (Active(game) == name)
		{
			Select(game, "Current mods");
		}
		string text = Retire(Folder(game, name), name);
		if (text == null)
		{
			return null;
		}
		Clean(text, name, partial: false);
		if (!Directory.Exists(text))
		{
			return null;
		}
		return text;
	}

	internal static string Import(string game, string name, string zip, Action<string> report)
	{
		Transactions.GameClosed();
		string text = Folder(game, name);
		string stage = text + ".build-" + Guid.NewGuid().ToString("N");
		Directory.CreateDirectory(stage);
		string[][] array = Entries(name).ToArray();
		try
		{
			using (ZipArchive zipArchive = ((zip == null) ? null : ZipFile.OpenRead(zip)))
			{
				int num = 0;
				string[][] array2 = array;
				foreach (string[] array3 in array2)
				{
					string text2 = array3[1];
					string text3 = Binary.Target(stage, text2);
					Directory.CreateDirectory(Path.GetDirectoryName(text3));
					report("Importing " + name + "    /    " + ++num + " of " + array.Length);
					if (zipArchive == null)
					{
						string text4 = Binary.Target(game, text2);
						Binary.Require(File.Exists(text4) && new FileInfo(text4).Length == long.Parse(array3[2]), "Missing or incompatible " + text2 + ". Choose the Dream 1.3.0 ZIP instead.");
						File.Copy(text4, text3);
					}
					else
					{
						ZipArchiveEntry entry = zipArchive.GetEntry("mods/" + text2.Replace('\\', '/'));
						Binary.Require(entry != null && entry.Length == long.Parse(array3[2]), "Wrong archive or missing " + text2 + ". Choose the original Ultimate Dream Battle 1.3.0 ZIP.");
						using Stream stream = entry.Open();
						using FileStream fileStream = new FileStream(text3, FileMode.CreateNew);
						byte[] array4 = new byte[81920];
						int num2;
						while ((num2 = stream.Read(array4, 0, array4.Length)) > 0)
						{
							Binary.Require(fileStream.Length + num2 <= entry.Length, "Invalid archive length.");
							fileStream.Write(array4, 0, num2);
						}
					}
					Binary.Require(Hash(text3) == array3[3], "Incompatible " + text2 + ". Import from an unmodified Dream 1.3.0 source.");
				}
			}
			report("Building fight cards, broadcast artwork and mat...");
			Write(stage, "DAT\\stage\\venues.txt", Render(game, name, "DAT\\stage\\venues.txt", null));
			Bitmap val = League.Badge(stage, name);
			try
			{
				foreach (string item in Graphics())
				{
					Write(stage, item, Render(game, name, item, val));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			File.WriteAllLines(Path.Combine(stage, "arena.sha256"), array.Select((string[] x) => x[3]).Concat(from rel in Graphics()
				select Hash(Binary.Target(stage, rel))));
			report("Checking standalone venue...");
			Check(stage, name);
			Transactions.GameClosed();
			string text5 = Retire(text, name);
			try
			{
				Directory.Move(stage, text);
			}
			catch
			{
				if (text5 != null && !Directory.Exists(text))
				{
					Directory.Move(text5, text);
				}
				throw;
			}
			if (text5 != null)
			{
				Clean(text5, name, partial: false);
				if (Directory.Exists(text5))
				{
					return text5;
				}
			}
			return null;
		}
		finally
		{
			if (Directory.Exists(stage))
			{
				Clean(stage, name, partial: true);
			}
		}
	}
}
