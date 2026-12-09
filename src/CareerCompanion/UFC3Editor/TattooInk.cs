using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace UFC3Editor;

internal static class TattooInk
{
	private static int L(int rgb)
	{
		return (((rgb >> 16) & 0xFF) * 3 + ((rgb >> 8) & 0xFF) * 6 + (rgb & 0xFF)) / 10;
	}

	private static int Pack(int rgb)
	{
		return ((rgb >> 8) & 0xF800) | ((rgb >> 5) & 0x7E0) | ((rgb >> 3) & 0x1F);
	}

	private static int RGB(int v)
	{
		return ((v >> 11) * 255 / 31 << 16) | (((v >> 5) & 0x3F) * 255 / 63 << 8) | ((v & 0x1F) * 255 / 31);
	}

	private static int Mix(int a, int b, int t)
	{
		int num = 0;
		for (int i = 0; i < 24; i += 8)
		{
			num |= (((a >> i) & 0xFF) * (255 - t) + ((b >> i) & 0xFF) * t + 127) / 255 << i;
		}
		return num;
	}

	internal static byte[] Body(byte[] save, Bitmap donor, bool sleeves)
	{
		Rectangle rectangle = new Rectangle(0, 520, 2048, 1528);
		return Transfer(save, donor, rectangle, rectangle, 83, 88, sleeves ? 1 : 2);
	}

	internal static byte[] Transfer(byte[] save, Bitmap donor, Rectangle src, Rectangle dst, int cutoff, int strength, int mode = 0)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		Shorts.Verify(save);
		Rectangle rectangle = new Rectangle(0, 0, 2048, 2048);
		Binary.Require(Shorts.SkinOK(save, 64) && ((Image)donor).Width == 2048 && ((Image)donor).Height == 2048 && rectangle.Contains(src) && rectangle.Contains(dst) && src.Width >= 12 && src.Height >= 12 && dst.Width >= 12 && dst.Height >= 12 && cutoff >= 20 && cutoff <= 160 && strength >= 1 && strength <= 100, "Draw a rectangle on each image first.");
		int width = dst.Width;
		int height = dst.Height;
		byte[] array = new byte[width * height];
		Bitmap val = new Bitmap(width, height);
		try
		{
			Graphics val2 = Graphics.FromImage((Image)(object)val);
			try
			{
				val2.InterpolationMode = (InterpolationMode)7;
				val2.DrawImage((Image)(object)donor, new Rectangle(0, 0, width, height), src, (GraphicsUnit)2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			BitmapData val3 = val.LockBits(new Rectangle(0, 0, width, height), (ImageLockMode)1, (PixelFormat)2498570);
			int[] array2 = new int[width * height];
			Marshal.Copy(val3.Scan0, array2, 0, array2.Length);
			val.UnlockBits(val3);
			for (int i = 0; i < array.Length; i++)
			{
				int num = array2[i];
				int num2 = cutoff - L(num);
				if (num2 <= 0 || ((num >> 24) & 0xFF) <= 200)
				{
					continue;
				}
				int num3 = Math.Min(255, num2 * 7) * strength / 100;
				if (mode != 0)
				{
					int num4 = i % width;
					int num5 = i / width + dst.Y;
					int num6 = Math.Min(num4, 2047 - num4);
					int num7 = Math.Min(Math.Min(num6 - 12, 375 - num6), Math.Min(num5 - 598, 1245 - num5));
					if (mode == 2)
					{
						int val4 = Math.Min(Math.Min(num6 - 400, Math.Abs(num4 - 1024) + num5 - 844), Math.Min(num5 - 774, 1238 - num5));
						int val5 = Math.Min(num6 - 22, Math.Min(num5 - 1296, 2012 - num5));
						num7 = Math.Max(num7, Math.Max(val4, val5));
					}
					int num8 = ((num >> 16) & 0xFF) - (num & 0xFF);
					num3 = num3 * Math.Max(0, Math.Min(44, num7)) / 44 * Math.Max(0, Math.Min(24, 42 - num8)) / 24;
				}
				array[i] = (byte)num3;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		byte[] array3 = (byte[])save.Clone();
		int num9 = 192;
		int[] array4 = new int[4];
		int[] array5 = new int[16];
		bool flag = false;
		for (int j = 0; j < 4; j++)
		{
			int num10 = 2048 >> j;
			int num11 = 1 << j;
			for (int k = (dst.Top / num11) & -4; k * num11 < dst.Bottom; k += 4)
			{
				for (int l = (dst.Left / num11) & -4; l * num11 < dst.Right; l += 4)
				{
					int num12 = num9 + (k * num10 + l * 4) + 8;
					array4[0] = RGB(BitConverter.ToUInt16(save, num12));
					array4[1] = RGB(BitConverter.ToUInt16(save, num12 + 2));
					array4[2] = Mix(array4[0], array4[1], 85);
					array4[3] = Mix(array4[0], array4[1], 170);
					uint num13 = BitConverter.ToUInt32(save, num12 + 4);
					bool flag2 = false;
					int rgb = 16777215;
					int rgb2 = 0;
					for (int m = 0; m < 16; m++)
					{
						int num14 = (l + m % 4) * num11 - dst.Left;
						int num15 = (k + m / 4) * num11 - dst.Top;
						int num16 = 0;
						for (int n = Math.Max(0, num15); n < Math.Min(num15 + num11, height); n++)
						{
							for (int num17 = Math.Max(0, num14); num17 < Math.Min(num14 + num11, width); num17++)
							{
								num16 += array[n * width + num17];
							}
						}
						num16 = (num16 + num11 * num11 / 2) / (num11 * num11);
						flag2 = flag2 || num16 > 0;
						int num18 = (array5[m] = Mix(array4[num13 & 3], 1317149, num16));
						num13 >>= 2;
						if (L(num18) < L(rgb))
						{
							rgb = num18;
						}
						if (L(num18) > L(rgb2))
						{
							rgb2 = num18;
						}
					}
					if (!flag2)
					{
						continue;
					}
					flag = true;
					int num19 = Pack(rgb2);
					int num20 = Pack(rgb);
					array3[num12] = (byte)num19;
					array3[num12 + 1] = (byte)(num19 >> 8);
					array3[num12 + 2] = (byte)num20;
					array3[num12 + 3] = (byte)(num20 >> 8);
					array4[0] = RGB(num19);
					array4[1] = RGB(num20);
					array4[2] = Mix(array4[0], array4[1], 85);
					array4[3] = Mix(array4[0], array4[1], 170);
					uint num21 = 0u;
					for (int num22 = 0; num22 < 16; num22++)
					{
						int num23 = 0;
						int num24 = int.MaxValue;
						for (int num25 = 0; num25 < 4; num25++)
						{
							int num26 = 0;
							for (int num27 = 0; num27 < 24; num27 += 8)
							{
								int num28 = ((array5[num22] >> num27) & 0xFF) - ((array4[num25] >> num27) & 0xFF);
								num26 += num28 * num28;
							}
							if (num26 < num24)
							{
								num24 = num26;
								num23 = num25;
							}
						}
						num21 |= (uint)(num23 << 2 * num22);
					}
					for (int num29 = 0; num29 < 4; num29++)
					{
						array3[num12 + 4 + num29] = (byte)(num21 >> 8 * num29);
					}
				}
			}
			num9 += num10 * num10;
		}
		Binary.Require(num9 == 5570752 && flag, "No dark ink found. Select a tattoo or raise the threshold.");
		Binary.SignTexture(array3);
		Shorts.Verify(array3);
		return array3;
	}
}
