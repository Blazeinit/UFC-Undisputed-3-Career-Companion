using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace UFC3Editor;

/// <summary>
/// The fighter pictures in DAT\menu\Textures\eventinterface.mpc: career news, matchups and fight cards. Each fighter
/// has a folder named by id with 00.dds (facing left), 01.dds (front) and 02.dds (facing right).
/// </summary>
internal sealed class CardArchive
{
	internal static readonly string[] Views = new string[3] { "00.dds", "01.dds", "02.dds" };

	internal const int Size = 512;

	internal const int Header = 128;

	internal readonly string File;

	private readonly Dictionary<int, Dictionary<string, (long at, int length)>> fighters = new Dictionary<int, Dictionary<string, (long, int)>>();

	internal CardArchive(string file)
	{
		File = file;
		using FileStream stream = System.IO.File.OpenRead(file);
		byte[] head = Read(stream, 0, 16);
		int tableLength = (int)Binary.U32(head, 0);
		long data = Binary.U32(head, 12);
		Binary.Require(tableLength >= 40 && tableLength < 4000000 && data < stream.Length, "Unknown card archive.");
		byte[] table = Read(stream, Binary.U32(head, 8), tableLength);
		foreach (int folder in Children(table, 0))
		{
			if (!int.TryParse(Binary.Name(table, folder + 4, 32), out var id))
			{
				continue;
			}
			Dictionary<string, (long, int)> views = fighters[id] = new Dictionary<string, (long, int)>();
			foreach (int file2 in Children(table, folder))
			{
				uint kind = Binary.U32(table, file2);
				if (kind >> 24 == 255)
				{
					views[Binary.Name(table, file2 + 4, 32)] = (data + Binary.U32(table, file2 + 36), (int)(kind & 0xFFFFFF) * 32);
				}
			}
		}
		Binary.Require(fighters.Count > 0, "Unknown card archive.");
	}

	/// <summary>Records are 40 bytes: child count or size, 32-byte name, first child or data offset.</summary>
	private static IEnumerable<int> Children(byte[] table, int record)
	{
		long count = Binary.U32(table, record) & 0xFFFF;
		long first = Binary.U32(table, record + 36);
		Binary.Require((first + count) * 40 <= table.Length, "Unknown card archive.");
		return Enumerable.Range(0, (int)count).Select((int i) => (int)(first + i) * 40);
	}

	private static byte[] Read(Stream stream, long at, int length)
	{
		Binary.Require(at >= 0 && length > 0 && at + length <= stream.Length, "Unknown card archive.");
		stream.Position = at;
		byte[] content = new byte[length];
		int total = 0;
		while (total < length)
		{
			int read = stream.Read(content, total, length - total);
			Binary.Require(read > 0, "Unknown card archive.");
			total += read;
		}
		return content;
	}

	internal byte[] Get(int id, string view)
	{
		if (!fighters.TryGetValue(id, out var views) || !views.TryGetValue(view, out var entry))
		{
			return null;
		}
		using FileStream stream = System.IO.File.OpenRead(File);
		return Read(stream, entry.at, entry.length);
	}

	/// <summary>True when every view is a 512 x 512 DXT5 picture, the only kind this writes.</summary>
	internal bool Fits(int id)
	{
		return Views.All(delegate(string view)
		{
			byte[] card = Get(id, view);
			return card != null && card.Length >= Header + Size * Size && Binary.Name(card, 0, 4) == "DDS " && BitConverter.ToInt32(card, 12) == Size && BitConverter.ToInt32(card, 16) == Size && Binary.Name(card, 84, 4) == "DXT5";
		});
	}

	/// <summary>Writes one picture's blocks into <paramref name="target"/>, a copy of this archive.</summary>
	internal void Put(Stream target, int id, string view, byte[] blocks)
	{
		Binary.Require(blocks.Length == Size * Size, "Wrong picture size.");
		target.Position = fighters[id][view].at + Header;
		target.Write(blocks, 0, blocks.Length);
	}
}

/// <summary>
/// Undisputed Reborn put new fighters in the 2012 game's slots, but many of its pictures still show the old fighter,
/// or only a grey silhouette. This makes new ones from the game's own fighter models, so they match who you fight.
/// Nothing is bundled: every picture comes from the player's own files. The replaced files are kept and can be put back.
/// </summary>
internal static class FighterCards
{
	private const string Textures = "DAT\\menu\\Textures\\";

