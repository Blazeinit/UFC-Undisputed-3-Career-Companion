using System;
using System.Drawing;
using System.Linq;

namespace UFC3Editor;

/// <summary>Tattoo engine tests on synthetic skins built from the layout templates.</summary>
internal static partial class UnitTests
{
	private const int SkinTone = 0xC89678;

	private const int Backdrop = 0x382418;

	private static int Packed(int rgb)
	{
		return (((rgb >> 16) & 0xFF) * 31 / 255 << 11) | (((rgb >> 8) & 0xFF) * 63 / 255 << 5) | ((rgb & 0xFF) * 31 / 255);
	}

	/// <summary>A 2048 DXT5 skin (DDS at offset 0) painted cell by cell from a template.</summary>
	private static byte[] SyntheticSkin(string[] template)
	{
		byte[] array = new byte[5570688];
		Array.Copy(new byte[4] { 68, 68, 83, 32 }, array, 4);
		BitConverter.GetBytes(124).CopyTo(array, 4);
		BitConverter.GetBytes(2048).CopyTo(array, 12);
		BitConverter.GetBytes(2048).CopyTo(array, 16);
		BitConverter.GetBytes(4).CopyTo(array, 28);
		Array.Copy(new byte[4] { 68, 88, 84, 53 }, 0, array, 84, 4);
		int num = 128;
		for (int i = 0; i < 4; i++)
		{
			int num2 = 2048 >> i;
			for (int j = 0; j < num2 / 4; j++)
			{
				for (int k = 0; k < num2 / 4; k++)
				{
					bool flag = template[(j * 4 << i) / 64][(k * 4 << i) / 64] == '#';
					Block(array, num + (j * (num2 / 4) + k) * 16, flag ? SkinTone : Backdrop, (byte)(flag ? 200 : 255));
				}
			}
			num += num2 * num2;
		}
		return array;
	}

	private static void Block(byte[] b, int p, int rgb, byte alpha)
	{
		b[p] = alpha;
		b[p + 1] = alpha;
		Array.Clear(b, p + 2, 6);
		int value = Packed(rgb);
		BitConverter.GetBytes((ushort)value).CopyTo(b, p + 8);
		BitConverter.GetBytes((ushort)value).CopyTo(b, p + 10);
		Array.Clear(b, p + 12, 4);
	}

	/// <summary>Paints a block-aligned rectangle on the top level of a DDS starting at <paramref name="offset"/>.</summary>
	private static void Paint(byte[] b, int offset, Rectangle r, int rgb)
	{
		for (int i = r.Top / 4; i < r.Bottom / 4; i++)
		{
			for (int j = r.Left / 4; j < r.Right / 4; j++)
			{
				int num = offset + 128 + (i * 512 + j) * 16;
				Block(b, num, rgb, b[num]);
			}
		}
	}

	/// <summary>A created-fighter texture file (CAFTEX.DAT layout) around a skin DDS, correctly signed.</summary>
	private static byte[] SyntheticSave(byte[] skin)
	{
		byte[] array = new byte[12534848];
		Array.Copy(skin, 0, array, 64, skin.Length);
		int[] array2 = new int[2] { 6963520, 7659968 };
		foreach (int num in array2)
		{
			Array.Copy(new byte[4] { 68, 68, 83, 32 }, 0, array, num, 4);
			BitConverter.GetBytes(124).CopyTo(array, num + 4);
			BitConverter.GetBytes(512).CopyTo(array, num + 12);
			BitConverter.GetBytes(1024).CopyTo(array, num + 16);
			BitConverter.GetBytes(4).CopyTo(array, num + 28);
			Array.Copy(new byte[4] { 68, 88, 84, 53 }, 0, array, num + 84, 4);
		}
		Binary.SignTexture(array);
		return array;
	}

	private static bool Darker(SkinMap before, SkinMap after, int x, int y)
	{
		return TattooInk.Luma(after.Rgb[y * 2048 + x]) * 10 < TattooInk.Luma(before.Rgb[y * 2048 + x]) * 6;
	}

