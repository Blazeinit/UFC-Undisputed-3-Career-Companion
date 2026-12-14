using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

internal sealed class CareerRecord
{
	internal string Name;

	internal string FileName;

	internal int Bank;

	internal int Slot;

	internal int Id;

	internal byte[] Listing;

	internal int Index => 96 + 29312 * Bank + 976 * Slot;

	internal int Start => 128 + 154900 * Slot;

	internal string FileData => Path.Combine(Path.GetDirectoryName(FileName), "CARO" + Bank.ToString("000") + ".DAT");

	/// <summary>True for Undisputed Reborn's roster-career index (version 8), which the Companion can't edit.</summary>
	internal static bool RebornIndex(byte[] data)
	{
		return data.Length == 1368032 && Binary.U32(data, 32) == 8;
	}

	internal static IEnumerable<CareerRecord> Read(string file, byte[] data)
	{
		Binary.Require(data.Length == 205248 && Binary.U32(data, 32) == 7, "Unknown career index.");
		byte[] copy = (byte[])data.Clone();
		Binary.SealCareer(copy, list: true);
		Binary.Require(Binary.Same(copy, data), "Career index checksum mismatch. Save again in Recomp.");
		for (int i = 0; i < 210; i++)
		{
			CareerRecord c = new CareerRecord
			{
				Bank = i / 30,
				Slot = i % 30,
				FileName = file,
				Listing = data
			};
			int p = c.Index;
			Binary.Require(Binary.U16(data, p) == c.Slot, "Unsupported career index order.");
			if (Binary.U16(data, p + 2) != 0)
			{
				c.Id = (int)Binary.U32(data, p + 4);
				c.Name = (Binary.Name(data, p + 16, 50) + " " + Binary.Name(data, p + 66, 25)).Trim();
				if (c.Name.Length == 0)
				{
					c.Name = "Unnamed fighter";
				}
				yield return c;
			}
		}
	}

	internal void Validate(byte[] data)
	{
		byte[] array = (byte[])data.Clone();
		Binary.SealCareer(array, list: false);
		Binary.Require(Binary.Same(array, data), "Career file checksum mismatch.");
		Binary.Require(Id > 0 && Binary.U16(data, Start + 1208) == Id && Binary.U16(Listing, Index + 2) == 8 && Binary.Same(Binary.Slice(data, Start + 20, 22), Binary.Slice(Listing, Index + 160, 22)), "Career identity or ratings differ. Editing is locked.");
	}

	internal Fighter Project(byte[] bank, string game)
	{
		Validate(bank);
		byte[] array = new byte[200688];
		Buffer.BlockCopy(bank, Start, array, 152, 154900);
		Buffer.BlockCopy(Listing, Index, array, 179184, 976);
		Buffer.BlockCopy(array, 1368, array, 178660, 512);
		Binary.Require(array[119273] <= 100 && array[121550] <= 60 && Binary.U16(array, 121548) == 1000, "Unknown career layout.");
		Fighter fighter = new Fighter();
		fighter.Record = this;
		fighter.Name = Name;
		fighter.Slot = Slot;
		fighter.Career = true;
		fighter.Caf = array;
		fighter.List = Listing;
		fighter.RawBank = bank;
		fighter.PathName = FileData;
		fighter.ListPath = FileName;
		fighter.GameFolder = game;
		Fighter fighter2 = fighter;
		fighter2.PhotoFile = Path.Combine(game, "UFC3-Editor-Settings", Binary.Identity(game, fighter2) + ".portrait.png");
		return fighter2;
	}

	internal Dictionary<string, byte[]> Pack(byte[] bank, byte[] projection)
	{
		Binary.Require(projection.Length == 200688 && projection[119273] <= 100 && Binary.U16(projection, 1360) == Id, "Roster identity or action count changed.");
		Dictionary<string, byte[]> dictionary = Change(bank, Binary.Slice(projection, 172, 22));
		byte[] array = dictionary[FileData];
		int[][] array2 = new int[4][]
		{
			new int[2] { 296, 1024 },
			new int[2] { 1368, 512 },
			new int[2] { 1880, 512 },
			new int[2] { 119273, 1 }
		};
		foreach (int[] array3 in array2)
		{
			Buffer.BlockCopy(projection, array3[0], array, Start + array3[0] - 152, array3[1]);
		}
		Binary.SealCareer(array, list: false);
		Fighter fighter = Read(FileName, dictionary[FileName]).Single((CareerRecord x) => x.Index == Index).Project(array, ".");
		int[][] array4 = new int[4][]
		{
			new int[2] { 172, 22 },
			new int[2] { 296, 1024 },
			new int[2] { 1368, 1024 },
			new int[2] { 119273, 1 }
		};
		foreach (int[] array5 in array4)
		{
			Binary.Require(Binary.Same(Binary.Slice(fighter.Caf, array5[0], array5[1]), Binary.Slice(projection, array5[0], array5[1])), "Roster write verification failed.");
		}
		return dictionary;
	}

	internal Dictionary<string, byte[]> Change(byte[] data, byte[] values)
	{
		Validate(data);
		Binary.Require(values.Length == 22, "Expected 22 ratings.");
		byte[] array = (byte[])Listing.Clone();
		byte[] array2 = (byte[])data.Clone();
		values.CopyTo(array, Index + 160);
		values.CopyTo(array2, Start + 20);
		Binary.SealCareer(array, list: true);
		Binary.SealCareer(array2, list: false);
		Read(FileName, array).Single((CareerRecord x) => x.Index == Index).Validate(array2);
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		dictionary.Add(FileName, array);
		dictionary.Add(FileData, array2);
		return dictionary;
	}
}
