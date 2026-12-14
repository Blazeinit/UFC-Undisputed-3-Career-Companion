using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

/// <summary>
/// Career mode builds a created fighter's skin at runtime from the shared parts in DAT\caf\cafdata_yz.mpc
/// (texture\to0\00001\&lt;part&gt;d.dds) and takes shorts from the shared design for the fighter's cut
/// (texture\tt0\&lt;cut&gt;\trd.dds), so edits to CAFTEX.DAT only show outside career. This class edits those
/// shared parts. Every created fighter uses them, so changes show on all created fighters in career mode.
/// </summary>
internal static class CareerLook
{
	/// <summary>Skin parts the tattoo tools may change (Shorts.Parts order): arms, torso, legs, hands. Never the face or feet.</summary>
	internal static readonly int[] InkParts = new int[7] { 0, 1, 2, 8, 9, 6, 7 };

	internal static string ArchivePath(string root)
	{
		return Binary.Target(root, Shorts.Archive);
	}

	/// <summary>
	/// The game's own archive (assets), never the mods copy: the mods copy may already hold career ink,
	/// and building on it would stack ink and make removal impossible.
	/// </summary>
	internal static string StockPath(string root)
	{
		if (Binary.Reborn(root))
		{
			// Reborn has no separate originals: use the copy kept before the first edit, or the live file while it is still untouched.
			string text2 = KeptOriginal(root);
			if (File.Exists(text2))
			{
				return text2;
			}
			Binary.Require(IsOriginal(ArchivePath(root)), "This game's shared skin file was already changed by something else, and there is no original to build on. Restore the original DAT\\caf\\cafdata_yz.mpc first.");
			return ArchivePath(root);
		}
		string text = Path.Combine(root, "assets", Shorts.Archive);
		return File.Exists(text) ? text : Binary.Asset(root, Shorts.Archive);
	}

	/// <summary>SHA-256 of the disc's cafdata_yz.mpc; Reborn 1.1 ships the same file.</summary>
	private const string OriginalHash = "4324276D41240830348EFB38E38891A2A453A937F34AED06E7EACE64354DB535";

	/// <summary>Where the original shared skin of a Reborn game is kept once the Companion has changed the live file.</summary>
	internal static string KeptOriginal(string root)
	{
		return Path.Combine(root, "UFC3-Editor-Settings", "originals", Path.GetFileName(Shorts.Archive));
	}

