using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace UFC3Editor;

public static class Binary
{
	public const string Pack = "UFC Undisputed Reborn 1.1";

	private static byte[] CafKey = new byte[16]
	{
		113, 87, 223, 10, 150, 107, 187, 221, 24, 12,
		146, 164, 245, 122, 243, 194
	};

	private static byte[] DataKey = new byte[16]
	{
		93, 51, 64, 86, 67, 224, 58, 231, 26, 93,
		139, 233, 145, 39, 64, 173
	};

	public static int U16(byte[] b, int p)
	{
		return (b[p] << 8) | b[p + 1];
	}

	public static uint U32(byte[] b, int p)
	{
		return (uint)((b[p] << 24) | (b[p + 1] << 16) | (b[p + 2] << 8) | b[p + 3]);
	}

	public static void Put16(byte[] b, int p, int n)
	{
		b[p] = (byte)(n >> 8);
		b[p + 1] = (byte)n;
	}

	public static void Put32(byte[] b, int p, int n)
	{
		b[p] = (byte)(n >> 24);
		b[p + 1] = (byte)(n >> 16);
		b[p + 2] = (byte)(n >> 8);
		b[p + 3] = (byte)n;
	}

	/// <summary>
	/// n bytes from position p, clamped to the array like Skip/Take (a range past the end comes back shorter).
	/// A direct copy: Skip walked every byte before p, which made slices deep inside big files very slow.
	/// </summary>
	public static byte[] Slice(byte[] b, int p, int n)
	{
		int num = Math.Max(0, p);
		int num2 = (num >= b.Length || n <= 0) ? 0 : Math.Min(n, b.Length - num);
		byte[] array = new byte[num2];
		if (num2 > 0)
		{
			Buffer.BlockCopy(b, num, array, 0, num2);
		}
		return array;
	}

	public static byte[] Hash(byte[] b)
	{
		using SHA256 sHA = SHA256.Create();
		return sHA.ComputeHash(b);
	}

	public static string Hex(byte[] b)
	{
		return BitConverter.ToString(Hash(b)).Replace("-", "");
	}

	public static string Name(byte[] b, int p, int n)
	{
		string @string = Encoding.UTF8.GetString(b, p, n);
		char[] separator = new char[1];
		return @string.Split(separator)[0];
	}

	public static bool Same(byte[] a, byte[] b)
	{
		if (a == b)
		{
			return true;
		}
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	public static void Require(bool v, string message)
	{
		if (!v)
		{
			throw new InvalidDataException(message);
		}
	}

	private static byte[] Digest(byte[] b, int start, byte[] key)
	{
		return Hash(Hash(Slice(b, start, 64 - start).Concat(Slice(b, 128, 199984)).Concat(Slice(b, 200176, b.Length - 200176)).ToArray()).Concat(key).ToArray());
	}

	public static void SignCaf(byte[] b)
	{
		Require(b.Length == 200688, "Unsupported CAFPRM size. Expected the Xbox 360 fighter layout.");
		Array.Copy(Digest(b, 32, CafKey), 0, b, 0, 32);
		byte[] array = Digest(b, 0, CafKey);
		int[] array2 = new int[4] { 1, 4, 11, 14 };
		for (int i = 0; i < 32; i++)
		{
			b[((i < 16) ? 64 : 200112) + i % 16 / 4 * 16 + array2[i % 4]] = array[i];
		}
	}

	public static void VerifyCaf(byte[] b)
	{
		byte[] array = (byte[])b.Clone();
		SignCaf(array);
		Require(Same(array, b), "CAFPRM checksum mismatch. No changes were made.");
	}

	public static void SignTexture(byte[] b)
	{
		Require(b.Length == 12534848, "Unknown created fighter texture layout.");
		byte[] first;
		using (SHA256 sHA = SHA256.Create())
		{
			first = sHA.ComputeHash(b, 32, b.Length - 32);
		}
		Array.Copy(Hash(first.Concat(DataKey).ToArray()), b, 32);
	}

	internal static void SealCareer(byte[] b, bool list)
	{
		Require(b.Length == (list ? 205248 : 4647200), "Unrecognised roster save length.");
		using SHA256 sHA = SHA256.Create();
		if (list)
		{
			Hash(sHA.ComputeHash(b, 32, b.Length - 32).Concat(DataKey).ToArray()).CopyTo(b, 0);
			return;
		}
		for (int num = 32; num >= 0; num -= 32)
		{
			sHA.Initialize();
			sHA.TransformBlock(b, num, 64 - num, null, 0);
			sHA.TransformBlock(b, 128, b.Length - 200, null, 0);
			sHA.TransformFinalBlock(b, b.Length - 8, 8);
			byte[] array = Hash(sHA.Hash.Concat(DataKey).ToArray());
			if (num == 32)
			{
				array.CopyTo(b, 0);
			}
			else
			{
				for (int i = 0; i < 32; i++)
				{
					b[((i < 16) ? 64 : (b.Length - 72)) + 16 * (i % 16 / 4) + (new int[4] { 1, 4, 11, 14 })[i % 4]] = array[i];
				}
			}
		}
	}

	public static void SignList(byte[] b)
	{
		Require(b.Length == 354672, "Unsupported CAFLIST size.");
		Array.Copy(Hash(Hash(Slice(b, 32, b.Length - 32)).Concat(DataKey).ToArray()), 0, b, 0, 32);
	}

	public static void VerifyList(byte[] b)
	{
		byte[] array = (byte[])b.Clone();
		SignList(array);
		Require(Same(array, b), "CAFLIST checksum mismatch. No changes were made.");
	}

	public static void BackgroundCheck(byte[] b)
	{
		Require(b.Length == 960 && Encoding.ASCII.GetString(b, 0, 8) == "BackGrou" && U32(b, 12) == 26, "Unsupported career_background.bin layout.");
	}

	public static bool Reborn(string root)
	{
		if (root != null)
		{
			return GameEdition.ClientData(root) != null || Directory.Exists(Path.Combine(GameEdition.Inner(root), "DAT")) || GameEdition.IsMons(root);
		}
		return false;
	}

	public static string Saves(string root)
	{
		return GameEdition.Saves(root);
	}

	public static string Target(string root, string path)
	{
		return Path.Combine(Reborn(root) ? GameEdition.RebornFolder(root) : Path.Combine(root, "mods"), path);
	}

	public static string Identity(string root, Fighter f)
	{
		Func<string, string> func = (string p) => Hex(Encoding.UTF8.GetBytes(p.ToUpperInvariant() + "|" + f.Name + "|" + U32(f.Caf, 179188))).Substring(0, 24);
		if (f.Record != null)
		{
			return func(f.SelectionKey);
		}
		string text = func(f.PathName);
		if (Reborn(root) || !f.PathName.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		string text2 = func(EditorForm.LegacyRoot + f.PathName.Substring(root.Length));
		string path = Path.Combine(root, "UFC3-Editor-Settings");
		if (!Directory.Exists(path) || Directory.GetFiles(path, text + ".*").Length != 0 || Directory.GetFiles(path, text2 + ".*").Length <= 0)
		{
			return text;
		}
		return text2;
	}

	public static string Asset(string root, string path)
	{
		if (Reborn(root))
		{
			return Target(root, path);
		}
		string text = Path.Combine(root, "mods", path);
		if (!File.Exists(text))
		{
			return Path.Combine(root, "assets", path);
		}
		return text;
	}
}
