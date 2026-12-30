using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UFC3Editor;

/// <summary>Game switcher tests on fake Recomp, Reborn and UFC3MONS folders.</summary>
internal static partial class UnitTests
{
	private static void Put(params string[] path)
	{
		string text = Path.Combine(path);
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		File.WriteAllText(text, "x");
	}

	private static void Editions(string temp)
	{
		GameEdition.ClientHome = Path.Combine(temp, "no-client");
		// 128 x 128 DXT1: 1024 blocks. A portrait: an empty surround, normal blocks, some reversed ones on the edge.
		byte[] portrait = new byte[8192];
		byte[] noise = new byte[8192];
		for (int i = 0; i < 8192; i += 8)
		{
			bool edge = i % 64 == 0;
			if (i >= 4096)
			{
				portrait[i + (edge ? 3 : 1)] = 200;
				portrait[i + (edge ? 1 : 3)] = 90;
			}
			noise[i + 1] = (byte)(i % 100);
			noise[i + 3] = 220;
		}
		Check(!Portrait.Scrambled(portrait, 0, 128) && Portrait.Scrambled(noise, 0, 128) && !Portrait.Scrambled(new byte[8192], 0, 128), "Portrait: a thumbnail saved as noise is told apart from a real one");
		string library = Path.Combine(temp, "Library");
		string recomp = Path.Combine(library, "Recomp-v1");
		string program = Path.Combine(library, "UFC3MONS");
		string reborn = Path.Combine(program, "Undisputed Reborn 1.1");
		string mons = Path.Combine(reborn, GameEdition.RebornData);
		Put(recomp, "ufc3.exe");
		Put(recomp, "assets", "DAT", "static_x.mpc");
		Put(program, "UFC3.exe");
		Put(program, "data", "ufc3-launcher-l1.exe");
		Put(mons, "DAT", "static_x.mpc");
		Check(GameEdition.Kind(recomp) == GameKind.Recomp, "Games: the Recomp folder");
		Check(GameEdition.Kind(reborn) == GameKind.None && GameEdition.Kind(mons) == GameKind.None, "Games: Reborn files without Xenia or UFC3MONS saves aren't a game yet");
		Directory.CreateDirectory(Path.Combine(reborn, "Xenia Canary"));
		Directory.CreateDirectory(Path.Combine(mons, ".ufc3mons-p11", "user", "Reborn-static-r9"));
		Check(GameEdition.Kind(reborn) == GameKind.Reborn && GameEdition.Kind(mons) == GameKind.Mons && GameEdition.Kind(program) == GameKind.None, "Games: Reborn and UFC3MONS are told apart");
		Check(Binary.Reborn(reborn) && Binary.Reborn(mons) && !Binary.Reborn(recomp), "Games: both use Reborn's game files");
		Check(Binary.Saves(recomp) == Path.Combine(recomp, "userdata") && Binary.Saves(reborn) == Path.Combine(reborn, "Xenia Canary\\content") && Binary.Saves(mons) == Path.Combine(mons, ".ufc3mons-p11", "user", "Reborn-static-r9"), "Games: each has its own saves");
		Check(Binary.Asset(reborn, "DAT\\a.bin") == Path.Combine(mons, "DAT\\a.bin") && Binary.Asset(mons, "DAT\\a.bin") == Path.Combine(mons, "DAT\\a.bin") && Binary.Target(recomp, "DAT\\a.bin") == Path.Combine(recomp, "mods", "DAT\\a.bin"), "Games: game files resolve for each layout");
		Check(GameEdition.Resolve(program) == mons && GameEdition.Resolve(reborn) == reborn && GameEdition.Resolve(recomp + "\\") == recomp && GameEdition.Resolve(temp) == null, "Games: picking the UFC3MONS folder opens its Reborn game");
		Check(GameEdition.MonsProgram(mons) == program, "Games: UFC3.exe is found above the game folder");
		string settings = Path.Combine(temp, "mons-settings");
		Directory.CreateDirectory(settings);
		File.WriteAllLines(Path.Combine(settings, "sources.ini"), new string[4] { "selected=0", "path0=" + mons, "path1=", "path2=C:\\missing.iso" });
		Check(GameEdition.MonsSources(settings).SequenceEqual(new string[1] { mons }), "Games: UFC3MONS's source list is read, ISO and empty entries left out");
		List<string> found = GameEdition.Detect(library, new string[3] { recomp, null, recomp + "\\" }, settings);
		Check(found.SequenceEqual(new string[3] { recomp, reborn, mons }), "Games: all three are listed once, Recomp first");
		string chosen = Path.Combine(temp, "memory", "games.txt");
		Check(!RootMemory.GamesChosen(chosen) && RootMemory.LoadGames(chosen).Count == 0, "Games: a new PC asks for its games");
		RootMemory.SaveGames(new string[2] { recomp + "\\", mons }, chosen);
		Check(RootMemory.GamesChosen(chosen) && RootMemory.LoadGames(chosen).SequenceEqual(new string[3] { recomp, mons, reborn }), "Games: the games found are remembered, UFC3MONS with its Reborn folder");
		Check(GameEdition.Detect(Path.Combine(temp, "nowhere"), RootMemory.LoadGames(chosen), Path.Combine(temp, "no-settings")).Count == 3, "Games: games outside the usual folder stay in the switcher");
		RootMemory.SaveGames(new string[0], chosen);
		Check(RootMemory.GamesChosen(chosen) && RootMemory.LoadGames(chosen).Count == 0, "Games: an empty choice is remembered too");
		Check(GameEdition.IsGameProcess("UFC3") && GameEdition.IsGameProcess("ufc3-launcher-l1") && GameEdition.IsGameProcess("ufc3-original-v48") && GameEdition.IsGameProcess("xenia_canary") && !GameEdition.IsGameProcess("UFC Undisputed 3 Career Companion") && !GameEdition.IsGameProcess("explorer"), "Games: every game's process is recognised as running");
	}
}
