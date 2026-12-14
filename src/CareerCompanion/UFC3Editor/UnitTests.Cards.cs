using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

/// <summary>Fighter card tests on a made-up Reborn game with two fighters and a model of one square.</summary>
internal static partial class UnitTests
{
	private static void Cards(string temp)
	{
		Pixels picture = new Pixels(16, 16);
		for (int i = 0; i < 256; i++)
		{
			picture.Data[i * 4] = (byte)(i % 16 * 8);
			picture.Data[i * 4 + 1] = (byte)(i / 16 * 8);
			picture.Data[i * 4 + 2] = 200;
			picture.Data[i * 4 + 3] = (byte)((i % 16 < 8) ? 255 : 0);
		}
		Pixels back = Pixels.FromDds(Dds(16, picture.ToDxt5()));
		Check(Enumerable.Range(0, 256).Where((int i) => i % 16 < 8).All((int i) => Enumerable.Range(0, 4).All((int k) => Math.Abs(back.Data[i * 4 + k] - picture.Data[i * 4 + k]) < 20)) && Enumerable.Range(0, 256).Where((int i) => i % 16 >= 8).All((int i) => back.Data[i * 4 + 3] == 0), "Cards: a picture keeps its colours and its see-through parts in the game's format");
		int[] wrong = FighterCards.WrongCards.ToArray();
		Check(wrong.Distinct().Count() == wrong.Length && new int[4] { 10, 118, 171, 313 }.All(wrong.Contains) && !new int[3] { 13, 272, 1000 }.Any(wrong.Contains) && !FighterCards.Copies.Keys.Any(wrong.Contains), "Cards: the list of wrong cards has no doubles and leaves the right ones out");

		FighterModel model = new FighterModel(Model());
		Pixels drawn = model.Draw(64, 0, -10, 20);
		int centre = (32 * 64 + 32) * 4;
		Check(drawn.Data[centre + 3] == 255 && drawn.Data[centre + 2] > drawn.Data[centre] && drawn.Data[3] == 0, "Cards: a fighter model is drawn in its own colours on a see-through background");
		float before = model.Parts[0].Vertices[1];
		model.LowerArms(90);
		Check(Math.Abs(before - -5f) < 0.01 && Math.Abs(model.Parts[0].Vertices[0] - 5f) < 0.01 && Math.Abs(model.Parts[0].Vertices[1] - -5f) < 0.01, "Cards: an arm turns about its shoulder");

		byte[] face = Dds(128, new byte[16384]);
		byte[] pack = new byte[16 + 64];
		Binary.Put32(pack, 0, 2);
		byte[] packed = Enumerable.Concat(Encoding.ASCII.GetBytes("YZLI"), new byte[28]).ToArray();
		Encoding.ASCII.GetBytes("fc008").CopyTo(pack, 16);
		Encoding.ASCII.GetBytes("fc009").CopyTo(pack, 48);
		Binary.Put32(pack, 36, 32);
		Binary.Put32(pack, 40, 80);
		Binary.Put32(pack, 68, 32);
		Binary.Put32(pack, 72, 112);
		pack = pack.Concat(packed).Concat(packed).ToArray();
		byte[] changed = FighterCards.PutFaces(pack, new Dictionary<string, byte[]> { { "fc008", face } });
		Check(Binary.Same(FighterModel.Inflate(changed, (int)Binary.U32(changed, 40), (int)Binary.U32(changed, 36)), face) && Binary.Same(Binary.Slice(changed, 48, 96), Binary.Slice(pack, 48, 96)), "Cards: one packed face is replaced and the others stay as they were");

		string root = Path.Combine(temp, "Cards", "Undisputed Reborn 1.1");
		string data = Path.Combine(root, GameEdition.RebornData);
		string textures = Path.Combine(data, "DAT", "menu", "Textures");
		Put(data, "DAT", "static_x.mpc");
		Directory.CreateDirectory(Path.Combine(root, "Xenia Canary"));
		Directory.CreateDirectory(Path.Combine(data, ".ufc3mons-p11", "user", "Reborn-static-r9"));
		Directory.CreateDirectory(Path.Combine(textures, "facepack"));
		Directory.CreateDirectory(Path.Combine(data, "DAT", "chara", "008"));
		File.WriteAllBytes(Path.Combine(data, "DAT", "chara", "008", "008.pac"), Model());
		File.WriteAllBytes(Path.Combine(textures, "eventinterface.mpc"), CardFile(8, 13));
		File.WriteAllBytes(Path.Combine(textures, "facepack", "fighterFace.pac"), pack);
		foreach (string name in new string[3] { "008", "117", "118" })
		{
			File.WriteAllBytes(Path.Combine(textures, "facepack", "fc" + name + ".dds"), face);
		}
		string[] files = Directory.GetFiles(textures, "*", SearchOption.AllDirectories);
		string[] hashes = files.Select(FighterCards.Hash).ToArray();
		CardArchive old = new CardArchive(Path.Combine(textures, "eventinterface.mpc"));
		byte[] other = old.Get(13, "01.dds");
		Check(FighterCards.Fixed(root).Count == 0, "Cards: an untouched game has nothing to undo");
		bool stopped = false;
		try
		{
			FighterCards.Fix(root, new Dictionary<int, string>(), null, (int _) => false, checkGame: false);
		}
		catch (OperationCanceledException)
		{
			stopped = true;
		}
		Check(stopped && files.Select(FighterCards.Hash).SequenceEqual(hashes), "Cards: cancelling changes nothing");
		FighterCards.Result result = FighterCards.Fix(root, new Dictionary<int, string>(), null, null, checkGame: false);
		CardArchive now = new CardArchive(Path.Combine(textures, "eventinterface.mpc"));
		Check(result.Cards == 1 && result.Faces == 1 && !Binary.Same(now.Get(8, "00.dds"), now.Get(13, "00.dds")) && Binary.Same(now.Get(13, "01.dds"), other), "Cards: only the wrong fighter's card changes");
		Check(FighterCards.Fixed(root).Count == 3 && FighterCards.Originals(data) == FighterCards.Originals(root), "Cards: the originals are kept once for Reborn and UFC3MONS");
		bool refused = false;
		try
		{
			FighterCards.Fix(root, new Dictionary<int, string>(), null, null, checkGame: false);
		}
		catch (InvalidDataException)
		{
			refused = true;
		}
		Check(refused, "Cards: fixed cards are never kept as the originals");
		FighterCards.Restore(root, checkGame: false);
		Check(files.Select(FighterCards.Hash).SequenceEqual(hashes) && FighterCards.Fixed(root).Count == 0 && Directory.GetFiles(textures, "*", SearchOption.AllDirectories).Length == files.Length && Directory.GetFiles(FighterCards.Originals(root)).Length == 0, "Cards: undo puts every file back and cleans up");
	}

