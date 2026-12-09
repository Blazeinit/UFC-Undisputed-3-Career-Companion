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

	private void ConversationTools(Panel title)
	{
		replyModeButton = Btn("Replies  /  Built-in", delegate
		{
			SelectVoice();
		});
		replyModeButton.Dock = 0;
		replyModeButton.SetBounds(180, 5, 185, 32);
		title.Controls.Add(replyModeButton);
		replyModeButton.BringToFront();
	}

	private async void SelectVoice()
	{
		if (replyBusy)
		{
			return;
		}
		if (replyModel != "")
		{
			replyModel = "";
			replyModeButton.Text = "Replies  /  Built-in";
			status.Text = "Using built-in replies.";
		}
		else
		{
			if ((int)MessageBox.Show(this, "Use a locally installed Ollama model for new replies this session? The local service receives your current post, recent exchanges with that account and relevant fight facts. No model will be downloaded.", "Local replies", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
			{
				return;
			}
			replyModeButton.Enabled = false;
			try
			{
				int num = default(int);
				_ = num;
				_ = 0;
				try
				{
					string[] models = await Task.Run(() => LocalVoice.Installed());
					if (this.IsDisposed)
					{
						return;
					}
					if (models.Length == 0)
					{
						throw new IOException();
					}
					ContextMenuStrip menu = new ContextMenuStrip();
					string[] array = models;
					foreach (string text in array)
					{
						string model = text;
						menu.Items.Add(model, null, delegate
						{
							replyModel = model;
							replyModeButton.Text = "Replies  /  Local AI";
							status.Text = "Using " + model + " for new posts. Click again to switch off.";
						});
					}
					menu.Closed += delegate
					{
						this.BeginInvoke((Action)delegate
						{
							(menu).Dispose();
						});
					};
					menu.Show(replyModeButton, 0, replyModeButton.Height);
				}
				catch (Exception)
				{
					if (!this.IsDisposed)
					{
						status.Text = "No local Ollama model available. Built-in replies are active.";
					}
				}
			}
			finally
			{
				if (!this.IsDisposed)
				{
					replyModeButton.Enabled = true;
				}
			}
		}
	}

	private async void Enhance(string id)
	{
		if (replyModel == "" || replyBusy || social == null || room == null)
		{
			return;
		}
		Buzz post = social.posts.FirstOrDefault((Buzz x) => x.id == id);
		if (post == null || Prediction.Read(post) != null)
		{
			return;
		}
		Buzz[] replies = room.threads[id];
		Buzz answer = replies.FirstOrDefault();
		string address = Regex.Match(post.body, "^@\\w+").Value;
		if (address.Equals("@DanaWhite", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string user = ((answer != null) ? answer.user : ((post.target != "") ? post.target : ((FanRoom.Index(address) >= 0) ? address : Buzz.Fans[Buzz.Seed(id) % Buzz.Fans.Length])));
		string path = socialFile;
		string model = replyModel;
		BoutFact fact = room.Lookup(post);
		List<Buzz> thread;
		string history = (room.talks.TryGetValue(user, out thread) ? string.Join("\n", from x in thread.Where((Buzz x) => x.replyingTo.id != id).Reverse().Take(3)
				.Reverse()
			select "Fighter: " + x.replyingTo.body + "\nYou: " + x.body) : "");
		string prompt = "You are " + user + ". " + FanRoom.Voice(user) + "\nFighter: " + playerName + "\nLast saved fight: " + ((fact == null) ? "unknown" : fact.Fact) + "\nNext opponent: " + ((post.opponent == "") ? "unknown" : post.opponent) + "\nRecent thread:\n" + history + "\nYour post being answered: " + post.parent + "\nFighter just wrote: " + post.body;
		replyBusy = true;
		replyModeButton.Text = "Writing a reply…";
		replyModeButton.Enabled = false;
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				string text = await Task.Run(() => LocalVoice.Generate(model, prompt));
				if (this.IsDisposed || socialFile != path || social == null)
				{
					return;
				}
				Buzz live = social.posts.FirstOrDefault((Buzz x) => x.id == id);
				if (live != null && !(live.savedLine != "") && !timeline.Any((Buzz x) => x.body == text))
				{
					live.savedLine = text;
					live.savedUser = user;
					try
					{
						social.Save();
					}
					catch
					{
						live.savedLine = "";
						live.savedUser = "";
						throw;
					}
					RefreshSocial();
					status.Text = "Local reply from " + user + " saved.";
				}
			}
			catch (Exception)
			{
				if (!this.IsDisposed)
				{
					status.Text = "Local model unavailable or reply rejected. Built-in conversation retained.";
				}
			}
		}
		finally
		{
			replyBusy = false;
			if (!this.IsDisposed)
			{
				replyModeButton.Enabled = true;
				replyModeButton.Text = "Replies  /  Local AI";
			}
		}
	}

	private void OpenConversation(Buzz item)
	{
		if (room == null)
		{
			return;
		}
		Form val = new Form();
		val.Text = "Conversation with " + item.user;
		val.StartPosition = (FormStartPosition)4;
		val.ClientSize = new Size(585, 515);
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		val.Icon = this.Icon;
		Form dlg = val;
		try
		{
			Studio.Dark(dlg);
			Label val2 = new Label();
			val2.Text = item.user + "    /    " + FanRoom.Role(item.user);
			val2.Dock = (DockStyle)1;
			val2.Height = 58;
			val2.ForeColor = Ink.Gold;
			val2.Padding = new Padding(18, 0, 0, 0);
			val2.TextAlign = (ContentAlignment)16;
			val2.Font = new Font("Segoe UI", 13f, (FontStyle)1);
			Label val3 = val2;
			RichTextBox val4 = new RichTextBox();
			val4.Dock = (DockStyle)5;
			val4.BorderStyle = 0;
			val4.BackColor = Ink.Card;
			val4.ForeColor = Ink.Light;
			val4.ReadOnly = true;
			val4.DetectUrls = false;
			val4.Font = new Font("Segoe UI", 11f);
			val4.ScrollBars = (RichTextBoxScrollBars)2;
			RichTextBox history = val4;
			Action<string, string, bool> action = delegate(string name, string body, bool mine)
			{
				history.SelectionColor = (mine ? Ink.Gold : Mint);
				history.AppendText(name + "\n");
				history.SelectionColor = Ink.Light;
				history.AppendText(body + "\n\n");
			};
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Buzz item2 in from z in timeline.AsEnumerable().Reverse()
				where z.user == item.user
				select z)
			{
				Buzz buzz = item2.replyingTo ?? item2.quote;
				if (buzz != null && buzz.parent != "" && hashSet.Add(buzz.parent))
				{
					action(item.user, buzz.parent, arg3: false);
				}
				if (buzz != null && hashSet.Add(buzz.id))
				{
					action(playerName, buzz.body, arg3: true);
				}
				if (hashSet.Add(item2.body))
				{
					action(item2.user, item2.body, arg3: false);
				}
			}
			Panel val5 = new Panel();
			val5.Dock = (DockStyle)5;
			val5.Padding = new Padding(18);
			val5.BackColor = Ink.Card;
			Panel val6 = val5;
			val6.Controls.Add(history);
			Button val7 = Btn("Reply to " + item.user, delegate
			{
				dlg.DialogResult = (DialogResult)1;
			});
			val7.Dock = (DockStyle)2;
			val7.Height = 45;
			val7.BackColor = Ink.Red;
			dlg.Controls.Add(val6);
			dlg.Controls.Add(val3);
			dlg.Controls.Add(val7);
			dlg.Shown += delegate
			{
				history.SelectionStart = history.TextLength;
				history.ScrollToCaret();
			};
			if ((int)dlg.ShowDialog(this) == 1)
			{
				DraftPost(item.user + " ", item);
			}
		}
		finally
		{
			if (dlg != null)
			{
				((IDisposable)dlg).Dispose();
			}
		}
	}
}
