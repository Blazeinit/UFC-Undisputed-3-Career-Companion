using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

internal class SocialStore
{
	internal List<Buzz> posts = new List<Buzz>();

	internal HashSet<string> hearts = new HashSet<string>();

	internal string file;

	private string original;

	internal SocialStore(string path)
	{
		file = path;
		original = (File.Exists(file) ? File.ReadAllText(file) : "");
		string[] array = original.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			string[] x = text.TrimEnd(new char[1] { '\r' }).Split(new char[1] { '|' });
			if (x[0] == "L" && x.Length == 2)
			{
				hearts.Add(x[1]);
				continue;
			}
			if (x[0] == "A" && x.Length == 4)
			{
				Buzz buzz = posts.LastOrDefault((Buzz z) => z.id == x[1]);
				if (buzz != null)
				{
					buzz.savedUser = Unpack(x[2]);
					buzz.savedLine = Unpack(x[3]);
				}
				continue;
			}
			Binary.Require((x.Length == 7 || x.Length == 10) && x[0] == "P", "Unrecognized feed data. Your posts were preserved.");
			posts.Add(new Buzz
			{
				parent = ((x.Length == 10) ? Unpack(x[7]) : ""),
				target = ((x.Length == 10) ? Unpack(x[8]) : ""),
				opponent = ((x.Length == 10) ? Unpack(x[9]) : ""),
				mine = true,
				id = x[1],
				anchor = x[2],
				tag = x[3],
				likes = int.Parse(x[4]),
				gain = int.Parse(x[5]),
				body = Encoding.UTF8.GetString(Convert.FromBase64String(x[6]))
			});
		}
	}

	private static string Unpack(string v)
	{
		return Encoding.UTF8.GetString(Convert.FromBase64String(v));
	}

	private static string Pack(string v)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(v ?? ""));
	}

	internal void Save()
	{
		IEnumerable<string> values = posts.Select((Buzz p) => string.Join("|", "P", p.id, p.anchor, p.tag, p.likes.ToString(), p.gain.ToString(), Pack(p.body), Pack(p.parent), Pack(p.target), Pack(p.opponent))).Concat(from p in posts
			where p.savedLine != ""
			select "A|" + p.id + "|" + Pack(p.savedUser) + "|" + Pack(p.savedLine)).Concat(hearts.Select((string id) => "L|" + id));
		string contents = string.Join("\n", values);
		Directory.CreateDirectory(Path.GetDirectoryName(file));
		using (new FileStream(file + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose))
		{
			Binary.Require((File.Exists(file) ? File.ReadAllText(file) : "") == original, "The feed changed in another window. Reopen the feed before posting.");
			string text = file + "." + Guid.NewGuid().ToString("N");
			File.WriteAllText(text, contents);
			if (File.Exists(file))
			{
				File.Replace(text, file, null);
			}
			else
			{
				File.Move(text, file);
			}
			original = contents;
		}
	}
}
