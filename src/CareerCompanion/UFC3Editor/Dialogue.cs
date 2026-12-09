using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UFC3Editor;

internal static class Dialogue
{
	private static bool Has(string s, string pattern)
	{
		return Regex.IsMatch(s, "\\b(?:" + pattern + ")\\b", RegexOptions.CultureInvariant);
	}

	internal static Buzz[] Build(Buzz post, List<string> memory, string rival, string opponent)
	{
		string text = post.body.Trim();
		string handle = Regex.Match(text, "^@[\\p{L}\\p{N}_]+").Value;
		string text2 = Regex.Replace(text.ToLowerInvariant().Replace("’", "'"), "@[\\p{L}\\p{N}_]+", "").Trim();
		string text3 = (post.parent ?? "").ToLowerInvariant();
		int i = Buzz.Seed(post.id);
		string text4 = Buzz.Tone(text);
		bool flag = handle.Length > 1;
		bool flag2 = flag && string.Equals(handle, rival, StringComparison.OrdinalIgnoreCase);
		string text5 = (flag ? Buzz.Fans.FirstOrDefault((string x) => x.Equals(handle, StringComparison.OrdinalIgnoreCase)) : null);
		if (flag2)
		{
			text5 = rival;
		}
		if (text5 == null)
		{
			text5 = Buzz.Fans[i % Buzz.Fans.Length];
		}
		List<string> options = new List<string>();
		Action<string> action = delegate(string s)
		{
			options.AddRange(s.Split(new char[1] { '|' }));
		};
		Prediction prediction = Prediction.Read(post);
		if (prediction != null)
		{
			string text6 = prediction.method + ((prediction.round > 0) ? (" in round " + prediction.round) : "");
			if (flag2)
			{
				action("A " + text6 + "? I’m pinning this until the results come in.|You just gave my corner something to put on the gym wall. Let’s see it.|I’ll be back in this thread after the fight. Don’t delete it.");
			}
			else
			{
				action("Saving this one. You called a " + text6 + " against " + prediction.opponent + ".|I’ve got the screenshot. We’re coming back to this after the fight.|That’s a bold call. I’ll be watching the clock.");
			}
		}
		else if (Has(text2, "repetitive|repeat(ing)?|same thing|already (said|asked)|again with|boring|bot|copy paste|broken record"))
		{
			action("Fair. I asked that already. I’ll give the mic to someone else.|Caught me. I’m retiring that line.|You’re right, I sound like a replay. What would you rather talk about?|Point taken. I’ll spare you the same question next time.|All right, new subject. Who picks the walkout song?|I’ll take the hint. No more reruns.");
		}
		else if (Has(text2, "you made mine|made my (day|week)|you too|likewise|right back at you"))
		{
			action("Then we’re even. I’m saving this exchange.|That goes straight in the group chat. My friends won’t believe me.|Look at us both having a good day for once.|I’ll be the loud one in the cheap seats next time.|Well, that’s my excuse to wear the shirt again tomorrow.");
		}
		else if (Has(text2, "shut up|leave me alone|stop|go away|enough|not funny|annoying"))
		{
			action("Understood. I’ll leave it there.|I got carried away. My bad.|All right, I’ll back off.");
		}
		else if (text3.Contains("canvas") || text3.Contains("wrong fighter") || text3.Contains("motivation") || text3.Contains("got the knockout"))
		{
			if (Has(text2, "respect|fair|my bad|humbled|wrong|congrats|credit"))
			{
				action("You owned it. That takes some doing after a night like that.|Fair play for coming back to the thread. Plenty of people would’ve deleted it.");
			}
			else if (Has(text2, "rematch|again|run it back"))
			{
				action("Another one? Leave the round predictions at home this time.|Let’s see how the next card shakes out. I still have that first screenshot.");
			}
			else
			{
				action("We both remember the prediction. What would you change next time?|At least you left the post up. I’ll give you that.");
			}
		}
		else if (flag2)
		{
			if (Has(text2, "respect|good luck|see you|good fight|honou?r"))
			{
				action("Same to you. Let’s make it a good one.|I’ll shake your hand after the bell. Until then, we’re working.|Respect. Hope both camps go well.");
			}
			else if (Has(text2, "scared|easy|knock|ko|sleep|duck|talk|beat"))
			{
				action("Keep that energy for the press conference.|I’ve heard predictions before. Bring yours to the cage.|You’ve got the sound bite. Let’s see who gets the result.");
			}
			else
			{
				action("I’ll remember that at the weigh-in.|Save the rest for fight night. I’ll be there.|Glad you saw the message. Now we both get to work.");
			}
		}
		else if (Has(text2, "pizza|burger|steak|coffee|sushi|pasta|tacos|chicken|kabob|kebab|beer|ramen|chips"))
		{
			string value = Regex.Match(text2, "\\b(pizza|burger|steak|coffee|sushi|pasta|tacos|chicken|kabob|kebab|beer|ramen|chips)\\b").Value;
			action("You had me at " + value + ". Where do you go for it?|I’m putting " + value + " on the menu for the next watch party.|Everyone in this thread is going to be craving " + value + " now.");
		}
		else if (Has(text2, "no|nah|nope|not really|never|disagree|wrong"))
		{
			if (text3.Contains("rematch"))
			{
				action("No rematch then. I’d rather see a fresh matchup too.|Okay, new opponent. Who gets the call?");
			}
			else
			{
				action("I read that one wrong. Thanks for setting me straight.|Fair enough. I’ll stop guessing.|There goes my prediction. I owe my mate a coffee.");
			}
		}
		else if (Has(text2, "yes|yeah|yep|absolutely|for sure|definitely|of course|deal|agreed"))
		{
			if (text3.Contains("rematch"))
			{
				action("Run it back then. I’m keeping that weekend free.|A second meeting would sell itself.");
			}
			else if (text3.Contains("burger"))
			{
				action("Knew it. Extra fries too, surely?|Burger it is. That settles the group chat debate.");
			}
			else
			{
				action("I’m holding you to that!|That settles it. I’ll tell the others.|Exactly what I wanted to hear.");
			}
		}
		else if (Has(text2, "sorry|my bad|apologize|apologise"))
		{
			action("No hard feelings. We’re good.|I appreciate you saying that. All good here.|I took it the wrong way too. Let’s move on.");
		}
		else if (Has(text2, "how are you|how's it going|what's up|how you doing|how r u"))
		{
			action("Working a late shift and following the card on my break. You?|Just got home from the gym. How’s camp going?|Trying to talk my friends into going to the next card.");
		}
		else if (Has(text2, "hey|hello|hi|yo") && text2.Length < 14)
		{
			action("Hey! Where are you checking in from today?|Evening! I was just watching the last card.|Hey, good to see you back on here.");
		}
		else if (Has(text2, "song|walkout|music|playlist") || text3.Contains("song"))
		{
			action("Play it loud enough that we can hear it in the upper deck.|You should let the crowd sing the first verse.|That intro has to hit right as you step out of the tunnel.");
		}
		else if (Has(text2, "home|sydney|australia|beach|holiday|kids|family|day off") && text4 != "Fans")
		{
			action("Hope you get a full day with your people before the next camp.|We see fight night. It’s good to hear a bit about the days in between.|A home crowd would be unreal. When do we get a card there?");
		}
		else
		{
			switch (text4)
			{
			case "Fans":
				action("We heard you too. My section was still chanting on the way out.|You stopped for a photo after the card. My brother’s still talking about it.|Been here since the first walkout. I’ll be there for the next one.|Sending this to the crew who stayed up to watch with me.|I’m glad the noise made it through the fence.|You keep showing up and so will we.");
				break;
			case "Title":
				action("Who would you want across from you in a five-rounder?|Give us one more ranked win and I’m on board.|I want to see that belt at the next open workout.|The champ’s camp has to be watching by now.|Take the contender fight first. Make it impossible to say no.");
				break;
			default:
				if (!Has(text2, "who should|who do you|opponent|matchup"))
				{
					if (text4 == "Camp")
					{
						action("Can we get a tour of the gym this time?|Show us the end of a session when everyone’s exhausted.|Who’s been in your corner the longest?|I’d watch a whole episode about the people behind camp.|When’s the next open workout?|I’m curious what you do on recovery days.");
					}
					else if (text4 == "Return" || Has(text2, "lost|loss|hurt|injured|tough night"))
					{
						action("I’m keeping the same seat for the comeback.|Take the time you need. One result won’t change who I back.|Rough one. Hope the trip home was quiet.|Don’t let the comments pick your next fight.");
					}
					else if (text4 == "Win")
					{
						action("I watched the replay twice and still missed the setup.|My neighbours knew the result before the broadcast caught up.|We had to rewind that last exchange for the whole room.|Hope the bonus comes through. You earned it.|I’m saving the ticket from that one.");
					}
					else if (text3.Contains("meal") || text3.Contains("burger"))
					{
						action("I didn’t have that on my post-fight menu. Now I’m curious.|Okay, that beats my guess. Is it always the same order?");
					}
					else if (text3.Contains("day off"))
					{
						action("I was hoping you’d say something like that. Even fighters need a weekend.|That sounds better than my Sunday plans.");
					}
					else if (text2.EndsWith("?"))
					{
						action("I’d put that to a vote before the next card.|Give me a minute on that one. What’s your take?|I’m probably in the minority here, but I’d give it a shot.");
					}
					else if (flag)
					{
						action("I didn’t see it that way at first. I get where you’re coming from.|That’s a different answer than I expected. How come?|I’ll take your word for it. You were there.|Now I’ve got to explain this whole conversation to my mates.|Okay, I’m listening. What happened next?");
					}
					else
					{
						action("You’ve got to give us the story behind that.|Was this before or after training today?|This is going to split the group chat.|I’d rather hear it from you than the rumour pages.|I missed the first part. What brought this on?|I want the long version on the next podcast.");
					}
					break;
				}
				goto case "Callout";
			case "Callout":
				if (!string.IsNullOrEmpty(opponent))
				{
					action("You’ve already got " + opponent + " on the calendar. That’s the one I want to see.|If you get past " + opponent + ", they’ll have to give you a bigger name.");
				}
				action("I’d take the highest-ranked fighter willing to sign.|I want a fresh matchup. No more running it back.|Say the name at the press conference. Let’s see who answers.|Careful, someone’s going to play this clip at the weigh-in.|Book it over five rounds and I’m buying tickets.");
				break;
			}
		}
		List<Buzz> output = new List<Buzz>();
		Action<string, List<string>, bool> action2 = delegate(string name, List<string> choices, bool rivalPost)
		{
			for (int j = 0; j < choices.Count; j++)
			{
				string text7 = choices[(i % choices.Count + j) % choices.Count];
				if (!memory.Contains(text7))
				{
					output.Add(new Buzz
					{
						replyingTo = post,
						id = post.id + ((output.Count == 0) ? "a" : "b"),
						user = name,
						body = text7,
						tag = (rivalPost ? "OPPONENT" : "REPLY"),
						rival = rivalPost,
						likes = 1 + i / (output.Count + 1) % 19
					});
					memory.Add(text7);
					if (memory.Count > 24)
					{
						memory.RemoveAt(0);
					}
					break;
				}
			}
		};
		action2(text5, options, flag2);
		if (!flag && output.Count > 0 && i % 3 != 0)
		{
			string arg = Buzz.Fans[(Array.IndexOf(Buzz.Fans, text5) + 1 + i % 9) % Buzz.Fans.Length];
			action2(arg, options, arg3: false);
		}
		return output.ToArray();
	}
}
