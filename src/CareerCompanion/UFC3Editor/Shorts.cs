using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;

namespace UFC3Editor;

internal class Shorts
{
	internal const int SkinSize = 5570688;

	internal const int ColorAt = 6963520;

	internal const int NormalAt = 7659968;

	internal const int Length = 696448;

	internal const string Archive = "DAT\\caf\\cafdata_yz.mpc";

	internal static readonly string[] Parts = new string[10] { "al", "ar", "bo", "fa", "fl", "fr", "hl", "hr", "ll", "lr" };

	private static readonly int[] X = new int[10] { 512, 1024, 448, 0, 0, 1536, 0, 1536, 0, 1600 };

	private static readonly int[] Y = new int[10] { 1280, 1280, 704, 0, 1664, 1664, 1280, 1280, 704, 704 };

	private static readonly int[] W = new int[10] { 512, 512, 1152, 2048, 512, 512, 512, 512, 448, 448 };

	private static readonly int[] H = new int[10] { 768, 768, 576, 704, 384, 384, 384, 384, 576, 576 };

	internal string name;

	internal string path;

	internal int color;

	internal int normal;

	internal int id;

	internal static int SkinSlot(byte[] archive, int part, out int room)
	{
		int num = 0;
		int num2 = 1;
		int num3;
		int num4;
		string[] array;
		checked
		{
			num3 = (int)Binary.U32(archive, 8);
			num4 = (int)Binary.U32(archive, 12);
			Binary.Require(num4 == 198656 && Binary.U32(archive, 4) == 387149824 && num3 == 32, "Unsupported shared CAF archive.");
			array = new string[5]
			{
				"root",
				"texture",
				"to0",
				"00001",
				Parts[part] + "d.dds"
			};
		}
		foreach (string text in array)
		{
			int num5 = -1;
			for (int j = 0; j < num2; j++)
			{
				int num6 = checked(num3 + 40 * (num + j));
				Binary.Require(num6 >= 32 && num6 <= num4 - 40, "Invalid skin directory.");
				if (Binary.Name(archive, num6 + 4, 32) == text)
				{
					num5 = num6;
					break;
				}
			}
			Binary.Require(num5 >= 0, "Missing shared skin part " + text);
			uint num7 = Binary.U32(archive, num5);
			num = checked((int)Binary.U32(archive, num5 + 36));
			num2 = (int)(num7 & 0xFFFF);
			if (text.EndsWith(".dds"))
			{
				Binary.Require(num7 >> 24 == 255, "Invalid skin entry.");
				room = checked((int)(num7 & 0xFFFFFFu) * 32);
				Binary.Require(room >= 1024 && num <= 387149824 - room, "Invalid part capacity.");
				return num4 + num;
			}
		}
		throw new InvalidDataException();
	}

	internal static byte[] InflatePart(byte[] b, int p, int room, int part)
	{
		int num = 128 + W[part] * H[part] * 85 / 64;
		Binary.Require(Binary.Name(b, p, 4) == "YZLI" && Binary.Name(b, p + 8, 4) == Parts[part] + "d" && BitConverter.ToInt32(b, p + 4) == num && b[p + 16] == 120, "Unexpected CAF skin entry.");
		byte[] array = new byte[num];
		using DeflateStream deflateStream = new DeflateStream(new MemoryStream(b, p + 18, room - 18), CompressionMode.Decompress);
		int num2;
		for (int i = 0; i < num; i += num2)
		{
			num2 = deflateStream.Read(array, i, num - i);
			if (num2 == 0)
			{
				throw new InvalidDataException("Incomplete skin.");
			}
		}
		Binary.Require(deflateStream.ReadByte() == -1 && Binary.Name(array, 0, 4) == "DDS " && Binary.Name(array, 84, 4) == "DXT5" && BitConverter.ToInt32(array, 12) == H[part] && BitConverter.ToInt32(array, 16) == W[part] && BitConverter.ToInt32(array, 28) == 4, "Incompatible skin part.");
		return array;
	}

