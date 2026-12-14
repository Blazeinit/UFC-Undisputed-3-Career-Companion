using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace UFC3Editor;

internal static class Biography
{
	internal static string Text(string name)
	{
		if (name == "Marcus Jones")
		{
			return "After playing at North Carolina, Jones spent six seasons on the Tampa Bay Buccaneers’ defensive line. He traded football for MMA and joined the heavyweight cast of The Ultimate Fighter in 2009.";
		}
		return "Open Edit backstory to look up " + name + "’s biography and review the source. Your simulated fights are tracked separately.";
	}

	internal static string Source(string name)
	{
		if (!(name == "Marcus Jones"))
		{
			return "https://en.wikipedia.org/wiki/Special:Search?search=" + Uri.EscapeDataString(name + " MMA");
		}
		return "https://www.mmafighting.com/2009/08/12/190057/marcus-jones-from-the-nfl-to-the-ultimate-fighter";
	}

	internal static string Read(string name)
	{
		// Wikipedia only accepts TLS 1.2 or newer; older .NET defaults can leave it off.
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		using (WebClient webClient = new WebClient())
		{
			webClient.Encoding = Encoding.UTF8;
			webClient.Headers["User-Agent"] = "UndisputedCareerCompanion/" + AppInfo.FullVersion + " (user-requested fighter biography)";
			string[] array = new string[3] { "", " (fighter)", " (mixed martial artist)" };
			foreach (string text in array)
			{
				string text2 = name + text;
				try
				{
					string text3 = webClient.DownloadString("https://en.wikipedia.org/api/rest_v1/page/summary/" + Uri.EscapeDataString(text2.Replace(" ", "_")));
					Dictionary<string, object> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(text3);
					if (!dictionary.ContainsKey("extract") || !dictionary.ContainsKey("title"))
					{
						continue;
					}
					string text4 = (string)dictionary["extract"];
					string text5 = (string)dictionary["title"];
					if (string.Equals(text5, text2, StringComparison.OrdinalIgnoreCase) && Regex.IsMatch(text4, "mixed martial artist|mixed martial arts|Ultimate Fighting Championship", RegexOptions.IgnoreCase))
					{
						int num = ((text4.Length <= 750) ? text4.Length : (text4.LastIndexOf('.', 749) + 1));
						if (num >= 40)
						{
							return text4.Substring(0, num) + "\r\n\r\nWikipedia contributors · CC BY-SA 4.0 · https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(text5.Replace(" ", "_")) + "\r\nhttps://creativecommons.org/licenses/by-sa/4.0/";
						}
					}
				}
				catch (WebException ex)
				{
					if (!(ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.NotFound } httpWebResponse))
					{
						throw;
					}
					httpWebResponse.Dispose();
				}
			}
		}
		throw new InvalidDataException("No matching MMA biography found. The existing story is unchanged.");
	}
}
