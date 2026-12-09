using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace UFC3Editor;

internal static class Art
{
	public static Bitmap Read(string root, int id)
	{
		bool flag = Binary.Reborn(root);
		if (!flag)
		{
			Bitmap val = EventImage(root, id);
			if (val != null)
			{
				return val;
			}
		}
		try
		{
			string text = Binary.Asset(root, "DAT\\menu\\Textures\\facepack\\fc" + id.ToString("D3") + ".dds");
			if (File.Exists(text) && new FileInfo(text).Length <= 2000000)
			{
				return Decode(File.ReadAllBytes(text));
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		if (!flag)
		{
			return null;
		}
		return EventImage(root, id);
	}

	private static Bitmap EventImage(string root, int id)
	{
		string[] array = (Binary.Reborn(root) ? new string[1] { "UFC Undisputed Reborn 1.1" } : new string[2] { "mods", "assets" });
		foreach (string path in array)
		{
			try
			{
				using BinaryReader binaryReader = new BinaryReader(File.OpenRead(Path.Combine(root, path, "DAT\\menu\\Textures\\eventinterface.mpc")));
				byte[] b = binaryReader.ReadBytes(16);
				int num = checked((int)Binary.U32(b, 0));
				if (num > 4000000)
				{
					continue;
				}
				binaryReader.BaseStream.Position = Binary.U32(b, 8);
				byte[] b2 = binaryReader.ReadBytes(num);
				int num2 = 0;
				int num3 = 1;
				string[] array2 = new string[3]
				{
					"root",
					id.ToString("D4"),
					"00.dds"
				};
				foreach (string text in array2)
				{
					int k;
					for (k = 0; k < num3 && Binary.Name(b2, 40 * (num2 + k) + 4, 32) != text; k++)
					{
					}
					if (k == num3)
					{
						break;
					}
					int num4 = 40 * (num2 + k);
					uint num5 = Binary.U32(b2, num4);
					int num6 = checked((int)Binary.U32(b2, num4 + 36));
					if (text == "00.dds" && num5 >> 24 == 255)
					{
						binaryReader.BaseStream.Position = Binary.U32(b, 12) + num6;
						Bitmap val = Decode(binaryReader.ReadBytes(Math.Min(2000000, (int)((num5 & 0xFFFFFF) * 32))));
						if (val != null)
						{
							return val;
						}
					}
					num2 = num6;
					num3 = (int)(num5 & 0xFFFF);
				}
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	internal static Bitmap Decode(byte[] b, bool skin = false, bool graphic = false)
	{
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected O, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		if (b.Length < 52)
		{
			return null;
		}
		bool flag = Binary.Name(b, 0, 4) == "DDS ";
		int num;
		int num2;
		if (flag)
		{
			if (b.Length < 128 || BitConverter.ToInt32(b, 4) != 124)
			{
				return null;
			}
			num = BitConverter.ToInt32(b, 16);
			num2 = BitConverter.ToInt32(b, 12);
			if (graphic && (num < 4 || num2 < 4 || num > 2048 || num2 > 2048 || num % 4 != 0 || num2 % 4 != 0))
			{
				return null;
			}
			if (!graphic && (!skin || num != 2048 || num2 != 2048) && (num != 1024 || num2 != 512) && (num != num2 || (num != 128 && num != 512)))
			{
				return null;
			}
			string text = Binary.Name(b, 84, 4);
			if (num == num2 && text == "DXT1" && b.Length >= 128 + num * num2 / 2)
			{
				return Portrait.Decode(b, 128, num);
			}
			if (text != "DXT5" || b.Length < 128 + num * num2)
			{
				return null;
			}
		}
		else
		{
			if (Binary.Name(b, 0, 4) != "360" || (Binary.U32(b, 32) & 0x3F) != 20)
			{
				return null;
			}
			int num3 = (int)Binary.U32(b, 36);
			num = (num3 & 0x1FFF) + 1;
			num2 = ((num3 >> 13) & 0x1FFF) + 1;
			if ((!graphic && (num != 512 || num2 != 512)) || num > 2048 || num2 > 2048 || b.Length < 52 + (long)((num + 127) / 128) * (long)((num2 + 127) / 128) * 16384)
			{
				return null;
			}
		}
		byte[] array = new byte[num * num2 * 4];
		int[] array2 = new int[8];
		int[,] array3 = new int[4, 3];
		bool flag2 = false;
		if (!flag)
		{
			for (int i = 52; i + 1 < b.Length; i += 2)
			{
				byte b2 = b[i];
				b[i] = b[i + 1];
				b[i + 1] = b2;
			}
		}
		for (int j = 0; j < num2 / 4; j++)
		{
			for (int k = 0; k < num / 4; k++)
			{
				int num4 = (k / 32 + j / 32 * ((num + 127) / 128)) * 2048 + (k % 8 + (j & 6) * 4) * 32 + (j & 8) * 128 + (j & 1) * 16;
				int num5 = (flag ? (128 + 16 * (j * (num / 4) + k)) : (52 + (num4 & -512) * 8 + (num4 & 0x1C0) * 4 + (num4 & 0x3F) + (j & 0x10) * 128 + (((j & 8) / 4 + k / 8) & 3) * 64));
				array2[0] = b[num5];
				array2[1] = b[num5 + 1];
				int num6 = ((array2[0] > array2[1]) ? 7 : 5);
				array2[6] = 0;
				array2[7] = 255;
				for (int l = 1; l < num6; l++)
				{
					array2[l + 1] = ((num6 - l) * array2[0] + l * array2[1]) / num6;
				}
				ulong num7 = BitConverter.ToUInt64(b, num5) >> 16;
				uint num8 = BitConverter.ToUInt32(b, num5 + 12);
				for (int m = 0; m < 2; m++)
				{
					int num9 = BitConverter.ToUInt16(b, num5 + 8 + 2 * m);
					array3[m, 0] = (num9 & 0x1F) * 255 / 31;
					array3[m, 1] = ((num9 >> 5) & 0x3F) * 255 / 63;
					array3[m, 2] = (num9 >> 11) * 255 / 31;
				}
				for (int n = 0; n < 3; n++)
				{
					array3[2, n] = (2 * array3[0, n] + array3[1, n]) / 3;
					array3[3, n] = (array3[0, n] + 2 * array3[1, n]) / 3;
				}
				for (int num10 = 0; num10 < 16; num10++)
				{
					int num11 = ((4 * j + num10 / 4) * num + 4 * k + num10 % 4) * 4;
					for (int num12 = 0; num12 < 3; num12++)
					{
						array[num11 + num12] = (byte)array3[(int)checked((nint)unchecked((long)(num8 & 3))), (int)checked((nint)num12)];
					}
					array[num11 + 3] = ((skin || (num == 1024 && num2 == 512)) ? byte.MaxValue : ((byte)array2[num7 & 7]));
					if (array[num11 + 3] > 64)
					{
						flag2 = true;
					}
					num7 >>= 3;
					num8 >>= 2;
				}
			}
		}
		if (!flag2)
		{
			return null;
		}
		Bitmap val = new Bitmap(num, num2, (PixelFormat)2498570);
		BitmapData val2 = val.LockBits(new Rectangle(0, 0, num, num2), (ImageLockMode)2, ((Image)val).PixelFormat);
		Marshal.Copy(array, 0, val2.Scan0, array.Length);
		val.UnlockBits(val2);
		return val;
	}
}
