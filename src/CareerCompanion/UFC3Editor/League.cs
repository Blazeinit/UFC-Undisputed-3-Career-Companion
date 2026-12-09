using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal static class League
{
	internal class LogoEntry
	{
		internal string File;

		internal string Hash;

		internal int Offset;

		internal int Size;

		internal LogoEntry(string f, int p, int n, string hash)
		{
			File = f;
			Offset = p;
			Size = n;
			Hash = hash;
		}

		internal void Stamp(byte[] b, Bitmap brand)
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Expected O, but got Unknown
			Binary.Require(Offset + Size <= b.Length && Binary.Hex(Binary.Slice(b, Offset, Size)) == Hash, "Different artwork in " + File + ". Restore WFA or remove the conflict first.");
			bool flag = Binary.Name(b, Offset, 4) == "DDS ";
			int num = (int)Binary.U32(b, Offset + 36);
			int num2 = (flag ? BitConverter.ToInt32(b, Offset + 16) : ((num & 0x1FFF) + 1));
			int num3 = (flag ? BitConverter.ToInt32(b, Offset + 12) : (((num >> 13) & 0x1FFF) + 1));
			int num4 = (num2 + 3) & -4;
			int num5 = (num3 + 3) & -4;
			Bitmap val = new Bitmap(num4, num5);
			try
			{
				Graphics val2 = Graphics.FromImage((Image)(object)val);
				try
				{
					Mark(val2, brand, num2, num3);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				byte[] array = new byte[num4 * num5];
				int p = 0;
				Encode(val, array, ref p);
				for (int i = 0; i < num5 / 4; i++)
				{
					for (int j = 0; j < num4 / 4; j++)
					{
						int num6 = (j / 32 + i / 32 * ((num2 + 127) / 128)) * 2048 + (j % 8 + (i & 6) * 4) * 32 + (i & 8) * 128 + (i & 1) * 16;
						int num7 = (i * num4 / 4 + j) * 16;
						int num8 = (flag ? (128 + num7) : (52 + (num6 & -512) * 8 + (num6 & 0x1C0) * 4 + (num6 & 0x3F) + (i & 0x10) * 128 + (((i & 8) / 4 + j / 8) & 3) * 64));
						Binary.Require(num8 + 16 <= Size, "Invalid logo tile.");
						for (int k = 0; k < 16; k++)
						{
							b[Offset + num8 + k] = array[num7 + (flag ? k : (k ^ 1))];
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			Bitmap val3 = Art.Decode(Binary.Slice(b, Offset, Size), skin: false, graphic: true);
			try
			{
				Binary.Require(val3 != null, "Logo failed to decode.");
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
	}

	internal const string Mat = "DAT\\stage\\0400_00_octlogo.tex";

	internal const string Route = "DAT\\stage\\u3cc-venue.txt";

	internal static readonly string[] Tables = new string[6] { "career", "generic", "exhibition", "guide", "caf", "shop" };

	internal static readonly LogoEntry[] GraphicsList = new LogoEntry[25]
	{
		new LogoEntry("DAT\\menu\\mad\\CAR_AWA_ft.pac", 238624, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_AWA_fter.pac", 210208, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_AWA_ko.pac", 200032, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_AWA_sm.pac", 199808, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_Event_d.pac", 3134304, 32820, "6FDE2A2420DFFA0A884408E7A7C96BF7E9BC3CC2830EF75CBB46E77CB6B6CAF1"),
		new LogoEntry("DAT\\menu\\mad\\CAR_MF_hstr.pac", 249312, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_MF_tech_pr.pac", 796480, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\menu\\mad\\CAR_MTUP.pac", 736512, 32820, "6FDE2A2420DFFA0A884408E7A7C96BF7E9BC3CC2830EF75CBB46E77CB6B6CAF1"),
		new LogoEntry("DAT\\menu\\mad\\CAR_NEWS_hof.pac", 224384, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_NEWS_ra.pac", 279552, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_NEWS_ret.pac", 224384, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\CAR_NEWS_sig.pac", 224384, 98356, "203E9D21A5264A020D899B931993A7CA8F21CA134BAA9EA1F33EFA7D37DCA468"),
		new LogoEntry("DAT\\menu\\mad\\EIF_match_WFA.pac", 1151424, 245812, "D3DFAF004D3656F246E32944C9524A1B0D3774A366345DB1FA9A7C421DF44FE8"),
		new LogoEntry("DAT\\menu\\mad\\EIF_match_WFA_pr.pac", 1497856, 245812, "D3DFAF004D3656F246E32944C9524A1B0D3774A366345DB1FA9A7C421DF44FE8"),
		new LogoEntry("DAT\\menu\\mad\\Trnstn_WFA.pac", 10944, 245812, "D3DFAF004D3656F246E32944C9524A1B0D3774A366345DB1FA9A7C421DF44FE8"),
		new LogoEntry("DAT\\menu\\mad\\Trnstn_WFAsd.pac", 11488, 245812, "D3DFAF004D3656F246E32944C9524A1B0D3774A366345DB1FA9A7C421DF44FE8"),
		new LogoEntry("DAT\\hud\\hud_stage_wfa.pac", 37440, 32896, "FB964494F78CDB6E3ECC0BD509AD7317EFDA0CA7C5A397C14F721C96725E58FB"),
		new LogoEntry("DAT\\hud\\pmov_wfa.pac", 602624, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa.pac", 677984, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa.pac", 746016, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa.pac", 816896, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa_after.pac", 42624, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa_after.pac", 113504, 32820, "D0161157C83325AB07D478E5AA2D609F113387E32ADF853DC9B6438B09E61D74"),
		new LogoEntry("DAT\\hud\\pmov_wfa_pre.pac", 35360, 32896, "6EFA88A2E517A83B6B7A5B7B4A1F80E0DBFECDDB2018BE0D93107A4FA625C0EE"),
		new LogoEntry("DAT\\hud\\pmov_wfa_pre.pac", 103520, 32896, "6EFA88A2E517A83B6B7A5B7B4A1F80E0DBFECDDB2018BE0D93107A4FA625C0EE")
	};

	internal static IEnumerable<string> Packages => GraphicsList.Select((LogoEntry x) => x.File).Distinct();

	internal static string FileName(string n)
	{
		return "DAT\\ytx\\EN\\" + n + ".ytx";
	}

	internal static int Basis(byte[] b)
	{
		Binary.Require(b.Length >= 64 && Binary.Name(b, 0, 4) == "DUMY" && Binary.Name(b, 24, 4) == "POF0", "Unsupported English table.");
		int num = checked(32 + (int)Binary.U32(b, 28));
		Binary.Require(num > 32 && num <= b.Length - 8 && Binary.Name(b, num, 4) == "POF0" && Binary.U32(b, num + 4) == b.Length - num - 8, "Invalid relocation table.");
		return num;
	}

	internal static Dictionary<int, string> Read(byte[] b)
	{
		int num = Basis(b);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		int num2 = checked((int)Binary.U32(b, 32));
		Binary.Require(num2 > 0 && num2 < 128, "Invalid sections.");
		for (int i = 0; i < num2; i++)
		{
			int num3;
			int num4;
			checked
			{
				num3 = 32 + (int)Binary.U32(b, 48 + i * 12);
				num4 = (int)Binary.U32(b, 44 + i * 12);
			}
			Binary.Require(num4 <= 100000 && num3 >= 40 && num3 <= num - num4 * 8, "Invalid text directory.");
			for (int j = 0; j < num4; j++)
			{
				int num5 = num3 + j * 8 + 4;
				int num6 = checked(32 + (int)Binary.U32(b, num5));
				int k;
				for (k = num6; k < num - 1 && (b[k] != 0 || b[k + 1] != 0); k += 2)
				{
				}
				Binary.Require(num6 >= 40 && k < num - 1, "Invalid text value.");
				dictionary[num5] = Encoding.BigEndianUnicode.GetString(b, num6, k - num6);
			}
		}
		return dictionary;
	}

	private static string Rename(string v, string name)
	{
		if (v.Contains("Machida all fought") || v.Contains("Frank Trigg -"))
		{
			return v;
		}
		return v.Replace("World Fighting Alliance®", name).Replace("World Fighting Alliance", name).Replace("WORLD FIGHTING ALLIANCE", name.ToUpperInvariant())
			.Replace("the WFA", "WFA")
			.Replace("The WFA", "WFA")
			.Replace("WFA", name.ToUpperInvariant());
	}

	internal static byte[] Replace(byte[] b, string name, out int changes)
	{
		Binary.Require(name == "Strikeforce" || name == "WEC", "Unknown promotion.");
		int num = Basis(b);
		Dictionary<int, string> dictionary = Read(b);
		changes = 0;
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(b, 0, num);
		foreach (KeyValuePair<int, string> item in dictionary)
		{
			string text = Rename(item.Value, name);
			if (text == item.Value)
			{
				continue;
			}
			if (!dictionary3.TryGetValue(text, out var value))
			{
				while (memoryStream.Length % 4 != 0)
				{
					memoryStream.WriteByte(0);
				}
				value = (dictionary3[text] = (int)memoryStream.Length - 32);
				byte[] bytes = Encoding.BigEndianUnicode.GetBytes(text + "\0");
				memoryStream.Write(bytes, 0, bytes.Length);
			}
			dictionary2[item.Key] = value;
			changes++;
		}
		Binary.Require(changes > 0, "No WFA text found. Restore the previous promotion backup before switching.");
		while ((memoryStream.Length - num) % 4 != 0)
		{
			memoryStream.WriteByte(0);
		}
		int num3 = (int)memoryStream.Length;
		memoryStream.Write(b, num, b.Length - num);
		byte[] array = memoryStream.ToArray();
		Binary.Put32(array, 28, num3 - 32);
		foreach (KeyValuePair<int, int> item2 in dictionary2)
		{
			Binary.Put32(array, item2.Key, item2.Value);
		}
		Dictionary<int, string> verify = Read(array);
		Binary.Require(verify.Count == dictionary.Count && dictionary.All((KeyValuePair<int, string> v) => verify[v.Key] == Rename(v.Value, name)), "Promotion verification failed.");
		return array;
	}

	internal static string ID(string n)
	{
		if (!(n == "Strikeforce"))
		{
			if (!(n == "WEC"))
			{
				return "";
			}
			return "69";
		}
		return "60";
	}

	internal static IEnumerable<string> Needs(string n)
	{
		string id = ID(n);
		string stage = ((id == "60") ? "0600" : "0200");
		if (id == "")
		{
			yield break;
		}
		try
		{
			string[] array = new string[6]
			{
				"venues.txt",
				stage + "_v" + id + ".pac",
				"octagon_00_v" + id + ".pac",
				stage + "_" + id + "_octlogo.tex",
				"venue_" + id + "_thumb.dds",
				"venue_" + id + "_picture.dds"
			};
			foreach (string file in array)
			{
				yield return "DAT\\stage\\" + file;
			}
		}
		finally
		{
		}
		yield return (id == "60") ? "DAT\\hud\\v60\\pmov_ppv_pre.pac" : "DAT\\menu\\mad\\v69\\Trnstn_UFN.pac";
	}

	internal static Bitmap Badge(string root, string name)
	{
		if (name == "WFA")
		{
			LogoEntry logoEntry = GraphicsList.First((LogoEntry x) => x.File.EndsWith("CAR_MTUP.pac"));
			return Art.Decode(Binary.Slice(File.ReadAllBytes(Path.Combine(root, "assets", logoEntry.File)), logoEntry.Offset, logoEntry.Size), skin: false, graphic: true);
		}
		bool flag = name == "Strikeforce";
		Binary.Require(flag || name == "WEC", "Select a supported promotion.");
		foreach (string item in Needs(name))
		{
			FileInfo fileInfo = new FileInfo(Binary.Asset(root, item));
			Binary.Require(fileInfo.Exists && fileInfo.Length > 0, "Missing " + Path.GetFileName(item));
		}
		string[] array = (flag ? new string[3] { "D72885B99E98AA9EA12668B2413F8D4B09DB0F1C618243D9A764331BBD9B5E33", "CBFB5F86D1ECE3C57252C01F8DAFF14900E0E069F653307F0C070C70BC78A6DF", "AF38F5988ACBD8702409E285CAA6B8D710410396E908EBFBA3D2C79C5A600ACC" } : new string[3] { "5CC5681D4631FEEEF3D5B4684683118951257D0E877710E4CD7D842A20445615", "F2185964E89AF54EC8547DFC1117DC3884A56D1E3C644F166D4BD6F50BFAFA19", "B1764CA8FFE244EBE01CF985132FC34FA55D53AFC4673BDC6A7D487111FD275A" });
		int num = 0;
		foreach (string item2 in Needs(name).Skip(1).Take(3))
		{
			Binary.Require(Binary.Hex(File.ReadAllBytes(Binary.Asset(root, item2))) == array[num++], "Unrecognised venue file " + Path.GetFileName(item2));
		}
		string row = (flag ? "60 ufc 6 1 60 STRIKEFORCE" : "69 ufc 2 1 69 WEC");
		Binary.Require(File.ReadLines(Binary.Asset(root, Needs(name).First())).Any((string x) => Regex.Replace(x.Trim(), "\\s+", " ").Equals(row, StringComparison.OrdinalIgnoreCase)), "Missing registry row in venues.txt for " + name);
		byte[] b = Binary.Slice(File.ReadAllBytes(Binary.Asset(root, Needs(name).Last())), flag ? 394624 : 405696, flag ? 32820 : 262196);
		Binary.Require(Binary.Hex(b) == (flag ? "FED70F3EDF91DDC66557CAEA25FDB7B41046742046D142685C2A84BC1D67E156" : "4158FE78287657EFF79E4481CCA844A0B0585D3D0300F887975F742FAFCBF88F"), "Unknown logo source for " + name);
		Bitmap val = Art.Decode(b, skin: false, graphic: true);
		Binary.Require(val != null, "Unreadable artwork.");
		int num2 = ((Image)val).Width;
		int num3 = 0;
		int num4 = ((Image)val).Height;
		int num5 = 0;
		for (int i = 0; i < ((Image)val).Height; i++)
		{
			for (int j = 0; j < ((Image)val).Width; j++)
			{
				if (val.GetPixel(j, i).A > 20)
				{
					num2 = Math.Min(num2, j);
					num3 = Math.Max(num3, j);
					num4 = Math.Min(num4, i);
					num5 = Math.Max(num5, i);
				}
			}
		}
		Bitmap val2 = val;
		try
		{
			Binary.Require(num2 <= num3 && num4 <= num5, "The logo is blank.");
			return val.Clone(new Rectangle(num2, num4, num3 - num2 + 1, num5 - num4 + 1), (PixelFormat)2498570);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void Mark(Graphics g, Bitmap img, int w, int h)
	{
		if (img != null)
		{
			float num = Math.Min((float)w / (float)((Image)img).Width, (float)h / (float)((Image)img).Height);
			int num2 = Math.Max(1, (int)((float)((Image)img).Width * num));
			int num3 = Math.Max(1, (int)((float)((Image)img).Height * num));
			g.InterpolationMode = (InterpolationMode)7;
			g.DrawImage((Image)(object)img, (w - num2) / 2, (h - num3) / 2, num2, num3);
		}
	}

	internal static byte[] Logo(byte[] b, Bitmap name)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		Binary.Require(b.Length == 482656 && Binary.Name(b, 16, 16) == "SLOT_00" && Binary.U32(b, 36) == 344192 && Binary.U32(b, 40) == 864 && Binary.Name(b, 864, 4) == "DDS " && BitConverter.ToInt32(b, 876) == 512 && BitConverter.ToInt32(b, 880) == 512 && BitConverter.ToInt32(b, 892) == 3 && Binary.Name(b, 948, 4) == "DXT5", "Unrecognized WFA arena logo.");
		byte[] result = (byte[])b.Clone();
		int p = 992;
		for (int num = 512; num >= 128; num /= 2)
		{
			Bitmap val = new Bitmap(num, num);
			try
			{
				Graphics val2 = Graphics.FromImage((Image)(object)val);
				try
				{
					Mark(val2, name, num, num);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				Encode(val, result, ref p);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		Binary.Require(p == 345056, "Invalid mat size.");
		return result;
	}

	private static void Encode(Bitmap img, byte[] result, ref int p)
	{
		Color[] array = new Color[16];
		for (int i = 0; i < ((Image)img).Height; i += 4)
		{
			for (int j = 0; j < ((Image)img).Width; j += 4)
			{
				ulong num = 0uL;
				uint num2 = 0u;
				int num3 = 99999;
				int num4 = -1;
				Color color = Color.Black;
				Color color2 = color;
				for (int k = 0; k < 16; k++)
				{
					ref Color reference = ref array[k];
					Color color3 = (reference = img.GetPixel(j + k % 4, i + k / 4));
					int num5 = (color3.A * 7 + 127) / 255;
					num |= (ulong)((long)(num5 switch
					{
						7 => 0, 
						0 => 1, 
						_ => 8 - num5, 
					}) << 3 * k);
					if (color3.A != 0)
					{
						int num6 = 3 * color3.R + 6 * color3.G + 2 * color3.B;
						if (num6 < num3)
						{
							num3 = num6;
							color2 = color3;
						}
						if (num6 > num4)
						{
							num4 = num6;
							color = color3;
						}
					}
				}
				int num7 = color.R - color2.R;
				int num8 = color.G - color2.G;
				int num9 = color.B - color2.B;
				int num10 = Math.Max(1, num7 * num7 + num8 * num8 + num9 * num9);
				for (int l = 0; l < 16; l++)
				{
					Color color4 = array[l];
					int num11 = (color4.R - color2.R) * num7 + (color4.G - color2.G) * num8 + (color4.B - color2.B) * num9;
					num2 |= (uint)(((6 * num11 < 5 * num10) ? ((6 * num11 >= 3 * num10) ? 2 : ((6 * num11 < num10) ? 1 : 3)) : 0) << 2 * l);
				}
				result[p] = byte.MaxValue;
				result[p + 1] = 0;
				for (int m = 0; m < 6; m++)
				{
					result[p + 2 + m] = (byte)(num >> 8 * m);
				}
				for (int n = 0; n < 2; n++)
				{
					Color color5 = ((n == 0) ? color : color2);
					int num12 = (color5.R >> 3 << 11) | (color5.G >> 2 << 5) | (color5.B >> 3);
					result[p + 8 + n * 2] = (byte)num12;
					result[p + 9 + n * 2] = (byte)(num12 >> 8);
				}
				for (int num13 = 0; num13 < 4; num13++)
				{
					result[p + 12 + num13] = (byte)(num2 >> num13 * 8);
				}
				p += 16;
			}
		}
	}

	internal static string Brand(byte[] b)
	{
		Dictionary<int, string>.ValueCollection values = Read(b).Values;
		if (!values.Contains("WFA"))
		{
			if (!values.Contains("STRIKEFORCE ARENA"))
			{
				if (!values.Contains("WEC ARENA"))
				{
					if (!values.Contains("BELLATOR ARENA"))
					{
						return "Unknown";
					}
					return "Legacy";
				}
				return "WEC";
			}
			return "Strikeforce";
		}
		return "WFA";
	}

	internal static string Current(string root)
	{
		return Brand(File.ReadAllBytes(Binary.Asset(root, FileName("generic"))));
	}

	private static string Digest(byte[] b)
	{
		if (b != null)
		{
			return Binary.Hex(b);
		}
		return "absent";
	}

	private static Dictionary<string, byte[]> Original(string root, Dictionary<string, byte[]> now)
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(now, StringComparer.OrdinalIgnoreCase);
		string path = Path.Combine(root, "UFC3-Editor-Backups");
		string key = Binary.Target(root, FileName("generic"));
		string key2 = Binary.Target(root, "DAT\\stage\\u3cc-venue.txt");
		HashSet<string> hashSet = new HashSet<string>();
		while (Brand(dictionary[key] ?? File.ReadAllBytes(Path.Combine(root, "assets", FileName("generic")))) != "WFA" || dictionary[key2] != null)
		{
			bool v = false;
			if (Directory.Exists(path))
			{
				foreach (string item in Directory.GetDirectories(path).OrderByDescending(Directory.GetLastWriteTimeUtc))
				{
					string path2 = Path.Combine(item, "backup.txt");
					if (hashSet.Contains(item) || !File.Exists(path2) || !File.Exists(Path.Combine(item, "complete.txt")))
					{
						continue;
					}
					string[] array = File.ReadAllLines(path2);
					if (array.Length < 2 || array[0] != "UFC3-EDITOR-BACKUP-1")
					{
						continue;
					}
					Dictionary<string, byte[]> dictionary2 = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
					for (int i = 1; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[1] { '\t' });
						if (array2.Length != 3)
						{
							break;
						}
						string fullPath;
						try
						{
							fullPath = Path.GetFullPath(Encoding.UTF8.GetString(Convert.FromBase64String(array2[0])));
						}
						catch
						{
							break;
						}
						if (!dictionary.ContainsKey(fullPath) || dictionary2.ContainsKey(fullPath) || Digest(dictionary[fullPath]) != array2[2])
						{
							break;
						}
						byte[] array3 = ((array2[1] == "absent") ? null : Transactions.ReadMaybe(Path.Combine(item, i - 1 + ".bin")));
						if (Digest(array3) != array2[1])
						{
							break;
						}
						dictionary2[fullPath] = array3;
					}
					if (dictionary2.Count != array.Length - 1 || (!dictionary2.ContainsKey(key2) && !dictionary2.ContainsKey(key)))
					{
						continue;
					}
					foreach (KeyValuePair<string, byte[]> item2 in dictionary2)
					{
						dictionary[item2.Key] = item2.Value;
					}
					hashSet.Add(item);
					v = true;
					break;
				}
			}
			Binary.Require(v, "No matching promotion backup. Check for changed files or a pack update. Nothing was overwritten.");
		}
		return dictionary;
	}

	internal static string RestoreWFA(string root, bool check = true)
	{
		return Install(root, "WFA", check);
	}

	internal static string Install(string root, string name, bool check = true, bool verify = false)
	{
		Binary.Require(!Binary.Reborn(root), "Select native Recomp.");
		if (check && !verify)
		{
			Transactions.GameClosed();
		}
		root = Path.GetFullPath(root);
		string text = Current(root);
		Binary.Require(text != "Unknown" && (text != "Legacy" || name == "WFA"), "Restore original WFA before choosing another promotion.");
		IEnumerable<string> enumerable = Tables.Select(FileName).Concat(new string[1] { "DAT\\stage\\0400_00_octlogo.tex" }).Concat(Packages)
			.Concat(new string[1] { "DAT\\stage\\u3cc-venue.txt" });
		Dictionary<string, byte[]> before = enumerable.ToDictionary<string, string, byte[]>((string x) => Binary.Target(root, x), (string x) => Transactions.ReadMaybe(Binary.Target(root, x)), StringComparer.OrdinalIgnoreCase);
		Dictionary<string, byte[]> dictionary = Original(root, before);
		if (name != "WFA")
		{
			Bitmap val = Badge(root, name);
			try
			{
				foreach (string rel in enumerable)
				{
					string key = Binary.Target(root, rel);
					if (rel == "DAT\\stage\\u3cc-venue.txt")
					{
						dictionary[key] = Encoding.ASCII.GetBytes("U3CC1/" + ID(name) + "\n");
						continue;
					}
					byte[] array = dictionary[key] ?? File.ReadAllBytes(Path.Combine(root, "assets", rel));
					if (rel == "DAT\\stage\\0400_00_octlogo.tex")
					{
						dictionary[key] = Logo(array, val);
					}
					else if (Packages.Contains(rel))
					{
						byte[] array2 = (byte[])array.Clone();
						foreach (LogoEntry item in GraphicsList.Where((LogoEntry x) => x.File == rel))
						{
							item.Stamp(array2, val);
						}
						dictionary[key] = array2;
					}
					else
					{
						dictionary[key] = Replace(array, name, out var _);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (verify)
		{
			Binary.Require(dictionary.All((KeyValuePair<string, byte[]> x) => Binary.Same(x.Value, before[x.Key])), "Incomplete graphics or route. Choose Repair graphics.");
			return null;
		}
		return Transactions.Apply(root, before, dictionary, check, text + " to " + name, "Promotion");
	}
}