	private static bool IsOriginal(string path)
	{
		using FileStream inputStream = File.OpenRead(path);
		using System.Security.Cryptography.SHA256 sHA = System.Security.Cryptography.SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "") == OriginalHash;
	}

	/// <summary>
	/// Call right before writing the shared file. For a Reborn game, keeps one copy of the original (about 390 MB)
	/// so ink can always be removed and backups stay small. Does nothing for the Recomp, which has assets.
	/// </summary>
	internal static void KeepOriginal(string root)
	{
		if (!Binary.Reborn(root) || File.Exists(KeptOriginal(root)))
		{
			return;
		}
		string text = KeptOriginal(root);
		string text2 = text + ".tmp";
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		try
		{
			File.Copy(ArchivePath(root), text2, overwrite: true);
			Binary.Require(IsOriginal(text2), "The original shared skin could not be kept, so nothing was changed.");
			File.Move(text2, text);
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	/// <summary>A 2048 × 2048 DXT5 DDS (header at 0) laid out like a created fighter's skin, assembled from the stock shared parts.</summary>
	internal static byte[] StockAtlas(string stock, out byte[][] tiles)
	{
		byte[] array = new byte[5570688];
		Array.Copy(new byte[4] { 68, 68, 83, 32 }, array, 4);
		BitConverter.GetBytes(124).CopyTo(array, 4);
		BitConverter.GetBytes(2048).CopyTo(array, 12);
		BitConverter.GetBytes(2048).CopyTo(array, 16);
		BitConverter.GetBytes(4).CopyTo(array, 28);
		Array.Copy(new byte[4] { 68, 88, 84, 53 }, 0, array, 84, 4);
		tiles = new byte[Shorts.Parts.Length][];
		using FileStream fileStream = File.OpenRead(stock);
		byte[] archive = Read(fileStream, 0, 198656);
		for (int i = 0; i < Shorts.Parts.Length; i++)
		{
			int room;
			int num = Shorts.SkinSlot(archive, i, out room);
			tiles[i] = Shorts.InflatePart(Read(fileStream, num, room), 0, room, i);
			Shorts.AtlasCopy(array, tiles[i], i, extract: false);
		}
		return array;
	}

	/// <summary>
	/// Writes the given parts of an edited atlas into the archive (all other parts go back to stock), keeping
	/// each part inside its slot. Returns the new archive bytes.
	/// </summary>
	internal static byte[] WriteSkin(byte[] archive, string stock, byte[] atlas, IEnumerable<int> parts)
	{
		Binary.Require(archive.Length == 387348480 && atlas.Length == 5570688, "Unsupported skin archive.");
		HashSet<int> hashSet = new HashSet<int>(parts);
		byte[] array = (byte[])archive.Clone();
		using FileStream fileStream = File.OpenRead(stock);
		Binary.Require(fileStream.Length == archive.Length, "The stock archive size differs.");
		byte[] archive2 = Read(fileStream, 0, 198656);
		foreach (int inkPart in InkParts)
		{
			int room;
			int num = Shorts.SkinSlot(archive, inkPart, out room);
			Binary.Require(num == Shorts.SkinSlot(archive2, inkPart, out var room2) && room == room2, "The shared skin layout changed.");
			byte[] array2 = Read(fileStream, num, room);
			if (!hashSet.Contains(inkPart))
			{
				Buffer.BlockCopy(array2, 0, array, num, room);
				continue;
			}
			byte[] array3 = Shorts.InflatePart(array2, 0, room, inkPart);
			Shorts.AtlasCopy(atlas, array3, inkPart, extract: true);
			Shorts.PutPart(array, num, room, array2, array3, inkPart);
		}
		return array;
	}

	/// <summary>The skin atlas assembled from an archive held in memory (for checks and previews).</summary>
	internal static byte[] Atlas(byte[] archive)
	{
		string text = Path.Combine(Path.GetTempPath(), "u3cc-career-" + Guid.NewGuid().ToString("N") + ".mpc");
		try
		{
			File.WriteAllBytes(text, archive);
			return StockAtlas(text, out var _);
		}
		finally
		{
			File.Delete(text);
		}
	}

	/// <summary>The shared skin part (Shorts.Parts index) for a tattoo part. Both use texture sides.</summary>
	internal static int PartIndex(TattooPart part)
	{
		return part switch
		{
			TattooPart.LeftArm => 0,
			TattooPart.RightArm => 1,
			TattooPart.Torso => 2,
			TattooPart.LeftLeg => 8,
			TattooPart.RightLeg => 9,
			TattooPart.LeftHand => 6,
			_ => 7,
		};
	}

	/// <summary>The archive to edit: the mods copy if there is one, otherwise the stock archive.</summary>
	internal static byte[] Current(string root, out byte[] expected)
	{
		string path = ArchivePath(root);
		expected = Transactions.ReadMaybe(path);
		return expected ?? File.ReadAllBytes(StockPath(root));
	}

	/// <summary>
	/// The shared skin with <paramref name="stamp"/>'s ink on the stock parts (other ink parts back to stock).
	/// With a null stamp, every arm, torso, leg and hand part goes back to stock.
	/// </summary>
	internal static byte[] Skin(string root, Func<byte[], byte[]> stamp, IEnumerable<int> parts, out byte[] expected)
	{
		string stock = StockPath(root);
		byte[] archive = Current(root, out expected);
		byte[] atlas = StockAtlas(stock, out var _);
		if (stamp == null)
		{
			return WriteSkin(archive, stock, atlas, new int[0]);
		}
		return WriteSkin(archive, stock, stamp(atlas), parts);
	}

	/// <summary>The archive with a created fighter's saved shorts design (from CAFTEX.DAT) as the shared design for its cut.</summary>
	internal static byte[] ShortsDesign(string root, Fighter fighter, byte[] caftex, out string cut, out byte[] expected)
	{
		cut = Shorts.Style(fighter);
		byte[] archive = Current(root, out expected);
		return Shorts.ReplaceStyle(archive, cut, Binary.Slice(caftex, 6963520, 696448));
	}

	private static byte[] Read(FileStream file, int pos, int size)
	{
		Binary.Require(pos >= 0 && size > 0 && pos + size <= file.Length, "Invalid shared archive.");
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
}
