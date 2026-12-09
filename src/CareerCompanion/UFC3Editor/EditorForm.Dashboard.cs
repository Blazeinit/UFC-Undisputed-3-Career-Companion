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

	private void BuildHome()
	{
		TabPage val = new TabPage("Dashboard");
		val.BackColor = Ink.Page;
		val.Padding = new Padding(19, 0, 19, 0);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.ColumnCount = 2;
		val3.RowCount = 4;
		TableLayoutPanel val4 = val3;
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 43f));
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 57f));
		int[] array = new int[4] { 50, 92, 0, 54 };
		foreach (int num in array)
		{
			val4.RowStyles.Add(new RowStyle((SizeType)((num != 0) ? 1 : 2), (num == 0) ? 100 : num));
		}
		val2.Controls.Add(val4);
		SmoothPanel val6 = new SmoothPanel();
		val6.Dock = (DockStyle)5;
		val6.Margin = Padding.Empty;
		val6.Paint += delegate (object sender, PaintEventArgs e)
		{
			Theme.Eyebrow(e.Graphics, "Career hub    /    Dashboard", 3, 2, val6.Width, Ink.Dim);
			Studio.Display(e.Graphics, "CAREER HOME", new Rectangle(3, 21, 400, 22), Color.White);
		};
		val4.Controls.Add(val6, 0, 0);
		Panel val7 = new Panel();
		val7.Dock = (DockStyle)5;
		Panel val8 = val7;
		Label val9 = new Label();
		val9.Dock = (DockStyle)5;
		val9.ForeColor = Mint;
		val9.TextAlign = (ContentAlignment)64;
		val9.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		tracking = val9;
		CheckBox val10 = new CheckBox();
		val10.Text = "Auto track";
		val10.Width = 104;
		val10.Dock = (DockStyle)4;
		val10.Checked = true;
		val10.Padding = new Padding(10, 0, 0, 0);
		val10.ForeColor = Ink.Light;
		val10.Font = new Font("Segoe UI", 9f);
		autoTrack = val10;
		val8.Controls.Add(tracking);
		val8.Controls.Add(autoTrack);
		val4.Controls.Add(val8, 1, 0);
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = new Padding(3, 0, 3, 9);
		metricsPanel = smoothPanel;
		metricsPanel.Paint += new PaintEventHandler(DrawMetrics);
		val4.Controls.Add(metricsPanel, 0, 1);
		val4.SetColumnSpan(metricsPanel, 2);
		SmoothPanel smoothPanel2 = new SmoothPanel();
		smoothPanel2.Dock = (DockStyle)5;
		smoothPanel2.BackColor = Ink.Card;
		smoothPanel2.Margin = new Padding(3, 0, 7, 0);
		bioPanel = smoothPanel2;
		bioPanel.Paint += new PaintEventHandler(DrawBio);
		val4.Controls.Add(bioPanel, 0, 2);
		TableLayoutPanel val11 = new TableLayoutPanel();
		val11.Dock = (DockStyle)5;
		val11.RowCount = 4;
		val11.ColumnCount = 1;
		val11.Margin = new Padding(3, 0, 3, 0);
		val11.BackColor = Ink.Card;
		TableLayoutPanel results = val11;
		results.RowStyles.Add(new RowStyle((SizeType)1, 35f));
		results.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		RowStyle chartHeight = new RowStyle((SizeType)1, 108f);
		results.RowStyles.Add(chartHeight);
		results.RowStyles.Add(new RowStyle((SizeType)1, 50f));
		results.Resize += delegate
		{
			float num6 = ((results.Height >= 405) ? 174 : ((results.Height >= 340) ? 119 : ((results.Height >= 240) ? 80 : 0)));
			if (chartHeight.Height != num6)
			{
				chartHeight.Height = num6;
			}
		};
		TableLayoutControlCollection controls = results.Controls;
		Label val12 = new Label();
		val12.Text = "FIGHT HISTORY      /      Right-click a win to edit";
		val12.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val12.Padding = new Padding(10, 0, 0, 0);
		val12.Dock = (DockStyle)5;
		val12.TextAlign = (ContentAlignment)16;
		val12.ForeColor = Ink.Light;
		controls.Add((historyTitle = val12), 0, 0);
		fightHistory.CellMouseClick += delegate (object sender, DataGridViewCellMouseEventArgs e)
		{
			if ((int)e.Button == 2097152 && e.RowIndex >= 0 && careerSeason != null && ruleFile != null)
			{
				int num3 = careerSeason.n - 1 - e.RowIndex;
				int num4 = 119868 + num3 * 28;
				if (fighter.Caf[num4 + 8] == 1)
				{
					string path = Season.WinFile(ruleFile, fighter.Caf, num4);
					ContextMenuStrip menu = new ContextMenuStrip();
					int[] array4 = new int[6] { 1, 2, 5, 7, 4, 0 };
					foreach (int num5 in array4)
					{
						int choice = num5;
						ToolStripMenuItem val19 = new ToolStripMenuItem((choice == 0) ? ("Use game result (" + MethodName(fighter.Caf[num4 + 9]) + ")") : MethodName(choice));
						val19.Checked = choice != 0 && MethodName(choice) == MethodName(careerSeason.methods[num3]);
						val19.Click += delegate
						{
							Guard(delegate
							{
								Directory.CreateDirectory(Path.GetDirectoryName(path));
								string text2 = path + "." + Guid.NewGuid().ToString("N");
								File.WriteAllText(text2, FightResult.Preference(choice).ToString());
								if (File.Exists(path))
								{
									File.Replace(text2, path, null);
								}
								else
								{
									File.Move(text2, path);
								}
								PreviewRealism();
								RefreshHome();
								status.Text = "Win method updated in the editor only. Game save unchanged.";
							});
						};
						menu.Items.Add(val19);
					}
					menu.Closed += delegate
					{
						this.BeginInvoke((Action)delegate
						{
							(menu).Dispose();
						});
					};
					menu.Show(Cursor.Position);
				}
			}
		};
		fightHistory.CellPainting += PaintResultChip;
		fightHistory.ReadOnly = true;
		fightHistory.RowTemplate.Height = 42;
		fightHistory.ColumnHeadersHeight = 29;
		fightHistory.Font = new Font("Segoe UI", 10f);
		fightHistory.Margin = Padding.Empty;
		fightHistory.SelectionMode = (DataGridViewSelectionMode)1;
		string[] array2 = new string[5] { "Result", "Opponent", "Method", "Rd", "Time" };
		foreach (string text in array2)
		{
			fightHistory.Columns.Add(text, text);
		}
		int[] array3 = new int[5] { 70, 157, 105, 46, 64 };
		for (int k = 0; k < 5; k++)
		{
			fightHistory.Columns[k].FillWeight = array3[k];
			fightHistory.Columns[k].MinimumWidth = k switch
			{
				4 => 59, 
				3 => 42, 
				_ => 68, 
			};
		}
		Panel val13 = new Panel();
		val13.Dock = (DockStyle)5;
		val13.Margin = Padding.Empty;
		Panel val14 = val13;
		val14.Controls.Add(fightHistory);
		SmoothPanel smoothPanel3 = new SmoothPanel();
		smoothPanel3.Dock = (DockStyle)5;
		smoothPanel3.BackColor = Ink.Page;
		debutPanel = smoothPanel3;
		val14.Controls.Add(debutPanel);
		debutPanel.BringToFront();
		debutPanel.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width = debutPanel.Width;
			int height = debutPanel.Height;
			if (width < 120 || height < 45 || fighter == null)
			{
				return;
			}
			Studio.Fade(graphics, new Rectangle(0, 0, width, height), Color.FromArgb(34, 34, 40), Ink.Black, 65f);
			Ink.Fill(graphics, Studio.Hot, 0, 0, 4, height);
			if (height >= 93)
			{
				Studio.Display(graphics, fighter.Name.ToUpperInvariant(), new Rectangle(18, 12, width - 28, 30), Ink.Light);
			}
			int num2 = ((height >= 93) ? 51 : 7);
			Font val18 = new Font("Segoe UI", 10f);
			try
			{
				TextRenderer.DrawText(graphics, storyText, val18, new Rectangle(19, num2, width - 36, height - num2 - 4), Ink.Dim, (TextFormatFlags)268470288);
			}
			finally
			{
				((IDisposable)val18)?.Dispose();
			}
		};
		results.Controls.Add(val14, 0, 1);
		Label val15 = new Label();
		val15.Dock = (DockStyle)5;
		val15.ForeColor = Ink.Gold;
		val15.BackColor = Ink.Black;
		val15.Padding = new Padding(10, 0, 8, 0);
		val15.TextAlign = (ContentAlignment)16;
		val15.Font = new Font("Segoe UI", 9f);
		val15.Margin = Padding.Empty;
		trackingNote = val15;
		results.Controls.Add(trackingNote, 0, 3);
		SmoothPanel smoothPanel4 = new SmoothPanel();
		smoothPanel4.Dock = (DockStyle)5;
		smoothPanel4.Margin = Padding.Empty;
		smoothPanel4.BackColor = Ink.Card;
		breakdownPanel = smoothPanel4;
		breakdownPanel.Paint += new PaintEventHandler(DrawWinBreakdown);
		breakdownPanel.MouseClick += ClickRival;
		breakdownPanel.MouseMove += HoverRival;
		results.Controls.Add(breakdownPanel, 0, 2);
		val4.Controls.Add(results, 1, 2);
		storyButton = Btn("Edit profile", delegate
		{
			Guard(EditBackstory);
		});
		reviewRealismButton = Btn("Review realism", delegate
		{
			tabs.SelectedIndex = 8;
		});
		Button obj = storyButton;
		Padding margin = (reviewRealismButton.Margin = new Padding(3, 9, 4, 6));
		obj.Margin = margin;
		reviewRealismButton.BackColor = Ink.Red;
		val4.Controls.Add(ButtonPair(viewCardButton = Btn("Fight card", delegate
		{
			ShowFightCard(!showingCard);
		}), storyButton), 0, 3);
		val4.Controls.Add(ButtonPair(pressButton = Btn("Press room", delegate
		{
			Guard(PressConference);
		}), reviewRealismButton), 1, 3);
		this.Shown += delegate
		{
			AnimateCard();
		};
		fightHistory.CellClick += delegate (object o, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				cardRow = e.RowIndex;
				ShowFightCard(show: true);
			}
		};
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedIndex == 9)
			{
				AnimateCard();
			}
		};
		this.FormClosed += delegate
		{
			if (cardOpponentPhoto != null)
			{
				cardOpponentPhoto.Dispose();
			}
			(cardMotion).Dispose();
		};
		Timer val17 = new Timer();
		val17.Interval = 2200;
		Timer timer = val17;
		timer.Tick += delegate
		{
			TickDashboard();
		};
		autoTrack.CheckedChanged += delegate
		{
			saveWatch = new SaveWatch();
			TickDashboard();
		};
		timer.Start();
		this.FormClosed += delegate
		{
			(timer).Dispose();
			if (facePhoto != null)
			{
				facePhoto.Dispose();
			}
		};
	}

	private void SetTracking(string text, bool ok)
	{
		tracking.Text = text;
		tracking.ForeColor = (ok ? Mint : Ink.Gold);
	}

	private void TickDashboard()
	{
		if (!this.Enabled || loading || !this.Visible || this.IsDisposed)
		{
			return;
		}
		if (this.fighter == null || !this.fighter.Career)
		{
			SetTracking("Select a career", ok: false);
			return;
		}
		if (!autoTrack.Checked)
		{
			SetTracking("Tracking off", ok: false);
			return;
		}
		bool flag = dirty || saveRealismButton.Enabled || stats.IsCurrentCellInEditMode || tech.IsCurrentCellInEditMode || background.IsCurrentCellInEditMode;
		try
		{
			Fighter fighter = saveWatch.Poll(this.fighter, flag);
			if (flag)
			{
				SetTracking("Paused for edits", ok: false);
				return;
			}
			if (fighter != null)
			{
				Season season = new Season(fighter.Caf, switches.Select((CheckBox x) => x.Checked).ToArray(), (int)startAge.Value, appliedRealism);
				bool flag2 = careerSeason == null || season.key != careerSeason.key;
				foreach (Fighter item in fighters.Items)
				{
					if (item.ListPath == fighter.ListPath && item.Record == null)
					{
						item.List = fighter.List;
					}
				}
				this.fighter.Caf = fighter.Caf;
				this.fighter.List = fighter.List;
				this.fighter.Record = fighter.Record;
				this.fighter.RawBank = fighter.RawBank;
				banner.Current = null;
				LoadFighter();
				if (flag2 && careerSeason.n > 0)
				{
					FlashOverlay();
				}
				watchText = (flag2 ? "History updated  " : "Save synced  ") + DateTime.Now.ToString("HH:mm");
				status.Text = (flag2 ? "Fight history changed. Review the latest result in Dashboard. No edits applied." : "Career save refreshed. No edits applied.");
			}
			SetTracking((watchText.Length > 0) ? watchText : "●   Watching save", ok: true);
		}
		catch (InvalidDataException ex)
		{
			SetTracking(ex.Message.StartsWith("Fighter changed") ? "Reload saves" : "Waiting for valid save", ok: false);
		}
		catch (IOException)
		{
			SetTracking("Waiting for save", ok: false);
		}
		catch (UnauthorizedAccessException)
		{
			SetTracking("Cannot read save", ok: false);
		}
		catch (Exception)
		{
			autoTrack.Checked = false;
			SetTracking("Reload saves", ok: false);
		}
	}

	private static string MethodName(int m)
	{
		return FightResult.Name(m);
	}

	internal static string OpponentName(byte[] ranking, Roster r, int entry)
	{
		int num = 16 + 56 * entry;
		if (ranking == null || ranking.Length < num + 56 || Binary.Name(ranking, 0, 8) != "Ranking" || entry >= Binary.U32(ranking, 12))
		{
			return "Entry " + entry;
		}
		int num2 = Binary.U16(ranking, num);
		if (r == null || !r.NamesById.TryGetValue(num2, out var value))
		{
			return "Fighter #" + num2;
		}
		return value;
	}

	private string DefaultBackstory()
	{
		if (fighter != null && fighter.Record != null)
		{
			return Biography.Text(fighter.Name);
		}
		string builtIn = FighterProfile.BuiltInStory(fighter?.Name);
		if (builtIn != null)
		{
			return builtIn;
		}
		if (fighter != null)
		{
			return fighter.Name + " started out on small local cards, fighting for a spot on a bigger stage. Now every bout adds a chapter to the story.";
		}
		return "Choose a created fighter to see their profile.";
	}

	private void RefreshHome()
	{
		banner.Record = null;
		banner.Invalidate();
		if (bioPanel == null)
		{
			return;
		}
		saveWatch = new SaveWatch();
		watchText = "";
		careerSeason = null;
		booking = null;
		storyFile = null;
		fightHistory.Rows.Clear();
		if (facePhoto != null)
		{
			facePhoto.Dispose();
		}
		facePhoto = ((fighter == null) ? null : Portrait.For(fighter, large: true));
		profile = FighterProfile.Load(null, fighter?.Name);
		careerFights = EffectiveCareerFights();
		startingAge = (int)startAge.Value;
		storyText = DefaultBackstory();
		trackingNote.Text = ((fighter != null && fighter.Pending) ? "Finish career setup in-game, save, then choose Reload saves." : "Select a career to track saved fights.");
		if (fighter != null)
		{
			string text = Binary.Identity(root, fighter);
			storyFile = Path.Combine(root, "UFC3-Editor-Settings", text + ".story.txt");
			try
			{
				if (File.Exists(storyFile))
				{
					storyText = File.ReadAllText(storyFile);
				}
				profile = FighterProfile.Load(FighterProfile.PathFor(storyFile), fighter.Name);
			}
			catch (IOException)
			{
				storyFile = null;
			}
			catch (UnauthorizedAccessException)
			{
				storyFile = null;
			}
		}
		if (fighter != null && fighter.Career)
		{
			try
			{
				Season season = (careerSeason = CurrentSeason());
				banner.Record = season;
				banner.Invalidate();
				byte[] ranking = null;
				byte[] extra = CareerExtra.Read(root, fighter.Caf);
				try
				{
					ranking = File.ReadAllBytes(Binary.Asset(root, "DAT\\careermode\\career_ranking.bin"));
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
				booking = Matchup.Read(fighter.Caf, extra, ranking, roster);
				for (int num = season.n - 1; num >= 0; num--)
				{
					int num2 = 119868 + num * 28;
					byte[] caf = fighter.Caf;
					int num3 = CareerExtra.Resolve(caf, (Binary.U16(caf, num2) == 1000) ? (num2 + 2) : num2, extra);
					int num4 = caf[num2 + 8];
					DataGridViewRow val = fightHistory.Rows[fightHistory.Rows.Add(new object[5]
					{
						num4 switch
						{
							2 => "LOSS", 
							1 => "WIN", 
							_ => "DRAW", 
						},
						OpponentName(ranking, roster, num3),
						MethodName(season.methods[num]),
						(caf[num2 + 5] == 0) ? "—" : caf[num2 + 5].ToString(),
						FightResult.Time(caf, num2)
					})];
					if (season.methods[num] != caf[num2 + 9])
					{
						val.Cells[2].Style.ForeColor = Ink.Gold;
						val.Cells[2].ToolTipText = "Edited result. Game recorded " + MethodName(caf[num2 + 9]) + ". Right-click to restore.";
					}
					val.Cells[0].Style.ForeColor = num4 switch
					{
						2 => Color.Salmon, 
						1 => Mint, 
						_ => Ink.Gold, 
					};
					val.Cells[1].ToolTipText = string.Concat(val.Cells[1].Value, "   /   Career entry ", num3);
				}
				fightHistory.ClearSelection();
				trackingNote.Text = ((!switches[0].Checked) ? "Realism off    /    No automatic changes to your fighter." : ((season.changed ? "REVIEW    /    " : "REALISM    /    ") + season.effects.Trim().Replace("\n", "    •    ")));
			}
			catch (InvalidDataException ex5)
			{
				trackingNote.Text = ex5.Message;
			}
		}
		if (booking != null && careerSeason != null && !switches[0].Checked)
		{
			trackingNote.Text = "Up next    /    " + booking.name + "      •      Realism off";
		}
		banner.Profile = profile;
		banner.NextOpponent = booking?.name;
		banner.CareerFights = careerFights;
		banner.StartingAge = startingAge;
		banner.Invalidate();
		storyButton.Enabled = storyFile != null;
		reviewRealismButton.Enabled = fighter != null && fighter.Career;
		reviewRealismButton.Text = ((careerSeason != null && careerSeason.changed) ? "Review pending effects" : "Review realism");
		SetTracking((careerSeason == null) ? "No career data" : (autoTrack.Checked ? "●   Watching save" : "Tracking off"), careerSeason != null && autoTrack.Checked);
		metricsPanel.Invalidate();
		bioPanel.Invalidate();
		breakdownPanel.Invalidate();
		RefreshSocial();
		cardRow = ((booking != null) ? (-1) : 0);
		viewCardButton.Enabled = booking != null || fightHistory.Rows.Count > 0;
		pressButton.Enabled = careerSeason != null;
		bool flag = fighter != null && careerSeason != null && careerSeason.n == 0;
		fightHistory.Visible = !flag;
		debutPanel.Visible = flag;
		historyTitle.Text = ((fighter != null && careerSeason != null && careerSeason.n == 0) ? "BEFORE THE DEBUT     /     FIGHTER PROFILE" : "FIGHT HISTORY      /      Right-click a win to edit");
		debutPanel.Invalidate();
		ShowFightCard(viewCardButton.Enabled);
	}

	private void DrawWinBreakdown(object sender, PaintEventArgs e)
	{
		int width = breakdownPanel.Width;
		int height = breakdownPanel.Height;
		rivalHits.Clear();
		if (height < 50 || width < 40 || careerSeason == null)
		{
			return;
		}
		Graphics graphics = e.Graphics;
		int[] array = new int[4];
		string[] array2 = new string[4] { "KO / TKO", "Submission", "Decision", "Other" };
		Color[] array3 = new Color[4]
		{
			Color.FromArgb(250, 65, 80),
			Mint,
			Ink.Gold,
			Ink.Dim
		};
		for (int i = 0; i < careerSeason.n; i++)
		{
			int num = 119868 + 28 * i;
			byte[] caf = fighter.Caf;
			if (caf[num + 8] == 1)
			{
				int num2;
				switch (careerSeason.methods[i])
				{
				default:
					num2 = 3;
					break;
				case 7:
				case 8:
				case 9:
				case 10:
					num2 = 2;
					break;
				case 5:
				case 6:
					num2 = 1;
					break;
				case 1:
				case 2:
					num2 = 0;
					break;
				}
				array[num2]++;
			}
		}
		if (careerSeason.n == 0)
		{
			Studio.Fade(graphics, new Rectangle(0, 0, width, height), Ink.Black, Ink.Card, 0f);
			Ink.Type(graphics, "CAMP REPORT     /     STRONGEST ATTRIBUTES", "Segoe UI", 11f, Ink.Gold, new Rectangle(18, 4, width - 28, 23), (FontStyle)1, 0);
			int num3 = Math.Min(4, (height - 26) / 26);
			int num4 = 0;
			{
				foreach (int item in (from v in Enumerable.Range(0, 22)
					orderby careerSeason.ratings[v] descending
					select v).Take(num3))
				{
					int num5 = 26 + num4++ * ((height - 26) / num3);
					int num6 = careerSeason.ratings[item];
					Ink.Type(graphics, Labels[item], "Segoe UI", 13f, Ink.Light, new Rectangle(18, num5, width / 2 - 14, 24), (FontStyle)1, 0);
					Ink.Fill(graphics, Ink.Line, width / 2, num5 + 10, width / 2 - 66, 5);
					Ink.Fill(graphics, Mint, width / 2, num5 + 10, (int)((width / 2 - 66) * Math.Min(1f, num6 / 100f) * cardPhase), 5);
					Ink.Type(graphics, num6.ToString(), "Segoe UI", 14f, Ink.Light, new Rectangle(width - 50, num5, 48, 24), (FontStyle)1, 0);
				}
				return;
			}
		}
		int num7 = ((array[3] == 0) ? 3 : 4);
		graphics.SmoothingMode = (SmoothingMode)4;
		Studio.Fade(graphics, new Rectangle(0, 0, width, height), Color.FromArgb(34, 34, 40), Ink.Card, 8f);
		if (width >= 520)
		{
			int split = width * 60 / 100;
			DrawRivals(graphics, new Rectangle(split + 10, 0, width - split - 24, height));
			width = split;
		}
		int num8 = Math.Min(height - 24, 116);
		int num9 = 22;
		int num10 = (height - num8) / 2;
		int num11 = Math.Max(5, num8 / 11);
		Pen val = new Pen(Ink.Line, num11);
		try
		{
			graphics.DrawEllipse(val, num9, num10, num8, num8);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		float num12 = -90f;
		for (int j = 0; j < num7; j++)
		{
			if (array[j] != 0)
			{
				float num13 = 360f * array[j] / Math.Max(1, careerSeason.w);
				Pen val2 = new Pen(array3[j], num11);
				try
				{
					graphics.DrawArc(val2, num9, num10, num8, num8, num12, ((num13 == 360f) ? 360f : (num13 - 2f)) * cardPhase);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				num12 += num13;
			}
		}
		int num14 = ((careerSeason.w != 0) ? ((int)Math.Round(100.0 * (array[0] + array[1]) / careerSeason.w)) : 0);
		Ink.Type(graphics, (careerSeason.w == 0) ? "—" : (num14 + "%"), "Impact", (num8 >= 80) ? 23 : 15, Ink.Light, new Rectangle(num9, num10 - ((num8 >= 80) ? 8 : 0), num8, num8), 0, (TextFormatFlags)1);
		if (num8 >= 80)
		{
			Ink.Type(graphics, "FINISH", "Segoe UI", 10f, Ink.Dim, new Rectangle(num9, height / 2 + 8, num8, 20), (FontStyle)1, (TextFormatFlags)1);
		}
		int num15 = num8 + 50;
		int num16 = (width - num15 - 8) / num7;
		Ink.Type(graphics, "WINS BY METHOD", "Segoe UI", 11f, Ink.Dim, new Rectangle(num15, height / 2 - ((height > 95) ? 48 : 36), width - num15, 18), (FontStyle)1, 0);
		for (int k = 0; k < num7; k++)
		{
			int x = num15 + k * num16;
			Ink.Type(graphics, array[k].ToString(), "Impact", (height > 95) ? 28 : 20, array3[k], new Rectangle(x, height / 2 - 14, num16, 31), 0, 0);
			Ink.Type(graphics, (num16 < 95 && k == 0) ? "KO / TKO" : array2[k], "Segoe UI", (num16 < 92) ? 11 : 13, Ink.Light, new Rectangle(x, height / 2 + 15, num16, 20), 0, 0);
		}
	}

	/// <summary>Results of the last <paramref name="count"/> fights, most recent first: 1 win, 2 loss, 3 draw.</summary>
	private int[] RecentResults(int count)
	{
		if (careerSeason == null || fighter == null)
		{
			return new int[0];
		}
		List<int> list = new List<int>();
		for (int i = careerSeason.n - 1; i >= 0 && list.Count < count; i--)
		{
			list.Add(fighter.Caf[119868 + 28 * i + 8]);
		}
		return list.ToArray();
	}

	private static Color ResultColor(int result)
	{
		return result switch
		{
			1 => Mint,
			2 => Studio.Hot,
			_ => Ink.Gold,
		};
	}

	private static void DrawChip(Graphics g, int result, Rectangle r)
	{
		Ink.Fill(g, ResultColor(result), r.X, r.Y, r.Width, r.Height);
		Theme.Text(g, result switch
		{
			1 => "W",
			2 => "L",
			_ => "D",
		}, Theme.Display, r.Height * 0.78f, Ink.Black, r, StringAlignment.Center);
	}

	private void PaintResultChip(object sender, DataGridViewCellPaintingEventArgs e)
	{
		if (e.ColumnIndex != 0 || e.RowIndex < 0)
		{
			return;
		}
		e.PaintBackground(e.ClipBounds, true);
		string text = Convert.ToString(e.Value);
		int result = (text == "WIN") ? 1 : ((text == "LOSS") ? 2 : 3);
		Rectangle bounds = e.CellBounds;
		int size = Math.Min(24, bounds.Height - 12);
		DrawChip(e.Graphics, result, new Rectangle(bounds.X + 10, bounds.Y + (bounds.Height - size) / 2, size, size));
		Theme.Text(e.Graphics, text, Theme.Heading, 15f, ResultColor(result), new RectangleF(bounds.X + 18 + size, bounds.Y, bounds.Width - size - 20, bounds.Height));
		e.Handled = true;
	}

	private void DrawMetrics(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = metricsPanel.Width;
		int height = metricsPanel.Height;
		Season season = careerSeason;
		float[] weights = new float[4] { 1.5f, 1f, 1f, 1.7f };
		string[] titles = new string[4]
		{
			"LAST 5",
			"WIN STREAK",
			switches[1].Checked ? "KO + TKO STREAK" : "KO LOSS STREAK",
			"CAREER CLOCK"
		};
		float total = weights.Sum();
		int x = 0;
		for (int i = 0; i < 4; i++)
		{
			int w = ((i == 3) ? (width - x) : ((int)((width + 8) * weights[i] / total) - 8));
			Studio.Fade(graphics, new Rectangle(x, 0, w, height), Color.FromArgb(34, 34, 40), Ink.Card, 18f);
			Ink.Fill(graphics, (i == 0) ? Ink.Red : ((i == 1) ? Mint : Ink.Line), x, 0, 40, 3);
			Theme.Text(graphics, titles[i], Theme.Label, 13f, Ink.Dim, new RectangleF(x + 14, 8f, w - 20, 16f), StringAlignment.Near, 1f);
			if (season == null)
			{
				Theme.Text(graphics, "—", Theme.Display, 34f, Ink.Dim, new RectangleF(x + 14, 30f, w - 20, 44f));
			}
			else if (i == 0)
			{
				int[] recent = RecentResults(5);
				if (recent.Length == 0)
				{
					Theme.Text(graphics, "DEBUT", Theme.Display, 34f, Ink.Gold, new RectangleF(x + 14, 30f, w - 20, 44f));
				}
				int size = Math.Min(38, Math.Min(height - 46, (w - 28) / 5 - 6));
				for (int j = 0; j < recent.Length; j++)
				{
					Rectangle chip = new Rectangle(x + 14 + j * (size + 6), 34, size, size);
					DrawChip(graphics, recent[j], chip);
					if (j == 0)
					{
						Ink.Fill(graphics, Color.White, chip.X, chip.Bottom + 4, size, 2);
					}
				}
			}
			else if (i == 1)
			{
				Theme.Text(graphics, season.wins.ToString(), Theme.Display, 40f, (season.wins > 0) ? Mint : Ink.Light, new RectangleF(x + 14, 28f, w - 20, 46f));
			}
			else if (i == 2)
			{
				Theme.Text(graphics, season.ko.ToString(), Theme.Display, 40f, (season.ko > 0) ? Ink.Gold : Ink.Light, new RectangleF(x + 14, 28f, w - 20, 46f));
			}
			else
			{
				int seasons = ((careerFights > 0) ? (careerFights / 4) : 0);
				int left = Math.Max(0, seasons - (season.year + 1));
				string big = ((seasons == 0) ? "—" : ((left == 0) ? "FINAL SEASON" : (left + ((left == 1) ? " SEASON LEFT" : " SEASONS LEFT"))));
				Theme.Text(graphics, big, Theme.Display, 30f, (left <= 1 && seasons > 0) ? Ink.Gold : Ink.Light, new RectangleF(x + 14, 26f, w - 20, 36f));
				string detail = ((seasons == 0) ? "Schedule unknown" : ("Season " + (season.year + 1) + " of " + seasons + "    ·    retires at " + (startingAge + seasons - 1)));
				using (Font small = new Font("Segoe UI", 9f))
				{
					TextRenderer.DrawText(graphics, detail, small, new Rectangle(x + 14, 60, w - 20, 18), Ink.Dim, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
				}
				if (seasons > 0)
				{
					Ink.Fill(graphics, Ink.Line, x, height - 5, w, 5);
					Ink.Fill(graphics, Ink.Red, x, height - 5, (int)(cardPhase * Math.Min(w, w * (season.year + 1) / seasons)), 5);
				}
			}
			x += w + 8;
		}
	}

	/// <summary>Opponents met more than once, or who have beaten this fighter: unavenged losses first, then most bouts.</summary>
	private List<KeyValuePair<string, int[]>> Rivals()
	{
		Dictionary<string, int[]> map = new Dictionary<string, int[]>();
		List<string> order = new List<string>();
		foreach (DataGridViewRow row in fightHistory.Rows)
		{
			string name = Convert.ToString(row.Cells[1].Value);
			string result = Convert.ToString(row.Cells[0].Value);
			if (!map.TryGetValue(name, out var h2h))
			{
				// wins, losses, draws, most recent result
				h2h = (map[name] = new int[4] { 0, 0, 0, (result == "WIN") ? 1 : ((result == "LOSS") ? 2 : 3) });
				order.Add(name);
			}
			h2h[(result == "WIN") ? 0 : ((result == "LOSS") ? 1 : 2)]++;
		}
		return (from name in order
			let h = map[name]
			where h[0] + h[1] + h[2] >= 2 || h[1] > 0
			orderby (h[1] > h[0]) descending, h[0] + h[1] + h[2] descending, h[1] descending
			select new KeyValuePair<string, int[]>(name, h)).Take(3).ToList();
	}

	/// <summary>Where each rival was drawn, so a click can open their latest fight card.</summary>
	private readonly List<KeyValuePair<Rectangle, string>> rivalHits = new List<KeyValuePair<Rectangle, string>>();

	private void ClickRival(object sender, MouseEventArgs e)
	{
		foreach (KeyValuePair<Rectangle, string> hit in rivalHits)
		{
			if (!hit.Key.Contains(e.Location))
			{
				continue;
			}
			foreach (DataGridViewRow row in fightHistory.Rows)
			{
				if (Convert.ToString(row.Cells[1].Value) == hit.Value)
				{
					cardRow = row.Index;
					fightHistory.ClearSelection();
					row.Selected = true;
					fightHistory.FirstDisplayedScrollingRowIndex = row.Index;
					ShowFightCard(show: true);
					status.Text = "Latest fight with " + hit.Value + ". The card shows your head-to-head record.";
					return;
				}
			}
		}
	}

	private void HoverRival(object sender, MouseEventArgs e)
	{
		breakdownPanel.Cursor = (rivalHits.Any((KeyValuePair<Rectangle, string> h) => h.Key.Contains(e.Location)) ? Cursors.Hand : Cursors.Default);
	}

	private void DrawRivals(Graphics g, Rectangle r)
	{
		Ink.Fill(g, Ink.Line, r.X - 10, r.Y + 12, 1, r.Height - 24);
		Theme.Text(g, "RIVALS", Theme.Label, 13f, Ink.Dim, new RectangleF(r.X, r.Y + 8, r.Width, 16f), StringAlignment.Near, 1f);
		rivalHits.Clear();
		List<KeyValuePair<string, int[]>> rivals = Rivals();
		if (rivals.Count == 0)
		{
			using Font small = new Font("Segoe UI", 9f);
			TextRenderer.DrawText(g, "Rematches and losses build rivalries.", small, new Rectangle(r.X, r.Y + 30, r.Width, 40), Ink.Dim, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
			return;
		}
		int line = Math.Max(22, Math.Min(32, (r.Height - 30) / 3));
		for (int i = 0; i < rivals.Count; i++)
		{
			int y = r.Y + 28 + i * line;
			int[] h = rivals[i].Value;
			DrawChip(g, h[3], new Rectangle(r.X, y + (line - 18) / 2, 18, 18));
			Theme.Text(g, rivals[i].Key.ToUpperInvariant(), Theme.Heading, 15f, Ink.Light, new RectangleF(r.X + 26, y, r.Width - 90, line), StringAlignment.Near, 0.4f);
			rivalHits.Add(new KeyValuePair<Rectangle, string>(new Rectangle(r.X, y, r.Width, line), rivals[i].Key));
			Theme.Text(g, h[0] + "-" + h[1] + "-" + h[2], Theme.Display, 17f, (h[1] > h[0]) ? Studio.Hot : Ink.Light, new RectangleF(r.Right - 64, y, 64f, line), StringAlignment.Far);
		}
	}

	private void DrawBio(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = bioPanel.Width;
		int height = bioPanel.Height;
		if (width < 10 || height < 10)
		{
			return;
		}
		if (showingCard)
		{
			DrawPoster(graphics, width, height);
			return;
		}
		if (fighter == null)
		{
			DrawGetStarted(graphics, width, height);
			return;
		}
		int num = Math.Max(95, height - 139);
		GraphicsState val = graphics.Save();
		graphics.SetClip(new Rectangle(0, 0, width, num));
		graphics.SmoothingMode = (SmoothingMode)4;
		Studio.Fade(graphics, new Rectangle(0, 0, width, num), Color.FromArgb(40, 40, 46), Ink.Black, 70f);
		int num2 = width * 2 / 3;
		Ink.Slant(graphics, Color.FromArgb(105, 11, 33), num2 - 17, width, num, num / 2);
		Ink.Slant(graphics, Ink.Red, num2, width, num, num / 2);
		Ink.Slant(graphics, Studio.Hot, num2 + 20, width, num, num / 2);
		Pen val2 = new Pen(Color.FromArgb(30, Ink.Black), 1f);
		try
		{
			for (int i = num2 + 20; i < width + num / 2; i += 6)
			{
				graphics.DrawLine(val2, i, 0, i - num / 2, num);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (facePhoto != null)
		{
			int num3 = ((facePhoto.Width == 128) ? Math.Min(num, width / 2) : Math.Min((int)(num * 1.65), width * 11 / 10));
			graphics.InterpolationMode = (InterpolationMode)7;
			graphics.DrawImage(facePhoto, new Rectangle(width * 73 / 100 - num3 / 2, 2, num3, num3));
		}
		Studio.Fade(graphics, new Rectangle(0, num * 2 / 3, width, num / 3 + 1), Color.Transparent, Color.FromArgb(215, Ink.Black), 90f);
		int num4 = num / 2;
		int x = 18;
		string nickname = profile.Nickname.ToUpperInvariant();
		if (nickname.StartsWith("THE ", StringComparison.Ordinal) && nickname.Length > 4)
		{
			Studio.Display(graphics, "THE", new Rectangle(x, num4 - 60, 65, 20), Studio.Hot);
			Studio.Display(graphics, nickname.Substring(4).Trim(), new Rectangle(x, num4 - 34, width * 44 / 100, 41), Color.White);
		}
		else if (nickname.Length > 0)
		{
			Studio.Display(graphics, nickname, new Rectangle(x, num4 - 34, width * 44 / 100, 41), Color.White);
		}
		else
		{
			Studio.Display(graphics, "PROFILE", new Rectangle(x, num4 - 34, width * 42 / 100, 32), Ink.Light);
		}
		Ink.Type(graphics, (profile.Division.Length > 0) ? profile.Division.ToUpperInvariant() : ((fighter == null) ? "NO FIGHTER" : (fighter.Career ? "CAREER" : "CREATED FIGHTER")), "Segoe UI", 12f, Ink.Gold, new Rectangle(x, num4 + 13, width / 2, 20), (FontStyle)1, 0);
		Ink.Type(graphics, (profile.Hometown.Length > 0) ? profile.Hometown : ((fighter != null && fighter.Record != null) ? "Roster career" : "Undisputed 3"), "Segoe UI", 13f, Ink.Light, new Rectangle(x, num4 + 33, width / 2, 21), 0, 0);
		if (booking != null && num > 211)
		{
			Ink.Fill(graphics, Ink.Black, 0, num - 39, width, 39);
			Ink.Type(graphics, "UP NEXT", "Segoe UI", 11f, Studio.Hot, new Rectangle(x, num - 38, 74, 36), (FontStyle)1, 0);
			Ink.Type(graphics, booking.name, "Segoe UI", 15f, Ink.Light, new Rectangle(94, num - 38, width - 106, 36), (FontStyle)1, 0);
		}
		graphics.Restore(val);
		Ink.Fill(graphics, Studio.Hot, 15, num + 17, 15, 2);
		Ink.Type(graphics, (fighter != null && fighter.Record != null && storyText == DefaultBackstory()) ? "FIGHTER BIO" : "BACKSTORY", "Segoe UI", 12f, Ink.Light, new Rectangle(38, num + 8, width - 50, 20), (FontStyle)1, 0);
		Font val3 = new Font("Segoe UI", (width > 395) ? 10.5f : 9.5f);
		try
		{
			TextRenderer.DrawText(graphics, storyText, val3, new Rectangle(15, num + 33, width - 30, Math.Max(1, height - num - 38)), Ink.Light, (TextFormatFlags)268470288);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	/// <summary>First-run guide shown until a fighter is selected.</summary>
	private void DrawGetStarted(Graphics g, int width, int height)
	{
		Studio.Backdrop(g, new Rectangle(0, 0, width, height));
		Studio.Fade(g, new Rectangle(0, 0, width, height), Color.FromArgb(225, Ink.Black), Color.FromArgb(250, Ink.Black), 90f);
		Ink.Fill(g, Ink.Red, 0, 0, width, 3);
		Theme.Eyebrow(g, "Get started", 20, 18, width - 40, Ink.Dim);
		Studio.Display(g, "STEP INTO THE OCTAGON", new Rectangle(20, 42, width - 40, 34), Color.White);
		string[] steps = new string[3]
		{
			"Create a fighter in the game's Career mode and save once.",
			"Open My fighters (Ctrl+2) and pick the career, or use Switch fighter.",
			"Press Launch game. The dashboard follows every saved fight."
		};
		using Font body = new Font("Segoe UI", 10f);
		for (int i = 0; i < steps.Length; i++)
		{
			int y = 96 + i * 54;
			if (y + 44 > height)
			{
				break;
			}
			Theme.FillStrap(g, Ink.Red, new RectangleF(20f, y, 42f, 38f), 8f);
			Theme.Text(g, (i + 1).ToString(), Theme.Display, 26f, Color.White, new RectangleF(20f, y, 42f, 38f), StringAlignment.Center);
			TextRenderer.DrawText(g, steps[i], body, new Rectangle(76, y, width - 96, 38), Ink.Light, TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
		}
		if (height > 290)
		{
			TextRenderer.DrawText(g, "Press Ctrl+K at any time to jump to a page.", body, new Rectangle(20, height - 34, width - 40, 22), Ink.Dim, TextFormatFlags.NoPrefix);
		}
	}

	private TextBox ProfileField(Form dlg, string label, string value, int x, int width)
	{
		Label caption = new Label();
		caption.Text = label.ToUpperInvariant();
		caption.AutoSize = true;
		caption.Location = new Point(x, 44);
		caption.ForeColor = Ink.Dim;
		caption.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
		TextBox box = new TextBox();
		box.BackColor = Ink.Card;
		box.ForeColor = Ink.Light;
		box.BorderStyle = (BorderStyle)1;
		box.MaxLength = 40;
		box.Text = value ?? "";
		box.SetBounds(x, 64, width, 26);
		dlg.Controls.Add(caption);
		dlg.Controls.Add(box);
		return box;
	}

	private void EditBackstory()
	{
		ShowFightCard(show: false);
		Form val = new Form();
		val.Text = fighter.Name + "  /  Profile and backstory";
		val.Size = new Size(560, 430);
		val.StartPosition = (FormStartPosition)4;
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		val.FormBorderStyle = (FormBorderStyle)3;
		Form dlg = val;
		try
		{
			TextBox val2 = new TextBox();
			val2.Multiline = true;
			val2.ScrollBars = (ScrollBars)2;
			val2.BackColor = Ink.Card;
			val2.ForeColor = Ink.Light;
			val2.MaxLength = 1200;
			val2.Text = storyText;
			val2.BorderStyle = (BorderStyle)1;
			TextBox field = val2;
			field.SetBounds(18, 104, 502, 214);
			Label val3 = new Label();
			val3.Text = "Profile and story are stored separately from the game save.";
			val3.AutoSize = true;
			val3.Location = new Point(18, 16);
			val3.ForeColor = Ink.Dim;
			Label hint = val3;
			Button ok = Btn("Save story", delegate
			{
				dlg.DialogResult = (DialogResult)1;
			});
			ok.Dock = 0;
			ok.BackColor = Ink.Red;
			ok.SetBounds(380, 334, 140, 36);
			Button reset = Btn("Use original", delegate
			{
				field.Text = DefaultBackstory();
			});
			reset.Dock = 0;
			reset.SetBounds(18, 334, 140, 36);
			dlg.Controls.AddRange(new Control[4]
			{
				hint,
				field,
				ok,
				reset
			});
			TextBox nicknameBox = ProfileField(dlg, "Nickname", profile.Nickname, 18, 160);
			TextBox hometownBox = ProfileField(dlg, "Hometown", profile.Hometown, 188, 170);
			TextBox divisionBox = ProfileField(dlg, "Division", profile.Division, 368, 152);
			if (fighter.Record != null)
			{
				string athlete = fighter.Name;
				Button online = Btn("Look up bio", null);
				online.Dock = 0;
				online.SetBounds(168, 334, 128, 36);
				LinkLabel val4 = new LinkLabel();
				val4.Text = "Source";
				val4.LinkColor = Ink.Gold;
				val4.AutoSize = true;
				val4.Left = 447;
				val4.Top = 16;
				LinkLabel val5 = val4;
				val5.LinkClicked += delegate
				{
					Guard(delegate
					{
						Process.Start(Biography.Source(athlete));
					});
				};
				online.Click += async delegate
				{
					if ((int)MessageBox.Show(dlg, "Look up " + athlete + " on English Wikipedia? Only the name is sent. Check the result before saving.", "Biography lookup", (MessageBoxButtons)4) != 6)
					{
						return;
					}
					Button obj = online;
					Button obj2 = ok;
					Button obj3 = reset;
					bool flag2 = (field.Enabled = false);
					bool flag4 = (obj3.Enabled = flag2);
					bool enabled = (obj2.Enabled = flag4);
					obj.Enabled = enabled;
					online.Text = "Searching…";
					try
					{
						int num = default(int);
						_ = num;
						_ = 0;
						try
						{
							string bio = await Task.Run(() => Biography.Read(athlete));
							if (!dlg.IsDisposed)
							{
								field.Text = bio;
								hint.Text = "Check identity and attribution before saving.";
							}
						}
						catch (Exception ex)
						{
							if (!dlg.IsDisposed)
							{
								MessageBox.Show(dlg, ex.Message, "Biography unavailable");
							}
						}
					}
					finally
					{
						if (!dlg.IsDisposed)
						{
							Button obj4 = online;
							Button obj5 = ok;
							Button obj6 = reset;
							bool flag7 = (field.Enabled = true);
							bool flag9 = (obj6.Enabled = flag7);
							bool enabled2 = (obj5.Enabled = flag9);
							obj4.Enabled = enabled2;
							online.Text = "Look up bio";
						}
					}
				};
				dlg.Controls.AddRange(new Control[2]
				{
					online,
					val5
				});
			}
			if ((int)dlg.ShowDialog(this) == 1)
			{
				FighterProfile edited = new FighterProfile
				{
					Nickname = FighterProfile.Clean(nicknameBox.Text),
					Hometown = FighterProfile.Clean(hometownBox.Text),
					Division = FighterProfile.Clean(divisionBox.Text)
				};
				edited.Save(FighterProfile.PathFor(storyFile));
				profile = edited;
				string text = field.Text.Trim();
				if (text.Length == 0)
				{
					text = DefaultBackstory();
				}
				Directory.CreateDirectory(Path.GetDirectoryName(storyFile));
				string text2 = storyFile + "." + Guid.NewGuid().ToString("N");
				File.WriteAllText(text2, text);
				if (File.Exists(storyFile))
				{
					File.Replace(text2, storyFile, null);
				}
				else
				{
					File.Move(text2, storyFile);
				}
				storyText = text;
				banner.Profile = profile;
				banner.Invalidate();
				debutPanel.Invalidate();
				bioPanel.Invalidate();
				status.Text = "Profile and backstory saved for " + fighter.Name + ".";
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

	private Control ButtonPair(Button a, Button b)
	{
		TableLayoutPanel val = new TableLayoutPanel();
		val.Dock = (DockStyle)5;
		val.ColumnCount = 2;
		val.RowCount = 1;
		val.Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		Padding margin = (b.Margin = new Padding(3, 8, 5, 5));
		a.Margin = margin;
		val2.Controls.Add(a, 0, 0);
		val2.Controls.Add(b, 1, 0);
		return val2;
	}

	private void AnimateCard()
	{
		if (showingCard && this.Visible && tabs.SelectedIndex == 9 && SystemInformation.IsMenuAnimationEnabled && !Environment.GetCommandLineArgs().Contains("--preview"))
		{
			cardMotion.Stop();
			cardMotion.Tick -= AnimateCardFrame;
			cardMotion.Tick += AnimateCardFrame;
			cardPhase = 0f;
			cardStart = Stopwatch.GetTimestamp();
			cardMotion.Start();
		}
	}

	private void AnimateCardFrame(object sender, EventArgs e)
	{
		double num = Math.Min(1.0, (Stopwatch.GetTimestamp() - cardStart) / (Stopwatch.Frequency * 0.38));
		cardPhase = (float)(1.0 - Math.Pow(1.0 - num, 3.0));
		if (num >= 1.0 || tabs.SelectedIndex != 9)
		{
			cardMotion.Stop();
			cardPhase = 1f;
		}
		bioPanel.Invalidate();
		breakdownPanel.Invalidate();
		metricsPanel.Invalidate();
	}

	private string HistoryCell(int col)
	{
		if (cardRow < 0 || cardRow >= fightHistory.Rows.Count)
		{
			return "";
		}
		return Convert.ToString(fightHistory.Rows[cardRow].Cells[col].Value);
	}

	private void ShowFightCard(bool show)
	{
		showingCard = show && viewCardButton.Enabled;
		viewCardButton.Text = (showingCard ? "Fighter profile" : "Fight card");
		if (cardOpponentPhoto != null)
		{
			cardOpponentPhoto.Dispose();
			cardOpponentPhoto = null;
		}
		if (!showingCard)
		{
			cardMotion.Stop();
			cardPhase = 1f;
			metricsPanel.Invalidate();
			breakdownPanel.Invalidate();
		}
		if (showingCard)
		{
			cardOpponent = ((cardRow < 0) ? booking.name : HistoryCell(1));
			if (cardRow < 0)
			{
				cardOpponentPhoto = Art.Read(root, booking.id);
			}
			else if (roster != null)
			{
				Donor donor = roster.Fighters.FirstOrDefault((Donor x) => x.Name == cardOpponent);
				if (donor != null)
				{
					cardOpponentPhoto = DonorPhoto(donor);
				}
			}
			AnimateCard();
		}
		bioPanel.Invalidate();
	}

	private void DrawPoster(Graphics g, int w, int h)
	{
		bool flag = cardRow < 0;
		int num = ((h < 320) ? 86 : 113);
		int num2 = h - num;
		int num3 = w / 2;
		if (num2 < 65)
		{
			return;
		}
		Rectangle r = new Rectangle(0, 0, w, num2);
		Studio.Backdrop(g, r);
		Studio.Fade(g, r, Color.FromArgb(185, 128, 1, 28), Color.FromArgb(180, 9, 22, 49), 0f);
		int num4 = (int)((double)((1f - cardPhase) * w) * 0.05);
		Ink.Slant(g, Color.FromArgb(135, Ink.Black), num3 + 24, 12, num2, 55);
		for (int i = 0; i < 2; i++)
		{
			Bitmap val = ((i == 0) ? facePhoto : cardOpponentPhoto);
			int num5 = i * num3;
			GraphicsState val2 = g.Save();
			g.SetClip(new Rectangle(num5, 32, num3, num2 - 32));
			int num6 = ((val == null || val.Width == 128) ? Math.Min(num3 + 14, num2 - 32) : Math.Min(num3 * 3 / 2, num2 + 18));
			int y = ((val != null && val.Width == 128) ? (num2 - num6) : Math.Max(31, num2 - num6));
			if (val != null)
			{
				g.InterpolationMode = (InterpolationMode)7;
				Ink.Photo(g, val, num5 + (num3 - num6) / 2 + ((i == 0) ? (-num4) : num4), y, num6, 0.91f);
			}
			else
			{
				Studio.Display(g, ((i == 0) ? fighter.Name : (cardOpponent + "?")).Substring(0, 1).ToUpperInvariant(), new Rectangle(num5 + num3 / 3, num2 / 3, num3 / 2, 55), Ink.Dim);
			}
			g.Restore(val2);
		}
		Studio.Fade(g, new Rectangle(0, num2 / 2, w, num2 - num2 / 2), Color.Transparent, Ink.Black, 90f);
		Ink.Fill(g, Ink.Black, 0, 0, w, 33);
		Ink.Fill(g, Studio.Hot, 0, 0, (int)(w * cardPhase), 3);
		Ink.Type(g, flag ? "UP NEXT     /     CONFIRMED MATCHUP" : ("FIGHT NIGHT     /     BOUT " + (fightHistory.Rows.Count - cardRow).ToString("00")), "Segoe UI", 11f, Ink.Light, new Rectangle(13, 4, w - 22, 28), (FontStyle)1, 0);
		Studio.Display(g, "VS", new Rectangle(num3 - 17, num2 - 43, 38, 29), Ink.Gold);
		Ink.Fill(g, Ink.Black, 0, num2, w, num);
		TextFormatFlags align = (TextFormatFlags)32769;
		for (int j = 0; j < 2; j++)
		{
			Ink.Type(g, ((j == 0) ? fighter.Name : cardOpponent).ToUpperInvariant(), "Impact", (w < 400) ? 16 : 19, Color.White, new Rectangle(j * num3 + 3, num2, num3 - 6, 29), 0, align);
		}
		Ink.Fill(g, Ink.Line, 15, num2 + 32, w - 30, 1);
		string text = (flag ? "MATCH BOOKED" : (HistoryCell(0) + "    /    " + HistoryCell(2) + "    /    R" + HistoryCell(3) + "    " + HistoryCell(4)));
		Ink.Type(g, text, "Segoe UI", 14f, (HistoryCell(0) == "LOSS") ? Studio.Hot : Ink.Gold, new Rectangle(6, num2 + 35, w - 12, 28), (FontStyle)1, align);
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		foreach (DataGridViewRow item in fightHistory.Rows)
		{
			DataGridViewRow val3 = item;
			if (val3.Index >= cardRow && !(Convert.ToString(val3.Cells[1].Value) != cardOpponent))
			{
				string text2 = Convert.ToString(val3.Cells[0].Value);
				if (text2 == "WIN")
				{
					num7++;
				}
				else if (text2 == "LOSS")
				{
					num8++;
				}
				else
				{
					num9++;
				}
			}
		}
		string text3 = (flag ? PredictionLine() : "");
		string text4 = ((text3 != "") ? ("YOUR PREDICTION    /    " + text3) : ((fightHistory.Rows.Count == 0) ? "CAREER DEBUT" : ((num7 + num8 + num9 > 0) ? ("HEAD TO HEAD    /    " + num7 + "–" + num8 + "–" + num9) : "Select a fight in history to see its card")));
		Ink.Type(g, text4, "Segoe UI", 12f, Ink.Dim, new Rectangle(4, h - 25, w - 8, 21), 0, align);
	}

	private void PressConference()
	{
		if (careerSeason == null)
		{
			return;
		}
		bool flag = booking != null;
		string text = (flag ? booking.name : ((fightHistory.Rows.Count == 0) ? "" : Convert.ToString(fightHistory.Rows[0].Cells[1].Value)));
		string text2 = ((fightHistory.Rows.Count == 0) ? "" : Convert.ToString(fightHistory.Rows[0].Cells[0].Value));
		string text3 = (flag ? ("What happens when you face " + text + "?") : ((text == "") ? "What should fans expect from your debut?" : ("What did you take away from the " + text + " fight?")));
		string[] array = (flag ? new string[3]
		{
			"I’m calling it now. First round KO against " + text + ".",
			text + " deserves respect. I’ll let the fight do the talking.",
			"I’m picking a submission in round 2. Save this post."
		} : ((text == "") ? new string[3] { "First walkout. I’ve pictured this since I was a kid.", "I know nobody picked me. Keep that same energy.", "Everyone back home, this one’s for you." } : ((text2 == "LOSS") ? new string[3]
		{
			text + " was better tonight. No excuses.",
			"Give me that rematch. I’d sign it right now.",
			"Taking a couple days off. Thanks for sticking with me."
		} : ((text2 == "WIN") ? new string[3]
		{
			"Respect to " + text + ". We both put a lot into that one.",
			"@DanaWhite I’m ready. Who’s next?",
			"I could hear my people over the crowd. That win’s yours too."
		} : new string[3]
		{
			"Run it back with " + text + ".",
			"How did you score it?",
			"Respect to " + text + ". We’ve got unfinished business."
		}))));
		Form val = new Form();
		val.Text = "Press room   /   Simulated interview";
		val.Icon = this.Icon;
		val.StartPosition = (FormStartPosition)4;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.ClientSize = new Size(614, 318);
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form dlg = val;
		try
		{
			Control.ControlCollection controls = dlg.Controls;
			Label val2 = new Label();
			val2.Text = "PRESS ROOM     /     " + fighter.Name.ToUpperInvariant();
			val2.Left = 20;
			val2.Top = 16;
			val2.Width = 580;
			val2.ForeColor = Ink.Gold;
			controls.Add(val2);
			Control.ControlCollection controls2 = dlg.Controls;
			Label val3 = new Label();
			val3.Text = text3;
			val3.Left = 20;
			val3.Top = 44;
			val3.Width = 576;
			val3.Height = 53;
			val3.Font = new Font("Segoe UI", 13f, (FontStyle)1);
			controls2.Add(val3);
			for (int i = 0; i < 3; i++)
			{
				string line = array[i];
				Button val4 = Btn(line, delegate
				{
					dlg.Tag = line;
					dlg.DialogResult = (DialogResult)1;
				});
				val4.Dock = 0;
				val4.SetBounds(18, 102 + i * 54, 578, 45);
				dlg.Controls.Add(val4);
			}
			Control.ControlCollection controls3 = dlg.Controls;
			Label val5 = new Label();
			val5.Text = "Choose a draft to edit in Social feed. Nothing is posted automatically.";
			val5.Left = 20;
			val5.Top = 274;
			val5.Width = 580;
			val5.Height = 40;
			val5.ForeColor = Ink.Dim;
			controls3.Add(val5);
			if ((int)dlg.ShowDialog(this) == 1)
			{
				tabs.SelectedIndex = 10;
				DraftPost((string)dlg.Tag);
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
