using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

/// <summary>
/// Tests that need no game files: run "Career Companion.exe --unit-test [output folder]".
/// The game-dependent checks are in Tests (--self-test).
/// </summary>
internal static partial class UnitTests
{
	private static readonly List<string> log = new List<string>();

	private static int failed;

	private static void Check(bool ok, string name)
	{
		log.Add((ok ? "PASS: " : "FAIL: ") + name);
		if (!ok)
		{
			failed++;
		}
	}

	private static void Throws(Action action, string name)
	{
		bool threw = false;
		try
		{
			action();
		}
		catch
		{
			threw = true;
		}
		Check(threw, name);
	}

	/// <summary>Runs every test, writes unit-tests.txt to <paramref name="output"/>, returns the failure count.</summary>
	internal static int Run(string output)
	{
		log.Clear();
		failed = 0;
		string temp = Path.Combine(Path.GetTempPath(), "u3cc-unit-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(temp);
		try
		{
			GuestBaseLog();
			RecompSettings(temp);
			CareerSchedule();
			Profiles(temp);
			Tattoos();
			GameFolderMemory(temp);
			Editions(temp);
			Updates(temp);
			Cards(temp);
		}
		catch (Exception ex)
		{
			Check(false, "Unexpected exception: " + ex);
		}
		finally
		{
			try
			{
				Directory.Delete(temp, recursive: true);
			}
			catch (IOException)
			{
			}
		}
		log.Add(failed == 0 ? "ALL PASSED (" + log.Count + ")" : failed + " FAILED");
		Directory.CreateDirectory(output);
		File.WriteAllLines(Path.Combine(output, "unit-tests.txt"), log);
		return failed;
	}

	private static void GuestBaseLog()
	{
		Check(GameProcess.ParseBaseLine("[i] Guest memory arena mapped: virtual base 0x0000000100000000, physical base 0x0000000200000000") == 0x100000000L, "Log: SDK wording before Sep 30 2026");
		Check(GameProcess.ParseBaseLine("2026-12-08 12:00:01 [system] guest memory mapped at virtual base 0x0000000400000000, physical base 0x0000000500000000") == 0x400000000L, "Log: current SDK wording");
		Check(GameProcess.ParseBaseLine("Guest memory mapped at virtual base 0x0000000100000000, physical base 0x0000000200000000") == 0x100000000L, "Log: Doxygen-era wording");
		Check(GameProcess.ParseBaseLine("physical base 0x0000000200000000") == 0, "Log: unrelated line ignored");
		Check(GameProcess.ParseBaseLine(null) == 0, "Log: null line ignored");
		Check(GuestAddress.CareerManager == 0x8335D4A0, "Guest address: career manager matches the Recomp source");
	}

	private static void RecompSettings(string temp)
	{
		string[] lines = new string[5]
		{
			"# ufc3.toml",
			"ufc3_render_scale = 2",
			"user_data_root = \"D:\\\\Games\\\\UDB\\\\userdata\"",
			"#ufc3_career_fights = 96",
			"ufc3_career_fights_extra = 7"
		};
		Check(RecompConfig.Get(lines, "ufc3_render_scale") == "2", "TOML: plain value");
		Check(RecompConfig.Get(lines, "user_data_root") == "D:\\Games\\UDB\\userdata", "TOML: escaped Windows path");
		Check(RecompConfig.Get(lines, RecompConfig.CareerFightsKey) == null, "TOML: commented line and longer key ignored");
		Check(RecompConfig.CareerFights(lines) == 48, "TOML: career length defaults to 48");
		string[] set = RecompConfig.Set(lines, RecompConfig.CareerFightsKey, "144");
		Check(set.Length == lines.Length + 1 && set[set.Length - 1] == "ufc3_career_fights = 144", "TOML: new setting appended");
		Check(RecompConfig.CareerFights(set) == 144, "TOML: career length read back");
		string[] again = RecompConfig.Set(set, RecompConfig.CareerFightsKey, "96");
		Check(again.Length == set.Length && RecompConfig.CareerFights(again) == 96, "TOML: existing setting replaced in place");
		Check(lines.Take(5).SequenceEqual(again.Take(5)), "TOML: other lines untouched");
		Check(RecompConfig.CareerFights(new string[1] { "ufc3_career_fights = 100 # comment" }) == 100, "TOML: trailing comment");
		Check(RecompConfig.CareerFights(new string[1] { "ufc3_career_fights = 97" }) == 96, "TOML: rounds like the game");
		Check(RecompConfig.CareerFights(new string[1] { "ufc3_career_fights = 500" }) == 192, "TOML: capped at 192");
		Check(RecompConfig.CareerFights(new string[1] { "ufc3_career_fights = 20" }) == 48, "TOML: below stock is stock");
		byte[] bytes = new byte[6] { 1, 2, 3, 4, 5, 6 };
		Check(Binary.Same(Binary.Slice(bytes, 2, 3), new byte[3] { 3, 4, 5 }), "Slice: middle bytes");
		Check(Binary.Same(Binary.Slice(bytes, 4, 10), new byte[2] { 5, 6 }), "Slice: a range past the end comes back shorter");
		Check(Binary.Slice(bytes, 9, 2).Length == 0 && Binary.Slice(bytes, 1, 0).Length == 0 && Binary.Slice(bytes, 1, -3).Length == 0, "Slice: empty when nothing is in range");
		Check(Binary.Same(Binary.Slice(bytes, -2, 2), new byte[2] { 1, 2 }), "Slice: a negative start counts from 0, like Skip");
		byte[] deep = new byte[64000000];
		deep[63999999] = 9;
		System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
		for (int i = 0; i < 2000; i++)
		{
			Binary.Slice(deep, 63999990, 10);
		}
		Check(Binary.Slice(deep, 63999999, 1)[0] == 9 && stopwatch.ElapsedMilliseconds < 500, "Slice: deep slices of a big file are instant");
		byte[] encoded = RecompConfig.Encode(new string[2] { "a = 1", "b = 2" });
		Check(Encoding.UTF8.GetString(encoded) == "a = 1\r\nb = 2\r\n" && encoded[0] == 97, "TOML: written like the launcher (no BOM, CRLF)");
		Check(RecompConfig.MovedFolders(temp, new string[1] { "user_data_root = \"userdata\"" }).Count == 0, "Folders: default userdata is not moved");
		Check(RecompConfig.MovedFolders(temp, new string[1] { "mods_root = \"elsewhere\"" }).Count == 1, "Folders: moved mods detected");
		Check(RecompConfig.MovedFolders(temp, new string[0]).Count == 0, "Folders: no toml means defaults");
		byte[] pattern = Encoding.ASCII.GetBytes(RecompConfig.CareerFightsKey);
		byte[] big = new byte[(1 << 20) + 64];
		Array.Copy(pattern, 0, big, (1 << 20) - 5, pattern.Length);
		Check(RecompConfig.Contains(new MemoryStream(big), pattern), "EXE scan: finds a setting name across a buffer boundary");
		Check(!RecompConfig.Contains(new MemoryStream(new byte[3000]), pattern), "EXE scan: absent setting");
		string exe = Path.Combine(temp, "ufc3.exe");
		File.WriteAllBytes(exe, Encoding.ASCII.GetBytes("MZ....ufc3_career_fights...."));
		Check(RecompConfig.Supports(temp, RecompConfig.CareerFightsKey), "EXE scan: Recomp with the setting");
		File.WriteAllBytes(exe, Encoding.ASCII.GetBytes("MZ....older build...."));
		File.SetLastWriteTimeUtc(exe, DateTime.UtcNow.AddMinutes(1));
		Check(!RecompConfig.Supports(temp, RecompConfig.CareerFightsKey), "EXE scan: rechecked after an update");
	}

	private static byte[] StockParam(int years)
	{
		byte[] b = new byte[4032];
		Binary.Put32(b, 0, 9999);
		Binary.Put32(b, 16, years);
		Binary.Put32(b, 20, 4);
		return b;
	}

	private static void CareerSchedule()
	{
		Check(CareerLength.Count(StockParam(12)) == 48, "Schedule: stock is 48 fights");
		Check(CareerLength.Count(StockParam(30)) == 120, "Schedule: 30 years is 120 fights");
		Check(CareerLength.Count(StockParam(11)) == 0, "Schedule: unsupported preset rejected");
		Check(CareerLength.Count(new byte[100]) == 0, "Schedule: wrong size rejected");
		byte[] changed = CareerLength.Change(StockParam(12), 144);
		Check(CareerLength.Count(changed) == 144 && Binary.U32(changed, 0) == 9999 && Binary.U32(changed, 20) == 4, "Schedule: change keeps the file stock-shaped for the Recomp");
		Throws(() => CareerLength.Change(StockParam(12), 50), "Schedule: non-preset length refused");
		Check(RecompConfig.RecompLengths.All((int x) => Array.IndexOf(CareerLength.Presets, x) >= 0), "Schedule: every Recomp length is a Companion preset");
	}

	private static void Profiles(string temp)
	{
		FighterProfile dan = FighterProfile.Load(null, "dan leblanc");
		Check(dan.Nickname == "The Dragon" && dan.Hometown == "Sydney, Australia" && dan.Division == "Middleweight", "Profile: built-in profile kept for the original fighter");
		Check(FighterProfile.Load(null, "Someone Else").IsEmpty, "Profile: other fighters start empty");
		Check(FighterProfile.BuiltInStory("Dan Leblanc") != null && FighterProfile.BuiltInStory("Someone") == null, "Profile: built-in backstory only for its fighter");
		string story = Path.Combine(temp, "Settings", "abc.story.txt");
		Check(FighterProfile.PathFor(story) == Path.Combine(temp, "Settings", "abc.profile.txt"), "Profile: stored beside the backstory");
		FighterProfile saved = new FighterProfile
		{
			Nickname = "Iron\nFist",
			Hometown = "Dublin, Ireland",
			Division = "Lightweight"
		};
		string file = FighterProfile.PathFor(story);
		saved.Save(file);
		FighterProfile loaded = FighterProfile.Load(file, "Dan Leblanc");
		Check(loaded.Nickname == "Iron Fist" && loaded.Hometown == "Dublin, Ireland" && loaded.Division == "Lightweight", "Profile: saved profile wins over the built-in one; line breaks removed");
		new FighterProfile().Save(file);
		Check(FighterProfile.Load(file, "Dan Leblanc").IsEmpty, "Profile: cleared fields stay cleared");
		Check(FighterProfile.Clean(new string('x', 60)).Length == 40, "Profile: fields capped at 40 characters");
		Check(FighterProfile.Parse(new string[3] { "nickname=A=B", "junk", "division = Heavyweight" }).Nickname == "A=B", "Profile: value may contain '='");
	}
}
