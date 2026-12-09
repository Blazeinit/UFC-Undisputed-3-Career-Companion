using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace UFC3Editor;

public partial class EditorForm
{

	private void BuildSocial()
	{
		this.FormClosed += delegate
		{
			if (opponentPhoto != null)
			{
				opponentPhoto.Dispose();
			}
		};
		TabPage val = new TabPage("Social feed");
		val.BackColor = Ink.Page;
		val.Padding = new Padding(19, 0, 19, 7);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.ColumnCount = 2;
		val3.RowCount = 2;
		TableLayoutPanel val4 = val3;
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 63f));
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 37f));
		val4.RowStyles.Add(new RowStyle((SizeType)1, 48f));
		val4.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val2.Controls.Add(val4);
		Panel val5 = new Panel();
		val5.Dock = (DockStyle)5;
		Panel val6 = val5;
		val4.Controls.Add(val6, 0, 0);
		val4.SetColumnSpan(val6, 2);
		Control.ControlCollection controls = val6.Controls;
		Label val7 = new Label();
		val7.Text = "SOCIAL FEED";
		val7.ForeColor = Ink.Light;
		val7.Font = new Font("Impact", 17f);
		val7.Dock = (DockStyle)3;
		val7.Width = 180;
		val7.TextAlign = (ContentAlignment)16;
		controls.Add(val7);
		Control.ControlCollection controls2 = val6.Controls;
		Label val8 = new Label();
		val8.Text = "●   SIMULATED FEED";
		val8.ForeColor = Mint07;
		val8.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val8.Dock = (DockStyle)4;
		val8.Width = 285;
		val8.TextAlign = (ContentAlignment)64;
		controls2.Add(val8);
		ConversationTools(val6);
		signing = Btn("UFC signing", delegate
		{
			Guard(Signing);
		});
		signing.Dock = 0;
		signing.SetBounds(375, 5, 150, 32);
		signing.BackColor = Ink.Red;
		val6.Controls.Add(signing);
		signing.BringToFront();
		FlowLayoutPanel val9 = new FlowLayoutPanel();
		val9.Dock = (DockStyle)5;
		val9.FlowDirection = (FlowDirection)1;
		val9.WrapContents = false;
		val9.AutoScroll = true;
		val9.Margin = new Padding(3, 0, 6, 0);
		val9.BackColor = Ink.Page;
		feed08 = val9;
		val4.Controls.Add(feed08, 0, 1);
		feed08.SizeChanged += delegate
		{
			ResizeCards08();
		};
		feed08.Scroll += delegate
		{
			feed08.Invalidate();
		};
		feed08.Paint += delegate (object sender, PaintEventArgs e)
		{
			foreach (Control item in (ArrangedElementCollection)feed08.Controls)
			{
				Control val22 = item;
				if (val22.Tag is Buzz { replyingTo: not null } buzz && val22.Bottom >= 0 && val22.Top <= feed08.Height)
				{
					Pen val23 = new Pen(buzz.rival ? Ink.Gold : Mint07, 2f);
					try
					{
						e.Graphics.DrawLines(val23, new Point[3]
						{
							new Point(val22.Left - 20, val22.Top - 2),
							new Point(val22.Left - 20, val22.Top + 28),
							new Point(val22.Left - 2, val22.Top + 28)
						});
					}
					finally
					{
						((IDisposable)val23)?.Dispose();
					}
				}
			}
		};
		TableLayoutPanel val10 = new TableLayoutPanel();
		val10.Dock = (DockStyle)5;
		val10.Margin = new Padding(6, 0, 3, 0);
		val10.ColumnCount = 1;
		val10.RowCount = 3;
		TableLayoutPanel val11 = val10;
		val11.RowStyles.Add(new RowStyle((SizeType)1, 109f));
		val11.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val11.RowStyles.Add(new RowStyle((SizeType)1, 91f));
		val4.Controls.Add(val11, 1, 1);
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = new Padding(0, 0, 0, 9);
		smoothPanel.BackColor = Ink.Card;
		profileCard08 = smoothPanel;
		profileCard08.Paint += delegate (object o, PaintEventArgs e)
		{
			int width = profileCard08.Width;
			Graphics graphics = e.Graphics;
			LinearGradientBrush val21 = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, width), 100), Color.FromArgb(55, 30, 41), Ink.Card, 0f);
			try
			{
				graphics.FillRectangle(val21, 0, 0, width, 100);
			}
			finally
			{
				((IDisposable)val21)?.Dispose();
			}
			Studio.Backdrop(graphics, new Rectangle(0, 0, width, 100));
			Studio.Fade(graphics, new Rectangle(0, 0, width, 100), Ink.Black, Color.FromArgb(140, Ink.Black), 0f);
			Ink.Fill(graphics, Ink.Red, 0, 0, 4, 100);
			Ink.Type(graphics, "FOLLOWERS", "Segoe UI", 11f, Ink.Dim, new Rectangle(16, 7, width - 25, 19), (FontStyle)1, 0);
			Ink.Type(graphics, followers08.ToString("N0"), "Arial Narrow", 34f, Color.White, new Rectangle(15, 25, width - 28, 43), (FontStyle)1, 0);
			if (booking != null)
			{
				Ink.Type(graphics, "NEXT OPPONENT", "Segoe UI", 10f, Ink.Gold, new Rectangle(width / 2, 7, width / 2 - 10, 20), (FontStyle)1, 0);
				Ink.Type(graphics, booking.name, "Segoe UI", 14f, Color.White, new Rectangle(width / 2, 28, width / 2 - 7, 29), (FontStyle)1, 0);
			}
			Ink.Type(graphics, ((social != null) ? social.posts.Count : 0) + " posts     /     " + ((social != null) ? social.hearts.Count : 0) + " liked", "Segoe UI", 12f, Ink.Dim, new Rectangle(16, 68, width - 25, 23), 0, 0);
		};
		val11.Controls.Add(profileCard08, 0, 0);
		TableLayoutPanel val12 = new TableLayoutPanel();
		val12.Dock = (DockStyle)5;
		val12.Margin = Padding.Empty;
		val12.BackColor = Ink.Card;
		val12.Padding = new Padding(10, 5, 10, 7);
		val12.ColumnCount = 1;
		val12.RowCount = 4;
		TableLayoutPanel val13 = val12;
		int[] array = new int[4] { 31, 0, 24, 40 };
		foreach (int num in array)
		{
			val13.RowStyles.Add(new RowStyle((SizeType)((num != 0) ? 1 : 2), (num == 0) ? 100 : num));
		}
		Label val14 = new Label();
		val14.Dock = (DockStyle)5;
		val14.TextAlign = (ContentAlignment)16;
		val14.Font = new Font("Segoe UI", 10f, (FontStyle)1);
		val14.ForeColor = Ink.Light;
		handle08 = val14;
		val13.Controls.Add(handle08, 0, 0);
		TextBox val15 = new TextBox();
		val15.Multiline = true;
		val15.MaxLength = 280;
		val15.Dock = (DockStyle)5;
		val15.BackColor = Ink.Black;
		val15.ForeColor = Ink.Light;
		val15.BorderStyle = (BorderStyle)1;
		val15.ScrollBars = (ScrollBars)2;
		val15.Font = new Font("Segoe UI", 10f);
		val15.AccessibleName = "Write a simulated post";
		composer = val15;
		val13.Controls.Add(composer, 0, 1);
		Label val16 = new Label();
		val16.Dock = (DockStyle)5;
		val16.ForeColor = Ink.Dim;
		val16.TextAlign = (ContentAlignment)64;
		val16.Font = new Font("Segoe UI", 8.5f);
		counter = val16;
		val13.Controls.Add(counter, 0, 2);
		post08 = Btn("Post to feed", delegate
		{
			Guard(Post08);
		});
		post08.BackColor = Ink.Red;
		post08.Margin = new Padding(3, 2, 3, 2);
		val13.Controls.Add(post08, 0, 3);
		val11.Controls.Add(val13, 0, 1);
		composer.TextChanged += delegate
		{
			Count08();
		};
		composer.KeyDown += delegate (object o, KeyEventArgs e)
		{
			if (e.Control && (int)e.KeyCode == 13)
			{
				e.SuppressKeyPress = true;
				Guard(Post08);
			}
		};
		TableLayoutPanel val17 = new TableLayoutPanel();
		val17.Dock = (DockStyle)5;
		val17.ColumnCount = 3;
		val17.RowCount = 2;
		val17.Margin = Padding.Empty;
		TableLayoutPanel val18 = val17;
		for (int k = 0; k < 3; k++)
		{
			val18.ColumnStyles.Add(new ColumnStyle((SizeType)2, 33.333332f));
		}
		val18.RowStyles.Add(new RowStyle((SizeType)1, 40f));
		val18.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		Label val19 = new Label();
		val19.Dock = (DockStyle)5;
		val19.ForeColor = Ink.Gold;
		val19.TextAlign = (ContentAlignment)16;
		val19.Font = new Font("Segoe UI", 9f);
		info08 = val19;
		val18.Controls.Add(info08, 0, 0);
		val18.SetColumnSpan(info08, 3);
		for (int l = 0; l < 3; l++)
		{
			int i = l;
			Button val20 = Btn((new string[3] { "Thank fans", "Camp", "Callout" })[l], delegate
			{
				if (social != null)
				{
					Draft08((new string[3] { "Thank you to everyone who backed me. I heard you all night!", "Back in the gym. What do you want to see from camp?", "Who’s next? Give me the toughest name in the division." })[i]);
				}
			});
			val20.Margin = new Padding((i != 0) ? 3 : 0, 2, (i != 2) ? 3 : 0, 6);
			val18.Controls.Add(val20, l, 1);
		}
		val11.Controls.Add(val18, 0, 2);
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedIndex == 10)
			{
				RefreshSocial();
				ResizeCards08();
			}
		};
	}

	private void Count08()
	{
		object obj;
		if (booking != null)
		{
			Buzz buzz = new Buzz();
			buzz.mine = true;
			buzz.opponent = booking.name;
			buzz.body = composer.Text;
			obj = Prediction.Read(buzz);
		}
		else
		{
			obj = null;
		}
		Prediction prediction = (Prediction)obj;
		counter.Text = ((prediction == null) ? "Ctrl + Enter" : ("Prediction   /   " + prediction.Label)) + "      " + composer.TextLength + " / 280";
		counter.ForeColor = ((prediction != null || composer.TextLength >= 270) ? Ink.Gold : Ink.Dim);
	}

	private void Draft08(string t, Buzz source = null)
	{
		if (composer.Text.Trim().Length <= 0 || (int)MessageBox.Show(this, "Replace the current draft?", "Social feed", (MessageBoxButtons)4) == 6)
		{
			answering = source;
			composer.Text = t;
			composer.Focus();
			composer.SelectionStart = composer.TextLength;
		}
	}

	private void Post08()
	{
		if (social == null)
		{
			return;
		}
		string body = composer.Text.Trim();
		if (body == "")
		{
			info08.Text = "Write a post or pick a prompt below.";
			composer.Focus();
			return;
		}
		Buzz post = Buzz.NewPost(body, anchor08, followers08, social.posts.Any((Buzz x) => string.Equals(x.body, body, StringComparison.OrdinalIgnoreCase)));
		Capture09(post, answering);
		social.posts.Add(post);
		try
		{
			social.Save();
		}
		catch
		{
			social.posts.Remove(post);
			throw;
		}
		answering = null;
		composer.Clear();
		RefreshSocial();
		int num = timeline.FirstOrDefault((Buzz x) => x.id == post.id)?.count ?? 0;
		info08.Text = ((post.gain >= 0) ? "+" : "") + post.gain + " followers    /    " + num + ((num == 1) ? " reply" : " replies");
		status.Text = "Posted to the simulated feed.";
		Enhance(post.id);
	}

	private void Capture09(Buzz post, Buzz source)
	{
		if (source != null && post.body.StartsWith(source.user + " ", StringComparison.OrdinalIgnoreCase))
		{
			post.parent = source.body;
			if (source.rival)
			{
				post.target = source.user;
			}
		}
		if (booking != null)
		{
			post.opponent = booking.name;
			if (post.body.StartsWith(booking.handle + " ", StringComparison.OrdinalIgnoreCase))
			{
				post.target = booking.handle;
			}
		}
	}

	private string SigningFile()
	{
		return Path.ChangeExtension(storyFile, "ufc-signing.txt");
	}

	private void Signing()
	{
		if (storyFile == null || season07 == null || social == null)
		{
			return;
		}
		string text = SigningFile();
		bool flag = File.Exists(text);
		if ((int)MessageBox.Show(this, (flag ? "Remove the simulated signing and its follow-up posts for " : "Record a UFC signing now for ") + fighter.Name + "? This only affects the fictional feed.", "UFC signing", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		if (flag)
		{
			File.Move(text, text + "." + DateTime.UtcNow.Ticks + ".bak");
		}
		else
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			using FileStream stream = new FileStream(text, FileMode.CreateNew, FileAccess.Write);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.WriteLine(anchor08);
			streamWriter.WriteLine(social.posts.Count);
		}
		RefreshSocial();
		status.Text = (flag ? "Signing removed from the simulated feed." : "Dana White announced your signing in the simulated feed.");
	}

	internal static Buzz DanaPost(string player, BoutFact f, int since)
	{
		string text = null;
		string text2 = "DANA WHITE";
		if (since == 0)
		{
			text2 = "UFC SIGNING";
			text = player + " just signed with the UFC. " + ((f != null && f.outcome == 1) ? ("I watched the " + f.Last + " fight twice. The second time I had the matchmakers in the room. ") : "") + "Welcome to the show. Who wants the first fight?";
		}
		else if (f != null && since == 1)
		{
			text = player + " " + ((f.outcome == 2) ? "I know you wanted that one back as soon as it was over. Call me Monday. Let’s talk about what comes next." : ((f.outcome == 3) ? ("A draw against " + f.Last + "? I’m curious how many people want to see those two run it back.") : ((f.how == "KO" || f.how == "TKO" || f.how == "Submission") ? ("You got the " + f.how + " against " + f.Last + " in round " + f.round + ". My phone’s been going off ever since.") : ("You got past " + f.Last + ". Now I want to see you against somebody who can push that pace."))));
		}
		else if (f != null && f.streak == 3 && since < 0)
		{
			text2 = "ON THE RADAR";
			text = "Three straight for " + player + ". I had the " + f.Last + " fight on in the office and half the room stopped working. Who else has been watching this kid?";
		}
		else if (f != null && since > 1 && f.streak == 5)
		{
			text = player + " five in a row. I’ve heard enough about who you want next. Give me a date.";
		}
		if (text != null)
		{
			Buzz buzz = new Buzz();
			buzz.id = "dana-" + ((f == null) ? "start" : f.key) + "-" + text2;
			buzz.user = "@DanaWhite";
			buzz.tag = text2;
			buzz.body = text;
			buzz.likes = 750 + Buzz.Seed(text) % 4200;
			return buzz;
		}
		return null;
	}

	private void RefreshSocial()
	{
		if (feed08 == null)
		{
			return;
		}
		int num = ((booking == null) ? (-1) : booking.id);
		if (num != photoId)
		{
			photoId = num;
			if (opponentPhoto != null)
			{
				opponentPhoto.Dispose();
			}
			opponentPhoto = ((photoId < 0) ? null : Art.Read(root, photoId));
		}
		string text = ((storyFile == null) ? "" : Path.ChangeExtension(storyFile, "feed.txt"));
		if (current08 != text)
		{
			answering = null;
			if (current08 != "")
			{
				drafts[current08] = composer.Text;
			}
			current08 = text;
			composer.Text = (drafts.ContainsKey(text) ? drafts[text] : "");
		}
		signing.Enabled = false;
		signing.Text = "UFC signing";
		room = null;
		timeline.Clear();
		social = null;
		followers08 = 0;
		anchor08 = "start";
		player08 = ((fighter == null) ? "" : ("@" + Regex.Replace(fighter.Name, "[^\\p{L}\\p{N}]", "")));
		handle08.Text = ((player08 == "") ? "Select a fighter" : ("Post as " + player08));
		info08.Text = "Quick drafts   /   Edit before posting";
		try
		{
			if (text != "")
			{
				social = new SocialStore(text);
			}
			if (social != null)
			{
				room = new FanRoom(player08);
				List<Buzz> list = new List<Buzz>();
				int num2 = ((season07 != null) ? season07.n : 0);
				for (int num3 = num2 - 1; num3 >= 0; num3--)
				{
					int num4 = 119868 + 28 * num3;
					byte[] caf = fighter.Caf;
					string key = Binary.Hex(Binary.Slice(caf, num4, 28));
					list.Add(Buzz.Fight(key, dan07 ? "The Dragon" : fighter.Name, Convert.ToString(history07.Rows[num2 - 1 - num3].Cells[1].Value), caf[num4 + 8], season07.methods[num3], caf[num4 + 5], num3, Finish093.Time(caf, num4)));
				}
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				for (int i = 0; i < num2; i++)
				{
					int num10 = 119868 + 28 * i;
					int num11 = num2 - i - 1;
					byte[] caf2 = fighter.Caf;
					int num12 = caf2[num10 + 8];
					string text2 = Finish093.Name(season07.methods[i]);
					if (num12 == 1)
					{
						num5++;
						num8++;
						switch (text2)
						{
						case "KO":
						case "TKO":
						case "Submission":
							num9++;
							break;
						}
					}
					else
					{
						num8 = 0;
						if (num12 == 2)
						{
							num6++;
						}
						else
						{
							num7++;
						}
					}
					BoutFact boutFact = new BoutFact();
					boutFact.key = list[num11].id;
					boutFact.name = Convert.ToString(history07.Rows[num11].Cells[1].Value);
					boutFact.how = text2;
					boutFact.time = Finish093.Time(caf2, num10);
					boutFact.outcome = num12;
					boutFact.round = caf2[num10 + 5];
					boutFact.wins = num5;
					boutFact.losses = num6;
					boutFact.draws = num7;
					boutFact.streak = num8;
					boutFact.finishes = num9;
					BoutFact boutFact2 = boutFact;
					room.history[boutFact2.key] = boutFact2;
				}
				if (num2 > 0)
				{
					anchor08 = list[0].id;
				}
				signing.Enabled = season07 != null;
				int num13 = -1;
				int result = 0;
				if (signing.Enabled && File.Exists(SigningFile()))
				{
					signing.Text = "Undo signing";
					string[] marker = File.ReadAllLines(SigningFile());
					if (marker.Length == 2 && int.TryParse(marker[1], out result))
					{
						int num14 = list.FindIndex((Buzz x) => x.id == marker[0]);
						num13 = ((!(marker[0] == "start")) ? ((num14 < 0) ? (-1) : (num2 - num14)) : 0);
					}
				}
				followers08 = Math.Max(25, 125 + list.Sum((Buzz x) => x.gain) + social.posts.Sum((Buzz x) => x.gain));
				Prediction prediction = ((booking == null) ? null : Prediction.For(social.posts, anchor08, booking.name));
				if (prediction != null)
				{
					prediction.post.call = prediction.Label + "    /    " + booking.name;
				}
				List<Buzz> list2 = social.posts.AsEnumerable().Reverse().ToList();
				Dictionary<string, Buzz[]> threads = room.threads;
				foreach (Buzz post in social.posts)
				{
					Buzz[] array = room.Read(post);
					post.count = array.Length;
					threads[post.id] = array;
				}
				Action<Buzz> action = delegate(Buzz p)
				{
					timeline.Add(p);
					timeline.AddRange(threads[p.id]);
				};
				if (booking != null)
				{
					Buzz buzz = booking.Message(player08, history07.Rows.Cast<DataGridViewRow>().Any((DataGridViewRow r) => Convert.ToString(r.Cells[1].Value) == booking.name), season07.wins);
					for (int j = 0; j < list.Count; j++)
					{
						if (Convert.ToString(history07.Rows[j].Cells[1].Value) != booking.name)
						{
							continue;
						}
						string text3 = ((j + 1 < list.Count) ? list[j + 1].id : ((num2 < 60) ? "start" : null));
						Prediction prediction2 = ((text3 == null) ? null : Prediction.For(social.posts, text3, booking.name));
						if (prediction2 != null)
						{
							int num15 = num2 - 1 - j;
							int num16 = 119868 + 28 * num15;
							Buzz buzz2 = prediction2.Resolve(player08, fighter.Caf[num16 + 8], season07.methods[num15], fighter.Caf[num16 + 5])[0];
							if (buzz2.tag != "UNCONFIRMED")
							{
								string text4 = ((buzz2.tag == "TURNED AROUND") ? "Still got that screenshot from the night I knocked you out. Calling the round again?" : ((buzz2.tag == "CALLED IT") ? "You called it last time. I’ve watched the replay more than you have. Let’s go again." : "Remember this prediction from our last fight? You making another one?"));
								Buzz buzz3 = new Buzz();
								buzz3.id = booking.key + "rematch";
								buzz3.rival = true;
								buzz3.quote = prediction2.post;
								buzz3.user = booking.handle;
								buzz3.tag = "REMATCH";
								buzz3.body = player08 + " " + text4;
								buzz3.likes = 145 + Buzz.Seed(booking.key) % 140;
								buzz = buzz3;
							}
						}
						break;
					}
					if (buzz != null)
					{
						foreach (Buzz item in list2.Where((Buzz x) => x.anchor == anchor08 && x.opponent == booking.name).ToList())
						{
							action(item);
							list2.Remove(item);
						}
						timeline.Add(buzz);
					}
				}
				foreach (Buzz fight in list)
				{
					int num17 = num2 - list.IndexOf(fight);
					Buzz buzz4 = DanaPost(player08, room.history[fight.id], (num13 < 0 || num17 < num13) ? (-1) : (num17 - num13));
					List<Buzz> list3 = list2.Where((Buzz x) => x.anchor == fight.id).ToList();
					foreach (Buzz item2 in list3)
					{
						if (num17 == num13 && buzz4 != null && social.posts.IndexOf(item2) < result)
						{
							timeline.Add(buzz4);
							buzz4 = null;
						}
						action(item2);
						list2.Remove(item2);
					}
					if (buzz4 != null)
					{
						timeline.Add(buzz4);
					}
					int num18 = list.IndexOf(fight);
					int num19 = Buzz.Seed(fight.id);
					string text5 = ((num18 + 1 < list.Count) ? list[num18 + 1].id : ((num2 < 60) ? "start" : null));
					Prediction prediction3 = ((text5 == null) ? null : Prediction.For(social.posts, text5, Convert.ToString(history07.Rows[num18].Cells[1].Value)));
					if (prediction3 != null)
					{
						int num20 = num2 - num18 - 1;
						int num21 = 119868 + 28 * num20;
						prediction3.post.call = prediction3.Label + "    /    " + prediction3.opponent;
						Buzz[] array2 = prediction3.Resolve(player08, fighter.Caf[num21 + 8], season07.methods[num20], fighter.Caf[num21 + 5]);
						timeline.AddRange(array2);
						followers08 = Math.Max(25, followers08 + array2[0].gain);
					}
					timeline.Add(fight);
					BoutFact currentFact = room.history[fight.id];
					BoutFact boutFact3 = (from x in list.Skip(num18 + 1)
						select room.history[x.id]).FirstOrDefault((BoutFact x) => x.name == currentFact.name);
					if (boutFact3 != null && !currentFact.name.StartsWith("Opponent "))
					{
						string text6 = ((currentFact.outcome == 3) ? "A draw this time. Are we doing this again?" : ((boutFact3.outcome != currentFact.outcome) ? ((boutFact3.outcome == 3) ? "We finally got a winner." : "They’ve both got a win over the other now. I want another one.") : ((currentFact.outcome == 1) ? ("Same winner twice. Who’s left for " + player08 + "?") : "That’s twice now. Time for a different matchup.")));
						timeline.Add(new Buzz
						{
							id = fight.id + "series",
							user = "@TheScorecard",
							tag = "REMATCH",
							body = player08 + " and " + currentFact.name + " went from " + boutFact3.how + " last time to " + currentFact.how + " tonight. " + text6,
							likes = 30 + num19 % 131
						});
					}
					string text7 = Buzz.Fans[(Array.IndexOf(Buzz.Fans, fight.user) + 5) % Buzz.Fans.Length];
					string text8 = Convert.ToString(history07.Rows[num18].Cells[1].Value);
					if (prediction3 == null)
					{
						string body;
						if (num18 == 0 && booking != null && season07.wins >= 2)
						{
							body = season07.wins + " straight. " + booking.name + " gets the next shot at ending that run. Who’s picking the upset?";
						}
						else if (num18 == 0 && season07.wins >= 2)
						{
							body = season07.wins + " wins in a row for " + player08 + ". Another step up or a rematch? I want to see the toughest matchup they can get.";
						}
						else if (Convert.ToString(history07.Rows[num18].Cells[0].Value) == "LOSS")
						{
							body = "Credit to " + text8 + ", but I’d watch those two run it back. Anyone else?";
						}
						else
						{
							BoutFact boutFact4 = room.history[fight.id];
							body = ((num18 % 3 == 0) ? ("At " + boutFact4.time + " the whole section was standing up. What did your corner say after the " + text8 + " fight?") : ((num18 % 3 == 1) ? ("I’ve watched " + player08 + " against " + text8 + " twice. Anyone got the view from the other side of the cage?") : ("That " + text8 + " result put " + player08 + " at " + boutFact4.Record + ". Who else remembers this card?")));
						}
						timeline.Add(new Buzz
						{
							id = fight.id + "talk",
							user = text7,
							body = body,
							tag = "FAN TALK",
							likes = 4 + num19 % 29
						});
						if (num18 == 0)
						{
							string[] array3 = new string[3]
							{
								"What’s the first meal after a fight, " + player08 + "? I’m guessing a burger.",
								"If we could pick your next walkout song, what would be on the shortlist, " + player08 + "?",
								"What’s a day off like for " + player08 + "? Please tell me it doesn’t start with a 5 a.m. run."
							};
							timeline.Add(new Buzz
							{
								id = fight.id + "life",
								user = Buzz.Fans[(Array.IndexOf(Buzz.Fans, text7) + 4) % Buzz.Fans.Length],
								body = array3[num19 % 3],
								tag = "OFF THE CLOCK",
								likes = 5 + num19 % 15
							});
						}
					}
				}
				foreach (Buzz item3 in list2)
				{
					if (num13 == 0 && social.posts.IndexOf(item3) < result)
					{
						timeline.Add(DanaPost(player08, null, 0));
						num13 = -1;
					}
					action(item3);
				}
				if (num13 == 0)
				{
					timeline.Add(DanaPost(player08, null, 0));
				}
				if (num2 == 0)
				{
					timeline.Add(new Buzz
					{
						id = "intro",
						user = "@CornerSeat",
						body = "Just followed " + player08 + ". What should we know about you before your first fight?",
						tag = "WELCOME",
						likes = 8
					});
				}
			}
		}
		catch (Exception)
		{
			social = null;
			timeline.Clear();
			info08.Text = "Feed unavailable. Check saved posts.";
		}
		Button obj = post08;
		bool enabled = (composer.Enabled = social != null);
		obj.Enabled = enabled;
		Count08();
		profileCard08.Invalidate();
		feed08.SuspendLayout();
		try
		{
			while (feed08.Controls.Count > 0)
			{
				(feed08.Controls[0]).Dispose();
			}
			feed08.AutoScrollPosition = Point.Empty;
			if (social == null)
			{
				Control.ControlCollection controls = feed08.Controls;
				Label val = new Label();
				val.AutoSize = true;
				val.Text = ((text == "") ? "Select a created fighter to open their feed." : "Could not read this fighter’s feed.");
				val.ForeColor = Ink.Dim;
				controls.Add(val);
			}
			else
			{
				foreach (Buzz item4 in timeline.Take(120))
				{
					AddCard08(item4);
				}
			}
			ResizeCards08();
		}
		finally
		{
			feed08.ResumeLayout(true);
			NotifyOverlay();
		}
	}

	private void ResizeCards08()
	{
		int num = Math.Max(300, feed08.Width - SystemInformation.VerticalScrollBarWidth - 3);
		foreach (Control item in (ArrangedElementCollection)feed08.Controls)
		{
			Control val = item;
			if (val.Tag is Buzz buzz)
			{
				int num2 = ((buzz.replyingTo != null) ? 42 : 0);
				int num3 = num - num2;
				int height = TextRenderer.MeasureText(buzz.body, val.Font, new Size(Math.Max(50, num3 - 84), 2000), (TextFormatFlags)268445712).Height;
				val.Size = new Size(num3, Math.Max(100, 79 + height) + (buzz.HasContext ? 21 : 0));
			}
		}
	}

	private void AddCard08(Buzz item)
	{
		bool reply = item.replyingTo != null;
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Tag = item;
		smoothPanel.Margin = new Padding(reply ? 42 : 0, 0, 0, (item.mine && item.count > 0) ? 2 : 9);
		smoothPanel.BackColor = (item.mine ? Color.FromArgb(48, 33, 41) : (reply ? Color.FromArgb(31, 35, 45) : Ink.Card));
		smoothPanel.Font = this.Font;
		smoothPanel.AccessibleName = (item.mine ? player08 : item.user) + " " + item.ReplyCaption(player08) + " " + item.body;
		SmoothPanel card = smoothPanel;
		card.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width = card.Width;
			int height = card.Height;
			graphics.SmoothingMode = (SmoothingMode)4;
			string text = (item.mine ? player08 : item.user);
			if (item.rival || text == "@DanaWhite")
			{
				Ink.Fill(graphics, Ink.Gold, 0, 0, 3, height);
			}
			if (item.mine)
			{
				Ink.Fill(graphics, Ink.Red, 0, 0, 3, height);
			}
			if (reply)
			{
				Ink.Fill(graphics, item.rival ? Ink.Gold : Mint07, 0, 0, 3, height);
			}
			if (item.HasContext)
			{
				Ink.Type(graphics, item.Context(player08), "Segoe UI", 12f, (item.rival || item.call != "") ? Ink.Gold : Mint07, new Rectangle(65, 31, width - 80, 20), (FontStyle)1, 0);
			}
			SolidBrush val = new SolidBrush(item.mine ? Ink.Red : accents[Buzz.Seed(text) % accents.Length]);
			try
			{
				graphics.FillEllipse(val, 13, 13, 39, 39);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (item.mine && face07 != null)
			{
				GraphicsPath val2 = new GraphicsPath();
				try
				{
					val2.AddEllipse(13, 13, 39, 39);
					GraphicsState val3 = graphics.Save();
					graphics.SetClip(val2);
					graphics.InterpolationMode = (InterpolationMode)7;
					graphics.DrawImage(face07, (face07.Width == 128) ? new Rectangle(13, 13, 39, 39) : new Rectangle(-12, 13, 96, 96));
					graphics.Restore(val3);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else if (text == "@DanaWhite")
			{
				Ink.Type(graphics, "DW", "Impact", 17f, Color.White, new Rectangle(13, 13, 39, 39), 0, (TextFormatFlags)1);
			}
			else if (item.rival && opponentPhoto != null && booking != null && item.user == booking.handle)
			{
				GraphicsPath val4 = new GraphicsPath();
				try
				{
					val4.AddEllipse(13, 13, 39, 39);
					GraphicsState val5 = graphics.Save();
					graphics.SetClip(val4);
					graphics.InterpolationMode = (InterpolationMode)7;
					graphics.DrawImage(opponentPhoto, new Rectangle(-20, 7, 105, 105));
					graphics.Restore(val5);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			else if (item.rival)
			{
				Ink.Type(graphics, "VS", "Impact", 18f, Ink.Light, new Rectangle(13, 13, 39, 39), 0, (TextFormatFlags)1);
			}
			else if (Array.IndexOf(Buzz.Fans, text) >= 0 && Studio.Fans != null)
			{
				Studio.Fan(graphics, (new int[12]
				{
					0, 2, 1, 3, 5, 4, 7, 9, 8, 10,
					11, 6
				})[Array.IndexOf(Buzz.Fans, text)], new Rectangle(13, 13, 39, 39));
			}
			else
			{
				Ink.Type(graphics, (text.Length > 1) ? text.Substring(1, 1).ToUpperInvariant() : "F", "Segoe UI", 19f, Color.White, new Rectangle(13, 13, 39, 39), (FontStyle)1, (TextFormatFlags)1);
			}
			Ink.Type(graphics, text, "Segoe UI", 14f, item.mine ? Ink.Gold : Ink.Light, new Rectangle(64, 9, width - 199, 23), (FontStyle)1, 0);
			int num = 76 + TextRenderer.MeasureText(text, card.Font).Width;
			if (!item.mine && width - num > 220)
			{
				Ink.Type(graphics, FanRoom.Role(text), "Segoe UI", 11f, Ink.Dim, new Rectangle(num, 10, width - num - 138, 22), 0, 0);
			}
			Ink.Type(graphics, (reply && item.rival) ? "OPPONENT REPLY" : item.tag, "Segoe UI", 11f, item.rival ? Ink.Gold : (reply ? Mint07 : Ink.Dim), new Rectangle(width - 134, 10, 119, 22), (FontStyle)1, (TextFormatFlags)2);
			TextRenderer.DrawText(graphics, item.body, card.Font, new Rectangle(65, item.HasContext ? 57 : 36, width - 84, height - (item.HasContext ? 90 : 69)), Ink.Light, (TextFormatFlags)268445712);
			bool flag2 = social != null && social.hearts.Contains(item.id);
			Ink.Type(graphics, (flag2 ? "♥  " : "♡  ") + (item.likes + (flag2 ? 1 : 0)), "Segoe UI Symbol", 14f, flag2 ? Color.Salmon : Ink.Dim, new Rectangle(65, height - 30, 90, 23), 0, 0);
			if (!item.mine && (item.quote == null || item.gain == 0))
			{
				Ink.Type(graphics, "Conversation  ›", "Segoe UI", 12f, Ink.Dim, new Rectangle(width - 133, height - 30, 116, 23), (FontStyle)1, (TextFormatFlags)2);
			}
			if (item.quote != null && item.gain != 0)
			{
				Ink.Type(graphics, ((item.gain > 0) ? "+" : "") + item.gain + " followers", "Segoe UI", 12f, (item.gain < 0) ? Color.Salmon : Mint07, new Rectangle(width - 143, height - 30, 128, 23), (FontStyle)1, (TextFormatFlags)2);
			}
			Ink.Type(graphics, (!item.mine) ? "↩   Reply" : ((item.count == 1) ? "1 reply" : (item.count + " replies")), "Segoe UI", 13f, Ink.Dim, new Rectangle(158, height - 30, 110, 23), (FontStyle)1, 0);
			if (item.mine)
			{
				Ink.Type(graphics, ((item.gain >= 0) ? "+" : "") + item.gain + " followers", "Segoe UI", 12f, (item.gain < 0) ? Color.Salmon : Mint07, new Rectangle(width - 143, height - 30, 128, 23), (FontStyle)1, (TextFormatFlags)2);
			}
		};
		card.MouseMove += delegate (object sender, MouseEventArgs e)
		{
			card.Cursor = ((e.Y >= card.Height - 34 && e.X >= 62 && (e.X < (item.mine ? 152 : 245) || (!item.mine && e.X >= card.Width - 134))) ? Cursors.Hand : Cursors.Default);
		};
		card.MouseClick += delegate (object sender, MouseEventArgs e)
		{
			if ((int)e.Button == 1048576 && e.Y >= card.Height - 34 && social != null)
			{
				if (!item.mine && e.X >= card.Width - 134 && (item.quote == null || item.gain == 0))
				{
					OpenConversation(item);
				}
				else if (e.X >= 62 && e.X < 152)
				{
					Guard(delegate
					{
						bool flag = social.hearts.Add(item.id);
						if (!flag)
						{
							social.hearts.Remove(item.id);
						}
						try
						{
							social.Save();
						}
						catch
						{
							if (flag)
							{
								social.hearts.Remove(item.id);
							}
							else
							{
								social.hearts.Add(item.id);
							}
							throw;
						}
						card.Invalidate();
						profileCard08.Invalidate();
					});
				}
				else if (e.X >= 155 && e.X < 245 && !item.mine)
				{
					Draft08(item.user + " ", item);
				}
			}
		};
		feed08.Controls.Add(card);
	}
}