	private static byte[] Dds(int size, byte[] blocks)
	{
		byte[] file = new byte[128 + blocks.Length];
		Encoding.ASCII.GetBytes("DDS ").CopyTo(file, 0);
		BitConverter.GetBytes(124).CopyTo(file, 4);
		BitConverter.GetBytes(size).CopyTo(file, 12);
		BitConverter.GetBytes(size).CopyTo(file, 16);
		Encoding.ASCII.GetBytes("DXT5").CopyTo(file, 84);
		blocks.CopyTo(file, 128);
		return file;
	}

	/// <summary>A card archive where each fighter has three empty pictures.</summary>
	private static byte[] CardFile(params int[] ids)
	{
		int records = 1 + ids.Length * 4;
		byte[] table = new byte[records * 40];
		int card = 128 + 512 * 512;
		Action<int, uint, string, int> record = delegate(int index, uint kind, string name, int at)
		{
			Binary.Put32(table, index * 40, (int)kind);
			Encoding.ASCII.GetBytes(name).CopyTo(table, index * 40 + 4);
			Binary.Put32(table, index * 40 + 36, at);
		};
		record(0, (uint)ids.Length, "root", 1);
		for (int i = 0; i < ids.Length; i++)
		{
			record(1 + i, 3u, ids[i].ToString("D4"), 1 + ids.Length + i * 3);
			for (int j = 0; j < 3; j++)
			{
				record(1 + ids.Length + i * 3 + j, 0xFF000000u | (uint)(card / 32), CardArchive.Views[j], (i * 3 + j) * card);
			}
		}
		byte[] head = new byte[16];
		Binary.Put32(head, 0, table.Length);
		Binary.Put32(head, 8, 16);
		Binary.Put32(head, 12, 16 + table.Length);
		return head.Concat(table).Concat(Enumerable.Range(0, ids.Length * 3).SelectMany((int _) => Dds(512, new byte[512 * 512]))).ToArray();
	}

