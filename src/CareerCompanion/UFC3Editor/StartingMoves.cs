using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

/// <summary>
/// The moves a created fighter had before the Companion first changed them. The game has no fixed starting list
/// (three of the 24 starting moves depend on the fighting style chosen at creation), so they come from the
/// Companion's own backup made right before that first change.
/// </summary>
internal static class StartingMoves
{
	/// <summary>Experience (two bytes per move), career level, camp and equipped level: everything the game keeps per move.</summary>
	private static readonly (int at, int size)[] Tables = new (int, int)[4]
	{
		(296, 1024),
		(1368, 512),
		(1880, 512),
		(178660, 512)
	};

	internal sealed class Found
	{
		internal byte[] Save;

		internal DateTime Time;

		internal int Count;
	}

	/// <summary>The fighter's save from before the oldest backup that changed his moves, or null when there is none.</summary>
	internal static Found Find(string root, Fighter fighter)
	{
		string folder = Path.Combine(root, "UFC3-Editor-Backups");
		if (!Directory.Exists(folder) || fighter.Record != null)
		{
			return null;
		}
		foreach (Backups.Entry entry in (from x in Directory.GetDirectories(folder).Select(Backups.Describe)
			where x != null && !x.Manual && x.Action != null && x.Action.IndexOf("Moves", StringComparison.OrdinalIgnoreCase) >= 0
			orderby x.Time
			select x))
		{
			string[] lines = File.ReadAllLines(Path.Combine(entry.Folder, "backup.txt"));
			for (int i = 1; i < lines.Length; i++)
			{
				string path = Encoding.UTF8.GetString(Convert.FromBase64String(lines[i].Split('\t')[0]));
				if (!string.Equals(Path.GetFullPath(path), Path.GetFullPath(fighter.PathName), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				byte[] save = Transactions.ReadBackup(root, entry.Folder, i - 1);
				// Only the same fighter: a slot can hold someone else after a fighter is deleted and created again.
				if (save != null && save.Length == fighter.Caf.Length && Binary.U32(save, 179188) == Binary.U32(fighter.Caf, 179188) && Binary.Name(save, 179200, 75) == Binary.Name(fighter.Caf, 179200, 75))
				{
					return new Found
					{
						Save = save,
						Time = entry.Time,
						Count = Enumerable.Range(0, 512).Count((int k) => save[1368 + k] >= 1 && save[1368 + k] <= 3)
					};
				}
			}
		}
		return null;
	}

	/// <summary>The fighter's save with every move table taken from <paramref name="older"/>; nothing else changes.</summary>
	internal static Dictionary<string, byte[]> Apply(Fighter fighter, byte[] older)
	{
		Binary.Require(fighter.Career && !fighter.Pending && fighter.Record == null, "Choose a created career fighter.");
		byte[] save = (byte[])fighter.Caf.Clone();
		foreach (var (at, size) in Tables)
		{
			Array.Copy(older, at, save, at, size);
		}
		Binary.SignCaf(save);
		return new Dictionary<string, byte[]> { { fighter.PathName, save } };
	}
}
