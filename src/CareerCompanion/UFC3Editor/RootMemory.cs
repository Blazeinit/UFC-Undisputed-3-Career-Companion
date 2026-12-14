using System;
using System.Collections.Generic;
using System.IO;

namespace UFC3Editor;

/// <summary>
/// Remembers the game folder between runs, so the Companion opens straight on the last Recomp folder
/// instead of asking every time. Stored per user in %LOCALAPPDATA%\UFC3 Career Companion\game-folder.txt,
/// which works the same for the installed and the portable edition.
/// </summary>
internal static class RootMemory
{
	internal static string StoreFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UFC3 Career Companion", "game-folder.txt");

	/// <summary>True when the folder holds a game the Companion can open (see <see cref="GameEdition"/>).</summary>
	internal static bool IsGame(string folder)
	{
		return GameEdition.Kind(folder) != GameKind.None;
	}

	/// <summary>The remembered folder, or null when none is stored or it no longer holds the game.</summary>
	internal static string Load(string file = null)
	{
		try
		{
			string path = file ?? StoreFile;
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path).Trim();
			return IsGame(text) ? text : null;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			return null;
		}
	}

	/// <summary>Stores the folder. Failing to store it is not an error: the user is simply asked next time.</summary>
	internal static void Save(string folder, string file = null)
	{
		try
		{
			string path = file ?? StoreFile;
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, Path.GetFullPath(folder).TrimEnd('\\') + Environment.NewLine);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
		}
	}

	/// <summary>
	/// Folders to try at start-up, best first: the setup hand-off, the remembered folder, the game folder the
	/// EXE sits in (the installed edition lives in &lt;game&gt;\CareerCompanion), then the default Recomp folder.
	/// </summary>
	internal static IEnumerable<string> Candidates(string exeFolder, string defaultRoot)
	{
		List<string> list = new List<string>();
		list.Add(Environment.GetEnvironmentVariable("U3CC_SETUP_ROOT"));
		list.Add(Load());
		string text = exeFolder;
		for (int i = 0; i < 3; i++)
		{
			if (string.IsNullOrEmpty(text))
			{
				break;
			}
			list.Add(text);
			text = Path.GetDirectoryName(text);
		}
		list.Add(defaultRoot);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in list)
		{
			if (IsGame(item) && hashSet.Add(Path.GetFullPath(item).TrimEnd('\\')))
			{
				yield return item;
			}
		}
	}
}
