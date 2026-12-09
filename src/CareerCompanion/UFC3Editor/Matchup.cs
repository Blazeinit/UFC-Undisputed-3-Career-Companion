using System.Text.RegularExpressions;

namespace UFC3Editor;

internal class Matchup
{
	internal string name;

	internal string handle;

	internal string key;

	internal int id;

	internal static Matchup Read(byte[] c, byte[] extra, byte[] ranking, Roster roster)
	{
		if (c == null || ranking == null || roster == null || ranking.Length < 16 || Binary.Name(ranking, 0, 8) != "Ranking")
		{
			return null;
		}
		Matchup match = null;
		for (int i = 0; i < 4; i++)
		{
			int num = 117928 + 320 * i;
			if ((c[num + 316] & 0x80) == 0)
			{
				continue;
			}
			for (int j = 0; j < 7; j++)
			{
				int num2 = num + 4 + 16 * j;
				int num3 = Binary.U16(c, num2 + 2);
				int num4 = Binary.U16(c, num2 + 4);
				if (num3 == 1000 == (num4 == 1000))
				{
					continue;
				}
				int num5 = CareerExtra.Resolve(c, (num3 == 1000) ? (num2 + 4) : (num2 + 2), extra, num2, 16);
				if (num5 >= Binary.U32(ranking, 12) || 16 + 56 * num5 + 56 > ranking.Length)
				{
					continue;
				}
				int num6 = Binary.U16(ranking, 16 + 56 * num5);
				if (roster.NamesById.TryGetValue(num6, out var value) && !string.IsNullOrWhiteSpace(value))
				{
					if (match != null)
					{
						return null;
					}
					Matchup match2 = new Matchup();
					match2.name = value;
					match2.id = num6;
					match2.handle = "@" + Regex.Replace(value, "[^\\p{L}\\p{N}]", "");
					match2.key = "bout" + Binary.U32(c, 179188) + "-" + c[119277] + "-" + c[119278] + "-" + num6;
					match = match2;
				}
			}
		}
		return match;
	}

	internal Buzz Message(string player, bool rematch, int streak)
	{
		int num = Buzz.Seed(key);
		if (num % 100 >= (rematch ? 70 : 45))
		{
			return null;
		}
		string[] array = (rematch ? new string[2]
		{
			"We’ve both seen the tape, " + player + ". I’ve made adjustments. Have you?",
			player + " I was hoping we’d get another one. See you at the weigh-in."
		} : new string[5]
		{
			player + " just got the same phone call I did. Hope you said yes.",
			"No interviews needed for this one. See you under the lights, " + player + ".",
			player + " I’m bringing my whole corner to the weigh-in. Save me a seat at the press conference.",
			"Been waiting for this matchup, " + player + ". Respect until that first bell.",
			(streak > 1) ? (player + " everyone keeps asking me about your " + streak + " straight wins. Let’s see what happens when the door shuts.") : (player + " let’s give them a reason to put us on the main card.")
		});
		Buzz buzz = new Buzz();
		buzz.id = key;
		buzz.user = handle;
		buzz.body = array[num / 100 % array.Length];
		buzz.likes = 65 + num % 201;
		buzz.tag = "OPPONENT";
		buzz.rival = true;
		return buzz;
	}
}