	internal const string Archive = Textures + "eventinterface.mpc";

	private const string FacePack = Textures + "facepack\\fighterFace.pac";

	/// <summary>Reborn 1.1 fighters whose card shows somebody else in at least one view, an outdated look, or nobody.</summary>
	private const string Wrong = "2-4 7-8 10-11 14 16 18 20 23-32 35 37 39-41 43 46 49-53 55-56 58-59 61-62 65-67 70-72 75-76 78 80-81 83-89 92 95 98 102-103 113 116-123 126 128 130-131 134-135 137-138 147 149-152 154 156 158 160 163 165-166 168 170-171 190-199 201-262 264-271 273-299 303 305-308 310-313 315 318 322-329 333-346 401-421";

	/// <summary>Fighters whose small face picture is the old fighter too.</summary>
	private static readonly int[] WrongFaces = new int[3] { 8, 117, 118 };

	/// <summary>Fighters whose model can't be drawn here, and their slot in the original game, used when it is on this PC.</summary>
	private static readonly Dictionary<int, int> FromOriginal = new Dictionary<int, int> { { 272, 327 }, { 317, 317 }, { 332, 311 } };

	/// <summary>The main slot of each alternate slot (1000 to 1023); 0 where Reborn has no fighter.</summary>
	private static readonly int[] MainSlots = new int[24]
	{
		3, 0, 9, 20, 21, 22, 23, 33, 36, 39, 45, 105, 124, 148, 6, 308, 309, 311, 0, 315,
		316, 319, 320, 328
	};

	internal static IEnumerable<int> WrongCards => Wrong.Split(' ').SelectMany(delegate(string part)
	{
		int[] ends = part.Split('-').Select(int.Parse).ToArray();
		return Enumerable.Range(ends[0], ends[ends.Length - 1] - ends[0] + 1);
	});

	/// <summary>Cards taken from another slot of the same fighter.</summary>
	internal static Dictionary<int, int> Copies
	{
		get
		{
			Dictionary<int, int> copies = Enumerable.Range(0, MainSlots.Length).Where((int i) => MainSlots[i] != 0).ToDictionary((int i) => 1000 + i, (int i) => MainSlots[i]);
			copies[90] = 127;
			copies[263] = 128;
			return copies;
		}
	}

	/// <summary>
	/// Reborn and UFC3MONS share these game files, so both keep the originals in one place: the outer Reborn folder
	/// when there is one.
	/// </summary>
	internal static string Originals(string root)
	{
		string data = GameEdition.RebornFolder(root);
		string outer = Path.GetDirectoryName(Path.GetFullPath(data).TrimEnd('\\'));
		string home = (outer != null && GameEdition.Kind(outer) == GameKind.Reborn) ? outer : root;
		return Path.Combine(home, "UFC3-Editor-Settings", "originals", "fighter cards");
	}

	private static string Record(string root)
	{
		return Path.Combine(Originals(root), "fixed.txt");
	}

	private static string FaceFile(int id)
	{
		return Textures + "facepack\\fc" + id.ToString("D3") + ".dds";
	}

	private static string[] Files => new string[2] { Archive, FacePack }.Concat(WrongFaces.Select(FaceFile)).ToArray();

	private static string Live(string root, string file)
	{
		return Path.Combine(GameEdition.RebornFolder(root), file);
	}

	private static string Kept(string root, string file)
	{
		return Path.Combine(Originals(root), Path.GetFileName(file));
	}

	internal static string Hash(string file)
	{
		using FileStream stream = File.OpenRead(file);
		using SHA256 sha = SHA256.Create();
		return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
	}

	/// <summary>Files still as <see cref="Fix"/> left them, with their originals kept. Empty when there is nothing to undo.</summary>
	internal static List<string> Fixed(string root)
	{
		if (!File.Exists(Record(root)))
		{
			return new List<string>();
		}
		Dictionary<string, string> written = (from line in File.ReadAllLines(Record(root))
			select line.Split('\t') into part
			where part.Length == 2
			select part).ToDictionary((string[] part) => part[0], (string[] part) => part[1]);
		return Files.Where((string file) => written.TryGetValue(Path.GetFileName(file), out var hash) && File.Exists(Kept(root, file)) && File.Exists(Live(root, file)) && Hash(Live(root, file)) == hash).ToList();
	}

