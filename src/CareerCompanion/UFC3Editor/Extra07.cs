using System;
using System.IO;

namespace UFC3Editor;

internal static class Extra07
{
	internal static ulong Hash(byte[] b, int p, int n)
	{
		ulong num = 1469598103934665603uL;
		for (int i = 0; i < n; i++)
		{
			num = (num ^ b[p + i]) * 1099511628211L;
		}
		return num;
	}

	internal static byte[] Read(string root, byte[] caf)
	{
		string text = Hash(caf, 2420, 115200).ToString("x16");
		string text2 = Path.Combine(root, "userdata", "career_extra", text + ".bin");
		try
		{
			if (File.Exists(text2) && new FileInfo(text2).Length < 4000000)
			{
				return File.ReadAllBytes(text2);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return null;
	}

	internal static int Resolve(byte[] c, int field, byte[] extra, int record = -1, int length = 28)
	{
		int num = Binary.U16(c, field);
		if (extra == null || extra.Length < 16 || Binary.Name(extra, 0, 4) != "CEX1")
		{
			return num;
		}
		long num2 = 8 + 418L * (long)Binary.U32(extra, 4);
		if (num2 > extra.Length - 8 || Binary.Name(extra, (int)num2, 4) != "IDX1")
		{
			return num;
		}
		int num3 = (int)num2 + 8;
		uint num4 = Binary.U32(extra, num3 - 4);
		if (num4 > (extra.Length - num3) / 24)
		{
			return num;
		}
		int num5 = ((record < 0) ? (field - (field - 119868) % 28) : record);
		for (int i = 0; i < num4; i++)
		{
			int num6 = num3 + 24 * i;
			if (Binary.U32(extra, num6) == field - 152 && Binary.U16(extra, num6 + 6) == num && Binary.U32(extra, num6 + 8) == num5 - 152 && Binary.U32(extra, num6 + 12) == length)
			{
				ulong num7 = ((ulong)Binary.U32(extra, num6 + 16) << 32) | Binary.U32(extra, num6 + 20);
				if (Hash(c, num5, length) == num7)
				{
					return Binary.U16(extra, num6 + 4);
				}
			}
		}
		return num;
	}
}
