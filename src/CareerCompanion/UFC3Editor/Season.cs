using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

internal class Season
{
	internal const int H = 119868;

	internal int ko;

	internal int wins;

	internal int n;

	internal int w;

	internal int l;

	internal int draw;

	internal int year;

	internal int actions;

	internal int[] ratings;

	internal string key;

	internal string recent = "";

	internal string effects = "";

	internal bool changed;

	internal bool aged;

	internal int[] methods = new int[60];

	internal static string WinFile(string settings, byte[] c, int p)
	{
		return Path.ChangeExtension(settings, Binary.Hex(Binary.Slice(c, p, 28)) + ".win.txt");
	}

	internal static int WinMethod(string settings, byte[] c, int p)
	{
		int result = c[p + 9];
		if (settings == null || c[p + 8] != 1)
		{
			return result;
		}
		try
		{
			string path = WinFile(settings, c, p);
			if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out var result2) && (result2 == 7 || result2 == 1 || result2 == 2 || result2 == 5 || result2 == 4))
			{
				return Finish093.Preference(result2);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return result;
	}

	internal Season(byte[] c, bool[] rules, int start, HashSet<string> used, string settings = null)
	{
		n = c[121550];
		year = c[119277];
		actions = c[119273];
		Binary.Require(n <= 60 && (n == 0 || Binary.U16(c, 121548) == 1000) && actions <= 100, "Unrecognized career data. No effects available.");
		ratings = ((IEnumerable<byte>)Binary.Slice(c, 172, 22)).Select((Func<byte, int>)((byte x) => x)).ToArray();
		key = Binary.Hex(Binary.Slice(c, 119868, n * 28));
		List<string> list = new List<string>();
		for (int i = 0; i < n; i++)
		{
			int num = 119868 + i * 28;
			int num2 = c[num + 8];
			int num3 = (methods[i] = WinMethod(settings, c, num));
			Binary.Require((Binary.U16(c, num) == 1000 || Binary.U16(c, num + 2) == 1000) && num2 >= 1 && num2 <= 3, "Unknown fight result. No effects available.");
			bool flag = num3 == 1;
			ko = ((num2 == 2 && (flag || (rules[1] && num3 == 2))) ? (ko + 1) : 0);
			wins = ((num2 == 1) ? (wins + 1) : 0);
			switch (num2)
			{
			case 1:
				w++;
				break;
			case 2:
				l++;
				break;
			default:
				draw++;
				break;
			}
			if (i >= n - 3)
			{
				list.Add(num2 switch
				{
					2 => "L", 
					1 => "W", 
					_ => "D", 
				} + " / " + Finish093.Name(num3));
			}
		}
		recent = string.Join("    ", list);
		if (!rules[0])
		{
			effects = "Realism is off. Your existing career rules stay in place.";
			return;
		}
		if (n == 0)
		{
			effects = "Save a completed fight to see its effects.";
			return;
		}
		if (rules[4] && ko >= 5)
		{
			effects = "Retirement due. Choose Retire in Career.\nThe editor leaves that decision to you.";
			return;
		}
		if (rules[4] && ko == 4)
		{
			effects = "Retirement warning • one more qualifying loss\n";
		}
		if (used.Contains(key))
		{
			effects += "Already applied for this result.";
			return;
		}
		if (rules[2] && ko >= 2)
		{
			ratings[1] -= 2;
			ratings[3] -= 2;
		}
		if (rules[3] && ko >= 3)
		{
			actions = Math.Min(1, actions);
		}
		if (rules[5] && start + year >= 35 && !used.Contains("year" + year))
		{
			ratings[0]--;
			ratings[1]--;
			aged = true;
		}
		if (rules[6] && wins > 0 && wins % 3 == 0)
		{
			actions = Math.Min(100, actions + 1);
		}
		int[] array = new int[3] { 0, 1, 3 };
		foreach (int num4 in array)
		{
			ratings[num4] = Math.Max(0, ratings[num4]);
			if (ratings[num4] != c[172 + num4])
			{
				changed = true;
				object obj = effects;
				effects = string.Concat(obj, num4 switch
				{
					1 => "Speed", 
					0 => "Footwork", 
					_ => "Cardio", 
				}, "   ", c[172 + num4], " → ", ratings[num4], "\n");
			}
		}
		if (actions != c[119273])
		{
			changed = true;
			object obj2 = effects;
			effects = string.Concat(obj2, "Training actions   ", c[119273], " → ", actions);
		}
		if (!changed)
		{
			effects += "No changes due for this result.";
		}
	}
}