	internal sealed class Result
	{
		internal int Cards;

		internal int Faces;

		/// <summary>Fighters whose card could not be made and was left as it was.</summary>
		internal readonly List<int> Skipped = new List<int>();
	}

	/// <summary>Makes the pictures and puts them in the game. Nothing in the game changes until every picture is ready.</summary>
	/// <param name="names">The roster, to make sure a copied card is the same fighter.</param>
	/// <param name="recomp">The original game, or null.</param>
	/// <param name="progress">Gets 0 to 100; return false to stop.</param>
	internal static Result Fix(string root, Dictionary<int, string> names, string recomp, Func<int, bool> progress, bool checkGame = true, IEnumerable<int> only = null, string models = null)
	{
		Binary.Require(Binary.Reborn(root), "Select Undisputed Reborn first.");
		Binary.Require(GameEdition.ClientData(root) == null, "This Reborn checks its own game files, so the Companion only changes your saves there.");
		if (checkGame)
		{
			Transactions.GameClosed();
		}
		Binary.Require(Fixed(root).Count == 0, "The fighter cards are already fixed. Put the originals back first to make them again.");
		foreach (string file in Files)
		{
			Binary.Require(File.Exists(Live(root, file)), "A picture file is missing from this game: " + file);
		}
		long size = new FileInfo(Live(root, Archive)).Length;
		Binary.Require(new DriveInfo(Path.GetPathRoot(Path.GetFullPath(root))).AvailableFreeSpace > size * 2 + 200000000, "Not enough free space: this needs about " + ((size * 2 + 200000000) / 1000000000.0).ToString("0.0") + " GB on the game's drive.");
		Result result = new Result();
		CardArchive cards = new CardArchive(Live(root, Archive));
		string source = models ?? GameEdition.RebornFolder(root);
		HashSet<int> wanted = (only == null) ? null : new HashSet<int>(only);
		Func<int, bool> chosen = (int id) => wanted == null || wanted.Contains(id);
		ConcurrentDictionary<int, byte[][]> made = new ConcurrentDictionary<int, byte[][]>();
		ConcurrentDictionary<int, byte[]> faces = new ConcurrentDictionary<int, byte[]>();
		Render(source, WrongCards.Where(chosen).Where(cards.Fits).ToArray(), made, faces, progress);
		AddOriginals(cards, recomp, chosen, made);
		foreach (KeyValuePair<int, int> copy in Copies.Where((KeyValuePair<int, int> x) => chosen(x.Key) && cards.Fits(x.Key) && cards.Fits(x.Value)))
		{
			if (names.TryGetValue(copy.Key, out var a) && names.TryGetValue(copy.Value, out var b) && a == b)
			{
				made[copy.Key] = made.TryGetValue(copy.Value, out var views) ? views : CardArchive.Views.Select((string view) => Binary.Slice(cards.Get(copy.Value, view), CardArchive.Header, CardArchive.Size * CardArchive.Size)).ToArray();
			}
		}
		result.Skipped.AddRange(from id in WrongCards.Concat(FromOriginal.Keys).Concat(Copies.Keys)
			where chosen(id) && !made.ContainsKey(id)
			orderby id
			select id);
		Binary.Require(made.Count > 0, "None of the pictures could be made from this game's files. Nothing was changed.");
		result.Cards = made.Count;
		result.Faces = faces.Count;
		Install(root, cards, made, faces, checkGame);
		progress?.Invoke(100);
		return result;
	}