	/// <summary>A fighter pac with a red 10 x 10 square that hangs on the left upper arm, whose shoulder is the origin.</summary>
	private static byte[] Model()
	{
		byte[] m = new byte[1200];
		Action<int, int> number = (int at, int value) => Binary.Put32(m, at, value);
		Action<int, float> real = (int at, float value) => BitConverter.GetBytes(value).Reverse().ToArray().CopyTo(m, at);
		Encoding.ASCII.GetBytes("JBOY").CopyTo(m, 0);
		number(24, 1);
		number(28, 64 - 8);
		number(32, 3);
		number(40, 300 - 8);
		const int name = 64 + 124;
		number(64, 4);
		number(64 + 4, 1);
		number(64 + 8, 1);
		number(64 + 12, 2);
		number(name - 32, 1);
		number(name - 24, 1);
		number(name - 20, 600 - 4 - 8);
		number(name - 16, 800 - 8);
		number(name - 12, 900 - 8);
		Encoding.ASCII.GetBytes("yVFighterSkin").CopyTo(m, name);
		number(name + 32, 1000 - 8);
		number(name + 36, 4);
		string[] bones = new string[3] { "null", "Bip L UpperArm", "Bip R UpperArm" };
		for (int i = 0; i < 3; i++)
		{
			Encoding.ASCII.GetBytes(bones[i]).CopyTo(m, 300 + 80 * i);
			number(300 + 80 * i + 48, i - 1);
		}
		float[][] corners = new float[4][] { new float[2] { -5, -5 }, new float[2] { 5, -5 }, new float[2] { -5, 5 }, new float[2] { 5, 5 } };
		for (int i = 0; i < 4; i++)
		{
			real(600 + 28 * i, corners[i][0]);
			real(600 + 28 * i + 4, corners[i][1]);
			real(600 + 28 * i + 20, 1);
			real(800 + 8 * i + 4, 1);
			real(900 + 8 * i, 0.5f);
			real(900 + 8 * i + 4, 0.5f);
			m[1012 + 2 * i + 1] = (byte)i;
		}
		number(1004, 4);
		number(1008, 1012 - 8);
		Pixels red = new Pixels(4, 4);
		for (int i = 0; i < 16; i++)
		{
			red.Data[i * 4 + 2] = 220;
			red.Data[i * 4 + 3] = 255;
		}
		byte[] skin = Dds(4, red.ToDxt5());
		byte[] textures = new byte[64 + skin.Length];
		Encoding.ASCII.GetBytes("001_skin").CopyTo(textures, 16);
		Encoding.ASCII.GetBytes("dds").CopyTo(textures, 32);
		Binary.Put32(textures, 36, skin.Length);
		Binary.Put32(textures, 40, 64);
		skin.CopyTo(textures, 64);
		byte[] pac = new byte[1024];
		Encoding.ASCII.GetBytes("001").CopyTo(pac, 16);
		Encoding.ASCII.GetBytes("ymx").CopyTo(pac, 32);
		Binary.Put32(pac, 36, m.Length);
		Binary.Put32(pac, 40, 1024);
		Encoding.ASCII.GetBytes("all").CopyTo(pac, 48);
		Encoding.ASCII.GetBytes("tex").CopyTo(pac, 64);
		Binary.Put32(pac, 68, textures.Length);
		Binary.Put32(pac, 72, 1024 + m.Length);
		return pac.Concat(m).Concat(textures).ToArray();
	}
}
