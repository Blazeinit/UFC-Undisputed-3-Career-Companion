using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal class Buzz
{
	internal string savedLine = "";

	internal string savedUser = "";

	internal string id;

	internal string user;

	internal string body;

	internal string tag;

	internal string anchor;

	internal int likes;

	internal int gain;

	internal bool mine;

	internal static string[] Fans = new string[12]
	{
		"@CornerSeat", "@BellToBell", "@MayaMMA", "@TheScorecard", "@LateCardLeo", "@CageSideJess", "@FightTape", "@RoundFive", "@SouthpawSam", "@OctagonOllie",
		"@NoEasyRounds", "@TheWalkout"
	};

	internal Buzz replyingTo;

	internal Buzz quote;

	internal string call = "";

	internal bool rival;

	internal int count;

	internal string parent = "";

	internal string target = "";

	internal string opponent = "";

	internal bool HasContext
	{
		get
		{
			if (replyingTo == null && quote == null)
			{
				return call != "";
			}
			return true;
		}
	}

	internal static int Seed(string s)
	{
		int num = 17;
		foreach (char c in s)
		{
			num = num * 31 + c;
		}
		return num & 0x7FFFFFFF;
	}

	private static string Pick(int k, params string[] options)
	{
		return options[k % options.Length];
	}

	internal static Buzz Fight(string key, string who, string opponent, int result, int method, int round, int index, string clock = null)
	{
		int num = Seed(key);
		string text = ((round > 0) ? (" in round " + round) : "");
		if (clock != null && clock != "—" && method <= 6)
		{
			text = text + " at " + clock;
		}
		string text2 = FightResult.Word(method);
		string text3 = result switch
		{
			3 => "A draw for " + who + " and " + opponent + ". Who had it the other way? I need that rematch.", 
			2 => Pick(num, "Tough night for " + who + ". Credit to " + opponent + ". Who should be next?", "Still backing " + who + " after that loss to " + opponent + ". One fight doesn’t define a career."), 
			_ => text2 switch
			{
				"decision" => Pick(num, who + " gets the nod over " + opponent + ". How did everyone score it?", "I had " + who + " ahead too. A decision over " + opponent + " is a solid night’s work."), 
				"KO" => Pick(num, who + " just knocked out " + opponent + text + ". I was still getting settled in my seat!", "I’ve watched the replay three times. " + who + " knocked out " + opponent + text + ".", "I need a replay. " + who + " just put " + opponent + " away by KO" + text + "!"), 
				"submission" => who + " gets the submission against " + opponent + text + ". That’s the finish I want to see on the replay.", 
				"TKO" => Pick(num, "A TKO for " + who + " against " + opponent + text + ". Give this fighter a bigger name next.", "Didn’t need the scorecards. " + who + " gets the TKO over " + opponent + text + "."), 
				_ => who + " gets the win over " + opponent + ". Who would you book next?", 
			}, 
		};
		bool flag = text2 == "KO" || text2 == "submission" || text2 == "TKO";
		Buzz buzz = new Buzz();
		buzz.id = key;
		buzz.user = Fans[num % Fans.Length];
		buzz.body = text3;
		buzz.tag = "FIGHT NIGHT";
		buzz.likes = 14 + num % 83 + index * 7;
		buzz.gain = result switch
		{
			3 => 24, 
			1 => (flag ? 220 : 108) + num % 95, 
			_ => -18, 
		};
		return buzz;
	}

	internal static string Tone(string body)
	{
		string input = Regex.Replace(body.ToLowerInvariant(), "@\\w+", "");
		if (Regex.IsMatch(input, "\\b(thank\\w*|grateful|appreciate|fans|love|support|respect)\\b"))
		{
			return "Fans";
		}
		if (Regex.IsMatch(input, "\\b(champ\\w*|belt|title|gold)\\b"))
		{
			return "Title";
		}
		if (Regex.IsMatch(input, "\\b(next|scared|duck\\w*|fight me|call\\w* out|rematch|anyone|bring it|smash|easy)\\b"))
		{
			return "Callout";
		}
		if (Regex.IsMatch(input, "\\b(training|camp|gym|grind|work|sparring|practice|back to work)\\b"))
		{
			return "Camp";
		}
		if (Regex.IsMatch(input, "\\b(loss|lost|sorry|bounce|comeback|back stronger)\\b"))
		{
			return "Return";
		}
		if (Regex.IsMatch(input, "\\b(ko|knockout|finish|won|win|victory|stoppage)\\b"))
		{
			return "Win";
		}
		if (Regex.IsMatch(input, "\\b(food|meal|dinner|eat|pizza|burger|breakfast|coffee|steak|lunch)\\b"))
		{
			return "Food";
		}
		if (Regex.IsMatch(input, "\\b(home|family|mum|dad|kids|holiday|vacation|sydney|beach)\\b"))
		{
			return "Home";
		}
		if (Regex.IsMatch(input, "\\b(song|music|walkout|playlist|album)\\b"))
		{
			return "Music";
		}
		if (!body.TrimStart(new char[0]).StartsWith("@"))
		{
			return "Life";
		}
		return "Reply";
	}

	internal string Context(string player)
	{
		if (quote != null)
		{
			return player + "   “" + quote.body.Replace("\n", " ").Replace("\r", " ") + "”";
		}
		if (call != "")
		{
			return "PREDICTION    /    " + call;
		}
		return ReplyCaption(player);
	}

	internal string ReplyCaption(string player)
	{
		if (replyingTo != null)
		{
			return "↳  Replying to " + player;
		}
		return "";
	}

	internal static Buzz[] Responses(Buzz post)
	{
		return Dialogue.Build(post, new List<string>(), post.target, post.opponent);
	}

	internal static Buzz NewPost(string text, string anchor, int followers, bool repeat)
	{
		text = text.Trim();
		Binary.Require(text.Length > 0 && text.Length <= 280, "Write a post of 1 to 280 characters.");
		string text2 = Tone(text);
		int num = Seed(text + anchor);
		Buzz buzz = new Buzz();
		buzz.id = Guid.NewGuid().ToString("N");
		buzz.anchor = anchor;
		buzz.body = text;
		buzz.tag = DateTime.Now.ToString("dd MMM  HH:mm");
		buzz.mine = true;
		buzz.likes = (repeat ? 1 : Math.Max(2, followers / ((text2 == "Callout") ? 6 : 12) + num % 13));
		buzz.gain = ((!repeat) ? ((text2 == "Callout") ? (num % 37 - 9) : ((text2 == "Fans") ? (12 + num % 14) : (3 + num % 12))) : 0);
		return buzz;
	}
}
