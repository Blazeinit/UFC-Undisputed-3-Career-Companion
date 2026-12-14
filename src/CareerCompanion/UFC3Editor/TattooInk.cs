using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace UFC3Editor;

/// <summary>Body areas the tattoo tools understand. Members are named by the side of the texture they sit on; <see cref="TattooInk.Names"/> gives the fighter's own side, which is the opposite.</summary>
internal enum TattooPart
{
	LeftArm,
	RightArm,
	Torso,
	LeftLeg,
	RightLeg,
	LeftHand,
	RightHand
}

/// <summary>
/// The top level (2048 × 2048) of a DXT5 skin texture, decoded to RGB, plus what kind of skin it is.
/// Roster skins (in each fighter's .pac) and created-fighter saves (CAFTEX.DAT) share a texture format
/// but lay the body out differently, so the layout is detected rather than assumed.
/// </summary>
internal sealed class SkinMap
{
	internal const int Size = 2048;

	internal int[] Rgb;

	/// <summary>Colour of the empty space between body parts.</summary>
	internal int Background;

	/// <summary>True for the created-fighter (CAF) layout, false for the roster layout.</summary>
	internal bool Created;

	/// <summary>False when the skin matches neither layout (some legacy roster skins): only box copies work.</summary>
	internal bool Known;

	/// <summary>How well the skin matches its layout's template (0–1).</summary>
	internal double Match;

	/// <summary>Body pixels: everything except solid background and the background-coloured rim around it.</summary>
	internal bool[] Mask;

	internal bool Skin(int x, int y)
	{
		return Mask[y * Size + x];
	}

	/// <summary>
	/// Dark ink can be close to the background colour, so a single pixel's colour isn't enough: background
	/// is where a whole 9 × 9 neighbourhood is background-coloured, plus background-coloured pixels next to it.
	/// </summary>
	private void BuildMask()
	{
		int num = Size * Size;
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = (byte)(TattooInk.Near(Rgb[i], Background) ? 1 : 0);
		}
		int[] array2 = Integral(array);
		byte[] array3 = new byte[num];
		for (int j = 0; j < Size; j++)
		{
			for (int k = 0; k < Size; k++)
			{
				array3[j * Size + k] = (byte)((Sum(array2, k - 4, j - 4, k + 5, j + 5, out var count) * 10 >= count * 9) ? 1 : 0);
			}
		}
		int[] array4 = Integral(array3);
		Mask = new bool[num];
		for (int l = 0; l < Size; l++)
		{
			for (int m = 0; m < Size; m++)
			{
				int num2 = l * Size + m;
				Mask[num2] = array3[num2] == 0 && (array[num2] == 0 || Sum(array4, m - 6, l - 6, m + 7, l + 7, out var _) == 0);
			}
		}
	}

	private static int[] Integral(byte[] v)
	{
		int[] array = new int[(Size + 1) * (Size + 1)];
		for (int i = 0; i < Size; i++)
		{
			int num = 0;
			for (int j = 0; j < Size; j++)
			{
				num += v[i * Size + j];
				array[(i + 1) * (Size + 1) + j + 1] = array[i * (Size + 1) + j + 1] + num;
			}
		}
		return array;
	}

	private static int Sum(int[] t, int x0, int y0, int x1, int y1, out int count)
	{
		x0 = Math.Max(0, x0);
		y0 = Math.Max(0, y0);
		x1 = Math.Min(Size, x1);
		y1 = Math.Min(Size, y1);
		count = (x1 - x0) * (y1 - y0);
		return t[y1 * (Size + 1) + x1] - t[y0 * (Size + 1) + x1] - t[y1 * (Size + 1) + x0] + t[y0 * (Size + 1) + x0];
	}

	/// <summary>Reads the DDS whose header starts at <paramref name="offset"/>.</summary>
	internal static SkinMap Read(byte[] b, int offset)
	{
		Binary.Require(Shorts.SkinOK(b, offset) && b.Length >= offset + 128 + Size * Size, "Unsupported skin texture.");
		SkinMap skinMap = new SkinMap
		{
			Rgb = new int[Size * Size]
		};
		int[] array = new int[4];
		int num = offset + 128;
		for (int i = 0; i < Size / 4; i++)
		{
			for (int j = 0; j < Size / 4; j++)
			{
				int num2 = num + (i * (Size / 4) + j) * 16 + 8;
				TattooInk.Palette(BitConverter.ToUInt16(b, num2), BitConverter.ToUInt16(b, num2 + 2), array);
				uint num3 = BitConverter.ToUInt32(b, num2 + 4);
				for (int k = 0; k < 16; k++)
				{
					skinMap.Rgb[(i * 4 + k / 4) * Size + j * 4 + k % 4] = array[num3 & 3];
					num3 >>= 2;
				}
			}
		}
		// Hair or black trim can be a larger flat area than the background, so try the most common flat
		// colours and keep the one whose empty space best matches a known layout.
		skinMap.Background = TattooInk.BackgroundCandidates(skinMap.Rgb).OrderByDescending((int c) => TattooInk.QuickAgreement(skinMap.Rgb, c)).FirstOrDefault();
		skinMap.BuildMask();
		skinMap.Created = TattooInk.LooksCreated(skinMap, out skinMap.Match);
		skinMap.Known = skinMap.Match >= TattooInk.LayoutMatch;
		return skinMap;
	}

	internal Bitmap ToBitmap()
	{
		Bitmap val = new Bitmap(Size, Size, (PixelFormat)2498570);
		BitmapData val2 = val.LockBits(new Rectangle(0, 0, Size, Size), (ImageLockMode)2, val.PixelFormat);
		int[] array = new int[Rgb.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Rgb[i] | -16777216;
		}
		Marshal.Copy(array, 0, val2.Scan0, array.Length);
		val.UnlockBits(val2);
		return val;
	}
}