	private static void Tattoos()
	{
		byte[] roster = SyntheticSkin(Template.Roster);
		byte[] save = SyntheticSave(SyntheticSkin(Template.Created));
		SkinMap target = SkinMap.Read(save, 64);
		Check(target.Created && target.Known && target.Background == TattooInk.Expand(Packed(Backdrop)), "Tattoo: created-fighter layout and background recognised");
		Paint(roster, 0, new Rectangle(1200, 1500, 96, 96), 0x282D37);
		// A full-width band on the left leg (clothing) and a warm dark patch on the torso (nipple-like).
		Paint(roster, 0, new Rectangle(0, 900, 384, 40), 0x101010);
		Paint(roster, 0, new Rectangle(900, 1000, 40, 40), 0x965A46);
		SkinMap source = SkinMap.Read(roster, 0);
		Check(!source.Created && source.Known, "Tattoo: roster layout recognised");
		double[] coverage = TattooInk.Coverage(source, TattooInk.DefaultSensitivity);
		Check(coverage[1] >= TattooInk.AutoSelectFor(TattooPart.RightArm) && coverage[0] == 0.0, "Tattoo: ink found on the right arm only");
		Check(coverage[3] == 0.0, "Tattoo: full-width leg band treated as clothing");
		Check(coverage[2] == 0.0, "Tattoo: warm marks (nipples, navel) are not ink");
		byte[] result = TattooInk.Apply(save, source, new TattooPart[1] { TattooPart.RightArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false);
		Shorts.Verify(result);
		Check(true, "Tattoo: result keeps a valid texture checksum");
		SkinMap after = SkinMap.Read(result, 64);
		Check(Darker(target, after, 1253, 1555), "Tattoo: ink lands at the matching place on the created fighter's arm");
		Rectangle box = TattooInk.Box(created: true, TattooPart.RightArm);
		box.Inflate(4, 4);
		bool flag = true;
		for (int i = 0; i < 2048 && flag; i++)
		{
			for (int j = 0; j < 2048; j++)
			{
				if (!box.Contains(j, i) && target.Rgb[i * 2048 + j] != after.Rgb[i * 2048 + j])
				{
					flag = false;
					break;
				}
			}
		}
		Check(flag, "Tattoo: nothing outside the chosen part changes");
		bool flag2 = true;
		for (int k = 64 + 128; k < 64 + 128 + 5570560; k += 16)
		{
			for (int l = 0; l < 8; l++)
			{
				if (save[k + l] != result[k + l])
				{
					flag2 = false;
				}
			}
		}
		Check(flag2, "Tattoo: alpha channel untouched on every mip level");
		Check(Binary.Same(Binary.Slice(save, 64 + 5570688, save.Length - 64 - 5570688), Binary.Slice(result, 64 + 5570688, result.Length - 64 - 5570688)), "Tattoo: shorts textures untouched");
		SkinMap skinMap = SkinMap.Read(TattooInk.Apply(save, source, new TattooPart[1] { TattooPart.RightArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: true), 64);
		Check(Darker(target, skinMap, 793, 1555) && !Darker(target, skinMap, 1253, 1555), "Tattoo: swap sides mirrors ink onto the other arm");
		Throws(delegate
		{
			TattooInk.Apply(save, source, new TattooPart[1] { TattooPart.LeftArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false);
		}, "Tattoo: a part without ink is refused");
		SkinMap skinMap2 = SkinMap.Read(TattooInk.Area(save, source, new Rectangle(1180, 1480, 140, 140), new Rectangle(700, 900, 140, 140), TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, mirror: false), 64);
		Check(Darker(target, skinMap2, 770, 970), "Tattoo: box copy places ink where the box is drawn");
		Random random = new Random(7);
		byte[] array = SyntheticSkin(Template.Roster);
		for (int m = 0; m < 2048; m += 64)
		{
			for (int n = 0; n < 2048; n += 64)
			{
				Paint(array, 0, new Rectangle(n, m, 64, 64), random.Next(0x1000000));
			}
		}
		SkinMap noise = SkinMap.Read(array, 0);
		Check(!noise.Known && TattooInk.Coverage(noise, 45) == null, "Tattoo: unrecognised layout refused for body parts");
		Throws(delegate
		{
			TattooInk.Apply(save, noise, new TattooPart[1] { TattooPart.Torso }, 45, 90, swap: false);
		}, "Tattoo: body-part copy from an unrecognised layout throws");
		byte[] inkedArm = SyntheticSkin(Template.Created);
		Paint(inkedArm, 0, new Rectangle(1100, 1400, 200, 200), 0x282D37);
		byte[] newFace = SyntheticSkin(Template.Created);
		Paint(newFace, 0, new Rectangle(800, 100, 400, 300), 0x5A3C28);
		byte[] newShorts = SyntheticSkin(Template.Created);
		Paint(newShorts, 0, new Rectangle(56, 740, 332, 36), 0x101010);
		Check(TattooInk.SameOutsideParts(target, SkinMap.Read(inkedArm, 0)), "Clean skin: ink on a tattoo area still matches");
		Check(!TattooInk.SameOutsideParts(target, SkinMap.Read(newFace, 0)), "Clean skin: a changed face does not match");
		Check(!TattooInk.SameOutsideParts(target, SkinMap.Read(newShorts, 0)), "Clean skin: a changed shorts line does not match");
		int[] array2 = new int[16];
		for (int num = 0; num < 16; num++)
		{
			array2[num] = TattooInk.Expand(Packed((num % 3 == 0) ? 0x203040 : 0xD0A080));
		}
		byte[] array3 = new byte[16];
		TattooInk.EncodeBlock(array2, array3, 8);
		int[] array4 = new int[4];
		TattooInk.Palette(BitConverter.ToUInt16(array3, 8), BitConverter.ToUInt16(array3, 10), array4);
		uint num2 = BitConverter.ToUInt32(array3, 12);
		bool flag3 = true;
		for (int num3 = 0; num3 < 16; num3++)
		{
			flag3 &= array4[num2 & 3] == array2[num3];
			num2 >>= 2;
		}
		Check(flag3, "Tattoo: DXT encoder reproduces a two-colour block exactly");
	}
}
