using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal sealed class FanRoom
{
	internal static readonly string[] Voices = new string[12]
	{
		"Front row regular, funny and self-deprecating", "Radio host who loves a rivalry", "Thoughtful gym regular with a dry wit", "Scorekeeper, precise about rounds and times", "Sleep-deprived night shift viewer", "Travelling fan who cares about the atmosphere", "Obsessive replay watcher", "Skeptical of hype and short fights", "Southpaw who notices details", "Armchair matchmaker",
		"Blunt critic who gives credit reluctantly", "Music obsessive who loves walkouts"
	};

	internal static readonly string[] Roles = new string[12]
	{
		"Regular", "Radio host", "Gym regular", "Scorekeeper", "Night shift", "Road crew", "Film room", "Skeptic", "Southpaw", "Matchmaker",
		"Critic", "Walkout DJ"
	};

	internal readonly Dictionary<string, BoutFact> history = new Dictionary<string, BoutFact>();

	internal readonly Dictionary<string, List<Buzz>> talks = new Dictionary<string, List<Buzz>>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> recent = new List<string>();

	private readonly List<string> fallback = new List<string>();

	internal readonly Dictionary<string, Buzz[]> threads = new Dictionary<string, Buzz[]>();

	internal string fighter;

	internal static int Index(string name)
	{
		return Array.FindIndex(Buzz.Fans, (string x) => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
	}

	internal static string Role(string name)
	{
		if (name == "@DanaWhite")
		{
			return "UFC • Simulated";
		}
		int num = Index(name);
		if (num >= 0)
		{
			return Roles[num];
		}
		return "Opponent";
	}

	internal static string Voice(string name)
	{
		int num = Index(name);
		if (num >= 0)
		{
			return Voices[num];
		}
		return "Rival fighter. Competitive, concise. Acknowledge actual results.";
	}

	internal FanRoom(string who)
	{
		fighter = who;
	}

	internal BoutFact Lookup(Buzz p)
	{
		history.TryGetValue(p.anchor ?? "", out var value);
		return value;
	}

	private static bool Has(string t, string pattern)
	{
		return Regex.IsMatch(t, "\\b(?:" + pattern + ")\\b", RegexOptions.CultureInvariant);
	}

	internal static string Clean(string value)
	{
		string input = Regex.Replace((value ?? "").ToLowerInvariant().Replace("’", "'"), "@[\\p{L}\\p{N}_]+", " ");
		input = Regex.Replace(input, "\\bu\\b", "you");
		input = Regex.Replace(input, "\\br\\b(?!\\s*\\d)", "are");
		return Regex.Replace(input, "\\s+", " ").Trim();
	}

	internal Buzz[] Read(Buzz post)
	{
		BoutFact boutFact = Lookup(post);
		string text = Clean(post.body);
		string text2 = Clean(post.parent);
		string mention = Regex.Match(post.body.Trim(), "^@[\\p{L}\\p{N}_]+").Value;
		int num = Index(mention);
		bool rival = mention != "" && string.Equals(mention, post.target, StringComparison.OrdinalIgnoreCase);
		int seed = Buzz.Seed(post.id);
		string user = (rival ? post.target : ((num >= 0) ? Buzz.Fans[num] : Buzz.Fans[seed % Buzz.Fans.Length]));
		if (!talks.TryGetValue(user, out var value))
		{
			value = new List<Buzz>();
		}
		Buzz buzz = value.LastOrDefault();
		string text3 = ((buzz == null) ? "" : Clean(buzz.replyingTo.body));
		List<Buzz> answers = new List<Buzz>();
		Action<string, string[]> say = delegate(string who, string[] pool)
		{
			if (!answers.Any((Buzz x) => x.user == who) && pool.Length != 0)
			{
				string text6 = null;
				for (int k = 0; k < pool.Length; k++)
				{
					string text7 = pool[(seed % pool.Length + k) % pool.Length];
					if (!string.IsNullOrWhiteSpace(text7) && !recent.Contains(text7))
					{
						text6 = text7;
						break;
					}
				}
				if (text6 != null)
				{
					int num2 = Buzz.Seed(post.id + who);
					bool flag7 = rival && who == user;
					answers.Add(new Buzz
					{
						replyingTo = post,
						id = post.id + (char)(97 + answers.Count),
						user = who,
						body = text6,
						rival = flag7,
						likes = (flag7 ? (45 + num2 % 110) : (2 + num2 % 29)),
						tag = (flag7 ? "OPPONENT" : "REPLY")
					});
				}
			}
		};
		Action<string[]> action = delegate(string[] pool)
		{
			say(user, pool);
		};
		Action<int, string[]> action2 = delegate(int i, string[] pool)
		{
			say((mention != "") ? user : Buzz.Fans[i], pool);
		};
		Prediction prediction = Prediction.Read(post);
		bool flag = Has(text, "are you high|you high|you drunk|are you blind|you good|what are you smoking|you serious|you ok|are you ok|can you read|do you even watch|are you dumb|you stupid|you are special|you're special");
		bool flag2 = Has(text, "told (you|ya)|called it|never doubt|knew it|say it|predict(ed)? it|manifest|keep doubting|what did i say|i said|i don't miss|i dont miss|my word");
		bool flag3 = Regex.IsMatch(text, "\\b(rnd|round|rd|r)\\s*#?\\d+\\b|\\b(first|second|third|fourth|fifth) round\\b");
		bool flag4 = Has(text, "how (long|fast)|what round|which round|what time|how quick|when did|how many rounds|time was");
		bool flag5 = Has(text, "title|belt|champ|champion|championship");
		bool flag6 = Has(text, "who'?s next|who is next|who should|who do you want|who do i fight|give me a name|next opponent|who you got");
		if (mention.Equals("@DanaWhite", StringComparison.OrdinalIgnoreCase))
		{
			string line = (Has(text, "bonus|money|pay") ? "My phone was quiet until somebody said bonus. Now the whole card’s texting me." : (Has(text, "title|belt|champ") ? "I like that you’re asking. Give me a name and tell me why beating them puts you next in line." : (Has(text, "thank|thanks|opportunity|appreciate") ? "You earned the call. Now go make the people who missed your last fight set a reminder for the next one." : (Has(text, "anyone|anybody|whoever|ready") ? "Anybody? Good. I’m taking a screenshot before I send you the name." : ((prediction != null) ? ("You’re calling " + prediction.Label + "? I’ll be sitting right there when the bell rings.") : ((boutFact != null) ? ("I saw the " + boutFact.Last + " fight. Give me one name you want next. Just one.") : "Tell me who you want across the cage. I’m listening."))))));
			Buzz buzz2 = new Buzz();
			buzz2.user = "@DanaWhite";
			buzz2.body = line;
			buzz2.replyingTo = post;
			buzz2.id = post.id + "a";
			buzz2.tag = "DANA REPLY";
			buzz2.likes = 240 + seed % 930;
			Buzz buzz3 = buzz2;
			if (!talks.ContainsKey(buzz3.user))
			{
				talks[buzz3.user] = new List<Buzz>();
			}
			if (talks[buzz3.user].Any((Buzz v) => v.body == line))
			{
				return threads[post.id] = new Buzz[0];
			}
			talks[buzz3.user].Add(buzz3);
			return threads[post.id] = new Buzz[1] { buzz3 };
		}
		if (prediction != null)
		{
			string text4 = prediction.method + ((prediction.round > 0) ? (" in round " + prediction.round) : "");
			if (!rival && prediction.method == "Submission" && boutFact != null && boutFact.how == "KO")
			{
				action2(6, new string[2]
				{
					"You just knocked out " + boutFact.Last + " at " + boutFact.time + " and now you’re calling a submission? " + prediction.opponent + " has two very different fights to prepare for.",
					"I went back to the " + boutFact.Last + " KO expecting another one. A tap this time? That’s a curveball."
				});
				action2(3, new string[2]
				{
					"On record. You’ve picked a win over " + prediction.opponent + " by submission" + ((prediction.round > 0) ? (" in round " + prediction.round) : "") + ". I’m checking back after the bell.",
					"Saving this. " + prediction.opponent + " to tap" + ((prediction.round > 0) ? (" in round " + prediction.round) : "") + ". You don’t get to change it at the weigh-in."
				});
			}
			else if (rival)
			{
				action(new string[3]
				{
					"A " + text4 + "? I’ll come back to this after the fight. Leave it up.",
					"I just read that to my corner. Nobody’s packing up early.",
					"You’ve got the whole thing written out. Do I get a copy of the script?"
				});
			}
			else
			{
				action2(3, new string[2]
				{
					"Putting it in writing. " + prediction.opponent + ", " + text4 + ". I’ll bring the timestamp.",
					"Got it. " + text4 + " against " + prediction.opponent + ". No editing this after the weigh-in."
				});
				action2(10, new string[2]
				{
					(boutFact != null && boutFact.streak > 1) ? ("I’ve watched you win " + boutFact.streak + " straight and I still think you’re getting ahead of yourself.") : "I’ll take the other side of that bet. Loser buys breakfast.",
					"I’m saving this for the post-fight interview."
				});
			}
		}
		else if (Has(text, "retire|delete your account|log off|leave this platform") && mention != "")
		{
			action(new string[3] { "Retire? I haven’t even got my first sponsor yet.", "I’ll retire when someone else takes over the terrible predictions.", "You can have my account when you pry it out of my group chat." });
		}
		else if (Has(text, "get in the ring|get in the cage|fight me|step in|you fight|you get in|you vs me") && !rival && mention != "")
		{
			action(new string[3]
			{
				"Absolutely not. I picked the username CornerSeat for a reason.".Replace("I picked the username CornerSeat for a reason.", (user == "@CornerSeat") ? "It says CornerSeat, not CornerMan. I paid to sit down." : "My contract says spectator."),
				"Me? I get winded climbing up to my seat.",
				"I’m undefeated on the couch. I’m not risking that record."
			});
		}
		else if (Has(text, "pussy|coward|scared|chicken|soft|clown|fraud|loser|idiot") && mention != "")
		{
			if (rival)
			{
				action(new string[2] { "That’s a lot of confidence for someone I’m about to meet at the weigh-in.", "Screenshot taken. Let’s hear it again after the bell." });
			}
			else if (text3.Contains("ring") || text3.Contains("cage"))
			{
				action(new string[2] { "You fight for a living. I have a desk job and a very reasonable fear of you.", "Call it what you want. My dental coverage is terrible." });
			}
			else
			{
				action(new string[2] { "My mates are never letting me live this down.", "I paid for the card and got roasted by the main attraction. Bargain." });
			}
		}
		else if (Has(text, "that'?s what i thought|exactly|thought so|case closed") && mention != "")
		{
			action(new string[2]
			{
				(value.Count > 1) ? "I’ve lost this exchange on every scorecard. I’m going back to watching the fights." : "Fine, take the point. I’ll be in the cheap seats.",
				"You win the argument. Can I have my evening back?"
			});
		}
		else if (flag)
		{
			if (rival)
			{
				action(new string[2] { "Funny. You were a lot quieter at the weigh-in.", "Keep talking. I’m still waiting for an answer." });
			}
			else if (boutFact != null && (flag3 || Regex.IsMatch(text3, "\\b(rnd|round|rd|r)\\s*\\d|first round") || text2.Contains("round")))
			{
				action(new string[2]
				{
					"No, just apparently incapable of reading a clock. " + boutFact.When + ". You were right.",
					"I walked into that. " + boutFact.When + " against " + boutFact.Last + ". I’ll stop arguing with the guy who was there."
				});
			}
			else if (boutFact != null)
			{
				action(new string[3]
				{
					"Stone cold sober. I’m just still trying to work out what happened at " + boutFact.time + ".",
					"I deserved that one. I’ll see myself out.",
					"My group chat told me not to hit send. Should’ve listened."
				});
			}
			else
			{
				action(new string[3] { "I’m catching strays for free here \ud83d\ude02", "All right, I set myself up for that one.", "Nope. Unfortunately this is just my personality." });
			}
		}
		else if (boutFact != null && (flag4 || flag3 || Has(text, "fight ended|check the clock|read the clock|timestamp")))
		{
			Match match = Regex.Match(text, "\\b(?:rnd|round|rd|r)\\s*#?([1-5])\\b");
			if (match.Success && match.Groups[1].Value != boutFact.round.ToString())
			{
				action(new string[1] { "I’ve got " + boutFact.When + " for " + boutFact.Last + ". Are we talking about the same fight?" });
			}
			else if (flag4)
			{
				action2(3, new string[2]
				{
					boutFact.When + " against " + boutFact.name + ". " + boutFact.how + ". I keep the receipts.",
					boutFact.name + ", " + boutFact.When + ". Got the replay paused right there."
				});
			}
			else
			{
				action(new string[2]
				{
					"Yep, " + boutFact.When + ". I was talking about the time on your post. You called it before the walkout.",
					boutFact.When + " against " + boutFact.Last + ". You’re right. I spent longer waiting for the replay than watching the fight."
				});
			}
		}
		else if (boutFact != null && flag2 && boutFact.outcome == 1)
		{
			if (rival)
			{
				action(new string[1] { "You got that one. Doesn’t mean I’m handing you the next one." });
			}
			else
			{
				action2(0, new string[3]
				{
					"Fine, you get one victory lap. " + boutFact.Last + " at " + boutFact.time + " is a pretty good receipt.",
					"I’ve got " + boutFact.When + " circled. While you’re telling the future, what are the lottery numbers?",
					"Okay, mystic " + fighter.TrimStart(new char[1] { '@' }) + ". Who’s next, and do I have time to order food?"
				});
				action2(7, new string[1] { "One accurate prediction and suddenly we’ve got a fortune teller in the division." });
			}
		}
		else if (boutFact != null && Has(text, "record|how many wins|what's my streak|how many fights|undefeated"))
		{
			action2(3, new string[2]
			{
				boutFact.Record + " after " + boutFact.Last + ". " + boutFact.finishes + " wins inside the distance.",
				"My sheet says " + boutFact.Record + ". Latest entry is " + boutFact.Fact + "."
			});
		}
		else if (boutFact != null && Has(text, "last fight|last win|who did i fight|how did i do|how did i win|what happened|how did it end"))
		{
			action2(6, new string[2]
			{
				boutFact.Fact + ". I’ve still got the replay open.",
				"The " + boutFact.Last + " one? " + boutFact.how + ", " + boutFact.When + ". That’s the last one on my feed."
			});
		}
		else if (Has(text, "repetitive|keep repeating|said that already|broken record|same question|bot|npc"))
		{
			action(new string[3] { "Caught me recycling material. I’ll take the L.", "Fair. I’m officially retiring that question.", "That’s twice I’ve done that, isn’t it? Muting myself for a minute." });
		}
		else if (!rival && flag6)
		{
			action2(9, new string[2]
			{
				(post.opponent != "") ? ("You’ve got " + post.opponent + " booked. I’d get through that one before picking the next name.") : ((boutFact == null) ? "Give me a debut against someone who’s already got a few wins." : ("Someone who can take you past the opening round. The " + boutFact.Last + " fight left me wanting more.")),
				"I’d take the best record they offer. A bigger name means a bigger crowd."
			});
			action2(7, new string[1] { "Someone who’ll make us find out what your cardio looks like." });
		}
		else if (!rival && flag5 && boutFact != null)
		{
			action2(7, new string[1] { (boutFact.wins < 5) ? (boutFact.Record + " and we’re talking belts already? Let me see you against a contender first.") : "I’d watch a five-round eliminator. Sell me on the title shot there." });
			action2(5, new string[2]
			{
				boutFact.finishes + " finishes. How many more do they want before they put you on the poster?",
				"If you get the shot, give us a week’s notice. Flights aren’t cheap."
			});
		}
		else if (!rival && boutFact != null && Has(text, "thanks|thank you|appreciate|my fans|love you|support") && boutFact.outcome == 1)
		{
			action2(5, new string[3]
			{
				"I paid for the whole card and got my money’s worth by " + boutFact.time + ". See you at the next one.",
				"I was in the cheap seats for " + boutFact.Last + ". Could you hear our section?",
				"My little brother was shouting your name at the TV. He’s going to frame this."
			});
			action2(4, new string[2]
			{
				(boutFact.round == 1) ? "I swapped shifts for that fight. You could’ve told me I only needed a ten-minute break \ud83d\ude2d" : "Clocked off just in time for the replay. Worth it.",
				"You’re welcome. Now please fight somewhere in my time zone."
			});
		}
		else if (!rival && boutFact != null && Has(text, "easy|too good|too fast|too strong|nobody|untouchable|goat|best|light work|no one|levels|too (e[az]|ez)|built different"))
		{
			action2(10, new string[1] { (boutFact.outcome == 1) ? ("You beat " + boutFact.Last + ". I’ll give you that. I’m not crowning anybody off one night.") : ("Did we watch the same " + boutFact.Last + " fight?") });
			action2(0, new string[1] { (boutFact.outcome == 1) ? ("I’d argue, but then you’d just post the clip at " + boutFact.time + " again.") : "That’s one way to get the rematch booked." });
		}
		else if (!rival && boutFact != null && Has(text, "rematch|run it back|again with"))
		{
			action2(9, new string[1] { (boutFact.outcome == 2) ? ("I’d watch you and " + boutFact.Last + " again. What’s different this time?") : ("I’ve seen the " + boutFact.Last + " matchup. Give me a fresh name instead.") });
			action2(6, new string[1] { "I’d pay to see the second one just to see what changes after " + boutFact.When + "." });
		}
		else if (!rival && Has(text, "pizza|burger|steak|coffee|sushi|pasta|tacos|chicken|kebab|beer|ramen|chips|fries"))
		{
			string value2 = Regex.Match(text, "\\b(pizza|burger|steak|coffee|sushi|pasta|tacos|chicken|kebab|beer|ramen|chips|fries)\\b").Value;
			action2(4, new string[2]
			{
				"Reading “" + value2 + "” halfway through a night shift is cruel. I’ve got a vending machine and four hours left.",
				"You’ve talked me into " + value2 + ". I was supposed to be saving money tonight."
			});
			action2(0, new string[1] { "I’m stealing your order for the next watch party." });
		}
		else if (!rival && Has(text, "song|music|walkout|playlist|album"))
		{
			action2(11, new string[3] { "Give me ten seconds of silence before the beat drops. Let the crowd start it.", "Are we picking something for the whole arena to sing or something just for you?", "I’m making a walkout playlist. What’s the one track you’d never cut?" });
		}
		else if (!rival && Has(text, "training|gym|camp|workout|sparring"))
		{
			action2(2, new string[3] { "Film the last five minutes of camp for once. Everyone looks good at the start.", "What’s the one drill you absolutely hate seeing on the board?", "I want the unglamorous stuff. Who opens the gym and who’s still there at closing?" });
			action2(8, new string[1] { "Any lefties in the room this camp? Asking for the neglected ten percent." });
		}
		else if (Has(text, "lol|lmao|haha+|lmfao|\ud83d\ude02|\ud83e\udd23") && mention != "")
		{
			action(new string[2]
			{
				(value.Count > 0) ? "I’m glad you’re laughing. I’ve been getting cooked in this thread all night." : "You can laugh, but I’m still waiting on an answer \ud83d\ude02",
				"That’s going straight in the group chat."
			});
		}
		else if (mention != "" && text.Length < 22 && Has(text, "why|what do you mean|how so|explain"))
		{
			if (text2.Contains("clock") || text2.Contains("timestamp"))
			{
				action(new string[1] { "The post was up before the fight. That’s why I’m giving you credit for calling it." });
			}
			else if (text2.Contains("contender") || text2.Contains("belt"))
			{
				action(new string[1] { "Because I want to see what happens against someone who’s already fought for a belt." });
			}
			else if (boutFact != null)
			{
				action(new string[1] { "I’m going off the " + boutFact.Last + " fight. " + boutFact.When + " is all I’ve got to judge it on." });
			}
		}
		if (answers.Count == 0)
		{
			Buzz[] array3 = Dialogue.Build(post, fallback, post.target, post.opponent);
			Buzz[] array4 = array3;
			foreach (Buzz buzz4 in array4)
			{
				if (!buzz4.body.StartsWith("Now I’ve got to explain") && !buzz4.body.StartsWith("I didn’t see it") && !buzz4.body.StartsWith("Okay, I’m listening") && !buzz4.body.StartsWith("I’ll take your word") && !buzz4.body.StartsWith("That’s a different answer"))
				{
					say(buzz4.user, new string[1] { buzz4.body });
				}
			}
		}
		if (answers.Count == 0 && mention != "" && buzz != null && value.Count < 5)
		{
			string text5 = Regex.Replace(buzz.replyingTo.body, "^@\\w+\\s*", "").Trim();
			if (text5.Length > 0 && text5.Length < 55 && text5 != post.body)
			{
				action(new string[1] { "We went from “" + text5 + "” to this in one thread. I’m going to need a minute \ud83d\ude02" });
			}
		}
		if (answers.Count == 0 && mention == "" && text.Length > 2 && boutFact != null)
		{
			action2(0, new string[2]
			{
				"I came here for the " + boutFact.Last + " highlights and somehow ended up in this conversation.",
				"This is exactly why I keep notifications on for you."
			});
		}
		if (post.savedLine != "" && post.savedUser != "")
		{
			answers.RemoveAll((Buzz x) => x.user == post.savedUser || x.id == post.id + "a");
			answers.Insert(0, new Buzz
			{
				user = post.savedUser,
				id = post.id + "a",
				rival = (post.savedUser == post.target),
				body = post.savedLine,
				tag = "REPLY",
				replyingTo = post,
				likes = 2 + seed % 23
			});
		}
		foreach (Buzz item in answers)
		{
			if (!talks.TryGetValue(item.user, out var value3))
			{
				value3 = (talks[item.user] = new List<Buzz>());
			}
			value3.Add(item);
			recent.Add(item.body);
			if (recent.Count > 40)
			{
				recent.RemoveAt(0);
			}
		}
		return threads[post.id] = answers.ToArray();
	}
}