/// <summary>
/// Copies tattoo ink from one skin texture onto a created fighter's saved skin (CAFTEX.DAT).
///
/// Ink is found relative to the source's own skin tone (so dark-skinned donors work and soft shading
/// is ignored) and moved body part to body part between the two texture layouts. It is applied as a
/// per-channel darkening of the target skin, which keeps coloured ink coloured and follows the target's
/// skin tone. Only the DXT colour blocks that change are re-encoded, on all four mip levels; alpha
/// blocks and every untouched block stay byte-identical.
/// </summary>
internal static class TattooInk
{
	internal const int DefaultSensitivity = 45;

	internal const int DefaultStrength = 90;

	/// <summary>Ink shapes smaller than this many pixels are dropped as specks (hair, pores).</summary>
	private const int MinSpeck = 24;

	/// <summary>Only shapes at least this large count towards a part's ink coverage.</summary>
	private const int MinShape = 150;

	/// <summary>Coverage at which a part counts as inked and is ticked automatically.</summary>
	internal const double AutoSelect = 0.002;

	/// <summary>
	/// Per-part threshold for ticking a part automatically. Hands have dark creases between the fingers and
	/// the torso has nipples and the navel, so they need clearer evidence than arms and legs.
	/// </summary>
	internal static double AutoSelectFor(TattooPart part)
	{
		return part switch
		{
			TattooPart.LeftHand => 0.04,
			TattooPart.RightHand => 0.04,
			TattooPart.Torso => 0.005,
			_ => AutoSelect,
		};
	}

	private const int Size = SkinMap.Size;

	/// <summary>
	/// Where the skin DDS starts: 64 in a created fighter's CAFTEX.DAT (which is then checked and re-signed),
	/// 0 in a bare skin texture such as the career atlas built from the shared parts.
	/// </summary>
	private static int Offset(byte[] b)
	{
		if (b.Length == 12534848)
		{
			Shorts.Verify(b);
			Binary.Require(Shorts.SkinOK(b, 64), "Unsupported saved skin.");
			return 64;
		}
		Binary.Require(b.Length == 5570688 && Shorts.SkinOK(b, 0), "Unsupported skin texture.");
		return 0;
	}

	// Shown to the user, in TattooPart order. The texture is drawn as if facing the fighter, so the
// texture's left-hand panels are the fighter's right side (confirmed in game: ink on the texture's
// right arm shows on the fighter's left arm).
	internal static readonly string[] Names = new string[7] { "Right arm", "Left arm", "Torso", "Right leg", "Left leg", "Right hand", "Left hand" };

	// Measured from the game's own textures. Legs start below the dark band where the shorts meet the skin.
	private static readonly Rectangle[] RosterParts = new Rectangle[7]
	{
		new Rectangle(520, 1290, 492, 758),
		new Rectangle(1036, 1290, 492, 758),
		new Rectangle(383, 640, 1281, 624),
		new Rectangle(0, 615, 383, 665),
		new Rectangle(1664, 615, 384, 665),
		new Rectangle(0, 1288, 516, 392),
		new Rectangle(1532, 1288, 516, 392)
	};

	private static readonly Rectangle[] CreatedParts = new Rectangle[7]
	{
		new Rectangle(560, 1310, 410, 722),
		new Rectangle(1076, 1310, 412, 722),
		new Rectangle(487, 700, 1074, 564),
		new Rectangle(58, 780, 328, 497),
		new Rectangle(1660, 780, 330, 497),
		new Rectangle(24, 1313, 465, 341),
		new Rectangle(1559, 1313, 460, 341)
	};

	/// <summary>Ink in one body part of a skin, with the part's own clean-up rules.</summary>
	internal static Layer ExtractPart(SkinMap source, TattooPart part, int sensitivity)
	{
		return Extract(source, Box(source.Created, part), sensitivity, IsLeg(part) || part == TattooPart.Torso, 6, Holes(source.Created, part));
	}

	/// <summary>Areas inside a part's box that belong to something else: the ears sit inside the roster torso box.</summary>
	private static Rectangle[] Holes(bool created, TattooPart part)
	{
		if (created || part != TattooPart.Torso)
		{
			return null;
		}
		return new Rectangle[2]
		{
			new Rectangle(580, 570, 240, 300),
			new Rectangle(1228, 570, 240, 300)
		};
	}

