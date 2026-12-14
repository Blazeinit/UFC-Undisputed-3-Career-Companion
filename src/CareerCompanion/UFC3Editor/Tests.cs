using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace UFC3Editor;

public static partial class Tests
{
	private static List<string> log = new List<string>();

	private static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

	private static void Check(bool value, string name)
	{
		// Set U3CC_TEST_TIMING=1 to see when each check finished.
		if (Environment.GetEnvironmentVariable("U3CC_TEST_TIMING") == "1")
		{
			name = name + "  [" + clock.Elapsed.TotalSeconds.ToString("0.0") + " s]";
		}
		if (!value)
		{
			throw new Exception("FAILED: " + name);
		}
		log.Add("PASS: " + name);
	}

	private static void Reject(Action a, string name)
	{
		bool value = false;
		try
		{
			a();
		}
		catch
		{
			value = true;
		}
		Check(value, name);
	}

	public static void Run(string game, string output, string fixturePath, bool full = false)
	{
		Directory.CreateDirectory(output);
		try
		{
			RunChecks(game, output, fixturePath, full);
		}
		catch (Exception ex)
		{
			// Keep the checks that passed and say where the run stopped.
			log.Add("STOPPED: " + ex.Message);
			throw;
		}
		finally
		{
			File.WriteAllLines(Path.Combine(output, "TEST-RESULTS.txt"), log);
		}
	}

