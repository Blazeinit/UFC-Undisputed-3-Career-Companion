using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

/// <summary>
/// A fighter's stance and movement style. Every fighter has a 276-byte profile: roster fighters in the "plpm" table
/// of DAT\static_x.mpc, a created fighter at byte 179296 of CAFPRM.DAT and again in its CAFLIST.DAT slot.
/// Bytes 128 to 175 hold twelve stance animation sets (three for each of four positions) and bytes 176 to 179 the
/// movement set. A created fighter has the generic ones; copying a roster fighter's gives his stance and footwork.
/// </summary>
internal static class FighterStyle
{
	internal const int Size = 276;

	internal const int InSave = 179296;

	private const int Start = 128;

	private const int Length = 52;

	internal static int InList(int slot)
	{
		return 224 + slot * 8864;
	}

	/// <summary>The style every created fighter starts with.</summary>
	internal static byte[] Default
	{
		get
		{
			byte[] style = new byte[Length];
			for (int i = 0; i < 4; i++)
			{
				Binary.Put32(style, i * 12, 0x17D6BE4E);
			}
			return style;
		}
	}

	/// <summary>A roster fighter's style, or null when the fighter has no profile.</summary>
	internal static byte[] Roster(string root, int id)
	{
		byte[] data = File.ReadAllBytes(Binary.Asset(root, "DAT\\static_x.mpc"));
		int table = UFC3Editor.Roster.Table(data, "plpm");
		int count = (int)Binary.U32(data, table);
		for (int i = 0; i < count; i++)
		{
			int at = table + 16 + i * Size;
			Binary.Require(at + Size <= data.Length, "Invalid fighter table.");
			if (Binary.U16(data, at) == id)
			{
				byte[] style = Binary.Slice(data, at + Start, Length);
				Binary.Require(Binary.U32(style, 48) != 0 && Enumerable.Range(0, 4).All((int k) => Binary.U32(style, k * 12) != 0), "This fighter has no stance and movement style of his own.");
				return style;
			}
		}
		return null;
	}

	internal static byte[] Of(Fighter fighter)
	{
		return Binary.Slice(fighter.Caf, InSave + Start, Length);
	}

	internal static bool IsDefault(Fighter fighter)
	{
		return Binary.Same(Of(fighter), Default);
	}

	/// <summary>The fighter's two files with <paramref name="style"/> written into both copies of the profile.</summary>
	internal static Dictionary<string, byte[]> Apply(Fighter fighter, byte[] style)
	{
		Binary.Require(fighter.Record == null && !fighter.Pending, "Stance and movement can be copied to created fighters only.");
		Binary.Require(style != null && style.Length == Length, "Unknown style.");
		Binary.Require(Binary.Same(Binary.Slice(fighter.Caf, InSave + Start, Length), Binary.Slice(fighter.List, InList(fighter.Slot) + Start, Length)), "The two copies of this fighter's style differ. Load and save the fighter in the game first.");
		byte[] save = (byte[])fighter.Caf.Clone();
		byte[] list = (byte[])fighter.List.Clone();
		Array.Copy(style, 0, save, InSave + Start, Length);
		Array.Copy(style, 0, list, InList(fighter.Slot) + Start, Length);
		Binary.SignCaf(save);
		Binary.SignList(list);
		return new Dictionary<string, byte[]>
		{
			{ fighter.PathName, save },
			{ fighter.ListPath, list }
		};
	}
}
