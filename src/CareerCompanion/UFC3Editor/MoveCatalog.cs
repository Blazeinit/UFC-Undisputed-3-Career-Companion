using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UFC3Editor;

public static class MoveCatalog
{
	public static Dictionary<uint, string> Names(string root, string file)
	{
		byte[] array = File.ReadAllBytes(Binary.Asset(root, "DAT\\ytx\\EN\\" + file + ".ytx"));
		int num = -1;
		for (int i = 0; i < Math.Min(array.Length - 4, 256); i++)
		{
			if (Encoding.ASCII.GetString(array, i, 4) == "POF0")
			{
				num = i + 8;
				break;
			}
		}
		Binary.Require(num >= 0, "Unsupported move-name table.");
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		int num2 = (int)Binary.U32(array, num);
		Binary.Require(num2 > 0 && num2 < 100, "Invalid move-name sections.");
		for (int j = 0; j < num2; j++)
		{
			int num3 = num + 8 + j * 12;
			int num4 = (int)Binary.U32(array, num3 + 4);
			int num5 = (int)Binary.U32(array, num3 + 8);
			Binary.Require(num4 >= 0 && num4 < 100000, "Invalid name count.");
			for (int k = 0; k < num4; k++)
			{
				int num6 = num + num5 + k * 8;
				uint key = Binary.U32(array, num6);
				int num7 = num + (int)Binary.U32(array, num6 + 4);
				int l;
				for (l = num7; l + 1 < array.Length && (array[l] != 0 || array[l + 1] != 0); l += 2)
				{
				}
				dictionary[key] = Encoding.BigEndianUnicode.GetString(array, num7, l - num7).Replace("<#Act_Left>", "Left").Replace("<#Act_Right>", "Right")
					.Replace("<#POS_CHANGE_L>", " (Left)")
					.Replace("<#POS_CHANGE_R>", " (Right)");
			}
		}
		return dictionary;
	}

	public static Dictionary<int, Move> Load(string root)
	{
		Dictionary<uint, string> dictionary = Names(root, "caf");
		byte[] array = File.ReadAllBytes(Binary.Asset(root, "DAT\\static_x.mpc"));
		int num = (int)Binary.U32(array, 12);
		int num2 = -1;
		Binary.Require(num > 0 && num < array.Length, "Invalid move archive.");
		for (int i = 0; i < num - 36; i++)
		{
			if (Encoding.ASCII.GetString(array, i, 11) == "careermove\0")
			{
				num2 = i;
				break;
			}
		}
		Binary.Require(num2 >= 0, "Career move table not found.");
		int num3 = num + (int)Binary.U32(array, num2 + 32);
		Binary.Require(Encoding.ASCII.GetString(array, num3, 4) == "Move", "Unsupported move table.");
		int num4 = (int)Binary.U32(array, num3 + 12);
		Binary.Require(num4 > 0 && num4 <= 512, "Invalid move count.");
		Dictionary<int, Move> dictionary2 = new Dictionary<int, Move>();
		for (int j = 0; j < num4; j++)
		{
			int num5 = num3 + 16 + j * 44;
			int num6 = Binary.U16(array, num5);
			if (!dictionary.TryGetValue(Binary.U32(array, num5 + 8), out var value))
			{
				value = "Technique " + num6;
			}
			dictionary2[num6] = new Move
			{
				Id = num6,
				Name = value,
				XP = new int[3]
				{
					Binary.U16(array, num5 + 26),
					Binary.U16(array, num5 + 28),
					Binary.U16(array, num5 + 30)
				}
			};
		}
		return dictionary2;
	}
}
