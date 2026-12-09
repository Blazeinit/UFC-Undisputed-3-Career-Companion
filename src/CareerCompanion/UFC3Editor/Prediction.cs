using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal class Prediction
{
	internal Buzz post;

	internal string method;

	internal string opponent;

	internal int round;

	internal string Label => method + ((round == 0) ? "" : ("  •  R" + round));

	internal static string Handle(string name)
	{
		return "@" + Regex.Replace(name, "[^\\p{L}\\p{N}]", "");
	}

	internal static Prediction Read(Buzz p)
	{
		if (p == null || !p.mine || string.IsNullOrWhiteSpace(p.opponent) || string.IsNullOrWhiteSpace(p.body))
		{
			return null;
		}
		string value = Handle(p.opponent);
		foreach (Match mention in Regex.Matches(p.body, "@[\\p{L}\\p{N}_]+"))
		{
			if (!mention.Value.Equals(value, StringComparison.OrdinalIgnoreCase) && !Buzz.Fans.Any((string x) => x.Equals(mention.Value, StringComparison.OrdinalIgnoreCase)))
			{
				return null;
			}
		}
		string text = Regex.Replace(p.body.ToLowerInvariant().Replace("’", "'"), "@[\\p{L}\\p{N}_]+", " ").Trim();
		if (text.Contains("?") || Regex.IsMatch(text, "\\b(no|not|never|maybe|might|hope|if|won'?t|don'?t|didn'?t|can'?t|isn'?t|was|were|got|lost|last fight|last time|knocked|ko'?d|you'?ll|he'?ll|i'?m getting|ko me|submit me|beat me|me out|he wins|you win|i lose|i get|he gets|you get)\\b"))
		{
			return null;
		}
		string text2 = (Regex.IsMatch(text, "\\bt\\.?k\\.?o\\b|\\btechnical knockout\\b") ? "TKO" : (Regex.IsMatch(text, "\\bk\\.?o\\b|\\bknock[ -]?out\\b|\\bknock\\b.{0,42}\\bout\\b|\\b(sleep|flatline) (him|you|them)\\b|\\blights out\\b") ? "KO" : (Regex.IsMatch(text, "\\b(submission|submit|sub|tapout|tap out|tap (him|you) out|make (him|you) tap)\\b") ? "Submission" : (Regex.IsMatch(text, "\\b(decision|on points|scorecards)\\b") ? "Decision" : (Regex.IsMatch(text, "\\b(finish|stoppage)\\b") ? "Finish" : null)))));
		if (text2 == null)
		{
			return null;
		}
		string[] array = new string[5] { "first|1st|one|1", "second|2nd|two|2", "third|3rd|three|3", "fourth|4th|four|4", "fifth|5th|five|5" };
		int num = 0;
		for (int i = 0; i < 5; i++)
		{
			string text3 = "(?:" + array[i] + ")";
			if (Regex.IsMatch(text, "\\b(?:(?:round|rnd|rd|r)[ .:#-]*" + text3 + "|" + text3 + "[ -]*(?:round|rnd|rd)|(?:in|inside|during) (?:the )?" + text3 + "|" + text3 + " (?:ko|tko|knockout|sub|finish))\\b"))
			{
				if (num != 0)
				{
					return null;
				}
				num = i + 1;
			}
		}
		if (num == 0 && !Regex.IsMatch(text, "\\b(i'?ll|i will|i'?m gonna|imma|gonna|going to|i predict|my prediction|i call|calling it|easy|i win|i'm winning|i’m calling|i guarantee|next fight|my pick)\\b"))
		{
			return null;
		}
		if (text2 == "Decision" && num > 0)
		{
			return null;
		}
		Prediction prediction = new Prediction();
		prediction.post = p;
		prediction.opponent = p.opponent;
		prediction.round = num;
		prediction.method = text2;
		return prediction;
	}

	internal static Prediction For(List<Buzz> posts, string anchor, string name)
	{
		for (int num = posts.Count - 1; num >= 0; num--)
		{
			Buzz buzz = posts[num];
			if (!(buzz.anchor != anchor) && string.Equals(buzz.opponent, name, StringComparison.OrdinalIgnoreCase))
			{
				Prediction prediction = Read(buzz);
				if (prediction != null)
				{
					return prediction;
				}
			}
		}
		return null;
	}

	internal Buzz[] Resolve(string player, int outcome, int code, int actualRound)
	{
		string text = FightResult.Word(code);
		string text2 = ((actualRound > 0) ? (" in round " + actualRound) : "");
		string text3 = method + ((round > 0) ? (" in round " + round) : "");
		string user = Handle(opponent);
		int gain = 0;
		bool flag = method.Equals(text, StringComparison.OrdinalIgnoreCase) || (method == "Finish" && (text == "KO" || text == "submission" || text == "TKO"));
		string text4;
		string body;
		string text5;
		if (outcome == 3)
		{
			text4 = "DRAW";
			body = "All that talk about a " + text3 + " and they couldn’t even split you two. Run it back.";
			text5 = "Neither of us got the last word. One more?";
		}
		else if (outcome == 2)
		{
			if (text == "KO")
			{
				text4 = "TURNED AROUND";
				gain = -35;
				if (method == "KO" && round > 0 && round == actualRound)
				{
					body = "Right round. Right finish. Wrong fighter. " + opponent + " just knocked out " + player + text2 + ".";
					text5 = "You called the round and the KO. You left out which one of us would be on the canvas.";
				}
				else
				{
					body = player + " called a " + text3 + ". Instead, " + opponent + " got the KO" + text2 + ". This post aged fast.";
					text5 = "You made the prediction. I got the knockout" + text2 + ".";
				}
			}
			else
			{
				text4 = "CALL MISSED";
				gain = -15;
				body = player + " promised a " + text3 + ". " + opponent + " took the win" + ((text == "unknown") ? "." : (" by " + text + ((text == "decision") ? "" : text2) + "."));
				text5 = "I kept that post on my phone all through camp. Thanks for the motivation.";
			}
		}
		else if (outcome != 1 || text == "unknown" || (round > 0 && flag && actualRound == 0))
		{
			text4 = "UNCONFIRMED";
			body = "I saved the prediction. The result doesn’t give enough detail to call it either way.";
			text5 = null;
		}
		else if (flag && (round == 0 || round == actualRound))
		{
			text4 = "CALLED IT";
			gain = 45;
			body = player + " called a " + text3 + " against " + opponent + " and actually did it. Someone check the timestamp.";
			text5 = "I saw this before the fight and laughed. You backed it up. Respect.";
		}
		else if (flag)
		{
			text4 = "WRONG ROUND";
			gain = 5;
			body = "Close, " + player + ". You got the " + text + text2 + ", but you called round " + round + ". I’m keeping the screenshot.";
			text5 = ((actualRound > round) ? "You got the win, but I made you work longer than you planned." : "You got there earlier than you thought. Fair play.");
		}
		else
		{
			text4 = "DIFFERENT FINISH";
			gain = 0;
			body = player + " got the win by " + text + ((text == "decision") ? "" : text2) + ". Anybody else remember the " + text3 + " prediction?";
			text5 = "You got the win. I’ll give you that. The prediction, though?";
		}
		int num = Buzz.Seed(post.id);
		List<Buzz> list = new List<Buzz>();
		if (num % 3 == 1 && text4 == "CALLED IT")
		{
			body = "I was in the replies telling " + player + " there was no chance of a " + text3 + ". I’ll leave that one up.";
			text5 = "My corner showed me this on Monday. Thought you were just selling the fight. Fair enough.";
		}
		else if (num % 3 == 2 && text4 == "CALLED IT")
		{
			body = "Someone in our group chat just dug this up. " + player + " had the " + text3 + " picked before we even had tickets.";
			text5 = "I owe you that one. I read this and still couldn’t stop it.";
		}
		else if (num % 3 != 0 && text4 == "TURNED AROUND" && method == "KO" && round > 0 && round == actualRound)
		{
			body = "I sent this to my brother before the walkouts. He just sent it back with " + opponent + "’s name circled.";
			text5 = "You called a KO in round " + round + ". Check who got their hand raised.";
		}
		else if (num % 3 == 1 && text4 == "DIFFERENT FINISH" && text == "decision")
		{
			body = "My mate took " + player + " at their word and skipped the scorecards. Had to call him back in for the decision.";
			text5 = "You got the nod. I’ve still got that " + text3 + " post saved.";
		}
		list.Add(new Buzz
		{
			id = post.id + "receipt",
			user = Buzz.Fans[num % Buzz.Fans.Length],
			body = body,
			tag = text4,
			quote = post,
			likes = 50 + num % 180,
			gain = gain
		});
		if (text5 != null)
		{
			list.Add(new Buzz
			{
				id = post.id + "reaction",
				user = user,
				body = player + " " + text5,
				tag = "POST-FIGHT",
				quote = post,
				rival = true,
				likes = 120 + num % 240
			});
		}
		return list.ToArray();
	}
}
