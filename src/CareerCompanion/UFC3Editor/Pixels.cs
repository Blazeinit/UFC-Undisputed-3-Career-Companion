using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace UFC3Editor;

/// <summary>A BGRA picture in memory, with the DXT1/DXT5 conversions the fighter cards need.</summary>
internal sealed class Pixels
{
	internal readonly int Width;

	internal readonly int Height;

	/// <summary>Four bytes per pixel: blue, green, red, alpha.</summary>
	internal readonly byte[] Data;

	internal Pixels(int width, int height, byte[] data = null)
	{
		Width = width;
		Height = height;
		Data = data ?? new byte[width * height * 4];
		Binary.Require(Data.Length == width * height * 4, "Wrong picture size.");
	}

	internal static Pixels From(Image image, int size)
	{
		using Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.CompositingMode = CompositingMode.SourceCopy;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, 0, 0, size, size);
		}
		Pixels pixels = new Pixels(size, size);
		BitmapData data = bitmap.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		Marshal.Copy(data.Scan0, pixels.Data, 0, pixels.Data.Length);
		bitmap.UnlockBits(data);
		return pixels;
	}

	internal Bitmap ToBitmap()
	{
		Bitmap bitmap = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
		BitmapData data = bitmap.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
		Marshal.Copy(Data, 0, data.Scan0, Data.Length);
		bitmap.UnlockBits(data);
		return bitmap;
	}

	/// <summary>Bilinear colour at texture coordinates, which repeat outside 0 to 1.</summary>
	internal void Sample(double u, double v, double[] bgra)
	{
		double x = (u - Math.Floor(u)) * Width - 0.5;
		double y = (v - Math.Floor(v)) * Height - 0.5;
		int left = (int)Math.Floor(x);
		int top = (int)Math.Floor(y);
		double right = x - left;
		double bottom = y - top;
		Array.Clear(bgra, 0, 4);
		for (int j = 0; j < 2; j++)
		{
			for (int i = 0; i < 2; i++)
			{
				int at = ((top + j + Height) % Height * Width + (left + i + Width) % Width) * 4;
				double weight = ((i == 0) ? (1 - right) : right) * ((j == 0) ? (1 - bottom) : bottom);
				for (int k = 0; k < 4; k++)
				{
					bgra[k] += weight * Data[at + k];
				}
			}
		}
	}

	/// <summary>Largest mip of a DXT1 or DXT5 DDS file.</summary>
	internal static Pixels FromDds(byte[] file)
	{
		Binary.Require(file.Length > 128 && Binary.Name(file, 0, 4) == "DDS ", "Unknown texture format.");
		int height = BitConverter.ToInt32(file, 12);
		int width = BitConverter.ToInt32(file, 16);
		string format = Encoding.ASCII.GetString(file, 84, 4);
		Binary.Require((format == "DXT1" || format == "DXT5") && width > 0 && height > 0 && width <= 4096 && height <= 4096, "Unknown texture format.");
		bool alpha = format == "DXT5";
		int step = alpha ? 16 : 8;
		Binary.Require(file.Length >= 128 + (width + 3) / 4 * ((height + 3) / 4) * step, "Incomplete texture.");
		Pixels pixels = new Pixels(width, height);
		int at = 128;
		int[] alphas = new int[8];
		int[,] colours = new int[4, 4];
		for (int y = 0; y < height; y += 4)
		{
			for (int x = 0; x < width; x += 4)
			{
				ulong alphaBits = 0;
				if (alpha)
				{
					AlphaPalette(file[at], file[at + 1], alphas);
					alphaBits = BitConverter.ToUInt64(file, at) >> 16;
				}
				int colour = at + step - 8;
				int first = BitConverter.ToUInt16(file, colour);
				int second = BitConverter.ToUInt16(file, colour + 2);
				Expand(first, colours, 0);
				Expand(second, colours, 1);
				bool four = alpha || first > second;
				for (int k = 0; k < 3; k++)
				{
					colours[2, k] = four ? ((2 * colours[0, k] + colours[1, k]) / 3) : ((colours[0, k] + colours[1, k]) / 2);
					colours[3, k] = four ? ((colours[0, k] + 2 * colours[1, k]) / 3) : 0;
				}
				uint bits = BitConverter.ToUInt32(file, colour + 4);
				for (int i = 0; i < 16; i++)
				{
					int px = x + i % 4;
					int py = y + i / 4;
					if (px >= width || py >= height)
					{
						continue;
					}
					int index = (int)((bits >> (2 * i)) & 3);
					int to = (py * width + px) * 4;
					for (int k = 0; k < 3; k++)
					{
						pixels.Data[to + k] = (byte)colours[index, k];
					}
					pixels.Data[to + 3] = (byte)(alpha ? alphas[(int)((alphaBits >> (3 * i)) & 7)] : ((!four && index == 3) ? 0 : 255));
				}
				at += step;
			}
		}
		return pixels;
	}

	/// <summary>This picture as DXT5 blocks, without a header.</summary>
	internal byte[] ToDxt5()
	{
		Binary.Require(Width % 4 == 0 && Height % 4 == 0, "Wrong picture size.");
		byte[] blocks = new byte[Width * Height];
		for (int y = 0; y < Height; y += 4)
		{
			for (int x = 0; x < Width; x += 4)
			{
				Encode(x, y, blocks, (y / 4 * (Width / 4) + x / 4) * 16);
			}
		}
		return blocks;
	}

	private void Encode(int x, int y, byte[] blocks, int to)
	{
		double[][] colour = new double[16][];
		int[] alpha = new int[16];
		for (int i = 0; i < 16; i++)
		{
			int at = ((y + i / 4) * Width + x + i % 4) * 4;
			colour[i] = new double[3] { Data[at], Data[at + 1], Data[at + 2] };
			alpha[i] = Data[at + 3];
		}
		EncodeAlpha(alpha, blocks, to);
		// See-through pixels have no colour of their own, so they must not pull on the others.
		int[] used = Enumerable.Range(0, 16).Where((int i) => alpha[i] > 8).ToArray();
		if (used.Length == 0)
		{
			return;
		}
		EncodeColour(colour, used, blocks, to + 8);
	}

	private static void AlphaPalette(int high, int low, int[] palette)
	{
		palette[0] = high;
		palette[1] = low;
		bool eight = high > low;
		for (int i = 1; i < (eight ? 7 : 5); i++)
		{
			palette[i + 1] = eight ? (((7 - i) * high + i * low) / 7) : (((5 - i) * high + i * low) / 5);
		}
		if (!eight)
		{
			palette[6] = 0;
			palette[7] = 255;
		}
	}

	private static void EncodeAlpha(int[] alpha, byte[] blocks, int to)
	{
		int high = alpha.Max();
		int low = alpha.Min();
		blocks[to] = (byte)high;
		blocks[to + 1] = (byte)low;
		if (high == low)
		{
			return;
		}
		int[] palette = new int[8];
		AlphaPalette(high, low, palette);
		ulong bits = 0;
		for (int i = 0; i < 16; i++)
		{
			int best = 0;
			for (int j = 1; j < 8; j++)
			{
				if (Math.Abs(palette[j] - alpha[i]) < Math.Abs(palette[best] - alpha[i]))
				{
					best = j;
				}
			}
			bits |= (ulong)best << (3 * i);
		}
		for (int i = 0; i < 6; i++)
		{
			blocks[to + 2 + i] = (byte)(bits >> (8 * i));
		}
	}

	/// <summary>Finds the two end colours along the block's main colour direction, then refines them by least squares.</summary>
	private static void EncodeColour(double[][] colour, int[] used, byte[] blocks, int to)
	{
		double[] mean = new double[3];
		foreach (int i in used)
		{
			for (int k = 0; k < 3; k++)
			{
				mean[k] += colour[i][k] / used.Length;
			}
		}
		double[,] spread = new double[3, 3];
		foreach (int i in used)
		{
			for (int r = 0; r < 3; r++)
			{
				for (int c = 0; c < 3; c++)
				{
					spread[r, c] += (colour[i][r] - mean[r]) * (colour[i][c] - mean[c]);
				}
			}
		}
		double[] axis = new double[3] { 0.577, 0.577, 0.577 };
		for (int turn = 0; turn < 12; turn++)
		{
			double[] next = new double[3];
			for (int r = 0; r < 3; r++)
			{
				for (int c = 0; c < 3; c++)
				{
					next[r] += spread[r, c] * axis[c];
				}
			}
			double length = Math.Sqrt(next.Sum((double v) => v * v));
			if (length < 1E-06)
			{
				break;
			}
			axis = next.Select((double v) => v / length).ToArray();
		}
		double[] along = used.Select((int i) => Enumerable.Range(0, 3).Sum((int k) => (colour[i][k] - mean[k]) * axis[k])).ToArray();
		double[] first = Enumerable.Range(0, 3).Select((int k) => mean[k] + axis[k] * along.Max()).ToArray();
		double[] second = Enumerable.Range(0, 3).Select((int k) => mean[k] + axis[k] * along.Min()).ToArray();
		double bestError = double.MaxValue;
		int[,] palette = new int[4, 4];
		double[] share = new double[4] { 1, 0, 2 / 3.0, 1 / 3.0 };
		for (int turn = 0; turn < 4; turn++)
		{
			int a = Pack(first);
			int b = Pack(second);
			if (a < b)
			{
				(a, b) = (b, a);
			}
			Expand(a, palette, 0);
			Expand(b, palette, 1);
			for (int k = 0; k < 3; k++)
			{
				palette[2, k] = (2 * palette[0, k] + palette[1, k]) / 3;
				palette[3, k] = (palette[0, k] + 2 * palette[1, k]) / 3;
			}
			uint bits = 0;
			double error = 0;
			double aa = 0;
			double bb = 0;
			double ab = 0;
			double[] towardsA = new double[3];
			double[] towardsB = new double[3];
			foreach (int i in used)
			{
				int best = 0;
				double bestDistance = double.MaxValue;
				for (int j = 0; j < 4; j++)
				{
					double distance = 0;
					for (int k = 0; k < 3; k++)
					{
						distance += (palette[j, k] - colour[i][k]) * (palette[j, k] - colour[i][k]);
					}
					if (distance < bestDistance)
					{
						bestDistance = distance;
						best = j;
					}
				}
				bits |= (uint)best << (2 * i);
				error += bestDistance;
				double f = share[best];
				aa += f * f;
				bb += (1 - f) * (1 - f);
				ab += f * (1 - f);
				for (int k = 0; k < 3; k++)
				{
					towardsA[k] += f * colour[i][k];
					towardsB[k] += (1 - f) * colour[i][k];
				}
			}
			if (error < bestError)
			{
				bestError = error;
				BitConverter.GetBytes((ushort)a).CopyTo(blocks, to);
				BitConverter.GetBytes((ushort)b).CopyTo(blocks, to + 2);
				BitConverter.GetBytes(bits).CopyTo(blocks, to + 4);
			}
			double determinant = aa * bb - ab * ab;
			if (Math.Abs(determinant) < 1E-06)
			{
				break;
			}
			for (int k = 0; k < 3; k++)
			{
				first[k] = (towardsA[k] * bb - towardsB[k] * ab) / determinant;
				second[k] = (towardsB[k] * aa - towardsA[k] * ab) / determinant;
			}
		}
	}

	private static int Pack(double[] bgr)
	{
		int Channel(double value, int max) => Math.Max(0, Math.Min(max, (int)Math.Round(value * max / 255)));
		return (Channel(bgr[2], 31) << 11) | (Channel(bgr[1], 63) << 5) | Channel(bgr[0], 31);
	}

	private static void Expand(int colour, int[,] palette, int row)
	{
		palette[row, 0] = (colour & 0x1F) * 255 / 31;
		palette[row, 1] = ((colour >> 5) & 0x3F) * 255 / 63;
		palette[row, 2] = (colour >> 11) * 255 / 31;
	}
}
