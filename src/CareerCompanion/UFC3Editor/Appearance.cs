using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal static class Appearance
{
	private struct Region
	{
		public long Address;

		public long Allocation;

		public uint AllocationProtect;

		public uint Padding;

		public long Length;

		public uint State;

		public uint Protect;

		public uint Type;

		public uint Reserved;
	}

	internal class Ratings
	{
		internal long Player;

		internal long Start;

		internal int Pid;

		internal byte[] Data;
	}

	private const int Size = 5420;

	private const string Original = "AA67B160E29378ECD23572C5DA50C286722B1113EB922224333EF25012AAB2BE";

	private const string Build = "198E4F7BD7C7BFD249957BEB1E6CC86FCAAAA1ED6E2E7A9085ADA1AE24F3B36E";

	private static int sessionId;

	private static DateTime sessionStart;

	private static long sessionBase;

	private static bool leftMain;

	internal static bool Watching => sessionId != 0;

	internal static long CheckShortsMenu(string root, Fighter f)
	{
		Binary.Require(!Binary.Reborn(root), "Career shorts require Recomp.");
		Process[] processesByName = Process.GetProcessesByName("ufc3");
		try
		{
			Binary.Require(processesByName.Length == 1, "Open one Recomp career at My Fighter.");
			Process process = processesByName[0];
			string fullPath = Path.GetFullPath(Path.Combine(root, "ufc3.exe"));
			Binary.Require(string.Equals(process.MainModule.FileName, fullPath, StringComparison.OrdinalIgnoreCase), "Choose the running Recomp folder.");
			string text = Binary.Hex(File.ReadAllBytes(fullPath));
			Binary.Require(text == "198E4F7BD7C7BFD249957BEB1E6CC86FCAAAA1ED6E2E7A9085ADA1AE24F3B36E" || text == "A074037439D846B4626C473614EC92634521C275E580E289B794ADBF3B099FF2", "Unknown Recomp build. Close it to edit shorts.");
			DateTime started = process.StartTime.ToUniversalTime();
			IntPtr intPtr = OpenProcess(4112, inherit: false, process.Id);
			Binary.Require(intPtr != IntPtr.Zero, "Cannot read Career. Run both apps at the same privilege level.");
			try
			{
				Inspect(intPtr, GuestBase(root, started), f);
				return started.Ticks;
			}
			finally
			{
				CloseHandle(intPtr);
			}
		}
		finally
		{
			Process[] array = processesByName;
			foreach (Process process2 in array)
			{
				process2.Dispose();
			}
		}
	}

	internal static int[] Flags(byte[] data)
	{
		Binary.Require(data.Length == 5420, "Unexpected menu size.");
		List<int> list = new List<int>();
		byte[] array = (byte[])data.Clone();
		int[] array2 = new int[4] { 0, 600, 2040, 3784 };
		foreach (int num in array2)
		{
			for (int k = num; k + 60 <= 5420 && Binary.U32(data, k) != uint.MaxValue; k += 60)
			{
				uint num2 = Binary.U32(data, k + 4);
				if (num2 >= 37 && num2 <= 62)
				{
					for (int l = 1; l <= 3; l++)
					{
						int num3 = k + 19 + l * 4;
						list.Add(num3);
						array[num3] = 0;
					}
				}
			}
		}
		Binary.Require(list.Count == 78 && Binary.Hex(array) == "AA67B160E29378ECD23572C5DA50C286722B1113EB922224333EF25012AAB2BE" && list.All((int i) => data[i] == 0 || data[i] == 1), "Unrecognized appearance menu. No changes made.");
		return list.ToArray();
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr OpenProcess(int access, bool inherit, int pid);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr h);

	[DllImport("kernel32.dll")]
	private static extern long VirtualQueryEx(IntPtr h, long address, out Region region, long size);

	[DllImport("kernel32.dll")]
	private static extern bool ReadProcessMemory(IntPtr h, long address, byte[] data, long count, out long done);

	[DllImport("kernel32.dll")]
	private static extern bool WriteProcessMemory(IntPtr h, long address, byte[] data, long count, out long done);

	private static byte[] Read(IntPtr h, long address)
	{
		byte[] array = new byte[5420];
		Binary.Require(ReadProcessMemory(h, address, array, 5420L, out var done) && done == 5420, "Could not read the menu. Restart the game and retry.");
		return array;
	}

	internal static long Locate(IntPtr h, long virtualBase)
	{
		Binary.Require(virtualBase >= 4294967296L && (virtualBase & 0xFFFF) == 0, "Invalid guest memory base.");
		long num = checked(virtualBase + 2201110728u);
		Binary.Require(VirtualQueryEx(h, num, out var region, 48L) == 48 && region.State == 4096 && (region.Protect & 0x100) == 0 && (region.Protect & 0xCCu) != 0 && region.Address + region.Length >= num + 5420, "The guest menu is not ready. Wait for the main menu and retry.");
		Flags(Read(h, num));
		return num;
	}

	internal static long GuestBase(string root, DateTime started)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(root, "logs"));
		if (directoryInfo.Exists)
		{
			foreach (FileInfo item in from f in directoryInfo.GetFiles("ufc3*.log")
				where f.LastWriteTimeUtc >= started.AddSeconds(-5.0)
				orderby f.LastWriteTimeUtc descending
				select f)
			{
				using StreamReader streamReader = new StreamReader(new FileStream(item.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
				for (int i = 0; i < 4096; i++)
				{
					if (streamReader.EndOfStream)
					{
						break;
					}
					Match match = Regex.Match(streamReader.ReadLine() ?? "", "Guest memory arena mapped: virtual base 0x([A-Fa-f0-9]+), physical base");
					if (match.Success)
					{
						return Convert.ToInt64(match.Groups[1].Value, 16);
					}
				}
			}
		}
		return 4294967296L;
	}

	internal static void Toggle(IntPtr h, long address, bool enabled, bool careerOnly = false)
	{
		byte[] data = Read(h, address);
		int[] source = Flags(data);
		if (careerOnly)
		{
			source = source.Where((int o, int i) => i % 3 == 0).ToArray();
		}
		List<int> list = new List<int>();
		byte value = (byte)(enabled ? 1u : 0u);
		byte[] array = (byte[])data.Clone();
		long done;
		try
		{
			foreach (int item in source.Where((int i) => data[i] != value))
			{
				Binary.Require(WriteProcessMemory(h, address + item, new byte[1] { value }, 1L, out done) && done == 1, "Menu update failed. Restart the game.");
				list.Add(item);
				array[item] = value;
			}
			Binary.Require(Binary.Same(Read(h, address), array), "Menu verification failed. Restart the game.");
		}
		catch
		{
			foreach (int item2 in list)
			{
				WriteProcessMemory(h, address + item2, new byte[1] { data[item2] }, 1L, out done);
			}
			throw;
		}
	}

	internal static string Snapshot(string root, Fighter f, string reason = "Appearance")
	{
		string text = Path.Combine(root, "userdata") + Path.DirectorySeparatorChar;
		string text2 = Backups.Create(root, (f.Record == null) ? Backups.Who(f.PathName, f.Caf) : f.Name, reason, manual: true);
		List<string> list = new List<string>();
		string[] array = new string[3]
		{
			Path.GetDirectoryName(f.PathName),
			Path.GetDirectoryName(f.ListPath),
			Path.Combine(text, "career_extra")
		};
		foreach (string text3 in array)
		{
			if (Directory.Exists(text3))
			{
				list.AddRange(Directory.GetFiles(text3));
			}
			if (File.Exists(text3 + ".header"))
			{
				list.Add(text3 + ".header");
			}
		}
		foreach (string item in list.Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			Binary.Require(item.StartsWith(text, StringComparison.OrdinalIgnoreCase), "Unexpected fighter path.");
			string text4 = Path.Combine(text2, "userdata", item.Substring(text.Length));
			Directory.CreateDirectory(Path.GetDirectoryName(text4));
			File.Copy(item, text4);
			Binary.Require(Binary.Same(File.ReadAllBytes(item), File.ReadAllBytes(text4)), "Backup verification failed.");
		}
		Binary.Require(Binary.Same(File.ReadAllBytes(f.PathName), f.RawBank ?? f.Caf) && Binary.Same(File.ReadAllBytes(f.ListPath), f.List), "Save changed. Click Load and try again.");
		File.WriteAllText(Path.Combine(text2, "RESTORE.txt"), "Close UFC Undisputed 3. Copy the backed-up userdata folder into your game folder to restore this snapshot. This replaces the saved fighter and shared system files, including any newer progress. Keep a copy of current userdata first.");
		return text2;
	}

	internal static bool ShouldRestore(string scene, ref bool away)
	{
		if (string.IsNullOrEmpty(scene))
		{
			return false;
		}
		if (scene.StartsWith("OFFLINE_OPTION", StringComparison.Ordinal))
		{
			return true;
		}
		if (scene.StartsWith("MAIN_MENU", StringComparison.Ordinal))
		{
			return away;
		}
		if (scene.StartsWith("CAF_", StringComparison.Ordinal) || scene.StartsWith("CAREER", StringComparison.Ordinal) || scene.StartsWith("CREATE_", StringComparison.Ordinal))
		{
			away = true;
		}
		return false;
	}

	private static string Scene(IntPtr h, long arena)
	{
		byte[] array = new byte[4];
		if (!ReadProcessMemory(h, arena + 2202294520u, array, 4L, out var done) || done != 4)
		{
			return "";
		}
		uint num = Binary.U32(array, 0);
		if (num < 65536 || num > 4294967040u || !ReadProcessMemory(h, arena + num + 16, array, 4L, out done) || done != 4)
		{
			return "";
		}
		uint num2 = Binary.U32(array, 0);
		byte[] array2 = new byte[64];
		if (num2 < 65536 || num2 > 4294967040u || !ReadProcessMemory(h, arena + num2 + 136, array2, 64L, out done) || done != 64)
		{
			return "";
		}
		return Binary.Name(array2, 0, 64);
	}

	internal static string Poll()
	{
		if (!Watching)
		{
			return null;
		}
		Process processById;
		try
		{
			processById = Process.GetProcessById(sessionId);
		}
		catch (ArgumentException)
		{
			sessionId = 0;
			return "Game closed. Appearance unlock cleared.";
		}
		using (processById)
		{
			if (processById.HasExited || processById.StartTime.ToUniversalTime() != sessionStart)
			{
				sessionId = 0;
				return "Appearance session ended.";
			}
			IntPtr intPtr = OpenProcess(4112, inherit: false, processById.Id);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			bool flag;
			try
			{
				string scene = Scene(intPtr, sessionBase);
				flag = ShouldRestore(scene, ref leftMain);
				if (leftMain && !flag)
				{
					flag = AtMyFighter(intPtr, sessionBase);
				}
			}
			finally
			{
				CloseHandle(intPtr);
			}
			if (!flag)
			{
				return null;
			}
			intPtr = OpenProcess(4152, inherit: false, processById.Id);
			Binary.Require(intPtr != IntPtr.Zero, "Could not reset appearance. Restart the game.");
			try
			{
				Binary.Require(!processById.HasExited, "Game closed.");
				Toggle(intPtr, Locate(intPtr, sessionBase), enabled: false, careerOnly: true);
				sessionId = 0;
				return "Original appearance menu restored automatically. Reopen Options if it was already open.";
			}
			finally
			{
				CloseHandle(intPtr);
			}
		}
	}

	internal static string Run(string root, Fighter fighter, bool enabled)
	{
		Binary.Require(!Binary.Reborn(root), "Live ratings and the appearance unlock require Recomp 1.2.2. Use saved fighter edits with Xenia closed.");
		string fullPath = Path.GetFullPath(Path.Combine(root, "ufc3.exe"));
		Process[] processesByName = Process.GetProcessesByName("ufc3");
		Binary.Require(processesByName.Length == 1, "Open Career > My Fighter in one copy of UFC Undisputed 3.");
		using Process process = processesByName[0];
		Binary.Require(string.Equals(process.MainModule.FileName, fullPath, StringComparison.OrdinalIgnoreCase) && Binary.Hex(File.ReadAllBytes(fullPath)) == "198E4F7BD7C7BFD249957BEB1E6CC86FCAAAA1ED6E2E7A9085ADA1AE24F3B36E", "This unlock supports only the original selected v1.2.2 executable.");
		IntPtr intPtr = OpenProcess(4152, inherit: false, process.Id);
		Binary.Require(intPtr != IntPtr.Zero, "Cannot access UFC Undisputed 3. Run the editor and game at the same privilege level.");
		try
		{
			long num = GuestBase(root, process.StartTime.ToUniversalTime());
			long num2 = Locate(intPtr, num);
			if (enabled)
			{
				Inspect(intPtr, num, fighter);
				byte[] table = Read(intPtr, num2);
				Binary.Require(Flags(table).All((int i) => table[i] == 0), "Appearance is already enabled. Restore menu first, or restart if you used an earlier version.");
			}
			string result = (enabled ? Snapshot(root, Fighter.Open(fighter.PathName)) : null);
			if (enabled)
			{
				Inspect(intPtr, num, fighter);
			}
			Toggle(intPtr, num2, enabled, careerOnly: true);
			sessionId = (enabled ? process.Id : 0);
			sessionStart = process.StartTime.ToUniversalTime();
			sessionBase = num2 - 2201110728u;
			leftMain = false;
			return result;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}

	private static byte[] Bytes(IntPtr h, long arena, long ptr, int count)
	{
		byte[] array = new byte[count];
		Binary.Require(ptr >= 65536 && ptr + count <= 4294967296L && ReadProcessMemory(h, arena + ptr, array, count, out var done) && done == count, "Return to Career > My Fighter and wait for it to finish loading.");
		return array;
	}

	private static long Word(IntPtr h, long arena, long ptr)
	{
		return Binary.U32(Bytes(h, arena, ptr, 4), 0);
	}

	internal static bool AtMyFighter(IntPtr h, long arena)
	{
		try
		{
			Func<long, long> func = (long p) => Word(h, arena, p);
			long num = func(2202294520L);
			long num2 = func(2201343136L);
			return func(num) == 2182059168u && func(num + 108) == 4 && func(func(num + 16)) == 2182206320u && func(num2) == 2181104428u && func(func(num2 + 16) + 4) == 5;
		}
		catch (InvalidDataException)
		{
			return false;
		}
	}

	internal static Ratings Inspect(IntPtr h, long arena, Fighter fighter)
	{
		Binary.Require(fighter != null && fighter.Career && AtMyFighter(h, arena), "Open Career > My Fighter. Stay on that screen, outside Customize, training and fights.");
		Func<long, long> func = (long p) => Word(h, arena, p);
		long num = func(2201343136L);
		long num2 = func(num + 20);
		long num3 = func(num2 + 4);
		long num4 = func(2203546680L);
		Binary.Require(func(num2) == 2181104512u && func(num3) == 2181104768u, "Unsupported career player layout.");
		byte[] b = Bytes(h, arena, num4 + 179188, 87);
		uint num5 = Binary.U32(fighter.Caf, 179188);
		Binary.Require(Binary.U16(Bytes(h, arena, num3 + 54, 2), 0) == num5 && Binary.U32(b, 0) == num5 && Binary.Name(b, 12, 50) == Binary.Name(fighter.Caf, 179200, 50) && Binary.Name(b, 62, 25) == Binary.Name(fighter.Caf, 179250, 25), "The active fighter does not match the selected career. Switch fighter and try again.");
		Ratings ratings = new Ratings();
		ratings.Player = num3;
		ratings.Data = Bytes(h, arena, num3 + 4, 22);
		return ratings;
	}

	internal static void WriteRatings(IntPtr h, long arena, Fighter f, Ratings previous, byte[] target)
	{
		Binary.Require(target != null && target.Length == 22, "Expected 22 ratings.");
		Ratings current = Inspect(h, arena, f);
		Binary.Require(current.Player == previous.Player && Binary.Same(current.Data, previous.Data), "The active player or ratings changed. Read live again.");
		long address = arena + current.Player + 4;
		long done;
		bool flag = WriteProcessMemory(h, address, target, 22L, out done) && done == 22;
		byte[] array = Bytes(h, arena, current.Player + 4, 22);
		if (flag && Binary.Same(array, target))
		{
			return;
		}
		if (AtMyFighter(h, arena) && Inspect(h, arena, f).Player == current.Player && array.Select((byte v, int i) => v == target[i] || v == current.Data[i]).All((bool v) => v))
		{
			WriteProcessMemory(h, address, current.Data, 22L, out done);
			if (Binary.Same(Bytes(h, arena, current.Player + 4, 22), current.Data))
			{
				throw new IOException("Update failed. Previous ratings restored.");
			}
		}
		throw new IOException("Live ratings could not be verified. Exit without saving and reload your career.");
	}

	internal static Ratings Live(string root, Fighter f, Ratings prev = null, byte[] next = null)
	{
		Binary.Require(!Binary.Reborn(root), "Live ratings and the appearance unlock require Recomp 1.2.2. Use saved fighter edits with Xenia closed.");
		Process[] processesByName = Process.GetProcessesByName("ufc3");
		Binary.Require(processesByName.Length == 1, "Start one copy of Recomp and open Career > My Fighter.");
		using Process process = processesByName[0];
		string fullPath = Path.GetFullPath(Path.Combine(root, "ufc3.exe"));
		Binary.Require(string.Equals(process.MainModule.FileName, fullPath, StringComparison.OrdinalIgnoreCase) && Binary.Hex(File.ReadAllBytes(fullPath)) == "198E4F7BD7C7BFD249957BEB1E6CC86FCAAAA1ED6E2E7A9085ADA1AE24F3B36E", "Unsupported game executable.");
		long ticks = process.StartTime.ToUniversalTime().Ticks;
		IntPtr intPtr = OpenProcess((next == null) ? 4112 : 4152, inherit: false, process.Id);
		Binary.Require(intPtr != IntPtr.Zero, "Unable to access the game. Run both programs at the same privilege level.");
		try
		{
			long arena = GuestBase(root, process.StartTime.ToUniversalTime());
			Ratings ratings = Inspect(intPtr, arena, f);
			ratings.Pid = process.Id;
			ratings.Start = ticks;
			if (next != null)
			{
				Binary.Require(prev != null && prev.Pid == process.Id && prev.Start == ticks, "Game restarted. Read live again.");
				Fighter fighter = Fighter.Open(f.PathName);
				Binary.Require(fighter.Name == f.Name && fighter.Career && Binary.U32(fighter.Caf, 179188) == Binary.U32(f.Caf, 179188), "Save changed. Reload saves first.");
				Snapshot(root, fighter, "Live ratings");
				WriteRatings(intPtr, arena, f, prev, next);
				ratings.Data = (byte[])next.Clone();
			}
			return ratings;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}
}
