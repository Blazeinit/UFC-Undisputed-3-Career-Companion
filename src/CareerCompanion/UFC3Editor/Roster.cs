using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace UFC3Editor;

public class Roster
{
	public Dictionary<int, string> NamesById = new Dictionary<int, string>();

	public Dictionary<int, HashSet<string>> Slots = new Dictionary<int, HashSet<string>>();

	public List<Donor> Fighters = new List<Donor>();

	internal static int Table(byte[] data, string name)
	{
		return Leaf(data, name);
	}

	private static int Leaf(byte[] data, string name)
	{
		int num = (int)Binary.U32(data, 12);
		for (int i = 36; i + 36 <= num; i += 40)
		{
			if (Binary.Name(data, i, 32) == name)
			{
				return checked(num + (int)Binary.U32(data, i + 32));
			}
		}
		throw new InvalidDataException("Missing game table " + name);
	}

	private static Dictionary<string, string> Decode(byte[] g, int pack, int e)
	{
		int num = checked(pack + (int)Binary.U32(g, e + 24));
		int num2 = (int)Binary.U32(g, e + 20);
		Binary.Require(num2 > 22 && num <= g.Length - num2 && Binary.Name(g, num, 4) == "YZLI", "Unsupported roster compression.");
		int num3 = BitConverter.ToInt32(g, num + 4);
		Binary.Require(num3 > 4 && num3 < 2000000, "Invalid roster table size.");
		byte[] array = new byte[num3];
		using (DeflateStream deflateStream = new DeflateStream(new MemoryStream(g, num + 18, num2 - 18), CompressionMode.Decompress))
		{
			int i;
			int num4;
			for (i = 0; i < num3; i += num4)
			{
				num4 = deflateStream.Read(array, i, num3 - i);
				if (num4 == 0)
				{
					break;
				}
			}
			Binary.Require(i >= 4 && deflateStream.ReadByte() == -1, "Invalid roster payload.");
			long num5 = Binary.U32(array, 0) * 24L + 4;
			Binary.Require(num5 == i || (num5 + 1 == i && array[i - 1] == 0), "Incomplete roster table.");
			num3 = (int)num5;
		}
		Binary.Require(Binary.U32(array, 0) * 24L + 4 == num3, "Invalid move entries.");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int j = 4; j < num3; j += 24)
		{
			dictionary[Encoding.ASCII.GetString(array, j, 6)] = Encoding.ASCII.GetString(array, j + 8, 8);
		}
		return dictionary;
	}

	public static Roster Load(string root, Dictionary<int, Move> moves)
	{
		Roster roster = new Roster();
		Dictionary<uint, string> dictionary = MoveCatalog.Names(root, "generic");
		// DLC fighters (ids 1300 and up, e.g. Jason Miller, Brian Stann) keep their names in dlc.ytx.
		try
		{
			foreach (KeyValuePair<uint, string> item in MoveCatalog.Names(root, "dlc"))
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary[item.Key] = item.Value;
				}
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
		{
		}
		byte[] s = File.ReadAllBytes(Binary.Asset(root, "DAT\\static_x.mpc"));
		byte[] array = File.ReadAllBytes(Binary.Asset(root, "DAT\\game_x.mpc"));
		int num = Leaf(array, "wtbp");
		int num2 = Leaf(s, "plpm");
		int num3 = Leaf(s, "tmlist");
		int cm = Leaf(s, "careermove");
		Dictionary<uint, int> dictionary2 = moves.Keys.ToDictionary((int i) => Binary.U32(s, cm + 16 + 44 * i + 4), (int i) => i);
		Dictionary<int, List<int>> dictionary3 = new Dictionary<int, List<int>>();
		foreach (int key in moves.Keys)
		{
			dictionary3[key] = new List<int>();
			roster.Slots[key] = new HashSet<string>();
		}
		for (int j = 0; j < Binary.U32(s, num3); j++)
		{
			int num4 = num3 + 4 + 24 * j;
			if (dictionary2.TryGetValue(Binary.U32(s, num4), out var value))
			{
				dictionary3[value].Add(num4);
				roster.Slots[value].Add(Binary.Name(s, num4 + 16, 6));
			}
		}
		Dictionary<int, int> dictionary4 = new Dictionary<int, int>();
		for (int l = 0; l < Binary.U32(array, num); l++)
		{
			int num5 = num + 16 + 32 * l;
			string text = Binary.Name(array, num5, 16);
			if (text.StartsWith("wazatbl") && int.TryParse(text.Substring(7), out var result))
			{
				dictionary4[result] = num5;
			}
		}
		for (int m = 0; m < Binary.U32(s, num2); m++)
		{
			int num6 = num2 + 16 + m * 276;
			int num7 = Binary.U16(s, num6);
			int num8 = (int)(Binary.U32(s, num6 + 180) >> 22);
			dictionary.TryGetValue(Binary.U32(s, num6 + 8), out var value2);
			dictionary.TryGetValue(Binary.U32(s, num6 + 16), out var value3);
			Donor donor = new Donor();
			donor.Id = num7;
			donor.Table = num8;
			donor.Name = (value2 + " " + value3).Trim();
			Donor donor2 = donor;
			if (donor2.Name.Length == 0 || donor2.Name.Contains("<#"))
			{
				continue;
			}
			roster.NamesById[num7] = donor2.Name;
			if (num7 == 0 || num7 >= 1200 || (num7 >= 700 && num7 < 1000) || num8 == 0 || num8 >= 800 || !dictionary4.ContainsKey(num8))
			{
				continue;
			}
			Dictionary<string, string> dictionary5;
			try
			{
				dictionary5 = Decode(array, num, dictionary4[num8]);
			}
			catch (InvalidDataException)
			{
				if (Binary.Reborn(root))
				{
					continue;
				}
				throw;
			}
			Dictionary<int, int> scores = new Dictionary<int, int>();
			foreach (KeyValuePair<int, List<int>> item in dictionary3)
			{
				List<int> list = new List<int>();
				int num9 = 0;
				foreach (int item2 in item.Value)
				{
					if (dictionary5.TryGetValue(Binary.Name(s, item2 + 16, 6), out var value4) && !value4.StartsWith("?"))
					{
						if (value4.Substring(0, 6) == Binary.Name(s, item2 + 8, 6) && value4[7] >= '0' && value4[7] <= '2')
						{
							list.Add(value4[7] - 48 + 1);
						}
						else
						{
							num9++;
						}
					}
				}
				if (list.Count != 0 && num9 <= 0)
				{
					scores[item.Key] = list.Count;
					donor2.Levels[item.Key] = (from x in list
						group x by x into x
						orderby x.Count() descending, x.Key
						select x).First().Key;
				}
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (int item3 in from k in scores.Keys
				orderby scores[k] descending, k
				select k)
			{
				if (hashSet.Overlaps(roster.Slots[item3]))
				{
					donor2.Levels.Remove(item3);
				}
				else
				{
					hashSet.UnionWith(roster.Slots[item3]);
				}
			}
			if (donor2.Levels.Count > 0)
			{
				roster.Fighters.Add(donor2);
			}
		}
		Binary.Require(roster.Fighters.Count > 0, "No compatible roster move tables found.");
		return roster;
	}

	public Dictionary<int, int> Merge(Dictionary<int, int> current, Donor d)
	{
		HashSet<string> taken = new HashSet<string>(d.Levels.Keys.SelectMany((int id) => Slots[id]));
		Dictionary<int, int> dictionary = current.Where((KeyValuePair<int, int> x) => !Slots[x.Key].Overlaps(taken)).ToDictionary((KeyValuePair<int, int> x) => x.Key, (KeyValuePair<int, int> x) => x.Value);
		foreach (KeyValuePair<int, int> level in d.Levels)
		{
			dictionary[level.Key] = (current.ContainsKey(level.Key) ? Math.Max(current[level.Key], level.Value) : level.Value);
		}
		return dictionary;
	}
}