	private static void Render(string data, int[] ids, ConcurrentDictionary<int, byte[][]> made, ConcurrentDictionary<int, byte[]> faces, Func<int, bool> progress)
	{
		int done = 0;
		bool stop = false;
		ParallelOptions options = new ParallelOptions
		{
			MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2)
		};
		Parallel.ForEach(ids, options, delegate(int id, ParallelLoopState loop)
		{
			if (stop)
			{
				loop.Stop();
				return;
			}
			try
			{
				string name = id.ToString("D3");
				FighterModel model = new FighterModel(File.ReadAllBytes(Path.Combine(data, "DAT\\chara", name, name + ".pac")));
				model.LowerArms(42);
				double top = model.HeadTop();
				made[id] = new double[3] { 28, 0, -28 }.Select((double yaw) => model.Draw(CardArchive.Size, yaw, top - 7, 74).ToDxt5()).ToArray();
				if (WrongFaces.Contains(id))
				{
					faces[id] = model.Draw(128, 0, top - 2.2, 34).ToDxt5();
				}
			}
			catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is IndexOutOfRangeException)
			{
				// An unreadable model keeps its old card and is counted as skipped.
			}
			int percent = Interlocked.Increment(ref done) * 90 / ids.Length;
			if (progress != null && !progress(percent))
			{
				stop = true;
			}
		});
		if (stop)
		{
			throw new OperationCanceledException();
		}
	}

	private static void AddOriginals(CardArchive cards, string recomp, Func<int, bool> chosen, ConcurrentDictionary<int, byte[][]> made)
	{
		string file = (recomp == null) ? null : Path.Combine(recomp, "assets", Archive);
		if (file == null || !File.Exists(file))
		{
			return;
		}
		CardArchive original = new CardArchive(file);
		foreach (KeyValuePair<int, int> item in FromOriginal.Where((KeyValuePair<int, int> x) => chosen(x.Key) && cards.Fits(x.Key)))
		{
			byte[][] views = CardArchive.Views.Select(delegate(string view)
			{
				byte[] card = original.Get(item.Value, view);
				using Bitmap bitmap = (card == null) ? null : Art.Decode(card, graphic: true);
				return (bitmap == null) ? null : Pixels.From(bitmap, CardArchive.Size).ToDxt5();
			}).ToArray();
			if (views.All((byte[] view) => view != null))
			{
				made[item.Key] = views;
			}
		}
	}

	private static void Install(string root, CardArchive cards, IDictionary<int, byte[][]> made, IDictionary<int, byte[]> faces, bool checkGame)
	{
		string originals = Originals(root);
		Directory.CreateDirectory(originals);
		List<string> changed = new List<string>();
		try
		{
			File.Copy(cards.File, cards.File + ".new", overwrite: true);
			changed.Add(Archive);
			using (FileStream target = new FileStream(cards.File + ".new", FileMode.Open, FileAccess.Write))
			{
				foreach (KeyValuePair<int, byte[][]> item in made)
				{
					for (int i = 0; i < 3; i++)
					{
						cards.Put(target, item.Key, CardArchive.Views[i], item.Value[i]);
					}
				}
			}
			Dictionary<string, byte[]> packed = new Dictionary<string, byte[]>();
			foreach (KeyValuePair<int, byte[]> item in faces)
			{
				byte[] face = File.ReadAllBytes(Live(root, FaceFile(item.Key)));
				if (face.Length == 128 + 128 * 128 && Binary.Name(face, 84, 4) == "DXT5")
				{
					item.Value.CopyTo(face, 128);
					File.WriteAllBytes(Live(root, FaceFile(item.Key)) + ".new", face);
					changed.Add(FaceFile(item.Key));
					packed[Path.GetFileNameWithoutExtension(FaceFile(item.Key))] = face;
				}
			}
			if (packed.Count > 0)
			{
				File.WriteAllBytes(Live(root, FacePack) + ".new", PutFaces(File.ReadAllBytes(Live(root, FacePack)), packed));
				changed.Add(FacePack);
			}
			foreach (string file in changed)
			{
				File.Copy(Live(root, file), Kept(root, file), overwrite: true);
				Binary.Require(Hash(Kept(root, file)) == Hash(Live(root, file)), "The original pictures could not be kept, so nothing was changed.");
			}
			File.WriteAllLines(Record(root), changed.Select((string file) => Path.GetFileName(file) + "\t" + Hash(Live(root, file) + ".new")));
			if (checkGame)
			{
				Transactions.GameClosed();
			}
			Swap(root, changed);
		}
		finally
		{
			foreach (string file in Files)
			{
				File.Delete(Live(root, file) + ".new");
			}
		}
	}

	/// <summary>Puts every prepared ".new" file in place, or none: a failure puts the earlier ones back.</summary>
	private static void Swap(string root, List<string> files)
	{
		List<string> done = new List<string>();
		try
		{
			foreach (string file in files)
			{
				File.Replace(Live(root, file) + ".new", Live(root, file), Live(root, file) + ".old");
				done.Add(file);
			}
		}
		catch
		{
			foreach (string file in done)
			{
				File.Copy(Live(root, file) + ".old", Live(root, file), overwrite: true);
			}
			throw;
		}
		finally
		{
			foreach (string file in files)
			{
				File.Delete(Live(root, file) + ".old");
			}
		}
	}

	/// <summary>
	/// Puts the kept originals back, then removes those copies. Files changed by something else since stay as they
	/// are, and so do their kept originals.
	/// </summary>
	internal static int Restore(string root, bool checkGame = true)
	{
		if (checkGame)
		{
			Transactions.GameClosed();
		}
		List<string> files = Fixed(root);
		Binary.Require(files.Count > 0, "There are no fixed fighter cards to undo.");
		try
		{
			foreach (string file in files)
			{
				File.Copy(Kept(root, file), Live(root, file) + ".new", overwrite: true);
				Binary.Require(Hash(Live(root, file) + ".new") == Hash(Kept(root, file)), "The originals could not be copied. Nothing was changed.");
			}
			Swap(root, files);
		}
		finally
		{
			foreach (string file in files)
			{
				File.Delete(Live(root, file) + ".new");
			}
		}
		foreach (string file in files)
		{
			File.Delete(Kept(root, file));
		}
		File.Delete(Record(root));
		return files.Count;
	}

	/// <summary>
	/// Replaces faces in fighterFace.pac (16-byte head, then 32-byte records: name, type, packed size, offset). A face
	/// that no longer fits its place goes to the end; every other byte stays the same.
	/// </summary>
	internal static byte[] PutFaces(byte[] pack, Dictionary<string, byte[]> faces)
	{
		int count = (int)Binary.U32(pack, 0);
		Binary.Require(count > 0 && 16 + 32L * count <= pack.Length, "Unknown face pack.");
		List<byte> result = new List<byte>(pack);
		for (int record = 16; record < 16 + 32 * count; record += 32)
		{
			if (!faces.TryGetValue(Binary.Name(pack, record, 16), out var face))
			{
				continue;
			}
			int size = (int)Binary.U32(pack, record + 20);
			int at = (int)Binary.U32(pack, record + 24);
			Binary.Require(at > 0 && size > 18 && at + size <= pack.Length && Binary.Name(pack, at, 4) == "YZLI", "Unknown face pack.");
			byte[] packed = Deflate(Binary.Slice(pack, at, 16), face);
			int room = (size + 15) / 16 * 16;
			if (packed.Length > room || at + room > pack.Length)
			{
				Pad(result);
				at = result.Count;
				result.AddRange(packed);
				Pad(result);
			}
			else
			{
				for (int i = 0; i < room; i++)
				{
					result[at + i] = (byte)((i < packed.Length) ? packed[i] : 0);
				}
			}
			byte[] place = new byte[8];
			Binary.Put32(place, 0, packed.Length);
			Binary.Put32(place, 4, at);
			for (int i = 0; i < 8; i++)
			{
				result[record + 20 + i] = place[i];
			}
		}
		return result.ToArray();
	}

	private static void Pad(List<byte> bytes)
	{
		while (bytes.Count % 16 != 0)
		{
			bytes.Add(0);
		}
	}

	private static byte[] Deflate(byte[] head, byte[] content)
	{
		BitConverter.GetBytes(content.Length).CopyTo(head, 4);
		using MemoryStream stream = new MemoryStream();
		stream.Write(head, 0, 16);
		stream.WriteByte(120);
		stream.WriteByte(156);
		using (DeflateStream deflate = new DeflateStream(stream, CompressionLevel.Optimal, leaveOpen: true))
		{
			deflate.Write(content, 0, content.Length);
		}
		byte[] check = new byte[4];
		Binary.Put32(check, 0, (int)Shorts.Adler(content));
		stream.Write(check, 0, 4);
		return stream.ToArray();
	}
}
