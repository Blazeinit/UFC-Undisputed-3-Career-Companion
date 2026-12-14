using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

public class Fighter
{
	internal CareerRecord Record;

	internal byte[] RawBank;

	internal string GameFolder;

	internal int FaceId = -1;

	public string PathName;

	public string ListPath;

	public string Name;

	public string PhotoFile;

	public byte[] Caf;

	public byte[] List;

	public int Slot;

	public bool Career;

	public bool Pending;

	internal string ProfileLabel
	{
		get
		{
			if (Record != null)
			{
				return "Roster " + Record.Bank.ToString("000") + " / Slot " + Slot.ToString("000");
			}
			return Directory.GetParent(PathName).Name;
		}
	}

	internal string SelectionKey => PathName + ((Record == null) ? "" : ("|" + Slot + "|" + Record.Id));

	internal Fighter Reopen()
	{
		if (Record == null)
		{
			return Open(PathName);
		}
		CareerRecord careerRecord = CareerRecord.Read(ListPath, File.ReadAllBytes(ListPath)).Single((CareerRecord x) => x.Index == Record.Index && x.Id == Record.Id && x.Name == Name);
		Fighter fighter = careerRecord.Project(File.ReadAllBytes(PathName), GameFolder);
		fighter.FaceId = FaceId;
		return fighter;
	}

	internal Dictionary<string, byte[]> Expected()
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		dictionary.Add(PathName, RawBank ?? Caf);
		dictionary.Add(ListPath, List);
		return dictionary;
	}

	internal Dictionary<string, byte[]> Output(Dictionary<string, byte[]> change)
	{
		if (Record != null)
		{
			return Record.Pack(RawBank, change[PathName]);
		}
		return change;
	}

	public static Fighter Open(string path)
	{
		Fighter fighter = new Fighter();
		fighter.PathName = path;
		fighter.Caf = File.ReadAllBytes(path);
		Binary.VerifyCaf(fighter.Caf);
		fighter.Name = Binary.Name(fighter.Caf, 179200, 50) + " " + Binary.Name(fighter.Caf, 179250, 25);
		fighter.Career = (Binary.U16(fighter.Caf, 130) & 1) != 0;
		fighter.ListPath = Path.Combine(Directory.GetParent(Directory.GetParent(path).FullName).FullName, "UFC2012_SYSTEM_DATA", "CAFLIST.DAT");
		fighter.List = File.ReadAllBytes(fighter.ListPath);
		Binary.VerifyList(fighter.List);
		List<int> list = new List<int>();
		for (int i = 0; i < 40; i++)
		{
			int num = 112 + i * 8864;
			if (Binary.U32(fighter.List, num + 4) == Binary.U32(fighter.Caf, 179188) && Binary.Name(fighter.List, num + 16, 50) == Binary.Name(fighter.Caf, 179200, 50) && Binary.Name(fighter.List, num + 66, 25) == Binary.Name(fighter.Caf, 179250, 25))
			{
				list.Add(i);
			}
		}
		Binary.Require(list.Count == 1, "Cannot uniquely match this fighter to CAFLIST.");
		fighter.Slot = list[0];
		fighter.Pending = (path.IndexOf("\\Xenia Canary\\content\\", StringComparison.OrdinalIgnoreCase) >= 0 || path.IndexOf("\\.ufc3mons-", StringComparison.OrdinalIgnoreCase) >= 0) && fighter.Career && fighter.Caf.Skip(172).Take(147284).All((byte v) => v == 0) && Binary.Slice(fighter.Caf, 179344, 22).All((byte v) => v == 1) && Binary.Slice(fighter.List, 272 + fighter.Slot * 8864, 22).All((byte v) => v == 1);
		if (fighter.Pending)
		{
			fighter.Career = false;
			return fighter;
		}
		Binary.Require(Binary.Slice(fighter.Caf, 172, 22).SequenceEqual(Binary.Slice(fighter.Caf, 179344, 22)) && Binary.Slice(fighter.Caf, 172, 22).SequenceEqual(Binary.Slice(fighter.List, 272 + fighter.Slot * 8864, 22)), "Fighter rating copies disagree. Load and save the fighter in-game first.");
		return fighter;
	}

	public Dictionary<string, byte[]> Edit(int[] stats, int actions, Dictionary<int, int> levels, Dictionary<int, Move> moves, bool importing = false)
	{
		Binary.Require(!Pending, "Finish career setup in-game and save first.");
		Binary.Require(stats.Length == 22 && stats.All((int x) => x >= 0 && x <= 255), "Ratings must be between 0 and 255.");
		Binary.Require(actions >= 0 && actions <= 100, "Actions must be between 0 and 100.");
		byte[] array = (byte[])Caf.Clone();
		byte[] array2 = ((Record == null) ? ((byte[])List.Clone()) : new byte[354672]);
		for (int i = 0; i < 22; i++)
		{
			array[172 + i] = (array[179344 + i] = (array2[272 + Slot * 8864 + i] = (byte)stats[i]));
		}
		if (Career)
		{
			array[119273] = (byte)actions;
		}
		if (importing)
		{
			Binary.Require(Career && levels.Count > 0, "Choose a career fighter and a nonempty move list.");
		}
		foreach (KeyValuePair<int, int> level in levels)
		{
			Binary.Require(moves.ContainsKey(level.Key) && level.Key >= 0 && level.Key < 512 && level.Value >= 1 && level.Value <= 3 && (importing || (Caf[1368 + level.Key] >= 1 && Caf[1368 + level.Key] <= 3)), "Invalid technique or level.");
		}
		foreach (int key in moves.Keys)
		{
			if (!levels.TryGetValue(key, out var value))
			{
				if (!importing || Caf[1368 + key] < 1 || Caf[1368 + key] > 3)
				{
					continue;
				}
				value = 255;
			}
			if (importing && value == 255)
			{
				array[1880 + key] = byte.MaxValue;
			}
			if (value != Caf[1368 + key])
			{
				Binary.Require(Caf[1368 + key] == Caf[178660 + key], "Career and equipped technique levels differ. Reload the fighter in-game.");
				array[1368 + key] = (array[178660 + key] = (byte)value);
				Binary.Put16(array, 296 + 2 * key, (value != 255) ? Math.Max(100 * value, moves[key].XP[value - 1]) : 0);
			}
		}
		Binary.SignCaf(array);
		Binary.SignList(array2);
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		dictionary.Add(PathName, array);
		dictionary.Add(ListPath, array2);
		return dictionary;
	}

	public override string ToString()
	{
		return Name + "  /  " + ProfileLabel;
	}
}