	/// <summary>Tattoo engine on the real textures, in memory only. Writes tattoo-preview.png to the output folder.</summary>
	private static void TattooChecks(string game, string save, string output, Roster roster)
	{
		string text = Path.Combine(Path.GetDirectoryName(save), "CAFTEX.DAT");
		if (!File.Exists(text))
		{
			log.Add("SKIPPED: tattoo checks. The fighter has no CAFTEX.DAT.");
			return;
		}
		byte[] array = File.ReadAllBytes(text);
		SkinMap skinMap = SkinMap.Read(array, 64);
		Check(skinMap.Created && skinMap.Known, "Tattoo: the created fighter's skin is recognised as the created-fighter layout");
		List<Shorts> list = Shorts.Skins(game, roster);
		int num = 0;
		foreach (Shorts item in list)
		{
			SkinMap skinMap2 = SkinMap.Read(item.Skin(), 0);
			Binary.Require(!skinMap2.Known || !skinMap2.Created, "Roster skin " + item.ToString() + " taken for a created fighter");
			if (skinMap2.Known)
			{
				num++;
			}
		}
		Check(num > 0 && num <= list.Count, "Tattoo: " + num + " of " + list.Count + " roster skins use the standard layout (others: box copies only)");
		Shorts shorts = list.FirstOrDefault((Shorts s) => s.id == 58);
		if (shorts == null)
		{
			log.Add("SKIPPED: Luiz Cane sleeve check. Roster skin #058 not found.");
			return;
		}
		SkinMap skinMap3 = SkinMap.Read(shorts.Skin(), 0);
		double[] array2 = TattooInk.Coverage(skinMap3, TattooInk.DefaultSensitivity);
		Check(array2[1] > 0.05 && array2[0] < TattooInk.AutoSelect && array2[2] < TattooInk.AutoSelectFor(TattooPart.Torso), "Tattoo: Luiz Cane's sleeve is found on his left arm only (" + Math.Round(array2[1] * 100.0) + "%)");
		byte[] array3 = TattooInk.Apply(array, skinMap3, new TattooPart[1] { TattooPart.RightArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false);
		Shorts.Verify(array3);
		SkinMap skinMap4 = SkinMap.Read(array3, 64);
		Rectangle rectangle = TattooInk.Box(created: true, TattooPart.RightArm);
		rectangle.Inflate(4, 4);
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < 2048; i++)
		{
			for (int j = 0; j < 2048; j++)
			{
				if (skinMap.Rgb[i * 2048 + j] != skinMap4.Rgb[i * 2048 + j])
				{
					if (rectangle.Contains(j, i))
					{
						num2++;
					}
					else
					{
						num3++;
					}
				}
			}
		}
		Check(num2 > 10000 && num3 == 0, "Tattoo: sleeve copied onto the created fighter's left arm only (" + num2 + " pixels)");
		Check(Binary.Same(File.ReadAllBytes(text), array), "Tattoo: saved skin unchanged by the checks");
		// Career mode: the same sleeve written into the shared skin parts, in memory only.
		string archivePath = CareerLook.ArchivePath(game);
		byte[] before = Transactions.ReadMaybe(archivePath);
		int part = CareerLook.PartIndex(TattooPart.RightArm);
		byte[] expected;
		byte[] career = CareerLook.Skin(game, (byte[] atlas) => TattooInk.Apply(atlas, skinMap3, new TattooPart[1] { TattooPart.RightArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false), new int[1] { part }, out expected);
		int room;
		int slot = Shorts.SkinSlot(career, part, out room);
		// Compare with the current shared file whose ink parts are back to the game's own (earlier ink is replaced).
		string stockPath = CareerLook.StockPath(game);
		byte[] baseline = CareerLook.WriteSkin(expected, stockPath, CareerLook.StockAtlas(stockPath, out var _), new int[0]);
		bool outside = true;
		for (int k = 0; k < career.Length && outside; k++)
		{
			if (career[k] != baseline[k] && (k < slot || k >= slot + room))
			{
				outside = false;
			}
		}
		SkinMap careerMap = SkinMap.Read(CareerLook.Atlas(career), 0);
		Rectangle armBox = TattooInk.Box(created: true, TattooPart.RightArm);
		int dark = 0;
		for (int y = armBox.Top; y < armBox.Bottom; y += 2)
		{
			for (int x = armBox.Left; x < armBox.Right; x += 2)
			{
				if (TattooInk.Luma(careerMap.Rgb[y * 2048 + x]) < 70)
				{
					dark++;
				}
			}
		}
		Check(outside && dark > 2000, "Career: the sleeve goes into the shared arm part only (" + dark + " ink samples)");
		// Applying the same ink again gives the same archive (ink is always built on the game's own parts).
		string stock = CareerLook.StockPath(game);
		byte[] again = CareerLook.WriteSkin(career, stock, TattooInk.Apply(CareerLook.StockAtlas(stock, out var _), skinMap3, new TattooPart[1] { TattooPart.RightArm }, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false), new int[1] { part });
		Check(Binary.Same(again, career), "Career: applying the same ink twice doesn't stack it");
		// Removing career ink puts every arm, torso, leg and hand part back to the game's own bytes.
		byte[] removed = CareerLook.WriteSkin(career, stock, CareerLook.StockAtlas(stock, out var _), new int[0]);
		bool clean = true;
		using (FileStream fileStream = File.OpenRead(stock))
		{
			foreach (int inkPart in CareerLook.InkParts)
			{
				int room2;
				int slot2 = Shorts.SkinSlot(removed, inkPart, out room2);
				byte[] own = new byte[room2];
				fileStream.Position = slot2;
				int got = 0;
				while (got < room2)
				{
					int n = fileStream.Read(own, got, room2 - got);
					if (n <= 0)
					{
						break;
					}
					got += n;
				}
				clean &= got == room2 && Binary.Same(own, Binary.Slice(removed, slot2, room2));
			}
		}
		Check(clean, "Career: removing ink puts the game's own skin parts back");
		// Career shorts: the fighter's saved design goes into its cut's shared slot only.
		try
		{
			Fighter fighter = Fighter.Open(save);
			string cut;
			byte[] expected2;
			byte[] withShorts = CareerLook.ShortsDesign(game, fighter, array, out cut, out expected2);
			int capacity;
			int at = Shorts.Locate(withShorts, cut, out capacity);
			bool only = withShorts.Length == expected2.Length;
			for (int k = 0; k < withShorts.Length && only; k++)
			{
				if (withShorts[k] != expected2[k] && (k < at || k >= at + capacity))
				{
					only = false;
				}
			}
			byte[] design = Shorts.Unpack(withShorts, at, capacity);
			int same = 0;
			int blocks = 0;
			for (int k = 128; k < design.Length; k += 16)
			{
				blocks++;
				if (Binary.Same(Binary.Slice(design, k + 8, 8), Binary.Slice(array, 6963520 + k + 8, 8)))
				{
					same++;
				}
			}
			Check(only && same * 100 >= blocks * 90, "Career: " + fighter.Name + "'s shorts go into cut " + cut + " only (" + same * 100 / Math.Max(1, blocks) + "% of colour blocks exact)");
		}
		catch (InvalidDataException ex)
		{
			log.Add("SKIPPED: career shorts. " + ex.Message);
		}
		Check(Binary.Same(Transactions.ReadMaybe(archivePath), before), "Career: shared archive unchanged by the checks");
		using Bitmap bitmap = skinMap4.ToBitmap();
		using Bitmap bitmap2 = new Bitmap(1024, 1024);
		using (Graphics graphics = Graphics.FromImage(bitmap2))
		{
			graphics.DrawImage(bitmap, 0, 0, 1024, 1024);
		}
		bitmap2.Save(Path.Combine(output, "tattoo-preview.png"));
	}

	private static void RunOptionsMenuChecks(string fixture, byte[] pack, byte[] stock)
	{
		byte[] fallback = EditorForm.StockOptions(pack, stock);
		Check(Binary.Same(Binary.Slice(fallback, 5064704, 155648), Binary.Slice(stock, 5046272, 155648)), "Original Options script copied exactly");
		for (int num13 = 0; num13 < pack.Length; num13++)
		{
			if ((num13 < 12552 || num13 >= 12556) && (num13 < 5064704 || num13 >= 5289984) && pack[num13] != fallback[num13])
			{
				throw new Exception("Unrelated menu changes");
			}
		}
		Check(value: true, "No changes outside Options script allocation and size field");
		string text5 = Path.Combine(fixture, "mods\\DAT\\menu\\Structure.mpc");
		Directory.CreateDirectory(Path.GetDirectoryName(text5));
		File.WriteAllBytes(text5, pack);
		string path3 = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text5, pack } }, new Dictionary<string, byte[]> { { text5, fallback } }, checkGame: false);
		Transactions.Restore(fixture, Path.Combine(path3, "backup.txt"), checkGame: false);
		Check(Binary.Same(File.ReadAllBytes(text5), pack), "Options rollback restores original mod archive byte for byte");
		Reject(delegate
		{
			EditorForm.StockOptions(fallback, stock);
		}, "Unrecognized or already modified menus rejected");
	}

	private static void RunChecks(string game, string output, string fixturePath, bool full)
	{
		bool recompLength = RecompConfig.Supports(game, RecompConfig.CareerFightsKey);
		log.Add("INFO: Recomp " + (GameProcess.RecompVersion(game) ?? "version unknown") + ". ufc3.exe " + (recompLength ? "has" : "does not have") + " the ufc3_career_fights setting, so career length " + (recompLength ? "can use the Recomp setting and \"Test original Options…\" is hidden." : "edits the schedule file only and \"Test original Options…\" is shown.") + " Career length in ufc3.toml: " + RecompConfig.CareerFights(RecompConfig.ReadLines(game)) + ".");
		// Pick saves the way the career list does, so the test sees what the app shows.
		List<string> appSaves = EditorForm.SaveFiles(game).Where((string x) => Path.GetFileName(x).Equals("CAFPRM.DAT", StringComparison.OrdinalIgnoreCase)).ToList();
		int recompBackups = Directory.GetFiles(Binary.Saves(game), "CAFPRM.DAT", SearchOption.AllDirectories).Count((string x) => x.IndexOf("save-backup", StringComparison.OrdinalIgnoreCase) >= 0);
		Check(appSaves.Count > 0 && appSaves.All((string x) => x.IndexOf("save-backup", StringComparison.OrdinalIgnoreCase) < 0), "Career list reads " + appSaves.Count + " save(s) and skips the " + recompBackups + " Recomp ufc3-save-backup cop" + ((recompBackups == 1) ? "y" : "ies"));
		string path = fixturePath ?? appSaves.First();
		Fighter f = Fighter.Open(path);
		Check(f.Name == "Dan Leblanc", "Dan's fighter is identified from CAFPRM and matched to CAFLIST");
		Dictionary<int, Move> catalog = MoveCatalog.Load(game);
		Check(catalog.Count == 407, "407 game move definitions parsed");
		Check(catalog[405].Name == "PRIDE Soccer Kick", "Localized move names match known move");
		Check(catalog[104].XP.SequenceEqual(new int[3] { 100, 200, 300 }), "Move XP thresholds parsed");
		int[] stats = Binary.Slice(f.Caf, 172, 22).Select((Func<byte, int>)((byte x) => x)).ToArray();
		Dictionary<string, byte[]> dictionary = f.Edit(stats, f.Caf[119273], new Dictionary<int, int>(), catalog);
		Check(Binary.Same(dictionary[f.PathName], f.Caf) && Binary.Same(dictionary[f.ListPath], f.List), "Unchanged edit is byte-identical, including both CAF checksums and list checksum");
		Roster roster = Roster.Load(game, catalog);
		Donor chuck = roster.Fighters.First((Donor x) => x.Id == 1);
		Check(chuck.Name == "Chuck Liddell" && chuck.Levels[16] == 3, "Chuck Liddell mapped to his level 3 overhand");
		Check(roster.Fighters.Count > 100, roster.Fighters.Count + " roster donors available");
		if (File.Exists(Binary.Asset(game, "DAT\\ytx\\EN\\dlc.ytx")))
		{
			string dlcName;
			Check(roster.NamesById.TryGetValue(1302, out dlcName) && dlcName == "Jason Miller", "DLC fighters are named (career opponent 1302 = " + (dlcName ?? "none") + ")");
		}
		byte[] imported = f.Edit(stats, 10, chuck.Levels, catalog, importing: true)[f.PathName];
		Binary.VerifyCaf(imported);
		Check(catalog.Keys.All((int i) => imported[1368 + i] == imported[178660 + i] && imported[1368 + i] == (chuck.Levels.ContainsKey(i) ? chuck.Levels[i] : 255)), "Replacement matches donor in both move tables");
		Check(Binary.Same(Binary.Slice(imported, 179188, 180), Binary.Slice(f.Caf, 179188, 180)), "Import preserves name, identity and ratings");
		Dictionary<int, int> current = catalog.Keys.Where((int i) => f.Caf[1368 + i] == 1).ToDictionary((int i) => i, (int i) => 1);
		foreach (Donor donor in roster.Fighters)
		{
			Dictionary<int, int> merged = roster.Merge(current, donor);
			Binary.Require(donor.Levels.All((KeyValuePair<int, int> x) => merged[x.Key] >= x.Value), "Missing move after merge");
			IEnumerable<int> source = merged.Keys.Except(donor.Levels.Keys);
			Func<int, bool> predicate = (int i) => !roster.Slots[i].Overlaps(donor.Levels.Keys.SelectMany((int k) => roster.Slots[k]));
			Binary.Require(source.All(predicate), "Conflicting input after merge");
		}
		Check(value: true, "All donors merge without losing donor techniques or retaining conflicting original inputs");
		Camps campData = new Camps(game);
		Fighter liveFighter = Fighter.Open(appSaves.First());
		Dictionary<int, int> dictionary2 = catalog.Keys.Where((int i) => liveFighter.Caf[1368 + i] >= 1 && liveFighter.Caf[1368 + i] <= 3).ToDictionary((int i) => i, (Func<int, int>)((int i) => liveFighter.Caf[1368 + i]));
		Dictionary<int, int> dictionary3 = campData.Assign(liveFighter.Caf, dictionary2.Keys);
		byte[] repaired = (byte[])liveFighter.Caf.Clone();
		campData.Apply(repaired, dictionary3);
		Binary.VerifyCaf(repaired);
		Check(dictionary3.All((KeyValuePair<int, int> x) => campData.Options[x.Key].Contains(repaired[1880 + x.Key])) && Binary.Same(Binary.Slice(repaired, 296, 1584), Binary.Slice(liveFighter.Caf, 296, 1584)), dictionary3.Count + " valid camp records, levels and XP preserved");
		int num = campData.Train(dictionary2, dictionary3);
		byte[] training = liveFighter.Edit(Binary.Slice(repaired, 172, 22).Select((Func<byte, int>)((byte x) => x)).ToArray(), repaired[119273], dictionary2, catalog)[liveFighter.PathName];
		campData.Apply(training, dictionary3);
		Binary.VerifyCaf(training);
		Check((from x in dictionary3
			group x by x.Value).All((IGrouping<int, KeyValuePair<int, int>> g) => g.Any((KeyValuePair<int, int> x) => training[1368 + x.Key] < 3 && training[178660 + x.Key] == training[1368 + x.Key])) && num <= 6, num + " moves lowered, each represented camp has a move below level 3");
		Check(Binary.Same(File.ReadAllBytes(liveFighter.PathName), liveFighter.Caf), "Live fighter unchanged during camp checks");
		byte[] broken = (byte[])f.Caf.Clone();
		broken[172] ^= 1;
		Reject(delegate
		{
			Binary.VerifyCaf(broken);
		}, "Corrupted CAF rejected");
		Reject(delegate
		{
			Binary.VerifyCaf(new byte[100]);
		}, "Truncated CAF rejected");
		byte[] bl = (byte[])f.List.Clone();
		bl[100] ^= 1;
		Reject(delegate
		{
			Binary.VerifyList(bl);
		}, "Corrupted list rejected");
		int[] invalid = (int[])stats.Clone();
		invalid[0] = 256;
		Reject(delegate
		{
			f.Edit(invalid, 3, new Dictionary<int, int>(), catalog);
		}, "Out-of-range rating rejected");
		Reject(delegate
		{
			f.Edit(stats, 101, new Dictionary<int, int>(), catalog);
		}, "Out-of-range training count rejected");
		// Any learned move will do. Prefer one below level 3 and raise it to 3; a fully
		// trained fighter (every learned move at 3) gets one lowered to 1 instead.
		int num2 = catalog.Keys.Where((int id) => f.Caf[1368 + id] >= 1 && f.Caf[1368 + id] <= 3).OrderBy((int id) => f.Caf[1368 + id]).First();
		int targetLevel = (f.Caf[1368 + num2] < 3) ? 3 : 1;
		int unlearned = catalog.Keys.First((int id) => f.Caf[1368 + id] == byte.MaxValue);
		Reject(delegate
		{
			f.Edit(stats, 3, new Dictionary<int, int> { { unlearned, 3 } }, catalog);
		}, "Unlearned move edits rejected");
		stats[0] = 255;
		Dictionary<string, byte[]> dictionary4 = f.Edit(stats, 100, new Dictionary<int, int> { { num2, targetLevel } }, catalog);
		byte[] c = dictionary4[f.PathName];
		byte[] l = dictionary4[f.ListPath];
		Binary.VerifyCaf(c);
		Binary.VerifyList(l);
		Check(c[172] == byte.MaxValue && c[179344] == byte.MaxValue && l[272 + f.Slot * 8864] == byte.MaxValue, "Rating synchronized across all three copies");
		Check(c[119273] == 100 && c[1368 + num2] == targetLevel && c[178660 + num2] == targetLevel && Binary.U16(c, 296 + num2 * 2) == Math.Max(100 * targetLevel, catalog[num2].XP[targetLevel - 1]), "Training actions, move level (" + f.Caf[1368 + num2] + " -> " + targetLevel + ") and XP updated");
		HashSet<int> allowed = new HashSet<int>(Enumerable.Range(0, 32));
		int[] array = new int[4] { 1, 4, 11, 14 };
		for (int m = 0; m < 32; m++)
		{
			allowed.Add(((m < 16) ? 64 : 200112) + m % 16 / 4 * 16 + array[m % 4]);
		}
		int[] array2 = new int[7] { 172, 179344, 119273, 0, 0, 0, 0 };
		array2[3] = 1368 + num2;
		array2[4] = 178660 + num2;
		array2[5] = 296 + num2 * 2;
		array2[6] = 297 + num2 * 2;
		int[] array3 = array2;
		foreach (int item in array3)
		{
			allowed.Add(item);
		}
		Check(Enumerable.Range(0, c.Length).All((int i) => c[i] == f.Caf[i] || allowed.Contains(i)), "All unrelated CAF bytes preserved");
		Check(Enumerable.Range(32, l.Length - 32).All((int i) => l[i] == f.List[i] || i == 272 + f.Slot * 8864), "All unrelated CAFLIST bytes preserved");
		string fixture = Path.Combine(output, "fixture-" + Guid.NewGuid().ToString("N"));
		string save = Path.Combine(fixture, "userdata", "UFC2012_CAF_001", "CAFPRM.DAT");
		string text = Path.Combine(fixture, "userdata", "UFC2012_SYSTEM_DATA", "CAFLIST.DAT");
		Directory.CreateDirectory(Path.GetDirectoryName(save));
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		File.WriteAllBytes(save, f.Caf);
		File.WriteAllBytes(text, f.List);
		SocialStore social8 = new SocialStore(Path.Combine(fixture, "test.feed.txt"));
		Check(!File.Exists(social8.file), "Viewing a new feed makes no files");
		Buzz buzz = Buzz.NewPost("Thanks fans!\\nSydney ♥ | 今日は", "bout", 123, repeat: false);
		social8.posts.Add(buzz);
		social8.hearts.Add("test");
		social8.Save();
		SocialStore socialStore = new SocialStore(social8.file);
		Check(socialStore.posts.Single().body == buzz.body && socialStore.hearts.Contains("test") && socialStore.posts[0].anchor == "bout", "Local posts, Unicode and likes survive reopening");
		Check(Buzz.Responses(buzz)[0].body == Buzz.Responses(socialStore.posts[0])[0].body, "Fan replies persist deterministically");
		Check(Buzz.Tone("Thanks fans!") == "Fans" && Buzz.Tone("Who’s next?") == "Callout" && Buzz.Tone("Back in camp") == "Camp" && Buzz.Tone("Pizza time!") == "Food", "Post content selects different reactions");
		Buzz buzz2 = Buzz.NewPost("@CornerSeat good question", "bout", 250, repeat: false);
		Check(Buzz.Responses(buzz2)[0].user == "@CornerSeat", "Mentioned fan responds to the fighter");
		Check(Buzz.Fight("a", "Dan", "Drew", 1, 1, 1, 0).body.Contains("Drew") && Buzz.Fight("a", "Dan", "Drew", 1, 1, 1, 0).body.Contains("round 1"), "Fan reactions use corrected methods and opponents");
		Check(Buzz.NewPost("Same", "bout", 120, repeat: true).gain == 0, "Duplicate posts do not farm followers");
		Reject(delegate
		{
			Buzz.NewPost("  ", "", 1, repeat: false);
		}, "Blank posts blocked");
		Reject(delegate
		{
			Buzz.NewPost(new string('a', 281), "", 1, repeat: false);
		}, "Post limit enforced");
		socialStore.posts.Add(buzz2);
		socialStore.Save();
		Reject(delegate
		{
			social8.Save();
		}, "Stale feed cannot overwrite new posts");
		Check(new SocialStore(Path.Combine(fixture, "second.feed.txt")).posts.Count == 0 && Binary.Same(File.ReadAllBytes(save), f.Caf), "Social data is isolated from other fighters and career saves");
		List<string> list = new List<string>();
		Buzz buzz3 = Buzz.NewPost("@NoEasyRounds thats repetitive", "bout", 200, repeat: false);
		Buzz[] array4 = Dialogue.Build(buzz3, list, "", "");
		Check(array4.Length == 1 && array4[0].user == "@NoEasyRounds" && !array4[0].body.Contains("made my week"), "Critical reply gets an acknowledgment from the addressed fan");
		for (int num3 = 0; num3 < 8; num3++)
		{
			Dialogue.Build(buzz3, list, "", "");
		}
		Check(list.Count == 6 && list.Distinct().Count() == 6, "Repeated prompts do not repeat the same dialogue");
		Buzz post = Buzz.NewPost("@TheScorecard You made mine", "bout", 200, repeat: false);
		Check(Dialogue.Build(post, list, "", "").Single().user == "@TheScorecard", "Reciprocal reply stays with the same fan");
		Buzz buzz4 = Buzz.NewPost("@TheScorecard yes", "bout", 200, repeat: false);
		buzz4.parent = "Is it a burger?";
		Check(Buzz.Responses(buzz4)[0].body.ToLower().Contains("burger") || Buzz.Responses(buzz4)[0].body.Contains("fries"), "Short answers use the parent question");
		Buzz buzz5 = Buzz.NewPost("@Rival Respect", "bout", 200, repeat: false);
		buzz5.target = "@Rival";
		buzz5.opponent = "Rival";
		buzz5.parent = "See you soon";
		socialStore.posts.Add(buzz5);
		socialStore.Save();
		Buzz buzz6 = new SocialStore(socialStore.file).posts.Last();
		Check(buzz6.parent == buzz5.parent && Buzz.Responses(buzz6).Single().rival, "Rival exchange survives reopening");
		Buzz buzz7 = Buzz.Responses(buzz6).Single();
		Check(buzz7.replyingTo == buzz6 && buzz7.ReplyCaption("@DanLeblanc").Contains("@DanLeblanc"), "Opponent reply links to the original fighter post after reload");
		int value;
		if (array4[0].replyingTo == buzz3)
		{
			Buzz buzz8 = new Buzz();
			buzz8.rival = true;
			value = ((buzz8.replyingTo == null) ? 1 : 0);
		}
		else
		{
			value = 0;
		}
		Check((byte)value != 0, "Fan replies are threaded and standalone rival posts remain separate");
		byte[] array5 = (byte[])f.Caf.Clone();
		int num4 = 117928;
		Array.Clear(array5, num4, 1280);
		byte[] array6 = new byte[72];
		Array.Copy(Encoding.ASCII.GetBytes("Ranking"), array6, 7);
		Binary.Put32(array6, 12, 1);
		Binary.Put16(array6, 16, 1);
		Binary.Put16(array5, num4 + 6, 1000);
		Binary.Put16(array5, num4 + 8, 0);
		Check(Matchup.Read(array5, null, array6, roster) == null, "Unconfirmed event cannot generate a rival post");
		array5[num4 + 316] = 128;
		Matchup match = Matchup.Read(array5, null, array6, roster);
		Check(match != null && match.name == "Chuck Liddell", "Booked opponent is resolved from the active schedule");
		Binary.Put16(array5, num4 + 6, 0);
		Binary.Put16(array5, num4 + 8, 1000);
		Check(Matchup.Read(array5, null, array6, roster).name == match.name, "Player can be in either corner");
		int num5 = 0;
		for (int num6 = 0; num6 < 100; num6++)
		{
			match.key = "match" + num6;
			Buzz buzz9 = match.Message("@Test", rematch: false, 2);
			if (buzz9 != null)
			{
				num5++;
				Binary.Require(buzz9.body == match.Message("@Test", rematch: false, 2).body, "Booking changed after reload");
			}
		}
		Check(num5 > 0 && num5 < 100, "Only some bookings trigger messages and reloading is stable");
		Func<string, Buzz> func = (string t) => new Buzz
		{
			id = "test",
			body = t,
			anchor = "previous",
			opponent = "Jason MacDonald",
			mine = true
		};
		Buzz buzz10 = func("@JasonMacDonald Lets go, Easy first round KO");
		Prediction prediction = Prediction.Read(buzz10);
		Check(prediction.round == 1 && prediction.method == "KO", "Existing MacDonald call recognized");
		string[] array7 = new string[6] { "ill ko someone in first", "I’ll knock him out in the first", "R1 KO", "1st-round knockout", "KO in round one", "imma ko him in the 1st" };
		foreach (string text2 in array7)
		{
			Check(Prediction.Read(func(text2)).round == 1, text2);
		}
		Check(Prediction.Read(func("Round 2 submission")).round == 2 && Prediction.Read(func("I’ll win by decision")).method == "Decision", "Other methods and rounds recognized");
		array7 = new string[6] { "I won't KO him in the first", "What if I lose by KO in the first?", "He'll KO me in round 1", "@SomebodyElse easy first round KO", "I got a first round KO", "Round 1 or round 2 KO" };
		foreach (string text3 in array7)
		{
			Check(Prediction.Read(func(text3)) == null, "Ignored: " + text3);
		}
		List<Buzz> list2 = new List<Buzz>();
		list2.Add(buzz10);
		List<Buzz> list3 = list2;
		Check(Prediction.For(list3, "previous", "Other") == null && Prediction.For(list3, "later", "Jason MacDonald") == null, "No reuse on different opponent or rematch");
		list3.Add(func("round 3 KO"));
		Check(Prediction.For(list3, "previous", "Jason MacDonald").round == 3, "Latest prediction replaces earlier call");
		Buzz[] array8 = prediction.Resolve("@DanLeblanc", 2, 1, 1);
		Check(array8[0].body.Contains("Wrong fighter") && array8[1].rival && array8[1].user == "@JasonMacDonald" && array8[0].quote == buzz10, "Turnaround quotes original claim and gets a rival response");
		Check(array8[0].gain < 0 && array8[0].id == prediction.Resolve("@DanLeblanc", 2, 1, 1)[0].id, "Repeat reads retain the same reaction ID");
		Check(prediction.Resolve("@Dan", 1, 1, 1)[0].gain > 0 && prediction.Resolve("@Dan", 1, 1, 2)[0].tag == "WRONG ROUND", "Exact call and wrong round distinguished");
		Check(prediction.Resolve("@Dan", 1, 7, 1)[0].tag == "DIFFERENT FINISH" && prediction.Resolve("@Dan", 1, 2, 1)[0].tag == "DIFFERENT FINISH", "Decision and TKO do not count as a KO");
		Check(prediction.Resolve("@Dan", 3, 1, 1)[0].tag == "DRAW" && prediction.Resolve("@Dan", 2, 5, 2)[0].tag == "CALL MISSED", "Draw and submission loss recognized");
		Prediction prediction2 = Prediction.Read(func("First round TKO"));
		Check(prediction2.Resolve("@Dan", 1, 2, 1)[0].tag == "CALLED IT" && prediction2.Resolve("@Dan", 1, 1, 1)[0].tag == "DIFFERENT FINISH", "TKO prediction remains distinct from KO");
		byte[] history93 = (byte[])f.Caf.Clone();
		Binary.Put16(history93, 121548, 1000);
		history93[121550] = 3;
		string[] array9 = new string[3] { "03E800540001000801020000000007DB00FF00020300010000A00000", "03E800590001000A01010000000007DB00FF00020325000000A00000", "03E800580001000C01010000000007DB00FF0002020D000000A00000" };
		for (int num7 = 0; num7 < 3; num7++)
		{
			for (int num8 = 0; num8 < 28; num8++)
			{
				history93[119868 + 28 * num7 + num8] = Convert.ToByte(array9[num7].Substring(2 * num8, 2), 16);
			}
		}
		Season season = new Season(history93, new bool[7], 27, new HashSet<string>());
		Check(season.recent == "W / TKO    W / KO    W / KO", "All three WFA methods match the Fight History screenshot without preferences");
		Check((from j in Enumerable.Range(0, 3)
			select FightResult.Time(history93, 119868 + 28 * j)).SequenceEqual(new string[3] { "3:00", "3:37", "2:13" }), "All three WFA times verified");
		Check(prediction.Resolve("@DanLeblanc", 1, season.methods[2], 1)[0].tag == "CALLED IT", "MacDonald round-one KO earns prediction credit");
		for (int num9 = 7; num9 <= 10; num9++)
		{
			Check(FightResult.Name(num9) == "Decision", "Decision group " + num9 + " cannot trigger a knockout");
		}
		array7 = new string[4] { "next fight sub rnd 1", "sub rnd1", "submission rd1", "sub r1" };
		foreach (string text4 in array7)
		{
			Buzz buzz11 = func(text4);
			buzz11.opponent = "Aaron Oreilly";
			Prediction prediction3 = Prediction.Read(buzz11);
			Check(prediction3 != null && prediction3.method == "Submission" && prediction3.round == 1 && prediction3.Resolve("@Dan", 1, 5, 1)[0].tag == "CALLED IT", "Round-one submission memory: " + text4);
			FanRoom fanRoom = new FanRoom("@Dan");
			Buzz[] source2 = fanRoom.Read(buzz11);
			Check(source2.Any((Buzz v) => v.body.Contains("Aaron Oreilly") && v.body.Contains("round 1")), "Specific submission reply: " + text4);
		}
		FanRoom fanRoom2 = new FanRoom("@Dan");
		fanRoom2.history["last"] = new BoutFact
		{
			name = "Jason MacDonald",
			time = "2:13",
			round = 1,
			how = "KO",
			outcome = 1
		};
		fanRoom2.Read(new Buzz
		{
			mine = true,
			anchor = "last",
			body = "@CornerSeat the fight ended rnd1",
			id = "chat1"
		});
		Buzz[] source3 = fanRoom2.Read(new Buzz
		{
			mine = true,
			anchor = "last",
			body = "@CornerSeat r u high",
			id = "chat2"
		});
		Check(source3.Any((Buzz v) => v.user == "@CornerSeat" && v.body.Contains("2:13")), "Fan remembers previous round correction");
		BoutFact boutFact = new BoutFact();
		boutFact.name = "Jason MacDonald";
		boutFact.key = "match";
		boutFact.streak = 3;
		boutFact.round = 1;
		boutFact.outcome = 1;
		boutFact.how = "KO";
		BoutFact boutFact2 = boutFact;
		Check(EditorForm.DanaPost("@Dan", boutFact2, -1).tag == "ON THE RADAR", "Scouting is separate from signing");
		Check(EditorForm.DanaPost("@Dan", boutFact2, 0).body.Contains("MacDonald"), "Signing remembers latest win");
		Check(EditorForm.DanaPost("@Dan", null, 0).body.Contains("UFC"), "Signing before first bout");
		Check(EditorForm.DanaPost("@Dan", boutFact2, 1).body.Contains("KO"), "Dana recognizes finish");
		boutFact2.outcome = 2;
		Check(EditorForm.DanaPost("@Dan", boutFact2, 1).body.Contains("Monday"), "Post-signing defeat");
		Buzz[] array10 = new FanRoom("@Dan").Read(new Buzz
		{
			mine = true,
			id = "direct",
			body = "@DanaWhite thanks for the opportunity"
		});
		Check(array10.Length == 1 && array10[0].user == "@DanaWhite" && array10[0].replyingTo != null, "Dana replies in thread");
		Fighter before7 = Fighter.Open(save);
		SaveWatch monitor7 = new SaveWatch();
		byte[] array11 = (byte[])f.Caf.Clone();
		int num10 = 119868;
		Binary.Put16(array11, num10 + 1680, 1000);
		array11[num10 + 1682] = 1;
		Binary.Put16(array11, num10, 1000);
		Binary.Put16(array11, num10 + 2, 89);
		array11[num10 + 8] = 1;
		array11[num10 + 9] = 7;
		Binary.SignCaf(array11);
		File.WriteAllBytes(save, array11);
		Check(monitor7.Poll(before7, paused: true) == null && monitor7.Poll(before7, paused: false) == null, "Watcher pauses for edits and waits for stable files");
		Fighter fighter = monitor7.Poll(before7, paused: false);
		Check(fighter != null && Binary.Same(fighter.Caf, array11) && Binary.Same(File.ReadAllBytes(save), array11), "Watcher refreshes verified career without writing");
		Check(monitor7.Poll(fighter, paused: false) == null, "Unchanged history does not trigger another refresh");
		string settings = Path.Combine(fixture, "fighter.txt");
		string path2 = Season.WinFile(settings, array11, num10);
		File.WriteAllText(path2, "7");
		Season season2 = new Season(array11, new bool[7], 27, new HashSet<string>(), settings);
		Check(season2.methods[0] == 1 && season2.recent.Contains("W / KO") && array11[num10 + 9] == 7, "KO correction updates history and realism without touching the original decision");
		byte[] array12 = (byte[])array11.Clone();
		array12[num10 + 5]++;
		Check(Season.WinMethod(settings, array12, num10) == 7, "Correction does not affect another fight");
		File.WriteAllText(path2, "0");
		Check(Season.WinMethod(settings, array11, num10) == 7, "Game method can be restored");
		byte[] array13 = new byte[40];
		Array.Copy(Encoding.ASCII.GetBytes("CEX1"), array13, 4);
		Array.Copy(Encoding.ASCII.GetBytes("IDX1"), 0, array13, 8, 4);
		Binary.Put32(array13, 12, 1);
		Binary.Put32(array13, 16, num10 + 2 - 152);
		Binary.Put16(array13, 20, 399);
		Binary.Put16(array13, 22, 89);
		Binary.Put32(array13, 24, num10 - 152);
		Binary.Put32(array13, 28, 28);
		ulong num11 = CareerExtra.Hash(array11, num10, 28);
		for (int num12 = 0; num12 < 8; num12++)
		{
			array13[39 - num12] = (byte)(num11 >> 8 * num12);
		}
		Check(CareerExtra.Resolve(array11, num10 + 2, array13) == 399, "Verified Recomp sidecar resolves stand-in fighter");
		array13[39] ^= 1;
		Check(CareerExtra.Resolve(array11, num10 + 2, array13) == 89, "Mismatched sidecar cannot override history");
		array11[num10 + 8] = 2;
		File.WriteAllBytes(save, array11);
		monitor7 = new SaveWatch();
		monitor7.Poll(before7, paused: false);
		Reject(delegate
		{
			monitor7.Poll(before7, paused: false);
		}, "Watcher rejects incomplete save");
		File.WriteAllBytes(save, f.Caf);
		bool away = false;
		Check(!Appearance.ShouldRestore("MAIN_MENU", ref away) && !Appearance.ShouldRestore("CAF_TOP", ref away) && !Appearance.ShouldRestore("CAF_CATEGORY", ref away) && !Appearance.ShouldRestore("", ref away) && Appearance.ShouldRestore("MAIN_MENU", ref away), "Appearance returns to normal after Create a Fighter");
		away = false;
		Check(Appearance.ShouldRestore("OFFLINE_OPTION", ref away), "Options triggers reset even if the prior scene was missed");
		byte[] stock = File.ReadAllBytes(Path.Combine(game, "assets\\DAT\\menu\\Structure.mpc"));
		byte[] pack = File.ReadAllBytes(Path.Combine(game, "mods\\DAT\\menu\\Structure.mpc"));
		if (Binary.Hex(pack) != "F2BBF02D495ACDD0F36F43322D60109428C3593CB9201F0AF33842D4A3A26087")
		{
			Reject(delegate
			{
				EditorForm.StockOptions(pack, stock);
			}, "Unrecognized installed menu safely rejected");
			// The remaining Options checks need the known menu pack. Use a copy placed in the
			// output folder if there is one; otherwise skip them rather than stop the run.
			string fixtureMenu = Path.Combine(output, "fixture-menu.mpc");
			pack = File.Exists(fixtureMenu) ? File.ReadAllBytes(fixtureMenu) : null;
		}
		if (pack == null)
		{
			log.Add("SKIPPED: Options menu rebuild checks. The installed menu mod is not the known Dream Battle pack, and no fixture-menu.mpc was supplied in the output folder.");
		}
		else
		{
			RunOptionsMenuChecks(fixture, pack, stock);
		}
		byte[] array14 = File.ReadAllBytes(Path.Combine(game, "assets", "DAT\\careermode\\career_param.bin"));
		Check(CareerLength.Count(array14) == 48, "Stock schedule is 12 years with 4 fights per year");
		byte[] custom = (byte[])array14.Clone();
		Binary.Put32(custom, 40, 222);
		Bitmap val = Portrait.Decode(new byte[8] { 0, 248, 0, 0, 0, 0, 0, 0 }, 0, 4);
		try
		{
			Check(val.GetPixel(0, 0).R == byte.MaxValue && val.GetPixel(0, 0).B == 0, "CAF thumbnail RGB565 decoding");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Check(Portrait.Decode(new byte[8] { 0, 0, 0, 0, 255, 255, 255, 255 }, 0, 4) == null, "Blank CAF portrait detected");
		array3 = CareerLength.Presets;
		foreach (int num14 in array3)
		{
			byte[] changedLength = CareerLength.Change(custom, num14);
			Check(Binary.U32(changedLength, 16) == num14 / 4 && Binary.U32(changedLength, 20) == 4 && CareerLength.Presets.All((int v) => CareerLength.Count(CareerLength.Change(changedLength, v)) == v), "All preset transitions from " + num14 + " keep four fights per year");
			Check(CareerLength.Count(changedLength) == num14 && Binary.Same(custom, CareerLength.Change(changedLength, 48)), num14 + " fight schedule preserves custom caps and unrelated parameters");
		}
		Reject(delegate
		{
			CareerLength.Change(custom, 999);
		}, "Unsupported length rejected");
		byte[] unusual = (byte[])custom.Clone();
		Binary.Put32(unusual, 20, 5);
		Reject(delegate
		{
			CareerLength.Change(unusual, 96);
		}, "Different calendar rejected");
		string text6 = Path.Combine(fixture, "mods", "DAT\\careermode\\career_param.bin");
		Directory.CreateDirectory(Path.GetDirectoryName(text6));
		File.WriteAllBytes(text6, custom);
		byte[] array15 = CareerLength.Change(custom, 192);
		string scheduleBackup = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text6, custom } }, new Dictionary<string, byte[]> { { text6, array15 } }, checkGame: false);
		byte[] array16 = (byte[])f.Caf.Clone();
		array16[119277] = 12;
		Binary.SignCaf(array16);
		File.WriteAllBytes(save, array16);
		Reject(delegate
		{
			CareerLength.CheckSaves(fixture, 48);
		}, "Year 13 prevents shortening to 48 fights");
		CareerLength.CheckSaves(fixture, 96);
		Reject(delegate
		{
			Transactions.Restore(fixture, Path.Combine(scheduleBackup, "backup.txt"), checkGame: false);
		}, "Year 13 also blocks restoring the shorter schedule");
		Check(Binary.Same(File.ReadAllBytes(text6), array15), "Blocked restore leaves extension intact");
		File.WriteAllBytes(save, f.Caf);
		Transactions.Restore(fixture, Path.Combine(scheduleBackup, "backup.txt"), checkGame: false);
		Check(Binary.Same(File.ReadAllBytes(text6), custom) && Binary.Same(File.ReadAllBytes(save), f.Caf), "Career length backup restores exact parameters without changing fighter");
		byte[] sim = (byte[])f.Caf.Clone();
		int num15 = 119868;
		Binary.Put16(sim, num15 + 1680, 1000);
		sim[119273] = 8;
		sim[119277] = 0;
		sim[172] = (sim[173] = (sim[175] = 90));
		for (int num16 = 0; num16 < 5; num16++)
		{
			Binary.Put16(sim, num15 + 28 * num16, 1000);
			sim[num15 + 28 * num16 + 8] = 2;
			sim[num15 + 28 * num16 + 9] = 1;
		}
		bool[] opts = new bool[7] { false, false, true, true, true, true, true };
		HashSet<string> used = new HashSet<string>();
		Func<Season> read = () => new Season(sim, opts, 23, used);
		sim[num15 + 1682] = 2;
		Check(!read().changed, "Disabled realism leaves ratings intact");
		opts[0] = true;
		Check(read().ratings[1] == 88 && read().ratings[3] == 88 && read().actions == 8, "Two KO losses affect speed and cardio");
		sim[num15 + 1682] = 3;
		Check(read().actions == 1, "Three KO losses restrict training");
		used.Add(read().key);
		Check(!read().changed, "Same result cannot stack");
		used.Clear();
		sim[num15 + 1682] = 4;
		Check(read().effects.Contains("warning"), "Four KO losses warn");
		sim[num15 + 1682] = 5;
		Check(read().effects.Contains("Retirement due") && !read().changed, "Five KO losses advise retirement without writing a retired flag");
		sim[num15 + 9 + 112] = 2;
		Check(read().ko == 0, "Default excludes TKO and resets streak");
		opts[1] = true;
		Check(read().ko == 5, "Optional stoppage counting");
		for (int num17 = 2; num17 < 5; num17++)
		{
			sim[num15 + 28 * num17 + 8] = 1;
		}
		Check(read().ko == 0 && read().actions == 9, "Wins reset KO streak and grant optional training bonus");
		sim[119273] = 100;
		Check(read().actions == 100, "Training bonus capped at 100");
		sim[119277] = 12;
		Check(read().ratings[0] == 89 && read().ratings[1] == 89, "Modeled age 35 decline");
		used.Add("year12");
		Check(!read().changed, "No second decline in same year");
		sim[num15 + 1682] = 61;
		Reject(delegate
		{
			read();
		}, "Invalid history refused");
		Donor donor2 = roster.Fighters.First((Donor x) => x.Name.Contains("St-Pierre"));
		byte[] copied = f.Edit(stats, 10, donor2.Levels, catalog, importing: true)[f.PathName];
		Dictionary<int, int> dictionary5 = campData.Assign(f.Caf, donor2.Levels.Keys);
		campData.Apply(copied, dictionary5);
		Binary.VerifyCaf(copied);
		Check(dictionary5.Count > 0 && donor2.Levels.All((KeyValuePair<int, int> x) => copied[1368 + x.Key] == x.Value && copied[178660 + x.Key] == x.Value), "GSP import retains " + donor2.Levels.Count + " roster move levels with " + dictionary5.Count + " camp records");
		byte[] array17 = File.ReadAllBytes(Path.Combine(game, "assets", "DAT\\ytx\\EN\\system.ytx"));
		byte[] array18 = Camps.Message(array17);
		Check(array18.Length == array17.Length && Encoding.BigEndianUnicode.GetString(array18).Contains("No upgrades available. Learned moves at level 3 are already at MAX LEVEL.") && Binary.Same(array18, Camps.Message(array18)), "English camp message updated in place and repeatable");
		string text7 = Path.Combine(fixture, "mods", "DAT\\ytx\\EN\\system.ytx");
		string path4 = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text7, null } }, new Dictionary<string, byte[]> { { text7, array18 } }, checkGame: false);
		Transactions.Restore(fixture, Path.Combine(path4, "backup.txt"), checkGame: false);
		Check(!File.Exists(text7), "Camp text override can be undone");
		string text8 = Backups.Create(fixture, "Dan Leblanc - Slot 001", "Live ratings", manual: true);
		string text9 = Backups.Create(fixture, "Dan Leblanc - Slot 001", "Live ratings", manual: true);
		Check(text8 != text9 && Path.GetFileName(text8).Contains("Dan Leblanc - Slot 001 - Before Live ratings"), "Readable snapshot names and unique consecutive backups");
		Check(Backups.Clean("D:a*n /\\? ", 28) == "D a n", "Filename sanitization");
		Check(Backups.Describe(text8) == null, "Incomplete backups hidden");
		byte[] array19 = (byte[])f.Caf.Clone();
		array19[172] ^= 1;
		array19[119273] ^= 1;
		array19[1368] ^= 1;
		array19[1880] ^= 1;
		Check(Backups.Changes(f.Caf, array19, "Georges St-Pierre") == "Ratings + Actions + Moves from Georges St-Pierre + Camps", "Combined edits include donor and all changed categories");
		Dictionary<string, byte[]> old = new Dictionary<string, byte[]>
		{
			{ save, f.Caf },
			{ text, f.List }
		};
		Dictionary<string, byte[]> next = new Dictionary<string, byte[]>
		{
			{ save, c },
			{ text, l }
		};
		string text10 = Transactions.Apply(fixture, old, next, checkGame: false);
		Fighter fighter2 = Fighter.Open(save);
		Check(fighter2.Caf[172] == byte.MaxValue, "Edited save reopens with valid integrity and list pairing");
		Transactions.Restore(fixture, Path.Combine(text10, "backup.txt"), checkGame: false);
		Check(Binary.Same(File.ReadAllBytes(save), f.Caf) && Binary.Same(File.ReadAllBytes(text), f.List), "Multi-file backup restores exact original bytes");
		Backups.Entry entry = Backups.Describe(text10);
		Check(entry.Who == "Dan Leblanc - Slot 001" && !entry.Manual, "Picker reads fighter and slot");
		string text11 = Path.Combine(fixture, "UFC3-Editor-Backups", "20261207-230213-596-76dc29");
		Directory.CreateDirectory(text11);
		array7 = new string[4] { "backup.txt", "complete.txt", "0.bin", "1.bin" };
		foreach (string path5 in array7)
		{
			if (File.Exists(Path.Combine(text10, path5)))
			{
				File.Copy(Path.Combine(text10, path5), Path.Combine(text11, path5));
			}
		}
		Backups.Entry entry2 = Backups.Describe(text11);
		Check(entry2.Time.Hour == 23 && entry2.Time.Minute == 2 && entry2.Who == entry.Who && entry2.Action == "Before Fighter edit", "Legacy folders identified without renaming or metadata");
		File.WriteAllBytes(save, c);
		Reject(delegate
		{
			Transactions.Apply(fixture, old, next, checkGame: false);
		}, "Concurrent save change rejected");
		File.WriteAllBytes(save, f.Caf);
		string text12 = Path.Combine(fixture, "mods", "DAT", "careermode", "career_background.bin");
		byte[] array20 = File.ReadAllBytes(Binary.Asset(game, "DAT\\careermode\\career_background.bin"));
		Binary.BackgroundCheck(array20);
		byte[] array21 = (byte[])array20.Clone();
		for (int num18 = 0; num18 < 198; num18++)
		{
			Binary.Put32(array21, 16 + num18 * 4, 100);
		}
		Check(array20.Take(16).SequenceEqual(array21.Take(16)) && array20.Skip(808).SequenceEqual(array21.Skip(808)), "New-career patch preserves header and unrelated rows");
		string path6 = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text12, null } }, new Dictionary<string, byte[]> { { text12, array21 } }, checkGame: false);
		Check(File.Exists(text12), "New override created with backup manifest");
		Transactions.Restore(fixture, Path.Combine(path6, "backup.txt"), checkGame: false);
		Check(!File.Exists(text12), "Restore removes an override that did not previously exist");
		File.WriteAllBytes(text12, array20);
		string path7 = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text12, array20 } }, new Dictionary<string, byte[]> { { text12, array21 } }, checkGame: false);
		Transactions.Restore(fixture, Path.Combine(path7, "backup.txt"), checkGame: false);
		Check(Binary.Same(File.ReadAllBytes(text12), array20), "Existing override restored byte-for-byte");
		byte[] shop = File.ReadAllBytes(Path.Combine(game, "assets", "DAT\\shop\\CredShop.pac"));
		byte[] zero = Shop.Free(shop);
		int[] offsets = Shop.Prices(shop);
		Check(Binary.U32(shop, offsets[0]) == 25000 && offsets.All((int o) => Binary.U32(zero, o) == 0), "All 12 upgrade prices reduced to zero including the 25,000 CRED strength program");
		Check(Enumerable.Range(0, shop.Length).All((int i) => shop[i] == zero[i] || offsets.Any((int o) => i >= o && i < o + 4)), "Sponsor data and all non-price bytes preserved");
		byte[] badShop = (byte[])shop.Clone();
		badShop[offsets[0] - 32] = 0;
		Reject(delegate
		{
			Shop.Free(badShop);
		}, "Unexpected shop structure rejected");
		string text13 = Path.Combine(fixture, "mods", "DAT\\shop\\CredShop.pac");
		byte[][] array22 = new byte[2][] { null, shop };
		foreach (byte[] array23 in array22)
		{
			if (array23 != null)
			{
				File.WriteAllBytes(text13, array23);
			}
			string path8 = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { text13, array23 } }, new Dictionary<string, byte[]> { { text13, zero } }, checkGame: false);
			Check(Binary.Same(File.ReadAllBytes(text13), zero), "Free shop override verified on disk");
			Transactions.Restore(fixture, Path.Combine(path8, "backup.txt"), checkGame: false);
			Check(Binary.Same(Transactions.ReadMaybe(text13), array23), "Shop restore verified with " + ((array23 == null) ? "no previous override" : "an existing override"));
		}
		string newer = Transactions.Apply(fixture, old, next, checkGame: false);
		File.WriteAllBytes(save, f.Caf);
		Reject(delegate
		{
			Transactions.Restore(fixture, Path.Combine(newer, "backup.txt"), checkGame: false);
		}, "Restore refuses to overwrite subsequent file changes");
		File.WriteAllBytes(text, f.List);
		string blocked = Path.Combine(fixture, "blocked.dat");
		Directory.CreateDirectory(blocked);
		Reject(delegate
		{
			Transactions.Apply(fixture, new Dictionary<string, byte[]>
			{
				{ save, f.Caf },
				{ blocked, null }
			}, new Dictionary<string, byte[]>
			{
				{ save, c },
				{
					blocked,
					new byte[1] { 1 }
				}
			}, checkGame: false);
		}, "Partial write failure detected");
		Check(Binary.Same(File.ReadAllBytes(save), f.Caf), "Earlier file rolled back after partial write failure");
		Check(Binary.Same(File.ReadAllBytes(path), f.Caf) && Binary.Same(File.ReadAllBytes(f.ListPath), f.List), "Input save unchanged by tests");
		TattooChecks(game, path, output, roster);
		if (full)
		{
			CareerRoundTrip(game, fixture, path, roster);
		}
		else
		{
			log.Add("SKIPPED: career round trip on a copy of the 390 MB shared archive (several minutes, about 2 GB while it runs). Add full to the command line to run it.");
		}
		log.Add("Not tested: loading edited saves in the running game. No live game files were modified.");
	}

	/// <summary>
	/// Career looks end to end on a copy: the game's own shared archive is copied into the fixture, career ink
	/// and shorts are written the way the buttons write them, then removed and restored from the backups.
	/// </summary>
	private static void CareerRoundTrip(string game, string fixture, string save, Roster roster)
	{
		string stockSource = Path.Combine(game, "assets", Shorts.Archive);
		string tex = Path.Combine(Path.GetDirectoryName(save), "CAFTEX.DAT");
		if (!File.Exists(stockSource) || !File.Exists(tex))
		{
			log.Add("SKIPPED: career round trip. No shared archive or CAFTEX.DAT.");
			return;
		}
		string stock = Path.Combine(fixture, "assets", Shorts.Archive);
		Directory.CreateDirectory(Path.GetDirectoryName(stock));
		File.Copy(stockSource, stock, overwrite: true);
		string backups = Path.Combine(fixture, "UFC3-Editor-Backups");
		HashSet<string> older = new HashSet<string>(Directory.Exists(backups) ? Directory.GetDirectories(backups) : new string[0], StringComparer.OrdinalIgnoreCase);
		try
		{
			string key = CareerLook.ArchivePath(fixture);
			byte[] caftex = File.ReadAllBytes(tex);
			// Luiz Cane (#058) has a known sleeve; the fighter's own skin may have no ink at all.
			Shorts luiz = Shorts.Skins(game, roster).FirstOrDefault((Shorts s) => s.id == 58);
			Binary.Require(luiz != null, "Roster skin #058 not found.");
			SkinMap source = SkinMap.Read(luiz.Skin(), 0);
			TattooPart[] legs = new TattooPart[1] { TattooPart.RightArm };
			int[] partList = new int[1] { CareerLook.PartIndex(TattooPart.RightArm) };
			Func<byte[], byte[]> stamp = (byte[] atlas) => TattooInk.Apply(atlas, source, legs, TattooInk.DefaultSensitivity, TattooInk.DefaultStrength, swap: false);
			byte[] expected;
			byte[] inked = CareerLook.Skin(fixture, stamp, partList, out expected);
			Check(expected == null, "Career round trip: no mods copy before the first write");
			string first = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { key, expected } }, new Dictionary<string, byte[]> { { key, inked } }, checkGame: false, "Career tattoos", "All created fighters");
			Check(first != null && Binary.Same(File.ReadAllBytes(key), inked), "Career round trip: career ink written to the mods copy with a backup");
			byte[] again = CareerLook.Skin(fixture, stamp, partList, out expected);
			Check(Transactions.Apply(fixture, new Dictionary<string, byte[]> { { key, expected } }, new Dictionary<string, byte[]> { { key, again } }, checkGame: false) == null, "Career round trip: applying the same ink again changes nothing");
			Fighter fighter = Fighter.Open(save);
			string cut;
			byte[] shorts = CareerLook.ShortsDesign(fixture, fighter, caftex, out cut, out expected);
			string second = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { key, expected } }, new Dictionary<string, byte[]> { { key, shorts } }, checkGame: false, "Career shorts", "All created fighters");
			Check(second != null, "Career round trip: shorts for cut " + cut + " written on top");
			string part = Path.Combine(second, "0.delta");
			Check(File.Exists(part) && !File.Exists(Path.Combine(second, "0.bin")) && new FileInfo(part).Length < 20000000, "Career round trip: the backup holds only the changed parts (" + (File.Exists(part) ? (new FileInfo(part).Length / 1048576.0).ToString("0.0") : "?") + " MB instead of 369 MB)");
			byte[] removed = CareerLook.Skin(fixture, null, new int[0], out expected);
			string third = Transactions.Apply(fixture, new Dictionary<string, byte[]> { { key, expected } }, new Dictionary<string, byte[]> { { key, removed } }, checkGame: false, "Career tattoos removed", "All created fighters");
			byte[] stockBytes = File.ReadAllBytes(stock);
			bool skinBack = true;
			foreach (int inkPart in CareerLook.InkParts)
			{
				int room;
				int slot = Shorts.SkinSlot(removed, inkPart, out room);
				skinBack &= Binary.Same(Binary.Slice(removed, slot, room), Binary.Slice(stockBytes, slot, room));
			}
			int capacity;
			int at = Shorts.Locate(removed, cut, out capacity);
			Check(third != null && skinBack && !Binary.Same(Binary.Slice(removed, at, capacity), Binary.Slice(stockBytes, at, capacity)), "Career round trip: removing ink restores the skin and keeps the career shorts");
			Transactions.Restore(fixture, Path.Combine(third, "backup.txt"), checkGame: false);
			Transactions.Restore(fixture, Path.Combine(second, "backup.txt"), checkGame: false);
			Check(Binary.Same(File.ReadAllBytes(key), inked), "Career round trip: Restore backup steps back through each change");
			Transactions.Restore(fixture, Path.Combine(first, "backup.txt"), checkGame: false);
			Check(!File.Exists(key), "Career round trip: restoring the first backup removes the mods copy again");
		}
		finally
		{
			File.Delete(stock);
			string modsCopy = CareerLook.ArchivePath(fixture);
			if (File.Exists(modsCopy))
			{
				File.Delete(modsCopy);
			}
			// Each backup holds a full copy of the archive; drop the ones this check made.
			if (Directory.Exists(backups))
			{
				foreach (string item in Directory.GetDirectories(backups).Where((string x) => !older.Contains(x)))
				{
					Directory.Delete(item, recursive: true);
				}
			}
		}
	}
}
