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
		int[] array = new int[4] { 45, 96, 0, 54 };
		foreach (int num in array)
		{
			val4.RowStyles.Add(new RowStyle((SizeType)((num != 0) ? 1 : 2), (num == 0) ? 100 : num));
		}
		val2.Controls.Add(val4);
		Label val5 = new Label();
		val5.Text = "CAREER DASHBOARD";
		val5.ForeColor = Ink.Light;
		val5.Font = new Font("Impact", 17f);
		val5.Dock = (DockStyle)5;
		val5.TextAlign = (ContentAlignment)16;
		Label val6 = val5;
		val4.Controls.Add(val6, 0, 0);
		Panel val7 = new Panel();
		val7.Dock = (DockStyle)5;
		Panel val8 = val7;
		Label val9 = new Label();
		val9.Dock = (DockStyle)5;
		val9.ForeColor = Mint07;
		val9.TextAlign = (ContentAlignment)64;
		val9.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		tracking07 = val9;
		CheckBox val10 = new CheckBox();
		val10.Text = "Auto track";
		val10.Width = 104;
		val10.Dock = (DockStyle)4;
		val10.Checked = true;
		val10.Padding = new Padding(10, 0, 0, 0);
		val10.ForeColor = Ink.Light;
		val10.Font = new Font("Segoe UI", 9f);
		auto07 = val10;
		val8.Controls.Add(tracking07);
		val8.Controls.Add(auto07);
		val4.Controls.Add(val8, 1, 0);
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = new Padding(3, 0, 3, 9);
		metrics07 = smoothPanel;
		metrics07.Paint += new PaintEventHandler(DrawMetrics07);
		val4.Controls.Add(metrics07, 0, 1);
		val4.SetColumnSpan(metrics07, 2);
		SmoothPanel smoothPanel2 = new SmoothPanel();
		smoothPanel2.Dock = (DockStyle)5;
		smoothPanel2.BackColor = Ink.Card;
		smoothPanel2.Margin = new Padding(3, 0, 7, 0);
		bio07 = smoothPanel2;
		bio07.Paint += new PaintEventHandler(DrawBio07);
		val4.Controls.Add(bio07, 0, 2);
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
		controls.Add((historyTitle100 = val12), 0, 0);
		history07.CellMouseClick += delegate (object sender, DataGridViewCellMouseEventArgs e)
		{
			if ((int)e.Button == 2097152 && e.RowIndex >= 0 && season07 != null && ruleFile != null)
			{
				int num3 = season07.n - 1 - e.RowIndex;
				int num4 = 119868 + num3 * 28;
				if (fighter.Caf[num4 + 8] == 1)
				{
					string path = Season.WinFile(ruleFile, fighter.Caf, num4);
					ContextMenuStrip menu = new ContextMenuStrip();
					int[] array4 = new int[6] { 1, 2, 5, 7, 4, 0 };
					foreach (int num5 in array4)
					{
						int choice = num5;
						ToolStripMenuItem val19 = new ToolStripMenuItem((choice == 0) ? ("Use game result (" + Method07(fighter.Caf[num4 + 9]) + ")") : Method07(choice));
						val19.Checked = choice != 0 && Method07(choice) == Method07(season07.methods[num3]);
						val19.Click += delegate
						{
							Guard(delegate
							{
								Directory.CreateDirectory(Path.GetDirectoryName(path));
								string text2 = path + "." + Guid.NewGuid().ToString("N");
								File.WriteAllText(text2, Finish093.Preference(choice).ToString());
								if (File.Exists(path))
								{
									File.Replace(text2, path, null);
								}
								else
								{
									File.Move(text2, path);
								}
								Preview65();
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
		history07.ReadOnly = true;
		history07.RowTemplate.Height = 42;
		history07.ColumnHeadersHeight = 29;
		history07.Font = new Font("Segoe UI", 10f);
		history07.Margin = Padding.Empty;
		history07.SelectionMode = (DataGridViewSelectionMode)1;
		string[] array2 = new string[5] { "Result", "Opponent", "Method", "Rd", "Time" };
		foreach (string text in array2)
		{
			history07.Columns.Add(text, text);
		}
		int[] array3 = new int[5] { 70, 157, 105, 46, 64 };
		for (int k = 0; k < 5; k++)
		{
			history07.Columns[k].FillWeight = array3[k];
			history07.Columns[k].MinimumWidth = k switch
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
		val14.Controls.Add(history07);
		SmoothPanel smoothPanel3 = new SmoothPanel();
		smoothPanel3.Dock = (DockStyle)5;
		smoothPanel3.BackColor = Ink.Page;
		debut100 = smoothPanel3;
		val14.Controls.Add(debut100);
		debut100.BringToFront();
		debut100.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width = debut100.Width;
			int height = debut100.Height;
			if (width < 120 || height < 45 || fighter == null)
			{
				return;
			}
			Studio.Fade(graphics, new Rectangle(0, 0, width, height), Color.FromArgb(32, 37, 48), Ink.Black, 65f);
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
		note07 = val15;
		results.Controls.Add(note07, 0, 3);
		SmoothPanel smoothPanel4 = new SmoothPanel();
		smoothPanel4.Dock = (DockStyle)5;
		smoothPanel4.Margin = Padding.Empty;
		smoothPanel4.BackColor = Ink.Card;
		breakdown07 = smoothPanel4;
		breakdown07.Paint += new PaintEventHandler(DrawWins07);
		results.Controls.Add(breakdown07, 0, 2);
		val4.Controls.Add(results, 1, 2);
		story07 = Btn("Edit backstory", delegate
		{
			Guard(EditStory07);
		});
		review07 = Btn("Review realism", delegate
		{
			tabs.SelectedIndex = 8;
		});
		Button obj = story07;
		Padding margin = (review07.Margin = new Padding(3, 9, 4, 6));
		obj.Margin = margin;
		review07.BackColor = Ink.Red;
		val4.Controls.Add(Pair10(view10 = Btn("Fight card", delegate
		{
			ShowCard10(!card10);
		}), story07), 0, 3);
		val4.Controls.Add(Pair10(press10 = Btn("Press room", delegate
		{
			Guard(Press10);
		}), review07), 1, 3);
		this.Shown += delegate
		{
			Animate10();
		};
		history07.CellClick += delegate (object o, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				row10 = e.RowIndex;
				ShowCard10(show: true);
			}
		};
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedIndex == 9)
			{
				Animate10();
			}
		};
		this.FormClosed += delegate
		{
			if (guest10 != null)
			{
				guest10.Dispose();
			}
			(motion10).Dispose();
		};
		Timer val17 = new Timer();
		val17.Interval = 2200;
		Timer timer = val17;
		timer.Tick += delegate
		{
			Tick07();
		};
		auto07.CheckedChanged += delegate
		{
			watch07 = new SaveWatch();
			Tick07();
		};
		timer.Start();
		this.FormClosed += delegate
		{
			(timer).Dispose();
			if (face07 != null)
			{
				face07.Dispose();
			}
		};
	}

	private void Track07(string text, bool ok)
	{
		tracking07.Text = text;
		tracking07.ForeColor = (ok ? Mint07 : Ink.Gold);
	}

	private void Tick07()
	{
		if (!this.Enabled || loading || !this.Visible || this.IsDisposed)
		{
			return;
		}
		if (this.fighter == null || !this.fighter.Career)
		{
			Track07("Select a career", ok: false);
			return;
		}
		if (!auto07.Checked)
		{
			Track07("Tracking off", ok: false);
			return;
		}
		bool flag = dirty || save65.Enabled || stats.IsCurrentCellInEditMode || tech.IsCurrentCellInEditMode || background.IsCurrentCellInEditMode;
		try
		{
			Fighter fighter = watch07.Poll(this.fighter, flag);
			if (flag)
			{
				Track07("Paused for edits", ok: false);
				return;
			}
			if (fighter != null)
			{
				Season season = new Season(fighter.Caf, switches.Select((CheckBox x) => x.Checked).ToArray(), (int)startAge.Value, applied65);
				bool flag2 = season07 == null || season.key != season07.key;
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
				if (flag2 && season07.n > 0)
				{
					Flash10();
				}
				watchText = (flag2 ? "History updated  " : "Save synced  ") + DateTime.Now.ToString("HH:mm");
				status.Text = (flag2 ? "Fight history changed. Review the latest result in Dashboard. No edits applied." : "Career save refreshed. No edits applied.");
			}
			Track07((watchText.Length > 0) ? watchText : "●   Watching save", ok: true);
		}
		catch (InvalidDataException ex)
		{
			Track07(ex.Message.StartsWith("Fighter changed") ? "Reload saves" : "Waiting for valid save", ok: false);
		}
		catch (IOException)
		{
			Track07("Waiting for save", ok: false);
		}
		catch (UnauthorizedAccessException)
		{
			Track07("Cannot read save", ok: false);
		}
		catch (Exception)
		{
			auto07.Checked = false;
			Track07("Reload saves", ok: false);
		}
	}

	private static string Method07(int m)
	{
		return Finish093.Name(m);
	}

	internal static string Opponent07(byte[] ranking, Roster r, int entry)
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

	private string Default07()
	{
		if (fighter != null && fighter.Record != null)
		{
			return Bio100.Text(fighter.Name);
		}
		if (dan07)
		{
			return "At a Sydney gym, Dan was always the last to leave. His coach called him The Dragon because he saved his fire for the final round. At 27, he’s taking that patience into the middleweight division.";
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
		if (bio07 == null)
		{
			return;
		}
		watch07 = new SaveWatch();
		watchText = "";
		season07 = null;
		booking = null;
		storyFile = null;
		history07.Rows.Clear();
		if (face07 != null)
		{
			face07.Dispose();
		}
		face07 = ((fighter == null) ? null : Portrait.For(fighter, large: true));
		dan07 = fighter != null && fighter.Name.Equals("Dan Leblanc", StringComparison.OrdinalIgnoreCase);
		limit07 = CareerLength.Count(paramSource);
		age07 = (int)startAge.Value;
		storyText = Default07();
		note07.Text = ((fighter != null && fighter.Pending) ? "Finish career setup in-game, save, then choose Reload saves." : "Select a career to track saved fights.");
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
				Season season = (season07 = Current65());
				banner.Record = season;
				banner.Invalidate();
				byte[] ranking = null;
				byte[] extra = Extra07.Read(root, fighter.Caf);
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
				booking = Match09.Read(fighter.Caf, extra, ranking, roster);
				for (int num = season.n - 1; num >= 0; num--)
				{
					int num2 = 119868 + num * 28;
					byte[] caf = fighter.Caf;
					int num3 = Extra07.Resolve(caf, (Binary.U16(caf, num2) == 1000) ? (num2 + 2) : num2, extra);
					int num4 = caf[num2 + 8];
					DataGridViewRow val = history07.Rows[history07.Rows.Add(new object[5]
					{
						num4 switch
						{
							2 => "LOSS", 
							1 => "WIN", 
							_ => "DRAW", 
						},
						Opponent07(ranking, roster, num3),
						Method07(season.methods[num]),
						(caf[num2 + 5] == 0) ? "—" : caf[num2 + 5].ToString(),
						Finish093.Time(caf, num2)
					})];
					if (season.methods[num] != caf[num2 + 9])
					{
						val.Cells[2].Style.ForeColor = Ink.Gold;
						val.Cells[2].ToolTipText = "Edited result. Game recorded " + Method07(caf[num2 + 9]) + ". Right-click to restore.";
					}
					val.Cells[0].Style.ForeColor = num4 switch
					{
						2 => Color.Salmon, 
						1 => Mint07, 
						_ => Ink.Gold, 
					};
					val.Cells[1].ToolTipText = string.Concat(val.Cells[1].Value, "   /   Career entry ", num3);
				}
				history07.ClearSelection();
				note07.Text = ((!switches[0].Checked) ? "Realism off    /    No automatic changes to your fighter." : ((season.changed ? "REVIEW    /    " : "REALISM    /    ") + season.effects.Trim().Replace("\n", "    •    ")));
			}
			catch (InvalidDataException ex5)
			{
				note07.Text = ex5.Message;
			}
		}
		if (booking != null && season07 != null && !switches[0].Checked)
		{
			note07.Text = "Up next    /    " + booking.name + "      •      Realism off";
		}
		story07.Enabled = storyFile != null;
		review07.Enabled = fighter != null && fighter.Career;
		review07.Text = ((season07 != null && season07.changed) ? "Review pending effects" : "Review realism");
		Track07((season07 == null) ? "No career data" : (auto07.Checked ? "●   Watching save" : "Tracking off"), season07 != null && auto07.Checked);
		metrics07.Invalidate();
		bio07.Invalidate();
		breakdown07.Invalidate();
		RefreshSocial();
		row10 = ((booking != null) ? (-1) : 0);
		view10.Enabled = booking != null || history07.Rows.Count > 0;
		press10.Enabled = season07 != null;
		bool flag = fighter != null && season07 != null && season07.n == 0;
		history07.Visible = !flag;
		debut100.Visible = flag;
		historyTitle100.Text = ((fighter != null && season07 != null && season07.n == 0) ? "BEFORE THE DEBUT     /     FIGHTER PROFILE" : "FIGHT HISTORY      /      Right-click a win to edit");
		debut100.Invalidate();
		ShowCard10(view10.Enabled);
	}

	private void DrawWins07(object sender, PaintEventArgs e)
	{
		int width = breakdown07.Width;
		int height = breakdown07.Height;
		if (height < 50 || width < 40 || season07 == null)
		{
			return;
		}
		Graphics graphics = e.Graphics;
		int[] array = new int[4];
		string[] array2 = new string[4] { "KO / TKO", "Submission", "Decision", "Other" };
		Color[] array3 = new Color[4]
		{
			Color.FromArgb(250, 65, 80),
			Mint07,
			Ink.Gold,
			Ink.Dim
		};
		for (int i = 0; i < season07.n; i++)
		{
			int num = 119868 + 28 * i;
			byte[] caf = fighter.Caf;
			if (caf[num + 8] == 1)
			{
				int num2;
				switch (season07.methods[i])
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
		if (season07.n == 0)
		{
			Studio.Fade(graphics, new Rectangle(0, 0, width, height), Ink.Black, Ink.Card, 0f);
			Ink.Type(graphics, "CAMP REPORT     /     STRONGEST ATTRIBUTES", "Segoe UI", 11f, Ink.Gold, new Rectangle(18, 4, width - 28, 23), (FontStyle)1, 0);
			int num3 = Math.Min(4, (height - 26) / 26);
			int num4 = 0;
			{
				foreach (int item in (from v in Enumerable.Range(0, 22)
					orderby season07.ratings[v] descending
					select v).Take(num3))
				{
					int num5 = 26 + num4++ * ((height - 26) / num3);
					int num6 = season07.ratings[item];
					Ink.Type(graphics, Labels[item], "Segoe UI", 13f, Ink.Light, new Rectangle(18, num5, width / 2 - 14, 24), (FontStyle)1, 0);
					Ink.Fill(graphics, Ink.Line, width / 2, num5 + 10, width / 2 - 66, 5);
					Ink.Fill(graphics, Mint07, width / 2, num5 + 10, (int)((width / 2 - 66) * Math.Min(1f, num6 / 100f) * phase10), 5);
					Ink.Type(graphics, num6.ToString(), "Segoe UI", 14f, Ink.Light, new Rectangle(width - 50, num5, 48, 24), (FontStyle)1, 0);
				}
				return;
			}
		}
		int num7 = ((array[3] == 0) ? 3 : 4);
		graphics.SmoothingMode = (SmoothingMode)4;
		int num8 = Math.Min(height - 24, 116);
		int num9 = 22;
		int num10 = (height - num8) / 2;
		Studio.Fade(graphics, new Rectangle(0, 0, width, height), Color.FromArgb(35, 40, 51), Ink.Card, 8f);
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
				float num13 = 360f * array[j] / Math.Max(1, season07.w);
				Pen val2 = new Pen(array3[j], num11);
				try
				{
					graphics.DrawArc(val2, num9, num10, num8, num8, num12, ((num13 == 360f) ? 360f : (num13 - 2f)) * phase10);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				num12 += num13;
			}
		}
		int num14 = ((season07.w != 0) ? ((int)Math.Round(100.0 * (array[0] + array[1]) / season07.w)) : 0);
		Ink.Type(graphics, (season07.w == 0) ? "—" : (num14 + "%"), "Impact", (num8 >= 80) ? 23 : 15, Ink.Light, new Rectangle(num9, num10 - ((num8 >= 80) ? 8 : 0), num8, num8), 0, (TextFormatFlags)1);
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

	private void DrawMetrics07(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = metrics07.Width;
		int height = metrics07.Height;
		Season season = season07;
		string[] array = new string[5]
		{
			(season != null && season.n == 60) ? "LAST 60   /   W–L–D" : "RECORD   /   W–L–D",
			"WIN STREAK",
			switches[1].Checked ? "KO + TKO STREAK" : "KO LOSS STREAK",
			"SIMULATED AGE",
			"SEASON"
		};
		string[] array2 = ((season == null) ? new string[5] { "—", "—", "—", "—", "—" } : new string[5]
		{
			season.w + "–" + season.l + "–" + season.draw,
			season.wins.ToString(),
			season.ko.ToString(),
			(age07 + season.year).ToString(),
			season.year + 1 + " / " + ((limit07 > 0) ? (limit07 / 4).ToString() : "?")
		});
		for (int i = 0; i < 5; i++)
		{
			int num = i * (width + 8) / 5;
			int num2 = (i + 1) * (width + 8) / 5 - num - 8;
			Studio.Fade(graphics, new Rectangle(num, 0, num2, height), Color.FromArgb(36, 41, 52), Ink.Card, 18f);
			string[] array3 = new string[5] { "\ue7c1", "\ue945", "\ue7ba", "\ue77b", "\ue787" };
			if (num2 > 148)
			{
				Ink.Type(graphics, array3[i], "Segoe MDL2 Assets", 27f, Color.FromArgb(73, 81, 99), new Rectangle(num + num2 - 46, 31, 42, 38), 0, 0);
			}
			Ink.Fill(graphics, i switch
			{
				1 => Mint07, 
				0 => Studio.Hot, 
				_ => Ink.Line, 
			}, num, 0, 34, 3);
			Ink.Type(graphics, array[i], "Segoe UI", 11f, Ink.Dim, new Rectangle(num + 12, 7, num2 - 17, 21), (FontStyle)1, 0);
			Ink.Type(graphics, array2[i], "Segoe UI", 30f, (i == 1) ? Mint07 : ((i == 2 && season != null && season.ko > 0) ? Ink.Gold : Ink.Light), new Rectangle(num + 12, 26, num2 - 41, 49), (FontStyle)1, 0);
			if (i == 4 && season != null && limit07 > 0)
			{
				Ink.Fill(graphics, Ink.Line, num, height - 4, num2, 4);
				Ink.Fill(graphics, Ink.Red, num, height - 4, (int)(phase10 * Math.Min(num2, num2 * (season.year + 1) * 4 / limit07)), 4);
			}
		}
	}

	private void DrawBio07(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = bio07.Width;
		int height = bio07.Height;
		if (width < 10 || height < 10)
		{
			return;
		}
		if (card10)
		{
			Poster10(graphics, width, height);
			return;
		}
		int num = Math.Max(95, height - 139);
		GraphicsState val = graphics.Save();
		graphics.SetClip(new Rectangle(0, 0, width, num));
		graphics.SmoothingMode = (SmoothingMode)4;
		Studio.Fade(graphics, new Rectangle(0, 0, width, num), Color.FromArgb(39, 44, 55), Ink.Black, 70f);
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
		if (face07 != null)
		{
			int num3 = ((face07.Width == 128) ? Math.Min(num, width / 2) : Math.Min((int)(num * 1.65), width * 11 / 10));
			graphics.InterpolationMode = (InterpolationMode)7;
			graphics.DrawImage(face07, new Rectangle(width * 73 / 100 - num3 / 2, 2, num3, num3));
		}
		Studio.Fade(graphics, new Rectangle(0, num * 2 / 3, width, num / 3 + 1), Color.Transparent, Color.FromArgb(215, Ink.Black), 90f);
		int num4 = num / 2;
		int x = 18;
		if (dan07)
		{
			Studio.Display(graphics, "THE", new Rectangle(x, num4 - 60, 65, 20), Studio.Hot);
			Studio.Display(graphics, "DRAGON", new Rectangle(x, num4 - 34, width * 44 / 100, 41), Color.White);
		}
		else
		{
			Studio.Display(graphics, "PROFILE", new Rectangle(x, num4 - 34, width * 42 / 100, 32), Ink.Light);
		}
		Ink.Type(graphics, dan07 ? "MIDDLEWEIGHT" : ((fighter == null) ? "NO FIGHTER" : (fighter.Career ? "CAREER" : "CREATED FIGHTER")), "Segoe UI", 12f, Ink.Gold, new Rectangle(x, num4 + 13, width / 2, 20), (FontStyle)1, 0);
		Ink.Type(graphics, dan07 ? "Sydney, Australia" : ((fighter != null && fighter.Record != null) ? "Roster career" : "Undisputed 3"), "Segoe UI", 13f, Ink.Light, new Rectangle(x, num4 + 33, width / 2, 21), 0, 0);
		if (booking != null && num > 211)
		{
			Ink.Fill(graphics, Ink.Black, 0, num - 39, width, 39);
			Ink.Type(graphics, "UP NEXT", "Segoe UI", 11f, Studio.Hot, new Rectangle(x, num - 38, 74, 36), (FontStyle)1, 0);
			Ink.Type(graphics, booking.name, "Segoe UI", 15f, Ink.Light, new Rectangle(94, num - 38, width - 106, 36), (FontStyle)1, 0);
		}
		graphics.Restore(val);
		Ink.Fill(graphics, Studio.Hot, 15, num + 17, 15, 2);
		Ink.Type(graphics, (fighter != null && fighter.Record != null && storyText == Default07()) ? "FIGHTER BIO" : "BACKSTORY", "Segoe UI", 12f, Ink.Light, new Rectangle(38, num + 8, width - 50, 20), (FontStyle)1, 0);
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

	private void EditStory07()
	{
		ShowCard10(show: false);
		Form val = new Form();
		val.Text = fighter.Name + "  /  Backstory";
		val.Size = new Size(560, 350);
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
			field.SetBounds(18, 48, 502, 190);
			Label val3 = new Label();
			val3.Text = "Personal story stored separately from the game save.";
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
			ok.SetBounds(380, 254, 140, 36);
			Button reset = Btn("Use original", delegate
			{
				field.Text = Default07();
			});
			reset.Dock = 0;
			reset.SetBounds(18, 254, 140, 36);
			dlg.Controls.AddRange(new Control[4]
			{
				hint,
				field,
				ok,
				reset
			});
			if (fighter.Record != null)
			{
				string athlete = fighter.Name;
				Button online = Btn("Look up bio", null);
				online.Dock = 0;
				online.SetBounds(168, 254, 128, 36);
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
						Process.Start(Bio100.Source(athlete));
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
							string bio = await Task.Run(() => Bio100.Read(athlete));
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
				string text = field.Text.Trim();
				if (text.Length == 0)
				{
					text = Default07();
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
				debut100.Invalidate();
				bio07.Invalidate();
				status.Text = "Backstory saved for " + fighter.Name + ".";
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

	private Control Pair10(Button a, Button b)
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

	private void Animate10()
	{
		if (card10 && this.Visible && tabs.SelectedIndex == 9 && SystemInformation.IsMenuAnimationEnabled && !Environment.GetCommandLineArgs().Contains("--preview"))
		{
			motion10.Stop();
			motion10.Tick -= Frame10;
			motion10.Tick += Frame10;
			phase10 = 0f;
			start10 = Stopwatch.GetTimestamp();
			motion10.Start();
		}
	}

	private void Frame10(object sender, EventArgs e)
	{
		double num = Math.Min(1.0, (Stopwatch.GetTimestamp() - start10) / (Stopwatch.Frequency * 0.38));
		phase10 = (float)(1.0 - Math.Pow(1.0 - num, 3.0));
		if (num >= 1.0 || tabs.SelectedIndex != 9)
		{
			motion10.Stop();
			phase10 = 1f;
		}
		bio07.Invalidate();
		breakdown07.Invalidate();
		metrics07.Invalidate();
	}

	private string Cell10(int col)
	{
		if (row10 < 0 || row10 >= history07.Rows.Count)
		{
			return "";
		}
		return Convert.ToString(history07.Rows[row10].Cells[col].Value);
	}

	private void ShowCard10(bool show)
	{
		card10 = show && view10.Enabled;
		view10.Text = (card10 ? "Fighter profile" : "Fight card");
		if (guest10 != null)
		{
			guest10.Dispose();
			guest10 = null;
		}
		if (!card10)
		{
			motion10.Stop();
			phase10 = 1f;
			metrics07.Invalidate();
			breakdown07.Invalidate();
		}
		if (card10)
		{
			opponent10 = ((row10 < 0) ? booking.name : Cell10(1));
			if (row10 < 0)
			{
				guest10 = Art.Read(root, booking.id);
			}
			else if (roster != null)
			{
				Donor donor = roster.Fighters.FirstOrDefault((Donor x) => x.Name == opponent10);
				if (donor != null)
				{
					guest10 = DonorPhoto(donor);
				}
			}
			Animate10();
		}
		bio07.Invalidate();
	}

	private void Poster10(Graphics g, int w, int h)
	{
		bool flag = row10 < 0;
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
		int num4 = (int)((double)((1f - phase10) * w) * 0.05);
		Ink.Slant(g, Color.FromArgb(135, Ink.Black), num3 + 24, 12, num2, 55);
		for (int i = 0; i < 2; i++)
		{
			Bitmap val = ((i == 0) ? face07 : guest10);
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
				Studio.Display(g, ((i == 0) ? fighter.Name : (opponent10 + "?")).Substring(0, 1).ToUpperInvariant(), new Rectangle(num5 + num3 / 3, num2 / 3, num3 / 2, 55), Ink.Dim);
			}
			g.Restore(val2);
		}
		Studio.Fade(g, new Rectangle(0, num2 / 2, w, num2 - num2 / 2), Color.Transparent, Ink.Black, 90f);
		Ink.Fill(g, Ink.Black, 0, 0, w, 33);
		Ink.Fill(g, Studio.Hot, 0, 0, (int)(w * phase10), 3);
		Ink.Type(g, flag ? "UP NEXT     /     CONFIRMED MATCHUP" : ("FIGHT NIGHT     /     BOUT " + (history07.Rows.Count - row10).ToString("00")), "Segoe UI", 11f, Ink.Light, new Rectangle(13, 4, w - 22, 28), (FontStyle)1, 0);
		Studio.Display(g, "VS", new Rectangle(num3 - 17, num2 - 43, 38, 29), Ink.Gold);
		Ink.Fill(g, Ink.Black, 0, num2, w, num);
		TextFormatFlags align = (TextFormatFlags)32769;
		for (int j = 0; j < 2; j++)
		{
			Ink.Type(g, ((j == 0) ? fighter.Name : opponent10).ToUpperInvariant(), "Impact", (w < 400) ? 16 : 19, Color.White, new Rectangle(j * num3 + 3, num2, num3 - 6, 29), 0, align);
		}
		Ink.Fill(g, Ink.Line, 15, num2 + 32, w - 30, 1);
		string text = (flag ? "MATCH BOOKED" : (Cell10(0) + "    /    " + Cell10(2) + "    /    R" + Cell10(3) + "    " + Cell10(4)));
		Ink.Type(g, text, "Segoe UI", 14f, (Cell10(0) == "LOSS") ? Studio.Hot : Ink.Gold, new Rectangle(6, num2 + 35, w - 12, 28), (FontStyle)1, align);
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		foreach (DataGridViewRow item in history07.Rows)
		{
			DataGridViewRow val3 = item;
			if (val3.Index >= row10 && !(Convert.ToString(val3.Cells[1].Value) != opponent10))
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
		string text3 = (flag ? Pick100() : "");
		string text4 = ((text3 != "") ? ("YOUR PREDICTION    /    " + text3) : ((history07.Rows.Count == 0) ? "CAREER DEBUT" : ((num7 + num8 + num9 > ((!flag) ? 1 : 0)) ? ("HEAD TO HEAD    /    " + num7 + "–" + num8 + "–" + num9) : "Select a fight in history to see its card")));
		Ink.Type(g, text4, "Segoe UI", 12f, Ink.Dim, new Rectangle(4, h - 25, w - 8, 21), 0, align);
	}

	private void Press10()
	{
		if (season07 == null)
		{
			return;
		}
		bool flag = booking != null;
		string text = (flag ? booking.name : ((history07.Rows.Count == 0) ? "" : Convert.ToString(history07.Rows[0].Cells[1].Value)));
		string text2 = ((history07.Rows.Count == 0) ? "" : Convert.ToString(history07.Rows[0].Cells[0].Value));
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
				Draft08((string)dlg.Tag);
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
