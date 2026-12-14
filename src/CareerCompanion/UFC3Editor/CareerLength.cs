using System;
using System.IO;

namespace UFC3Editor;

public static class CareerLength
{
	public const string Asset = "DAT\\careermode\\career_param.bin";

	public static readonly int[] Presets = new int[12]
	{
		48, 52, 56, 60, 64, 72, 80, 88, 96, 120,
		144, 192
	};

	public static int Count(byte[] b)
	{
		if (b == null || b.Length != 4032 || Binary.U32(b, 0) != 9999 || Binary.U32(b, 20) != 4)
		{
			return 0;
		}
		uint num = Binary.U32(b, 16);
		if (num > 48 || Array.IndexOf(Presets, (int)(num * 4)) < 0)
		{
			return 0;
		}
		return (int)(num * 4);
	}

	public static byte[] Change(byte[] b, int fights)
	{
		Binary.Require(Count(b) > 0 && Array.IndexOf(Presets, fights) >= 0, "Unsupported career schedule.");
		byte[] array = (byte[])b.Clone();
		Binary.Put32(array, 16, fights / 4);
		return array;
	}

	public static void CheckSaves(string root, int fights)
	{
		CheckProfile(root, fights);
		if (!Binary.Reborn(root)) return;
		string data = GameEdition.RebornFolder(root);
		string other = GameEdition.IsMons(root) ? Path.GetDirectoryName(data) : data;
		if (other != null && (GameEdition.Kind(other) == GameKind.Reborn || GameEdition.Kind(other) == GameKind.Mons)
			&& string.Equals(Path.GetFullPath(GameEdition.RebornFolder(other)),Path.GetFullPath(data),StringComparison.OrdinalIgnoreCase))
			CheckProfile(other, fights);
	}

	private static void CheckProfile(string root, int fights)
	{
		string path = Binary.Saves(root);
		if (!Directory.Exists(path))
		{
			return;
		}
		string[] files = Directory.GetFiles(path, "CAFPRM.DAT", SearchOption.AllDirectories);
		foreach (string text in files)
		{
			if (text.IndexOf("backup", StringComparison.OrdinalIgnoreCase) < 0)
			{
				byte[] array = File.ReadAllBytes(text);
				Binary.VerifyCaf(array);
				if (((uint)Binary.U16(array, 130) & (true ? 1u : 0u)) != 0)
				{
					Binary.Require(array[119277] < fights / 4, "This schedule is too short for " + Directory.GetParent(text).Name + " in year " + (1 + array[119277]) + ". Keep the longer schedule.");
				}
			}
		}
	}
}