	/// <summary>
	/// True when two created-fighter skins look the same everywhere outside the tattoo areas (face, hair,
	/// ears, feet, the shorts line). Small differences from the game re-compressing the texture are allowed.
	/// </summary>
	internal static bool SameOutsideParts(SkinMap a, SkinMap b)
	{
		Rectangle[] array = CreatedParts.Select(delegate(Rectangle r)
		{
			r.Inflate(8, 8);
			return r;
		}).ToArray();
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < Size; i += 4)
		{
			for (int j = 0; j < Size; j += 4)
			{
				if (Array.Exists(array, (Rectangle r) => r.Contains(j, i)))
				{
					continue;
				}
				int num4 = Math.Abs(Luma(a.Rgb[i * Size + j]) - Luma(b.Rgb[i * Size + j]));
				num += num4;
				num2++;
				if (num4 > 24)
				{
					num3++;
				}
			}
		}
		return num2 > 0 && (double)num / (double)num2 < 3.0 && num3 * 2000 < num2;
	}

	private static bool IsLeg(TattooPart part)
	{
		return part == TattooPart.LeftLeg || part == TattooPart.RightLeg;
	}

	internal static Rectangle Box(bool created, TattooPart part)
	{
		return (created ? CreatedParts : RosterParts)[(int)part];
	}

	/// <summary>The same part on the other side of the body (the torso is its own partner).</summary>
	internal static TattooPart Partner(TattooPart part)
	{
		return part switch
		{
			TattooPart.LeftArm => TattooPart.RightArm,
			TattooPart.RightArm => TattooPart.LeftArm,
			TattooPart.LeftLeg => TattooPart.RightLeg,
			TattooPart.RightLeg => TattooPart.LeftLeg,
			TattooPart.LeftHand => TattooPart.RightHand,
			TattooPart.RightHand => TattooPart.LeftHand,
			_ => part,
		};
	}

	internal static int Luma(int c)
	{
		return (((c >> 16) & 0xFF) * 3 + ((c >> 8) & 0xFF) * 6 + (c & 0xFF)) / 10;
	}

	internal static bool Near(int a, int b)
	{
		int num = ((a >> 16) & 0xFF) - ((b >> 16) & 0xFF);
		int num2 = ((a >> 8) & 0xFF) - ((b >> 8) & 0xFF);
		int num3 = (a & 0xFF) - (b & 0xFF);
		return num * num + num2 * num2 + num3 * num3 < 576;
	}

	/// <summary>
	/// The empty space between body parts is the only large area of one flat colour, so the background is
	/// the most common colour among perfectly flat 8 × 8 tiles. Skin, hair and ink are never that flat.
	/// </summary>
	internal static int BackgroundOf(int[] rgb)
	{
		return BackgroundCandidates(rgb).FirstOrDefault();
	}

	/// <summary>Template agreement using plain colour distance to <paramref name="bg"/> (cheap; for choosing the background).</summary>
	internal static double QuickAgreement(int[] rgb, int bg)
	{
		string[] array = new string[32];
		for (int i = 0; i < 32; i++)
		{
			char[] array2 = new char[32];
			for (int j = 0; j < 32; j++)
			{
				int num = 0;
				for (int k = 8; k < 64; k += 16)
				{
					for (int l = 8; l < 64; l += 16)
					{
						if (!Near(rgb[(i * 64 + k) * Size + j * 64 + l], bg))
						{
							num++;
						}
					}
				}
				array2[j] = ((num * 2 > 16) ? '#' : '.');
			}
			array[i] = new string(array2);
		}
		return Math.Max(Agreement(array, CreatedTemplate), Agreement(array, RosterTemplate));
	}

	/// <summary>The three most common colours among perfectly flat 8 × 8 tiles, most common first.</summary>
	internal static List<int> BackgroundCandidates(int[] rgb)
	{
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		for (int i = 0; i < Size; i += 8)
		{
			for (int j = 0; j < Size; j += 8)
			{
				int num = rgb[(i + 4) * Size + j + 4];
				bool flag = true;
				for (int k = 0; k < 8 && flag; k += 2)
				{
					for (int l = 0; l < 8 && flag; l += 2)
					{
						flag = Distance(rgb[(i + k) * Size + j + l], num) <= 48;
					}
				}
				if (flag)
				{
					int key = num & 0xF0F0F0;
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = (dictionary[key] = new int[4]);
					}
					value[0]++;
					value[1] += (num >> 16) & 0xFF;
					value[2] += (num >> 8) & 0xFF;
					value[3] += num & 0xFF;
				}
			}
		}
		List<int> list = (from v in dictionary.Values
			orderby v[0] descending
			select (v[1] / v[0] << 16) | (v[2] / v[0] << 8) | (v[3] / v[0])).Take(3).ToList();
		if (list.Count == 0)
		{
			list.Add(0);
		}
		return list;
	}

	// Where each layout has skin, on a 32 × 32 grid of 64-pixel cells ('#' = mostly skin). Built from
	// the game's created-fighter saves and from the roster skins that share the standard layout.
	private static readonly string[] CreatedTemplate = Template.Created;

	private static readonly string[] RosterTemplate = Template.Roster;

	/// <summary>32 × 32 map of where a skin texture has skin.</summary>
	internal static string[] Occupancy(SkinMap s)
	{
		string[] array = new string[32];
		for (int i = 0; i < 32; i++)
		{
			char[] array2 = new char[32];
			for (int j = 0; j < 32; j++)
			{
				int num = 0;
				int num2 = 0;
				for (int k = 4; k < 64; k += 8)
				{
					for (int l = 4; l < 64; l += 8)
					{
						num2++;
						if (s.Skin(j * 64 + l, i * 64 + k))
						{
							num++;
						}
					}
				}
				array2[j] = ((num * 2 > num2) ? '#' : '.');
			}
			array[i] = new string(array2);
		}
		return array;
	}

	/// <summary>
	/// Balanced agreement with a template: the average of how many of its skin cells and how many of its
	/// empty cells the grid matches. A grid that is all skin (or all empty) scores 0.5 against any template.
	/// </summary>
	internal static double Agreement(string[] grid, string[] template)
	{
		if (template == null || template.Length != 32)
		{
			return 0.0;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < 32; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				if (template[i][j] == '#')
				{
					num++;
					if (grid[i][j] == '#')
					{
						num2++;
					}
				}
				else
				{
					num3++;
					if (grid[i][j] != '#')
					{
						num4++;
					}
				}
			}
		}
		return ((double)num2 / (double)Math.Max(1, num) + (double)num4 / (double)Math.Max(1, num3)) / 2.0;
	}

	/// <summary>Which template the skin matches better, and how well (0–1).</summary>
	internal static bool LooksCreated(SkinMap s, out double agreement)
	{
		string[] grid = Occupancy(s);
		double num = Agreement(grid, CreatedTemplate);
		double num2 = Agreement(grid, RosterTemplate);
		agreement = Math.Max(num, num2);
		return num > num2;
	}

	/// <summary>Minimum template agreement for body-part copies. Legacy roster layouts score well below it.</summary>
	internal const double LayoutMatch = 0.6;

	internal static int Expand(int v)
	{
		return ((v >> 11) * 255 / 31 << 16) | (((v >> 5) & 0x3F) * 255 / 63 << 8) | ((v & 0x1F) * 255 / 31);
	}

	/// <summary>The four colours of a DXT5 colour block (always the four-colour mode), as the decoders do it.</summary>
	internal static void Palette(int c0, int c1, int[] pal)
	{
		pal[0] = Expand(c0);
		pal[1] = Expand(c1);
		pal[2] = 0;
		pal[3] = 0;
		for (int i = 0; i < 24; i += 8)
		{
			int num = (pal[0] >> i) & 0xFF;
			int num2 = (pal[1] >> i) & 0xFF;
			pal[2] |= (2 * num + num2) / 3 << i;
			pal[3] |= (num + 2 * num2) / 3 << i;
		}
	}

	private static double Smooth(double t)
	{
		t = Math.Max(0.0, Math.Min(1.0, t));
		return t * t * (3.0 - 2.0 * t);
	}

	/// <summary>Ink found in one area of a source skin: coverage and how much each channel darkens.</summary>
	internal sealed class Layer
	{
		internal Rectangle Box;

		internal float[] Alpha;

		internal float[] R;

		internal float[] G;

		internal float[] B;

		/// <summary>Share of the area's skin that carries ink.</summary>
		internal double Coverage;
	}

	/// <summary>
	/// Sensitivity 1–100: how faint a mark still counts as ink. Ink is measured as darkening against a
	/// local estimate of the skin around it, so overall skin tone and broad shading don't count.
	/// </summary>
	internal static Layer Extract(SkinMap s, Rectangle box, int sensitivity, bool bands = false, int margin = 0, Rectangle[] holes = null)
	{
		box.Intersect(new Rectangle(0, 0, Size, Size));
		Binary.Require(box.Width >= 12 && box.Height >= 12, "Choose a larger area.");
		Binary.Require(sensitivity >= 1 && sensitivity <= 100, "Sensitivity must be between 1 and 100.");
		int width = box.Width;
		int height = box.Height;
		int num = width * height;
		// Ink may only come from skin at least 6 px from the background (part outlines and padding rims
		// are dark against the skin they surround), away from the box edges, and outside any holes.
		bool[] inner = new bool[num];
		{
			int num31 = width + 13;
			int num32 = height + 13;
			int[] array20 = new int[(num31 + 1) * (num32 + 1)];
			for (int num33 = 0; num33 < num32; num33++)
			{
				int num34 = 0;
				for (int num35 = 0; num35 < num31; num35++)
				{
					int num36 = box.X - 6 + num35;
					int num37 = box.Y - 6 + num33;
					num34 += ((num36 < 0 || num37 < 0 || num36 >= Size || num37 >= Size || !s.Skin(num36, num37)) ? 1 : 0);
					array20[(num33 + 1) * (num31 + 1) + num35 + 1] = array20[num33 * (num31 + 1) + num35 + 1] + num34;
				}
			}
			for (int num38 = 0; num38 < height; num38++)
			{
				for (int num39 = 0; num39 < width; num39++)
				{
					if (num39 < margin || num38 < margin || num39 >= width - margin || num38 >= height - margin)
					{
						continue;
					}
					int num40 = num39 + 13;
					int num41 = num38 + 13;
					if (array20[num41 * (num31 + 1) + num40] - array20[num38 * (num31 + 1) + num40] - array20[num41 * (num31 + 1) + num39] + array20[num38 * (num31 + 1) + num39] != 0)
					{
						continue;
					}
					bool flag2 = true;
					if (holes != null)
					{
						Point pt = new Point(box.X + num39, box.Y + num38);
						flag2 = !Array.Exists(holes, (Rectangle h) => h.Contains(pt));
					}
					inner[num38 * width + num39] = flag2;
				}
			}
		}
		bool[] array = new bool[num];
		int[] array2 = new int[num];
		int[] array3 = new int[num];
		List<int> list = new List<int>();
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num2 = s.Rgb[(box.Y + i) * Size + box.X + j];
				array3[i * width + j] = num2;
				array2[i * width + j] = Luma(num2);
				if (s.Skin(box.X + j, box.Y + i))
				{
					array[i * width + j] = true;
					if (((i ^ j) & 3) == 0)
					{
						list.Add(num2);
					}
				}
			}
		}
		Layer layer = new Layer
		{
			Box = box,
			Alpha = new float[num],
			R = new float[num],
			G = new float[num],
			B = new float[num]
		};
		if (list.Count < 64)
		{
			return layer;
		}
		list.Sort((int a, int b) => Luma(a).CompareTo(Luma(b)));
		// Fallback tone: the area's median skin. Start from the local average so areas with two skin
		// tones (the back of a hand and its palm) are each judged against their own tone, but never
		// let a large solid tattoo pull its own reference down below 60% of the median.
		int num3 = list[list.Count / 2];
		double num4 = Math.Max(1, Luma(num3));
		double[] array4 = new double[num];
		double[] array5 = new double[num];
		double[] array6 = new double[num];
		double[] array7 = new double[num];
		double[] array8 = new double[num];
		for (int k = 0; k < num; k++)
		{
			array4[k] = (array[k] ? 1 : 0);
		}
		Blur(array4, array3, width, height, 40, array5, array6, array7, array8);
		for (int num30 = 0; num30 < num; num30++)
		{
			double val = ((array8[num30] < 0.5) ? num4 : ((array5[num30] * 3.0 + array6[num30] * 6.0 + array7[num30]) / 10.0));
			array4[num30] = ((array[num30] && (double)array2[num30] >= 0.85 * Math.Max(val, 0.6 * num4)) ? 1 : 0);
		}
		for (int l = 0; l < 2; l++)
		{
			Blur(array4, array3, width, height, 40, array5, array6, array7, array8);
			for (int m = 0; m < num; m++)
			{
				if (array8[m] < 0.5)
				{
					array5[m] = (num3 >> 16) & 0xFF;
					array6[m] = (num3 >> 8) & 0xFF;
					array7[m] = num3 & 0xFF;
				}
				double num5 = (array5[m] * 3.0 + array6[m] * 6.0 + array7[m]) / 10.0;
				array4[m] = ((array[m] && (double)array2[m] >= 0.88 * num5) ? 1 : 0);
				if (l == 1)
				{
					double num6 = 1.0 - (double)array2[m] / Math.Max(1.0, num5);
					double num7 = 0.4 - 0.32 * (double)sensitivity / 100.0;
					layer.Alpha[m] = (float)(inner[m] ? Smooth((num6 - num7) / 0.16) : 0.0);
					layer.R[m] = (float)Math.Min(1.0, (double)((array3[m] >> 16) & 0xFF) / Math.Max(1.0, array5[m]));
					layer.G[m] = (float)Math.Min(1.0, (double)((array3[m] >> 8) & 0xFF) / Math.Max(1.0, array6[m]));
					layer.B[m] = (float)Math.Min(1.0, (double)(array3[m] & 0xFF) / Math.Max(1.0, array7[m]));
					// Tattoo ink darkens blue as much as red or more. Nipples, the navel and lips
					// darken towards red-brown, so warm marks are left out.
					layer.Alpha[m] *= (float)Smooth((0.06 - (double)(layer.R[m] - layer.B[m])) / 0.08);
				}
			}
		}
		// Drop isolated specks (pores, stray hairs) and keep strokes and fills.
		double[] array9 = new double[num];
		for (int n = 0; n < num; n++)
		{
			array9[n] = layer.Alpha[n];
		}
		double[] array10 = BoxMean(array9, width, height, 3);
		for (int num11 = 0; num11 < num; num11++)
		{
			layer.Alpha[num11] *= (float)Smooth((array10[num11] - 0.12) / 0.25);
		}
		if (bands)
		{
			// On legs and the torso, dark rows that cross almost the whole part are clothing or seams (shorts hems, knee
			// bands, tights, the torso's bottom edge), not tattoos.
			bool[] array11 = new bool[height];
			for (int num12 = 0; num12 < height; num12++)
			{
				int num13 = 0;
				int num14 = 0;
				for (int num15 = 0; num15 < width; num15++)
				{
					if (array[num12 * width + num15])
					{
						num13++;
						if (layer.Alpha[num12 * width + num15] > 0.5f)
						{
							num14++;
						}
					}
				}
				array11[num12] = num13 > width / 4 && num14 * 4 > num13 * 3;
			}
			for (int num16 = 0; num16 < height; num16++)
			{
				bool flag = false;
				for (int num17 = Math.Max(0, num16 - 6); num17 <= Math.Min(height - 1, num16 + 6) && !flag; num17++)
				{
					flag = array11[num17];
				}
				if (flag)
				{
					for (int num18 = 0; num18 < width; num18++)
					{
						layer.Alpha[num16 * width + num18] = 0f;
					}
				}
			}
		}
		// Tattoos are connected shapes; hair and pores are scattered specks. Drop specks from the ink and
		// measure coverage from real shapes only, so small tattoos still register and hairy skin doesn't.
		int[] array12 = new int[num];
		List<int> list2 = new List<int> { 0 };
		Stack<int> stack = new Stack<int>();
		for (int num19 = 0; num19 < num; num19++)
		{
			if (array12[num19] != 0 || layer.Alpha[num19] <= 0.2f)
			{
				continue;
			}
			int count = list2.Count;
			int num20 = 0;
			array12[num19] = count;
			stack.Push(num19);
			while (stack.Count > 0)
			{
				int num21 = stack.Pop();
				num20++;
				int num22 = num21 % width;
				int num23 = num21 / width;
				for (int num24 = 0; num24 < 4; num24++)
				{
					int num25 = num22 + ((num24 == 0) ? 1 : ((num24 == 1) ? (-1) : 0));
					int num26 = num23 + ((num24 == 2) ? 1 : ((num24 == 3) ? (-1) : 0));
					if (num25 >= 0 && num25 < width && num26 >= 0 && num26 < height)
					{
						int num27 = num26 * width + num25;
						if (array12[num27] == 0 && layer.Alpha[num27] > 0.2f)
						{
							array12[num27] = count;
							stack.Push(num27);
						}
					}
				}
			}
			list2.Add(num20);
		}
		int num8 = 0;
		int num9 = 0;
		for (int num10 = 0; num10 < num; num10++)
		{
			int num28 = list2[array12[num10]];
			if (array12[num10] != 0 && num28 < MinSpeck)
			{
				layer.Alpha[num10] = 0f;
			}
			if (array[num10])
			{
				num8++;
				if (layer.Alpha[num10] > 0.5f && array12[num10] != 0 && num28 >= MinShape)
				{
					num9++;
				}
			}
		}
		layer.Coverage = ((num8 == 0) ? 0.0 : ((double)num9 / (double)num8));
		return layer;
	}

	/// <summary>Weighted box blur of the three channels (normalised convolution, integral images).</summary>
	private static void Blur(double[] w, int[] rgb, int width, int height, int radius, double[] r, double[] g, double[] b, double[] weight)
	{
		int num = width + 1;
		double[] array = new double[num * (height + 1)];
		double[] array2 = new double[array.Length];
		double[] array3 = new double[array.Length];
		double[] array4 = new double[array.Length];
		for (int i = 0; i < height; i++)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			for (int j = 0; j < width; j++)
			{
				int num6 = i * width + j;
				double num7 = w[num6];
				num2 += num7;
				num3 += num7 * (double)((rgb[num6] >> 16) & 0xFF);
				num4 += num7 * (double)((rgb[num6] >> 8) & 0xFF);
				num5 += num7 * (double)(rgb[num6] & 0xFF);
				int num8 = (i + 1) * num + j + 1;
				array[num8] = array[num8 - num] + num2;
				array2[num8] = array2[num8 - num] + num3;
				array3[num8] = array3[num8 - num] + num4;
				array4[num8] = array4[num8 - num] + num5;
			}
		}
		for (int k = 0; k < height; k++)
		{
			int num9 = Math.Max(0, k - radius);
			int num10 = Math.Min(height, k + radius + 1);
			for (int l = 0; l < width; l++)
			{
				int num11 = Math.Max(0, l - radius);
				int num12 = Math.Min(width, l + radius + 1);
				int num13 = num10 * num + num12;
				int num14 = num9 * num + num12;
				int num15 = num10 * num + num11;
				int num16 = num9 * num + num11;
				double num17 = array[num13] - array[num14] - array[num15] + array[num16];
				int num18 = k * width + l;
				weight[num18] = num17;
				if (num17 >= 0.5)
				{
					r[num18] = (array2[num13] - array2[num14] - array2[num15] + array2[num16]) / num17;
					g[num18] = (array3[num13] - array3[num14] - array3[num15] + array3[num16]) / num17;
					b[num18] = (array4[num13] - array4[num14] - array4[num15] + array4[num16]) / num17;
				}
			}
		}
	}

	private static double[] BoxMean(double[] v, int width, int height, int radius)
	{
		int num = width + 1;
		double[] array = new double[num * (height + 1)];
		for (int i = 0; i < height; i++)
		{
			double num2 = 0.0;
			for (int j = 0; j < width; j++)
			{
				num2 += v[i * width + j];
				array[(i + 1) * num + j + 1] = array[i * num + j + 1] + num2;
			}
		}
		double[] array2 = new double[v.Length];
		for (int k = 0; k < height; k++)
		{
			int num3 = Math.Max(0, k - radius);
			int num4 = Math.Min(height, k + radius + 1);
			for (int l = 0; l < width; l++)
			{
				int num5 = Math.Max(0, l - radius);
				int num6 = Math.Min(width, l + radius + 1);
				array2[k * width + l] = (array[num4 * num + num6] - array[num3 * num + num6] - array[num4 * num + num5] + array[num3 * num + num5]) / (double)((num4 - num3) * (num6 - num5));
			}
		}
		return array2;
	}

	/// <summary>Share of each part of a source skin that carries ink, in TattooPart order.</summary>
	internal static double[] Coverage(SkinMap source, int sensitivity)
	{
		if (!source.Known)
		{
			return null;
		}
		double[] array = new double[Names.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ExtractPart(source, (TattooPart)i, sensitivity).Coverage;
		}
		return array;
	}

	/// <summary>Per-pixel multipliers (0–255 = ×0–×1) for the three channels, and which 4×4 blocks they touch.</summary>
	private sealed class Stencil
	{
		internal byte[] Factor = new byte[Size * Size * 3];

		internal bool[] Touched = new bool[Size / 4 * (Size / 4)];

		internal int Inked;

		internal Stencil()
		{
			for (int i = 0; i < Factor.Length; i++)
			{
				Factor[i] = byte.MaxValue;
			}
		}
	}

	private static float Sample(float[] v, int width, int height, double x, double y)
	{
		x = Math.Max(0.0, Math.Min(width - 1, x));
		y = Math.Max(0.0, Math.Min(height - 1, y));
		int num = (int)x;
		int num2 = (int)y;
		int num3 = Math.Min(width - 1, num + 1);
		int num4 = Math.Min(height - 1, num2 + 1);
		double num5 = x - (double)num;
		double num6 = y - (double)num2;
		return (float)((double)v[num2 * width + num] * (1.0 - num5) * (1.0 - num6) + (double)v[num2 * width + num3] * num5 * (1.0 - num6) + (double)v[num4 * width + num] * (1.0 - num5) * num6 + (double)v[num4 * width + num3] * num5 * num6);
	}

	/// <summary>Stretches a layer over <paramref name="to"/> on the target, on its skin only.</summary>
	private static void Stamp(Stencil st, SkinMap target, Layer ink, Rectangle to, bool mirror, int strength)
	{
		to.Intersect(new Rectangle(0, 0, Size, Size));
		int width = ink.Box.Width;
		int height = ink.Box.Height;
		double num = (double)strength / 100.0;
		for (int i = to.Top; i < to.Bottom; i++)
		{
			double y = ((double)(i - to.Top) + 0.5) * (double)height / (double)to.Height - 0.5;
			for (int j = to.Left; j < to.Right; j++)
			{
				if (!target.Skin(j, i))
				{
					continue;
				}
				double num2 = ((double)(j - to.Left) + 0.5) * (double)width / (double)to.Width - 0.5;
				if (mirror)
				{
					num2 = (double)(width - 1) - num2;
				}
				double num3 = (double)Sample(ink.Alpha, width, height, num2, y) * num;
				if (num3 < 0.004)
				{
					continue;
				}
				double[] array = new double[3]
				{
					Sample(ink.R, width, height, num2, y),
					Sample(ink.G, width, height, num2, y),
					Sample(ink.B, width, height, num2, y)
				};
				int num4 = (i * Size + j) * 3;
				bool flag = false;
				for (int k = 0; k < 3; k++)
				{
					double num5 = 1.0 - num3 * (1.0 - array[k]);
					int num6 = (int)Math.Round((double)(int)st.Factor[num4 + k] * num5);
					if (num6 < st.Factor[num4 + k])
					{
						st.Factor[num4 + k] = (byte)num6;
						flag = true;
					}
				}
				if (flag)
				{
					st.Touched[i / 4 * (Size / 4) + j / 4] = true;
					if (num3 * (1.0 - Math.Min(array[0], Math.Min(array[1], array[2]))) > 0.04)
					{
						st.Inked++;
					}
				}
			}
		}
	}

	/// <summary>
	/// Copies ink from the given parts of <paramref name="source"/> onto the created fighter's saved skin.
	/// With <paramref name="swap"/>, each part goes to its partner on the other side, mirrored.
	/// </summary>
	internal static byte[] Apply(byte[] save, SkinMap source, IEnumerable<TattooPart> parts, int sensitivity, int strength, bool swap)
	{
		return Apply(save, source, parts, sensitivity, strength, swap, out var _);
	}

	internal static byte[] Apply(byte[] save, SkinMap source, IEnumerable<TattooPart> parts, int sensitivity, int strength, bool swap, out int inked)
	{
		int TopOffset = Offset(save);
		Binary.Require(strength >= 1 && strength <= 100, "Strength must be between 1 and 100.");
		Binary.Require(source.Known, "This skin uses a different layout, so body parts can't be matched. Use Draw a box instead.");
		SkinMap target = SkinMap.Read(save, TopOffset);
		Stencil stencil = new Stencil();
		bool flag = false;
		foreach (TattooPart part in parts)
		{
			flag = true;
			Layer ink = ExtractPart(source, part, sensitivity);
			Stamp(stencil, target, ink, Box(created: true, swap ? Partner(part) : part), swap, strength);
		}
		Binary.Require(flag, "Choose at least one body part.");
		inked = stencil.Inked;
		Binary.Require(stencil.Inked > 0, "No ink found in the selected parts. Raise the sensitivity or choose another skin.");
		return Write(save, stencil);
	}

	/// <summary>Copies the ink inside one box of the source into a box drawn on the target.</summary>
	internal static byte[] Area(byte[] save, SkinMap source, Rectangle from, Rectangle to, int sensitivity, int strength, bool mirror)
	{
		int TopOffset = Offset(save);
		Binary.Require(from.Width >= 12 && from.Height >= 12 && to.Width >= 12 && to.Height >= 12, "Draw a box on each image first.");
		Binary.Require(strength >= 1 && strength <= 100, "Strength must be between 1 and 100.");
		SkinMap target = SkinMap.Read(save, TopOffset);
		Stencil stencil = new Stencil();
		Stamp(stencil, target, Extract(source, from, sensitivity), to, mirror, strength);
		Binary.Require(stencil.Inked > 0, "No ink found in that box. Raise the sensitivity or draw around the tattoo.");
		return Write(save, stencil);
	}

	/// <summary>Applies the multipliers to every mip level, re-encoding only the colour blocks they touch.</summary>
	private static byte[] Write(byte[] save, Stencil st)
	{
		int TopOffset = Offset(save);
		byte[] array = (byte[])save.Clone();
		int num = TopOffset + 128;
		int[] array2 = new int[4];
		int[] array3 = new int[16];
		for (int i = 0; i < 4; i++)
		{
			int num2 = Size >> i;
			int num3 = 1 << i;
			int num4 = num2 / 4;
			for (int j = 0; j < num4; j++)
			{
				for (int k = 0; k < num4; k++)
				{
					bool flag = false;
					for (int l = 0; l < num3 && !flag; l++)
					{
						for (int m = 0; m < num3 && !flag; m++)
						{
							flag = st.Touched[(j * num3 + l) * (Size / 4) + k * num3 + m];
						}
					}
					if (!flag)
					{
						continue;
					}
					int num5 = num + (j * num4 + k) * 16 + 8;
					Palette(BitConverter.ToUInt16(array, num5), BitConverter.ToUInt16(array, num5 + 2), array2);
					uint num6 = BitConverter.ToUInt32(array, num5 + 4);
					for (int n = 0; n < 16; n++)
					{
						int num7 = array2[num6 & 3];
						num6 >>= 2;
						int num8 = (j * 4 + n / 4) * num3;
						int num9 = (k * 4 + n % 4) * num3;
						int num10 = 0;
						for (int num11 = 0; num11 < 24; num11 += 8)
						{
							int num12 = 2 - num11 / 8;
							int num13 = 0;
							for (int num14 = 0; num14 < num3; num14++)
							{
								for (int num15 = 0; num15 < num3; num15++)
								{
									num13 += st.Factor[((num8 + num14) * Size + num9 + num15) * 3 + num12];
								}
							}
							num10 |= Math.Min(255, (((num7 >> num11) & 0xFF) * num13 + 255 * num3 * num3 / 2) / (255 * num3 * num3)) << num11;
						}
						array3[n] = num10;
					}
					EncodeBlock(array3, array, num5);
				}
			}
			num += num2 * num2;
		}
		Binary.Require(num == TopOffset + 128 + 5570560, "Skin mip mismatch.");
		if (TopOffset != 0)
		{
			Binary.SignTexture(array);
			Shorts.Verify(array);
		}
		return array;
	}

	private static int Pack(double r, double g, double b)
	{
		int num = (int)Math.Round(Math.Max(0.0, Math.Min(255.0, r)) * 31.0 / 255.0);
		int num2 = (int)Math.Round(Math.Max(0.0, Math.Min(255.0, g)) * 63.0 / 255.0);
		int num3 = (int)Math.Round(Math.Max(0.0, Math.Min(255.0, b)) * 31.0 / 255.0);
		return (num << 11) | (num2 << 5) | num3;
	}

	private static int Distance(int a, int b)
	{
		int num = ((a >> 16) & 0xFF) - ((b >> 16) & 0xFF);
		int num2 = ((a >> 8) & 0xFF) - ((b >> 8) & 0xFF);
		int num3 = (a & 0xFF) - (b & 0xFF);
		return num * num + num2 * num2 + num3 * num3;
	}

	/// <summary>
	/// Encodes 16 colours as a DXT colour block: endpoints along the colours' principal axis, then one
	/// least-squares refinement, keeping whichever fits better.
	/// </summary>
	internal static void EncodeBlock(int[] colors, byte[] dest, int p)
	{
		double[] array = new double[3];
		for (int i = 0; i < 16; i++)
		{
			array[0] += (colors[i] >> 16) & 0xFF;
			array[1] += (colors[i] >> 8) & 0xFF;
			array[2] += colors[i] & 0xFF;
		}
		for (int j = 0; j < 3; j++)
		{
			array[j] /= 16.0;
		}
		double[,] array2 = new double[3, 3];
		for (int k = 0; k < 16; k++)
		{
			double[] array3 = new double[3]
			{
				(double)((colors[k] >> 16) & 0xFF) - array[0],
				(double)((colors[k] >> 8) & 0xFF) - array[1],
				(double)(colors[k] & 0xFF) - array[2]
			};
			for (int l = 0; l < 3; l++)
			{
				for (int m = 0; m < 3; m++)
				{
					array2[l, m] += array3[l] * array3[m];
				}
			}
		}
		double[] array4 = new double[3] { 0.577, 0.577, 0.577 };
		for (int n = 0; n < 8; n++)
		{
			double[] array5 = new double[3];
			for (int num = 0; num < 3; num++)
			{
				for (int num2 = 0; num2 < 3; num2++)
				{
					array5[num] += array2[num, num2] * array4[num2];
				}
			}
			double num3 = Math.Sqrt(array5[0] * array5[0] + array5[1] * array5[1] + array5[2] * array5[2]);
			if (num3 < 1E-09)
			{
				break;
			}
			for (int num4 = 0; num4 < 3; num4++)
			{
				array4[num4] = array5[num4] / num3;
			}
		}
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		for (int num7 = 0; num7 < 16; num7++)
		{
			double num8 = ((double)((colors[num7] >> 16) & 0xFF) - array[0]) * array4[0] + ((double)((colors[num7] >> 8) & 0xFF) - array[1]) * array4[1] + ((double)(colors[num7] & 0xFF) - array[2]) * array4[2];
			num5 = Math.Min(num5, num8);
			num6 = Math.Max(num6, num8);
		}
		int c = Pack(array[0] + num6 * array4[0], array[1] + num6 * array4[1], array[2] + num6 * array4[2]);
		int c2 = Pack(array[0] + num5 * array4[0], array[1] + num5 * array4[1], array[2] + num5 * array4[2]);
		int[] indices = new int[16];
		long num9 = Fit(colors, ref c, ref c2, indices);
		// Least squares on the chosen indices (weights 1, 0, 2/3, 1/3 for endpoint 0).
		double[] array6 = new double[4] { 1.0, 0.0, 2.0 / 3.0, 1.0 / 3.0 };
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double[] array7 = new double[3];
		double[] array8 = new double[3];
		for (int num13 = 0; num13 < 16; num13++)
		{
			double num14 = array6[indices[num13]];
			double num15 = 1.0 - num14;
			num10 += num14 * num14;
			num11 += num15 * num15;
			num12 += num14 * num15;
			for (int num16 = 0; num16 < 3; num16++)
			{
				double num17 = (colors[num13] >> 16 - 8 * num16) & 0xFF;
				array7[num16] += num14 * num17;
				array8[num16] += num15 * num17;
			}
		}
		double num18 = num10 * num11 - num12 * num12;
		if (Math.Abs(num18) > 1E-06)
		{
			double[] array9 = new double[3];
			double[] array10 = new double[3];
			for (int num19 = 0; num19 < 3; num19++)
			{
				array9[num19] = (array7[num19] * num11 - array8[num19] * num12) / num18;
				array10[num19] = (array8[num19] * num10 - array7[num19] * num12) / num18;
			}
			int c3 = Pack(array9[0], array9[1], array9[2]);
			int c4 = Pack(array10[0], array10[1], array10[2]);
			int[] array11 = new int[16];
			if (Fit(colors, ref c3, ref c4, array11) < num9)
			{
				c = c3;
				c2 = c4;
				indices = array11;
			}
		}
		uint num20 = 0u;
		for (int num21 = 0; num21 < 16; num21++)
		{
			num20 |= (uint)(indices[num21] << 2 * num21);
		}
		dest[p] = (byte)c;
		dest[p + 1] = (byte)(c >> 8);
		dest[p + 2] = (byte)c2;
		dest[p + 3] = (byte)(c2 >> 8);
		for (int num22 = 0; num22 < 4; num22++)
		{
			dest[p + 4 + num22] = (byte)(num20 >> 8 * num22);
		}
	}

	/// <summary>Orders the endpoints (first above second, as the four-colour mode expects), picks indices, returns the error.</summary>
	private static long Fit(int[] colors, ref int c0, ref int c1, int[] indices)
	{
		if (c0 < c1)
		{
			int num = c0;
			c0 = c1;
			c1 = num;
		}
		int[] array = new int[4];
		Palette(c0, c1, array);
		long num2 = 0L;
		for (int i = 0; i < 16; i++)
		{
			int num3 = 0;
			int num4 = int.MaxValue;
			for (int j = 0; j < ((c0 == c1) ? 1 : 4); j++)
			{
				int num5 = Distance(colors[i], array[j]);
				if (num5 < num4)
				{
					num4 = num5;
					num3 = j;
				}
			}
			indices[i] = num3;
			num2 += num4;
		}
		return num2;
	}
}
