using System;
using System.Collections.Generic;
using System.IO;

namespace UFC3Editor;

/// <summary>
/// Personal details shown on the dashboard that the game save doesn't hold: nickname, hometown
/// and division. Stored beside the fighter's backstory in UFC3-Editor-Settings, never in the save.
/// </summary>
internal sealed class FighterProfile
{
	internal string Nickname = "";

	internal string Hometown = "";

	internal string Division = "";

	internal bool IsEmpty => Nickname.Length == 0 && Hometown.Length == 0 && Division.Length == 0;

	/// <summary>Profiles that came built in before profiles were editable, keyed by fighter name.</summary>
	private static readonly Dictionary<string, FighterProfile> BuiltIn = new Dictionary<string, FighterProfile>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"Dan Leblanc",
			new FighterProfile
			{
				Nickname = "The Dragon",
				Hometown = "Sydney, Australia",
				Division = "Middleweight"
			}
		}
	};

	/// <summary>Backstories that came built in, keyed by fighter name.</summary>
	private static readonly Dictionary<string, string> BuiltInStories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"Dan Leblanc",
			"At a Sydney gym, Dan was always the last to leave. His coach called him The Dragon because he saved his fire for the final round. At 27, he’s taking that patience into the middleweight division."
		}
	};

	/// <summary>The profile file that goes with a backstory file.</summary>
	internal static string PathFor(string storyFile)
	{
		if (storyFile == null)
		{
			return null;
		}
		return storyFile.EndsWith(".story.txt", StringComparison.OrdinalIgnoreCase) ? storyFile.Substring(0, storyFile.Length - ".story.txt".Length) + ".profile.txt" : storyFile + ".profile.txt";
	}

	/// <summary>The built-in backstory for a fighter, or null.</summary>
	internal static string BuiltInStory(string name)
	{
		return name != null && BuiltInStories.TryGetValue(name, out string story) ? story : null;
	}

	/// <summary>Reads the saved profile, or the built-in one for this fighter, or an empty profile.</summary>
	internal static FighterProfile Load(string file, string name)
	{
		try
		{
			if (file != null && File.Exists(file))
			{
				return Parse(File.ReadAllLines(file));
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return name != null && BuiltIn.TryGetValue(name, out FighterProfile builtIn) ? builtIn.Copy() : new FighterProfile();
	}

	internal static FighterProfile Parse(IEnumerable<string> lines)
	{
		FighterProfile profile = new FighterProfile();
		foreach (string line in lines)
		{
			int eq = line.IndexOf('=');
			if (eq <= 0)
			{
				continue;
			}
			string key = line.Substring(0, eq).Trim();
			string value = Clean(line.Substring(eq + 1));
			if (key.Equals("nickname", StringComparison.OrdinalIgnoreCase))
			{
				profile.Nickname = value;
			}
			else if (key.Equals("hometown", StringComparison.OrdinalIgnoreCase))
			{
				profile.Hometown = value;
			}
			else if (key.Equals("division", StringComparison.OrdinalIgnoreCase))
			{
				profile.Division = value;
			}
		}
		return profile;
	}

	internal string[] ToLines()
	{
		return new string[4]
		{
			"# Career Companion fighter profile",
			"nickname=" + Clean(Nickname),
			"hometown=" + Clean(Hometown),
			"division=" + Clean(Division)
		};
	}

	/// <summary>Writes the profile atomically.</summary>
	internal void Save(string file)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(file));
		string temp = file + "." + Guid.NewGuid().ToString("N");
		File.WriteAllLines(temp, ToLines());
		if (File.Exists(file))
		{
			File.Replace(temp, file, null);
		}
		else
		{
			File.Move(temp, file);
		}
	}

	internal FighterProfile Copy()
	{
		return new FighterProfile
		{
			Nickname = Nickname,
			Hometown = Hometown,
			Division = Division
		};
	}

	/// <summary>One line, no control characters, at most 40 characters.</summary>
	internal static string Clean(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		char[] chars = text.ToCharArray();
		for (int i = 0; i < chars.Length; i++)
		{
			if (char.IsControl(chars[i]))
			{
				chars[i] = ' ';
			}
		}
		string clean = new string(chars).Trim();
		return clean.Length > 40 ? clean.Substring(0, 40).Trim() : clean;
	}
}