	private static byte[] DeflatePart(byte[] b)
	{
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteByte(120);
		memoryStream.WriteByte(156);
		using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
		{
			deflateStream.Write(b, 0, b.Length);
		}
		byte[] array = new byte[4];
		Binary.Put32(array, 0, (int)Adler(b));
		memoryStream.Write(array, 0, 4);
		return memoryStream.ToArray();
	}

	internal static void AtlasCopy(byte[] atlas, byte[] tile, int part, bool extract)
	{
		int num = 128;
		int num2 = 128;
		for (int i = 0; i < 4; i++)
		{
			int num3 = 2048 >> i;
			int num4 = W[part] >> i;
			int num5 = H[part] >> i;
			int num6 = X[part] >> i;
			int num7 = Y[part] >> i;
			for (int j = 0; j < num5; j += 4)
			{
				int num8 = num + (num7 + j) * num3 + num6 * 4;
				if (extract)
				{
					Buffer.BlockCopy(atlas, num8, tile, num2, num4 * 4);
				}
				else
				{
					Buffer.BlockCopy(tile, num2, atlas, num8, num4 * 4);
				}
				num2 += num4 * 4;
			}
			num += num3 * num3;
		}
		Binary.Require(num2 == tile.Length && num == 5570688, "Skin mip mismatch.");
	}

	private static int Shade(int c)
	{
		return (((c >> 16) & 0xFF) * 3 + ((c >> 8) & 0xFF) * 6 + (c & 0xFF)) / 10;
	}

	private static int MixSkin(int a, int b, double weight)
	{
		int num = 0;
		for (int i = 0; i <= 16; i += 8)
		{
			num |= (int)Math.Round(((a >> i) & 0xFF) * (1.0 - weight) + ((b >> i) & 0xFF) * weight) << i;
		}
		return num;
	}

	private static void Palette(byte[] src, int p, int[] pal)
	{
		for (int i = 0; i < 2; i++)
		{
			int num = BitConverter.ToUInt16(src, p + 2 * i);
			pal[i] = ((num >> 11) * 255 / 31 << 16) | (((num >> 5) & 0x3F) * 255 / 63 << 8) | ((num & 0x1F) * 255 / 31);
		}
		pal[2] = MixSkin(pal[0], pal[1], 1.0 / 3.0);
		pal[3] = MixSkin(pal[0], pal[1], 2.0 / 3.0);
	}

	private static double Smooth(double t)
	{
		t = Math.Max(0.0, Math.Min(1.0, t));
		return t * t * (3.0 - 2.0 * t);
	}

