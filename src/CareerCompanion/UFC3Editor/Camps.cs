using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

public class Camps
{
	public const string TextPath = "DAT\\ytx\\EN\\system.ytx";

	public const string Updated = "No upgrades available. Learned moves at level 3 are already at MAX LEVEL.";

	public string[] Names = new string[6];

	public List<int>[] Options = (from i in Enumerable.Range(0, 512)
		select new List<int>()).ToArray();

	public static byte[] Message(byte[] input)
	{
		Encoding bigEndianUnicode = Encoding.BigEndianUnicode;
		string @string = bigEndianUnicode.GetString(input);
		if (@string.Contains("No upgrades available. Learned moves at level 3 are already at MAX LEVEL."))
		{
			return input;
		}
		int num = @string.IndexOf("You must learn a new move at this camp before you can come here to level up.", StringComparison.Ordinal);
		Binary.Require(num >= 0 && @string.LastIndexOf("You must learn a new move at this camp before you can come here to level up.", StringComparison.Ordinal) == num && "No upgrades available. Learned moves at level 3 are already at MAX LEVEL.".Length <= "You must learn a new move at this camp before you can come here to level up.".Length, "Unrecognized English camp message. No changes made.");
		byte[] array = (byte[])input.Clone();
		bigEndianUnicode.GetBytes("No upgrades available. Learned moves at level 3 are already at MAX LEVEL.".PadRight("You must learn a new move at this camp before you can come here to level up.".Length, '\0')).CopyTo(array, num * 2);
		return array;
	}

	public Camps(string root)
	{
		byte[] array = File.ReadAllBytes(Binary.Asset(root, "DAT\\careermode\\career_camp.bin"));
		Binary.Require(array.Length >= 1360 && Binary.Name(array, 144, 8) == "Move_Tab" && Binary.U32(array, 156) == 6 && Binary.U32(array, 152) == 1200, "Unsupported camp table.");
		Dictionary<uint, string> dictionary = MoveCatalog.Names(root, "generic");
		for (int j = 0; j < 6; j++)
		{
			Names[j] = dictionary[Binary.U32(array, 16 + j * 20)];
			for (int k = 0; k < 100; k++)
			{
				int num = Binary.U16(array, 160 + j * 200 + 2 * k);
				if (num != 65535)
				{
					Binary.Require(num < 512, "Invalid camp technique.");
					Options[num].Add(j);
				}
			}
		}
	}

	public Dictionary<int, int> Assign(byte[] save, IEnumerable<int> ids)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] counts = new int[6];
		foreach (int item in from i in ids
			orderby (save[1880 + i] == byte.MaxValue) ? 1 : 0, Options[i].Count, i
			select i)
		{
			List<int> list = Options[item];
			if (list.Count != 0)
			{
				int num = save[1880 + item];
				int num3 = (dictionary[item] = (list.Contains(num) ? num : list.OrderBy((int x) => counts[x]).First()));
				counts[num3]++;
			}
		}
		return dictionary;
	}

	public int Train(Dictionary<int, int> levels, Dictionary<int, int> assigned)
	{
		int num = 0;
		foreach (IGrouping<int, KeyValuePair<int, int>> item in from x in assigned
			group x by x.Value)
		{
			if (!item.Any((KeyValuePair<int, int> x) => levels[x.Key] < 3))
			{
				levels[item.First().Key] = 2;
				num++;
			}
		}
		return num;
	}

	public void Apply(byte[] data, Dictionary<int, int> assigned)
	{
		foreach (KeyValuePair<int, int> item in assigned)
		{
			Binary.Require(Options[item.Key].Contains(item.Value) && data[1368 + item.Key] >= 1 && data[1368 + item.Key] <= 3, "Invalid camp assignment.");
			data[1880 + item.Key] = (byte)item.Value;
		}
		Binary.SignCaf(data);
	}
}
