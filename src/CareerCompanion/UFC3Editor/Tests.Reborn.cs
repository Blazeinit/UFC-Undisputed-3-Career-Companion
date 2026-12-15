using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

public static partial class Tests
{
	/// <summary>
	/// --edition-test &lt;Undisputed Reborn 1.1 folder&gt; &lt;output folder&gt;: reads the Reborn game and tries every kind
	/// of write on copies, once laid out for Xenia and once for UFC3MONS. The game folder is only read.
	/// </summary>
	public static void RunReborn(string game, string output)
	{
		Directory.CreateDirectory(output);
		try
		{
			Check(GameEdition.Kind(game) == GameKind.Reborn, "Reborn: the folder is recognised");
			Dictionary<int, Move> moves = MoveCatalog.Load(game);
			Roster roster = Roster.Load(game, moves);
			Check(moves.Count == 407 && roster.Fighters.Count > 300, "Reborn: " + moves.Count + " techniques and " + roster.Fighters.Count + " roster donors read");
			string save = EditorForm.SaveFiles(game).OrderByDescending(x => File.GetLastWriteTimeUtc(x)).FirstOrDefault((string x) => Path.GetFileName(x) == "CAFPRM.DAT" && Fighter.Open(x).Career);
			if (save == null)
			{
				log.Add("SKIPPED: no created career in the Reborn saves, so writes can't be tried.");
				return;
			}
			Layout(game, output, save, moves, roster, mons: false);
			Layout(game, output, save, moves, roster, mons: true);
		}
		catch (Exception ex)
		{
			log.Add("STOPPED: " + ex.Message);
			throw;
		}
		finally
		{
			File.WriteAllLines(Path.Combine(output, "TEST-RESULTS.txt"), log);
		}
	}