	internal static void BlendBody(byte[] skin, byte[] ink, int part)
	{
		int num = 136;
		int[] array = new int[4];
		int[] array2 = new int[4];
		int[] array3 = new int[16];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < H[part] >> i; j += 4)
			{
				int num2 = 0;
				while (num2 < W[part] >> i)
				{
					if (j + 4 << i > ((part < 2) ? 96 : ((part == 2) ? 120 : 32)))
					{
						Palette(skin, num, array);
						Palette(ink, num, array2);
						uint num3 = BitConverter.ToUInt32(skin, num + 4);
						uint num4 = BitConverter.ToUInt32(ink, num + 4);
						int num5 = 16777215;
						int num6 = 0;
						bool flag = false;
						for (int k = 0; k < 16; k++)
						{
							int num7 = array[num3 & 3];
							int num8 = array2[num4 & 3];
							num3 >>= 2;
							num4 >>= 2;
							double num9 = (j + k / 4 + 0.5) * (1 << i);
							double num10 = (num2 + k % 4 + 0.5) * (1 << i);
							double num11 = Math.Min(num10, W[part] - num10);
							double num12;
							if (part < 2)
							{
								num12 = Smooth((num9 - 96.0) / 114.0);
							}
							else if (part == 2)
							{
								double num13 = Math.Abs(num10 - 576.0);
								double num14 = 120.0 + 145.0 * Smooth((num13 - 110.0) / 140.0) * (1.0 - Smooth((num13 - 410.0) / 105.0));
								num12 = Smooth((num9 - num14) / 80.0) * Smooth((num11 - 42.0) / 54.0) * Smooth((550.0 - num9) / 64.0);
							}
							else
							{
								num12 = Smooth((num9 - 32.0) / 54.0) * Smooth((H[part] - num9 - 22.0) / 52.0) * Smooth((num11 - 18.0) / 42.0);
							}
							if (part >= 2)
							{
								num12 *= Smooth((Shade(num7) - 60) / 46.0) * Smooth((Shade(num8) - 9) / 15.0);
							}
							double weight = num12 * Smooth((126 - Shade(num8)) / 55.0) * Smooth((30 - ((num8 >> 16) - (num8 & 0xFF))) / 21.0);
							int num15 = (array3[k] = MixSkin(num7, num8, weight));
							flag = flag || num7 != num15;
							if (Shade(num15) < Shade(num5))
							{
								num5 = num15;
							}
							if (Shade(num15) > Shade(num6))
							{
								num6 = num15;
							}
						}
						if (flag)
						{
							for (int l = 0; l < 2; l++)
							{
								int num16 = ((l == 0) ? num6 : num5);
								int num17 = ((num16 >> 8) & 0xF800) | ((num16 >> 5) & 0x7E0) | ((num16 >> 3) & 0x1F);
								skin[num + 2 * l] = (byte)num17;
								skin[num + 2 * l + 1] = (byte)(num17 >> 8);
							}
							Palette(skin, num, array);
							uint num18 = 0u;
							for (int m = 0; m < 16; m++)
							{
								int num19 = 0;
								int num20 = int.MaxValue;
								for (int n = 0; n < 4; n++)
								{
									int num21 = 0;
									for (int num22 = 0; num22 < 24; num22 += 8)
									{
										int num23 = ((array3[m] >> num22) & 0xFF) - ((array[n] >> num22) & 0xFF);
										num21 += num23 * num23;
									}
									if (num21 < num20)
									{
										num20 = num21;
										num19 = n;
									}
								}
								num18 |= (uint)(num19 << 2 * m);
							}
							for (int num24 = 0; num24 < 4; num24++)
							{
								skin[num + 4 + num24] = (byte)(num18 >> 8 * num24);
							}
						}
					}
					num2 += 4;
					num += 16;
				}
			}
		}
	}

	/// <summary>
	/// Compresses a skin part and writes it into its slot (<paramref name="room"/> bytes at <paramref name="at"/>),
	/// keeping the slot's 16-byte entry header from <paramref name="stockSlot"/>. If it doesn't fit, alpha is
	/// simplified step by step until it does. Verified by decompressing it again.
	/// </summary>
	internal static void PutPart(byte[] archive, int at, int room, byte[] stockSlot, byte[] part, int index)
	{
		byte[] array = (byte[])part.Clone();
		byte[] array2 = DeflatePart(array);
		int num = 1;
		while (array2.Length > room - 16 && num <= 64)
		{
			for (int i = 128; i < array.Length; i += 16)
			{
				int num2 = (array[i] + array[i + 1]) / 2;
				array[i] = (array[i + 1] = (byte)(num2 / num * num));
				Array.Clear(array, i + 2, 6);
			}
			array2 = DeflatePart(array);
			num *= 2;
		}
		Binary.Require(array2.Length <= room - 16, "The " + Parts[index] + " skin part doesn't fit its slot. No files changed.");
		Buffer.BlockCopy(stockSlot, 0, archive, at, 16);
		Array.Clear(archive, at + 16, room - 16);
		Buffer.BlockCopy(array2, 0, archive, at + 16, array2.Length);
		Binary.Require(Binary.Same(array, InflatePart(archive, at, room, index)), "Shared skin verification failed.");
	}

	internal static byte[] SharedSkin(byte[] source, string original, byte[] donor, bool sleeves = false)
	{
		Binary.Require(source.Length == 387348480 && (donor == null || (donor.Length == 5570688 && SkinOK(donor, 0))), "Unsupported skin or archive.");
		byte[] array = (byte[])source.Clone();
		using FileStream fileStream = File.OpenRead(original);
		Binary.Require(fileStream.Length == source.Length, "Base archive size differs.");
		byte[] archive = Read(fileStream, 0, 198656);
		for (int i = 0; i < 10; i++)
		{
			int room;
			int num = SkinSlot(source, i, out room);
			Binary.Require(num == SkinSlot(archive, i, out var room2) && room == room2, "Shared skin layout changed.");
			byte[] array2 = Read(fileStream, num, room);
			byte[] array3 = InflatePart(array2, 0, room, i);
			if (donor == null || i == 3 || (sleeves && i >= 2))
			{
				Buffer.BlockCopy(array2, 0, array, num, room);
				continue;
			}
			byte[] array4 = (byte[])array3.Clone();
			AtlasCopy(donor, array4, i, extract: true);
			BlendBody(array3, array4, i);
			byte[] array5 = DeflatePart(array3);
			int num2 = 1;
			while (array5.Length > room - 16 && num2 <= 64)
			{
				for (int j = 128; j < array3.Length; j += 16)
				{
					int num3 = (array3[j] + array3[j + 1]) / 2;
					array3[j] = (array3[j + 1] = (byte)(num3 / num2 * num2));
					Array.Clear(array3, j + 2, 6);
				}
				array5 = DeflatePart(array3);
				num2 *= 2;
			}
			Binary.Require(array5.Length <= room - 16, "This skin cannot fit the " + Parts[i] + " slot. No files changed.");
			Buffer.BlockCopy(array2, 0, array, num, 16);
			Array.Clear(array, num + 16, room - 16);
			Buffer.BlockCopy(array5, 0, array, num + 16, array5.Length);
			Binary.Require(Binary.Same(array3, InflatePart(array, num, room, i)), "Shared skin verification failed.");
		}
		return array;
	}

	internal static byte[] ReplaceSkin(byte[] save, byte[] donor)
	{
		Verify(save);
		Binary.Require(SkinOK(save, 64) && donor != null && donor.Length == 5570688 && SkinOK(donor, 0), "Unsupported skin texture.");
		byte[] array = (byte[])save.Clone();
		Buffer.BlockCopy(donor, 128, array, 192, 5570560);
		Binary.SignTexture(array);
		Verify(array);
		return array;
	}

	internal static bool SkinOK(byte[] b, int p)
	{
		if (p >= 0 && p <= b.Length - 128 && Binary.Name(b, p, 4) == "DDS " && BitConverter.ToInt32(b, p + 4) == 124 && BitConverter.ToInt32(b, p + 12) == 2048 && BitConverter.ToInt32(b, p + 16) == 2048 && BitConverter.ToInt32(b, p + 28) == 4)
		{
			return Binary.Name(b, p + 84, 4) == "DXT5";
		}
		return false;
	}

	internal static List<Shorts> Skins(string root, Roster roster)
	{
		List<Shorts> list = new List<Shorts>();
		foreach (Donor item in roster.Fighters.OrderBy((Donor x) => x.Name))
		{
			string text = item.Id.ToString("D3");
			string text2 = Binary.Asset(root, Path.Combine("DAT", "chara", text, text + ".pac"));
			if (!File.Exists(text2))
			{
				continue;
			}
			try
			{
				using FileStream fileStream = File.OpenRead(text2);
				if (!Table(fileStream, 0, "tex").TryGetValue("all", out var value))
				{
					continue;
				}
				byte[] b = Read(fileStream, value, 16);
				int num = checked((int)Binary.U32(b, 0));
				if (num < 1 || num > 128)
				{
					continue;
				}
				byte[] array = Read(fileStream, value + 16, 32 * num);
				for (int i = 0; i < array.Length; i += 32)
				{
					if (!(Binary.Name(array, i, 16) != text + "_skin") && !(Binary.Name(array, i + 16, 4) != "dds") && Binary.U32(array, i + 20) == 5570688)
					{
						int num2 = checked(value + (int)Binary.U32(array, i + 24));
						if (num2 >= value + 16 + array.Length && num2 <= fileStream.Length - 5570688 && SkinOK(Read(fileStream, num2, 128), 0))
						{
							list.Add(new Shorts
							{
								id = item.Id,
								path = text2,
								color = num2,
								name = item.Name + "   /   #" + text
							});
						}
					}
				}
			}
			catch (IOException)
			{
			}
			catch (InvalidDataException)
			{
			}
			catch (OverflowException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return list;
	}

	internal byte[] Skin()
	{
		using FileStream file = File.OpenRead(path);
		byte[] array = Read(file, color, 5570688);
		Binary.Require(SkinOK(array, 0), "Skin layout changed.");
		return array;
	}

	public override string ToString()
	{
		return name;
	}

	private static byte[] Read(FileStream file, int pos, int size)
	{
		Binary.Require(pos >= 0 && size > 0 && pos + size <= file.Length, "Invalid equipment archive.");
		file.Position = pos;
		byte[] array = new byte[size];
		int num;
		for (int i = 0; i < size; i += num)
		{
			num = file.Read(array, i, size - i);
			if (num <= 0)
			{
				throw new EndOfStreamException();
			}
		}
		return array;
	}

	private static bool Valid(byte[] b, int p)
	{
		if (p >= 0 && p <= b.Length - 128 && Binary.Name(b, p, 4) == "DDS " && BitConverter.ToInt32(b, p + 4) == 124 && BitConverter.ToInt32(b, p + 12) == 512 && BitConverter.ToInt32(b, p + 16) == 1024 && BitConverter.ToInt32(b, p + 28) == 4)
		{
			return Binary.Name(b, p + 84, 4) == "DXT5";
		}
		return false;
	}

	private static Dictionary<string, int> Table(FileStream f, int off, string type)
	{
		int num = checked((int)Binary.U32(Read(f, off, 16), 0));
		Binary.Require(num > 0 && num <= 128, "Unknown PAC table.");
		byte[] array = Read(f, off + 16, 32 * num);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < array.Length; i += 32)
		{
			if (!(Binary.Name(array, i + 16, 4) != type))
			{
				int num2;
				int num3;
				checked
				{
					num2 = (int)Binary.U32(array, i + 20);
					num3 = off + (int)Binary.U32(array, i + 24);
				}
				if (num3 >= off + 16 + 32 * num && num2 <= f.Length - num3 && (!(type == "dds") || (num2 == 696448 && Valid(Read(f, num3, 128), 0))))
				{
					dictionary[Binary.Name(array, i, 16)] = num3;
				}
			}
		}
		return dictionary;
	}

	internal static List<Shorts> Catalog(string root, Roster roster)
	{
		List<Shorts> list = new List<Shorts>();
		foreach (Donor item in roster.Fighters.OrderBy((Donor x) => x.Name))
		{
			string text = item.Id.ToString("D3");
			string text2 = Binary.Asset(root, "DAT\\chara\\" + text + "\\" + text + ".pac");
			if (!File.Exists(text2))
			{
				continue;
			}
			try
			{
				using FileStream f = File.OpenRead(text2);
				if (!Table(f, 0, "tex").TryGetValue("all", out var value))
				{
					continue;
				}
				Dictionary<string, int> dictionary = Table(f, value, "dds");
				if (!dictionary.TryGetValue(text + "_trunks_n", out var value2))
				{
					continue;
				}
				string[] array = new string[2] { "", "2" };
				foreach (string text3 in array)
				{
					if (dictionary.TryGetValue(text + "_trunks_c" + text3, out var value3))
					{
						list.Add(new Shorts
						{
							path = text2,
							id = item.Id,
							color = value3,
							normal = value2,
							name = item.Name + "   /   #" + text + "   /   " + ((text3 == "") ? "Home" : "Alternate")
						});
					}
				}
			}
			catch (IOException)
			{
			}
			catch (InvalidDataException)
			{
			}
			catch (OverflowException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return list;
	}

	internal static void Verify(byte[] b)
	{
		Binary.Require(b.Length == 12534848 && Valid(b, 6963520) && Valid(b, 7659968), "Unsupported CAF texture file.");
		byte[] b2 = (byte[])b.Clone();
		Binary.SignTexture(b2);
		Binary.Require(Binary.Same(b, b2), "CAF texture checksum mismatch. Reload the save.");
	}

	internal byte[] Patch(byte[] source)
	{
		Verify(source);
		byte[] array = (byte[])source.Clone();
		using (FileStream file = File.OpenRead(path))
		{
			int[] array2 = new int[2] { 6963520, 7659968 };
			foreach (int num in array2)
			{
				byte[] array3 = Read(file, (num == 6963520) ? color : normal, 696448);
				Binary.Require(Valid(array3, 0), "Roster texture changed. Reopen the preview.");
				Array.Copy(array3, 128, array, num + 128, 696320);
			}
		}
		Binary.SignTexture(array);
		return array;
	}

	internal byte[] ReadColor()
	{
		using FileStream file = File.OpenRead(path);
		byte[] array = Read(file, color, 696448);
		Binary.Require(Valid(array, 0), "Source changed.");
		return array;
	}

	internal static string Style(Fighter f)
	{
		byte[] gear = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(f.PathName), "CAFGEAR.DAT"));
		Binary.Require(gear.Length == 165552, "Unknown equipment format.");
		using (SHA256 sHA = SHA256.Create())
		{
			byte[] second = new byte[16]
			{
				93, 51, 64, 86, 67, 224, 58, 231, 26, 93,
				139, 233, 145, 39, 64, 173
			};
			Binary.Require(Binary.Same(Binary.Slice(gear, 0, 32), Binary.Hash(sHA.ComputeHash(gear, 32, gear.Length - 32).Concat(second).ToArray())), "Gear checksum mismatch.");
		}
		int p = 168728;
		Binary.Require(Enumerable.Range(10, 10).Any((int i) => Binary.Same(Binary.Slice(f.Caf, p, 6600), Binary.Slice(gear, 68 + 6616 * i, 6600))), "Equipped shorts differ from the saved wardrobe.");
		int num = (int)((Binary.U32(f.Caf, p) >> 13) & 0x7FFF);
		Binary.Require(num <= 9001 && num % 1000 == 1, "Select a basic shorts cut in Customize and save before using shared styles.");
		return num.ToString("D5");
	}

	internal static uint Adler(byte[] data)
	{
		uint num = 1u;
		uint num2 = 0u;
		foreach (byte b in data)
		{
			num = (num + b) % 65521;
			num2 = (num2 + num) % 65521;
		}
		return (num2 << 16) | num;
	}

	internal static byte[] Unpack(byte[] b, int p, int length)
	{
		Binary.Require(length >= 22 && p >= 0 && p <= b.Length - length && Binary.Name(b, p, 4) == "YZLI" && BitConverter.ToInt32(b, p + 4) == 696448 && Binary.Name(b, p + 8, 4) == "trd" && b[p + 16] == 120, "Unsupported shorts compression.");
		byte[] array = new byte[696448];
		using DeflateStream deflateStream = new DeflateStream(new MemoryStream(b, p + 18, length - 18), CompressionMode.Decompress);
		int num;
		for (int i = 0; i < 696448; i += num)
		{
			num = deflateStream.Read(array, i, 696448 - i);
			Binary.Require(num > 0, "Incomplete style.");
		}
		Binary.Require(deflateStream.ReadByte() == -1 && Valid(array, 0), "Unexpected style layout.");
		return array;
	}

	internal static int Locate(byte[] b, string style, out int capacity)
	{
		int num = 0;
		int num2 = 1;
		checked
		{
			int num3 = (int)Binary.U32(b, 8);
			int num4 = (int)Binary.U32(b, 12);
			capacity = 0;
			string[] array = new string[5] { "root", "texture", "tt0", style, "trd.dds" };
			foreach (string text in array)
			{
				int num5 = -1;
				uint num7;
				unchecked
				{
					for (int j = 0; j < num2; j++)
					{
						int num6 = checked(num3 + 40 * (num + j));
						Binary.Require(num6 >= 0 && num6 <= num4 - 40, "Invalid style directory.");
						if (Binary.Name(b, num6 + 4, 32) == text)
						{
							num5 = num6;
							break;
						}
					}
					Binary.Require(num5 >= 0, "Missing shorts style " + text);
					num7 = Binary.U32(b, num5);
					num = checked((int)Binary.U32(b, num5 + 36));
					num2 = (int)(num7 & 0xFFFF);
				}
				if (text == "trd.dds")
				{
					Binary.Require(num7 >> 24 == 255, "Invalid style file.");
					capacity = (int)(num7 & 0xFFFFFFu) * 32;
					return num4 + num;
				}
			}
			throw new InvalidDataException();
		}
	}

	/// <summary>zlib-compresses a design (deflate with the zlib header and Adler-32), as the archive stores it.</summary>
	private static byte[] Pack(byte[] b)
	{
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteByte(120);
		memoryStream.WriteByte(156);
		using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
		{
			deflateStream.Write(b, 0, b.Length);
		}
		byte[] array = new byte[4];
		Binary.Put32(array, 0, (int)Adler(b));
		memoryStream.Write(array, 0, 4);
		return memoryStream.ToArray();
	}

	internal static byte[] ReplaceStyle(byte[] archive, string style, byte[] design)
	{
		int capacity;
		int num = Locate(archive, style, out capacity);
		byte[] array = Unpack(archive, num, capacity);
		Binary.Require(design.Length == 696448 && Valid(design, 0), "Wrong design size.");
		Array.Copy(design, 128, array, 128, 696320);
		byte[] array3 = Pack(array);
		// A busier design than the cut's own can compress past the slot. Simplify step by step until it fits:
		// first the alpha channel (flattened per block), then the lowest colour bits.
		for (int num2 = 1; array3.Length > capacity - 16 && num2 <= 64; num2 *= 2)
		{
			for (int i = 128; i < array.Length; i += 16)
			{
				int num3 = (array[i] + array[i + 1]) / 2;
				array[i] = (array[i + 1] = (byte)(num3 / num2 * num2));
				Array.Clear(array, i + 2, 6);
			}
			array3 = Pack(array);
		}
		for (int num4 = 1; array3.Length > capacity - 16 && num4 <= 3; num4++)
		{
			int num5 = ~((1 << num4) - 1) & 0xFFFF;
			int num6 = (num5 & 0x1F) | ((num5 & 0x1F) << 11) | (((num5 << 1) & 0x3F) << 5);
			for (int j = 128; j < array.Length; j += 16)
			{
				for (int k = 8; k < 12; k += 2)
				{
					int num7 = (array[j + k] | (array[j + k + 1] << 8)) & num6;
					array[j + k] = (byte)num7;
					array[j + k + 1] = (byte)(num7 >> 8);
				}
			}
			array3 = Pack(array);
		}
		Binary.Require(array3.Length <= capacity - 16, "Design too large for this cut. Try another design.");
		byte[] array4 = (byte[])archive.Clone();
		Array.Clear(array4, num + 16, capacity - 16);
		Array.Copy(array3, 0, array4, num + 16, array3.Length);
		Binary.Require(Binary.Same(array, Unpack(array4, num, capacity)), "Shorts verification failed.");
		return array4;
	}

	internal static byte[] FitHem(byte[] raw, int percent)
	{
		Binary.Require(raw != null && raw.Length == 696448 && Valid(raw, 0) && percent >= 55 && percent <= 100, "Invalid shorts fit.");
		if (percent == 100)
		{
			return raw;
		}
		byte[] array = (byte[])raw.Clone();
		int num = 128;
		for (int i = 0; i < 4; i++)
		{
			int num2 = 128 >> i;
			int num3 = 4096 >> i;
			int num4 = 16 >> i;
			int num5 = 8 >> i;
			int num6 = (num2 * percent + 50) / 100;
			int num7 = num6 - num4 - num5;
			for (int j = num4; j < num2; j++)
			{
				int num8 = ((j < num6 - num5) ? (num4 + (2 * (j - num4) + 1) * (num2 - num4 - num5) / (2 * num7)) : Math.Min(num2 - 1, num2 - num6 + j));
				Buffer.BlockCopy(raw, num + num8 * num3, array, num + j * num3, num3);
			}
			num += num2 * num3;
		}
		Binary.Require(num == 696448, "Unexpected mip layout.");
		return array;
	}

	internal static Bitmap Preview(byte[] data)
	{
		byte[] array = new byte[696448];
		Array.Copy(data, 6963520, array, 0, 696448);
		return Art.Decode(array);
	}
}
