using System.IO;
using System.Linq;

namespace UFC3Editor;

/// <summary>Game-folder memory tests on a fake Recomp folder.</summary>
internal static partial class UnitTests
{
	private static void GameFolderMemory(string temp)
	{
		string game = Path.Combine(temp, "Recomp");
		Directory.CreateDirectory(Path.Combine(game, "assets", "DAT"));
		Directory.CreateDirectory(Path.Combine(game, "CareerCompanion"));
		File.WriteAllText(Path.Combine(game, "ufc3.exe"), "MZ");
		File.WriteAllText(Path.Combine(game, "assets", "DAT", "static_x.mpc"), "x");
		string store = Path.Combine(temp, "memory", "game-folder.txt");
		Check(RootMemory.IsGame(game) && !RootMemory.IsGame(temp) && !RootMemory.IsGame(null), "Folder: a Recomp folder is recognised by ufc3.exe and its assets");
		Check(RootMemory.Load(store) == null, "Folder: nothing remembered yet");
		RootMemory.Save(game + "\\", store);
		Check(RootMemory.Load(store) == game, "Folder: remembered folder read back");
		Check(RootMemory.Candidates(Path.Combine(game, "CareerCompanion"), null).Contains(game), "Folder: the EXE inside <game>\\CareerCompanion finds its game");
		Check(RootMemory.Candidates(Path.Combine(temp, "elsewhere"), game).Contains(game), "Folder: the default Recomp folder is tried");
		File.Delete(Path.Combine(game, "ufc3.exe"));
		Check(RootMemory.Load(store) == null, "Folder: a remembered folder that lost the game is ignored");
		Check(!RootMemory.Candidates(Path.Combine(game, "CareerCompanion"), game).Contains(game), "Folder: folders without the game are never opened");
		// Arena base files: after a Recomp update, the updater's backup of the replaced file is used.
		string arena = Path.Combine(temp, "ArenaGame");
		string older = Path.Combine(arena, "update-backups", "20261208-140446-to-v1.3.0");
		string newer = Path.Combine(arena, "update-backups", "20261209-115546-to-v1.3.1");
		Directory.CreateDirectory(older);
		Directory.CreateDirectory(newer);
		File.WriteAllText(Path.Combine(arena, "ufc3.exe"), "recomp 1.3.1");
		File.WriteAllText(Path.Combine(older, "ufc3.exe"), "recomp 1.2.2");
		File.WriteAllText(Path.Combine(newer, "ufc3.exe"), "recomp 1.3.0");
		string want = Package.Digest(Path.Combine(newer, "ufc3.exe")).Replace("-", "");
		Check(EditorForm.ArenaBase(arena, "ufc3.exe", want) == Path.Combine(newer, "ufc3.exe"), "Arena: the 1.3.0 file is found in update-backups after a Recomp update");
		Check(EditorForm.ArenaBase(arena, "ufc3.exe", Package.Digest(Path.Combine(arena, "ufc3.exe")).Replace("-", "")) == Path.Combine(arena, "ufc3.exe"), "Arena: a matching file in the game folder is used directly");
		File.Delete(Path.Combine(newer, "ufc3.exe"));
		Check(EditorForm.ArenaBase(arena, "ufc3.exe", want) == null, "Arena: no matching copy means no build");
		// Big mods files are backed up as the chunks that differ from the game's own copy.
		string deltaRoot = Path.Combine(temp, "DeltaGame");
		string original = Path.Combine(deltaRoot, "assets", "DAT", "caf", "big.mpc");
		string modded = Path.Combine(deltaRoot, "mods", "DAT", "caf", "big.mpc");
		string folder = Path.Combine(deltaRoot, "backup");
		Directory.CreateDirectory(Path.GetDirectoryName(original));
		Directory.CreateDirectory(Path.GetDirectoryName(modded));
		Directory.CreateDirectory(folder);
		byte[] stock = new byte[Transactions.DeltaMin + 100000];
		for (int i = 0; i < stock.Length; i += 4099)
		{
			stock[i] = (byte)(i * 7);
		}
		File.WriteAllBytes(original, stock);
		byte[] edited = (byte[])stock.Clone();
		edited[5] = 1;
		edited[9000000] = 2;
		edited[edited.Length - 1] = 3;
		Transactions.WriteBackup(deltaRoot, folder, 0, modded, edited);
		Check(!File.Exists(Path.Combine(folder, "0.bin")) && new FileInfo(Path.Combine(folder, "0.delta")).Length < 300000, "Backup: a big mods file is stored as its changed chunks (" + new FileInfo(Path.Combine(folder, "0.delta")).Length / 1024 + " KB)");
		Check(Binary.Same(Transactions.ReadBackup(deltaRoot, folder, 0), edited), "Backup: the chunks rebuild the exact file");
		byte[] small = new byte[100];
		small[0] = 1;
		Transactions.WriteBackup(deltaRoot, folder, 1, modded, small);
		Check(File.Exists(Path.Combine(folder, "1.bin")) && Binary.Same(Transactions.ReadBackup(deltaRoot, folder, 1), small), "Backup: small files are stored whole");
		stock[123] = 99;
		File.WriteAllBytes(original, stock);
		bool refused = false;
		try
		{
			Transactions.ReadBackup(deltaRoot, folder, 0);
		}
		catch (InvalidDataException)
		{
			refused = true;
		}
		Check(refused, "Backup: a changed game original is refused instead of rebuilding a wrong file");
		Check(Transactions.ReadBackup(deltaRoot, folder, 5) == null, "Backup: a missing part reads as nothing");
		// Direct launches (no launcher) must still load the mod pack, or modded saves can crash a match.
		Check(RecompConfig.LaunchArguments(arena, new string[0]) == "", "Launch: no mods folder, no mods argument");
		Directory.CreateDirectory(Path.Combine(arena, "mods"));
		Check(RecompConfig.LaunchArguments(arena, new string[1] { "resolution_scale = 2" }) == "--mods_enabled=true", "Launch: mods load when ufc3.toml doesn't say");
		Check(RecompConfig.LaunchArguments(arena, new string[1] { "mods_enabled = true" }) == "--mods_enabled=true", "Launch: mods load when ufc3.toml turns them on");
		Check(RecompConfig.LaunchArguments(arena, new string[1] { "mods_enabled = false" }) == "", "Launch: mods stay off when ufc3.toml turns them off");
	}
}