	private static void Layout(string game, string output, string save, Dictionary<int, Move> moves, Roster roster, bool mons)
	{
		string name = mons ? "UFC3MONS" : "Reborn (Xenia)";
		string top = Path.Combine(output, "fx" + Guid.NewGuid().ToString("N").Substring(0, 6));
		string root = mons ? Path.Combine(top, GameEdition.RebornData) : top;
		string data = Path.Combine(top, GameEdition.RebornData);
		string source = GameEdition.RebornFolder(game);
		string account = mons ? Path.Combine(data, ".ufc3mons-p11-test", "user", "Reborn-static-r9", "B13EBABEBABEBABE") : Path.Combine(top, "Xenia Canary", "content", "E03000004B821A46");
		string package = Path.Combine(account, "5451087D", "00000001", Path.GetFileName(Path.GetDirectoryName(save)));
		string system = Path.Combine(account, "5451087D", "00000001", "UFC2012_SYSTEM_DATA");
		try
		{
			foreach (string item in new string[5] { "DAT\\static_x.mpc", "DAT\\shop\\CredShop.pac", "DAT\\careermode\\career_param.bin", "DAT\\careermode\\career_background.bin", Shorts.Archive })
			{
				Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(data, item)));
				// The shared skin starts from the original, even when the game's own file has ink by now.
				File.Copy((item == Shorts.Archive) ? CareerLook.StockPath(game) : Path.Combine(source, item), Path.Combine(data, item));
			}
			Directory.CreateDirectory(package);
			Directory.CreateDirectory(system);
			foreach (string file in Directory.GetFiles(Path.GetDirectoryName(save)))
			{
				File.Copy(file, Path.Combine(package, Path.GetFileName(file)));
			}
			File.Copy(Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(save)), "UFC2012_SYSTEM_DATA", "CAFLIST.DAT"), Path.Combine(system, "CAFLIST.DAT"));
			Check(GameEdition.Kind(root) == (mons ? GameKind.Mons : GameKind.Reborn), name + ": the layout is recognised");
			string caf = EditorForm.SaveFiles(root).Single();
			Check(caf == Path.Combine(package, "CAFPRM.DAT"), name + ": the created fighter is found in its own saves");

			Fighter saved = Fighter.Open(caf);
			log.Add(name + ": " + saved.Name);
			string snapshot = Appearance.Snapshot(root, saved, "Career length test");
			Check(Binary.Same(File.ReadAllBytes(Path.Combine(snapshot, "Packages", Path.GetFileName(package), "CAFPRM.DAT")), saved.Caf), name + ": snapshot follows save layout");
			string schedule = Binary.Target(root, CareerLength.Asset);
			byte[] baseline = File.ReadAllBytes(schedule);
			int goal = CareerLength.Count(baseline) == 96 ? 144 : 96;
			CareerLength.CheckSaves(root, goal);
			string backup = Transactions.Apply(root, new Dictionary<string, byte[]> {{schedule,baseline}},
				new Dictionary<string, byte[]> {{schedule,CareerLength.Change(baseline,goal)}}, false, "Schedule");
			Check(CareerLength.Count(File.ReadAllBytes(Binary.Asset(root,CareerLength.Asset))) == goal, name + ": changed schedule read back");
			Transactions.Restore(root, Path.Combine(backup, "backup.txt"), false);
			Check(Binary.Same(baseline,File.ReadAllBytes(schedule)), name + ": schedule restored");

			// Ratings, through the same calls as Save fighter.
			Fighter fighter = Fighter.Open(caf);
			int[] stats = Binary.Slice(fighter.Caf, 172, 22).Select((byte x) => (int)x).ToArray();
			stats[0] = (stats[0] == 77) ? 78 : 77;
			string made = Transactions.Apply(root, fighter.Expected(), fighter.Output(fighter.Edit(stats, fighter.Caf[119273], new Dictionary<int, int>(), moves)), checkGame: false, "Ratings", fighter.Name);
			Check(Fighter.Open(caf).Caf[172] == stats[0], name + ": a rating edit is saved and reads back");
			Transactions.Restore(root, Path.Combine(made, "backup.txt"), checkGame: false);
			Check(Binary.Same(File.ReadAllBytes(caf), fighter.Caf), name + ": Restore backup undoes it byte for byte");

			// Stance and movement from Dominick Cruz, then back to the created-fighter one.
			byte[] cruz = FighterStyle.Roster(root, 146);
			Transactions.Apply(root, fighter.Expected(), FighterStyle.Apply(fighter, cruz), checkGame: false, "Stance from Dominick Cruz", fighter.Name);
			Fighter styled = Fighter.Open(caf);
			Check(Binary.Same(FighterStyle.Of(styled), cruz) && Binary.Same(Binary.Slice(styled.List, FighterStyle.InList(styled.Slot) + 128, 52), cruz) && Binary.Same(Binary.Slice(styled.Caf, 128, 179424 - 128), Binary.Slice(fighter.Caf, 128, 179424 - 128)), name + ": Cruz's stance and movement go in both copies and nothing else changes");
			Transactions.Apply(root, styled.Expected(), FighterStyle.Apply(styled, FighterStyle.Default), checkGame: false, "Default stance", fighter.Name);
			Check(FighterStyle.IsDefault(Fighter.Open(caf)), name + ": the created-fighter stance comes back");
			Transactions.Apply(root, Fighter.Open(caf).Expected(), new Dictionary<string, byte[]> { { caf, fighter.Caf }, { fighter.ListPath, fighter.List } }, checkGame: false, "Test cleanup", fighter.Name);

			// Reset moves: after a moves change, the moves from before it come back.
			byte[] startSave = File.ReadAllBytes(caf);
			Dictionary<int, int> levels = Enumerable.Range(0, 512).Where((int k) => startSave[1368 + k] >= 1 && startSave[1368 + k] <= 3).ToDictionary((int k) => k, (int k) => 3);
			levels[moves.Keys.First((int k) => !levels.ContainsKey(k))] = 3;
			Transactions.Apply(root, fighter.Expected(), fighter.Output(fighter.Edit(stats.Select((int x, int i) => (int)fighter.Caf[172 + i]).ToArray(), fighter.Caf[119273], levels, moves, importing: true)), checkGame: false, "Moves from Test", fighter.Name);
			Fighter changed = Fighter.Open(caf);
			StartingMoves.Found found = StartingMoves.Find(root, changed);
			Check(found != null && found.Count == levels.Count - 1, name + ": the moves from before the first change are found in the backups");
			Transactions.Apply(root, changed.Expected(), StartingMoves.Apply(changed, found.Save), checkGame: false, "Moves reset", fighter.Name);
			byte[] resetSave = File.ReadAllBytes(caf);
			Check(Binary.Same(Binary.Slice(resetSave, 1368, 512), Binary.Slice(startSave, 1368, 512)) && Binary.Same(Binary.Slice(resetSave, 1880, 512), Binary.Slice(startSave, 1880, 512)) && Binary.Same(Binary.Slice(resetSave, 296, 1024), Binary.Slice(startSave, 296, 1024)), name + ": Reset moves gives back levels, camps and experience");
			Transactions.Apply(root, Fighter.Open(caf).Expected(), new Dictionary<string, byte[]> { { caf, fighter.Caf } }, checkGame: false, "Test cleanup", fighter.Name);

			string original = Environment.GetEnvironmentVariable("U3CC_TEST_MAGAZINE");
			if (!string.IsNullOrEmpty(original)) {
				string magazine = Binary.Target(root,Magazine.Asset);
				Directory.CreateDirectory(Path.GetDirectoryName(magazine));
				File.Copy(Binary.Asset(game,Magazine.Asset),magazine);
				string art = Magazine.Apply(root, original, checkGame: false);
				Check(Binary.Same(File.ReadAllBytes(magazine), File.ReadAllBytes(original)), name + ": stock magazine installed");
				Transactions.Restore(root,Path.Combine(art,"backup.txt"),false);
				Check(Binary.Same(File.ReadAllBytes(magazine),File.ReadAllBytes(Binary.Asset(game,Magazine.Asset))),name + ": Reborn magazine restored");
			}

			if (!mons)
			{
				FixCards(game, root, roster);
			}

			// Shared game files: the CRED shop.
			string shop = Binary.Target(root, "DAT\\shop\\CredShop.pac");
			byte[] prices = File.ReadAllBytes(shop);
			if (Binary.Same(prices,Shop.Free(prices))) {
				Binary.Put32(prices,Shop.Prices(prices)[0],25000);
				File.WriteAllBytes(shop,prices);
			}
			made = Transactions.Apply(root, new Dictionary<string, byte[]> { { shop, prices } }, new Dictionary<string, byte[]> { { shop, Shop.Free(prices) } }, checkGame: false);
			Check(Shop.Prices(File.ReadAllBytes(shop)).All((int o) => Binary.U32(File.ReadAllBytes(shop), o) == 0), name + ": free training is written to the game's shop");
			Transactions.Restore(root, Path.Combine(made, "backup.txt"), checkGame: false);
			Check(Binary.Same(File.ReadAllBytes(shop), prices), name + ": the shop is restored");

			// Tattoos: the saved skin and, opted in, the shared skin.
			Shorts inked = Shorts.Skins(game, roster).FirstOrDefault((Shorts x) => StandardInk(x));
			Binary.Require(inked != null, "No roster skin with clear ink found.");
			SkinMap skin = SkinMap.Read(inked.Skin(), 0);
			double[] coverage = TattooInk.Coverage(skin, TattooInk.DefaultSensitivity);
			TattooPart part = (TattooPart)((coverage[1] >= coverage[0]) ? 1 : 0);
			string tex = Path.Combine(package, "CAFTEX.DAT");
			byte[] clean = File.ReadAllBytes(tex);
			byte[] worn = TattooInk.Apply(clean, skin, new TattooPart[1] { part }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false);
			Shorts.Verify(worn);
			string key = CareerLook.ArchivePath(root);
			byte[] before;
			byte[] after = CareerLook.Skin(root, (byte[] atlas) => TattooInk.Apply(atlas, skin, new TattooPart[1] { part }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false), new int[1] { CareerLook.PartIndex(part) }, out before);
			CareerLook.KeepOriginal(root);
			Check(Binary.Same(File.ReadAllBytes(CareerLook.KeptOriginal(root)), before), name + ": the original shared skin is kept before the first edit");
			made = Transactions.Apply(root, new Dictionary<string, byte[]> { { tex, clean }, { key, before } }, new Dictionary<string, byte[]> { { tex, worn }, { key, after } }, checkGame: false, "Tattoos", fighter.Name);
			Check(Binary.Same(File.ReadAllBytes(tex), worn) && Binary.Same(File.ReadAllBytes(key), after), name + ": " + inked.name.Split('/')[0].Trim() + "'s ink is written to the fighter and the shared skin");
			Check(new DirectoryInfo(made).GetFiles().Sum((FileInfo x) => x.Length) < 40000000, name + ": that backup stays small");
			byte[] now;
			Check(Binary.Same(CareerLook.Skin(root, null, new int[0], out now), before) && Binary.Same(now, after), name + ": the shared ink can be taken off again");
			Transactions.Restore(root, Path.Combine(made, "backup.txt"), checkGame: false);
			Check(Binary.Same(File.ReadAllBytes(tex), clean) && Binary.Same(File.ReadAllBytes(key), before), name + ": Restore backup undoes both");

			// Shorts design from Reborn's own roster.
			Shorts design = Shorts.Catalog(game, roster).First();
			byte[] dressed = design.Patch(clean);
			Binary.SignTexture(dressed);
			Shorts.Verify(dressed);
			Check(!Binary.Same(dressed, clean), name + ": " + design.name.Split('/')[0].Trim() + "'s shorts fit the saved texture");
			byte[] kit = CareerLook.ShortsDesign(root, fighter, dressed, out string style, out byte[] prior);
			Check(!Binary.Same(kit,prior), name + ": cut " + style + " changed");
			made = Transactions.Apply(root, new Dictionary<string, byte[]> {{tex,clean},{key,prior}}, new Dictionary<string,byte[]> {{tex,dressed},{key,kit}},false,"Career shorts");
			Check(Binary.Same(File.ReadAllBytes(key),kit) && Binary.Same(File.ReadAllBytes(tex),dressed), name + ": career shorts written to cut and save");
			Transactions.Restore(root,Path.Combine(made,"backup.txt"),false);
			Check(Binary.Same(File.ReadAllBytes(key),prior) && Binary.Same(File.ReadAllBytes(tex),clean),name + ": shorts restored");
		}
		finally
		{
			if (Directory.Exists(top))
			{
				Directory.Delete(top, recursive: true);
			}
		}
	}

	/// <summary>Fighter cards from the real fighter models, on a copy of the picture files (about 1 GB while it runs).</summary>
	private static void FixCards(string game, string root, Roster roster)
	{
		string source = Path.Combine(GameEdition.RebornFolder(game), "DAT\\menu\\Textures");
		string target = Path.Combine(GameEdition.RebornFolder(root), "DAT\\menu\\Textures");
		Directory.CreateDirectory(Path.Combine(target, "facepack"));
		foreach (string item in new string[5] { "eventinterface.mpc", "facepack\\fighterFace.pac", "facepack\\fc008.dds", "facepack\\fc117.dds", "facepack\\fc118.dds" })
		{
			File.Copy(Path.Combine(source, item), Path.Combine(target, item));
		}
		string[] files = Directory.GetFiles(target, "*", SearchOption.AllDirectories);
		string[] hashes = files.Select(FighterCards.Hash).ToArray();
		CardArchive before = new CardArchive(Path.Combine(source, "eventinterface.mpc"));
		// O'Malley keeps his skin in a shorts slot, 1006 copies Machida (23) and Aspinall (13) is not on the list.
		FighterCards.Result result = FighterCards.Fix(root, roster.NamesById, null, null, checkGame: false, only: new int[6] { 118, 150, 10, 23, 1006, 13 }, models: GameEdition.RebornFolder(game));
		CardArchive after = new CardArchive(Path.Combine(target, "eventinterface.mpc"));
		Check(result.Cards == 5 && result.Skipped.Count == 0 && result.Faces == 1, "Cards: " + result.Cards + " real fighters drawn from their models");
		Pixels smith = Pixels.FromDds(after.Get(118, "01.dds"));
		Check(smith.Data[3] == 0 && smith.Data[(150 * 512 + 256) * 4 + 3] == 255, "Cards: the fighter stands in the middle of a see-through card");
		Check(Binary.Same(Binary.Slice(after.Get(1006, "02.dds"), 128, 262144), Binary.Slice(after.Get(23, "02.dds"), 128, 262144)) && Binary.Same(after.Get(13, "00.dds"), before.Get(13, "00.dds")), "Cards: an alternate slot follows the main one and right cards stay");
		FighterCards.Restore(root, checkGame: false);
		Check(files.Select(FighterCards.Hash).SequenceEqual(hashes), "Cards: undo puts the real files back byte for byte");
	}

	private static bool StandardInk(Shorts shorts)
	{
		SkinMap skinMap = SkinMap.Read(shorts.Skin(), 0);
		if (!skinMap.Known)
		{
			return false;
		}
		double[] array = TattooInk.Coverage(skinMap, TattooInk.DefaultSensitivity);
		return Math.Max(array[0], array[1]) > 0.05;
	}
}
