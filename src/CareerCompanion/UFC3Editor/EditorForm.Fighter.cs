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

	private void BuildStats()
	{
		TableLayoutPanel val = Tab("Fighter attributes", "Edit offline ratings from 0 to 255. Saving includes pending technique changes.\nClose the game before saving. Live ratings require a supported created fighter.");
		stats.Columns.Add("Stat", "Rating");
		stats.Columns[0].ReadOnly = true;
		stats.Columns[0].FillWeight = 75f;
		stats.Columns.Add("Value", "Edit value");
		stats.EditMode = 0;
		stats.Columns[1].FillWeight = 32f;
		stats.Columns[1].DefaultCellStyle.Font = new Font("Segoe UI", 10f, (FontStyle)1);
		stats.Columns.Add("Scale", "Rating scale   /   255");
		stats.Columns[2].ReadOnly = true;
		stats.CellPainting += new DataGridViewCellPaintingEventHandler(PaintScale);
		stats.CellValueChanged += delegate
		{
			stats.InvalidateColumn(2);
		};
		Track(stats);
		val.Controls.Add(Board(), 0, 1);
		stats.CellValueChanged += delegate (object sender, DataGridViewCellEventArgs e)
		{
			if (!loading && e.RowIndex >= 0 && e.ColumnIndex == 1 && stats.Rows.Count == 22 && values[e.RowIndex].Text != Convert.ToString(stats.Rows[e.RowIndex].Cells[1].Value))
			{
				SyncRatings();
			}
		};
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val3 = val2;
		Control.ControlCollection controls = val3.Controls;
		Label val4 = new Label();
		val4.Text = "Training actions  /  100";
		val4.AutoSize = true;
		val4.Margin = new Padding(0, 12, 8, 0);
		controls.Add(val4);
		actions.Maximum = 100m;
		actions.Width = 72;
		actions.Margin = new Padding(0, 8, 20, 0);
		actions.ValueChanged += delegate
		{
			if (!loading)
			{
				fighterDirty = true;
			}
		};
		val3.Controls.Add(actions);
		Button val5 = Btn("Set ratings to 255", delegate
		{
			if (fighter != null)
			{
				foreach (DataGridViewRow item in stats.Rows)
				{
					DataGridViewRow val7 = item;
					val7.Cells[1].Value = 255;
				}
			}
		});
		val5.Dock = 0;
		val5.Width = 165;
		val3.Controls.Add(val5);
		save = Btn("Save fighter", SaveFighter);
		save.Dock = 0;
		save.Width = 160;
		save.BackColor = Red;
		save.ForeColor = Color.White;
		val3.Controls.Add(save);
		liveRatingsButton = Btn("Live ratings", delegate
		{
			Guard(LiveWindow);
		});
		Button val6 = liveRatingsButton;
		val6.Dock = 0;
		val6.Width = 138;
		val6.BackColor = Ink.Gold;
		val6.ForeColor = Ink.Black;
		val3.Controls.Add(val6);
		val.Controls.Add(val3, 0, 2);
	}

	private void BuildRoster()
	{
		TableLayoutPanel val = Tab("Copy moves", "Choose a fighter. Both buttons send changes to Techniques for review. Save fighter commits them.\\nMerge keeps compatible moves and higher levels. Replacement removes moves missing from the roster list.".Replace("\\n", Environment.NewLine));
		TableLayoutPanel val2 = new TableLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.ColumnCount = 1;
		val2.RowCount = 2;
		TableLayoutPanel val3 = val2;
		val3.RowStyles.Add(new RowStyle((SizeType)1, 40f));
		val3.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		TableLayoutPanel val4 = new TableLayoutPanel();
		val4.Dock = (DockStyle)5;
		val4.ColumnCount = 2;
		TableLayoutPanel val5 = val4;
		val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		donors.Dock = (DockStyle)5;
		donors.DropDownStyle = (ComboBoxStyle)2;
		donors.AutoCompleteSource = (AutoCompleteSource)256;
		donors.AutoCompleteMode = (AutoCompleteMode)3;
		donors.SelectedIndexChanged += delegate
		{
			ShowDonor();
		};
		pickDonor = Btn("Search roster", PickRoster);
		pickDonor.TextAlign = (ContentAlignment)16;
		pickDonor.Padding = new Padding(9, 0, 0, 0);
		val5.Controls.Add(pickDonor, 0, 0);
		rosterInfo.TextAlign = (ContentAlignment)16;
		rosterInfo.Dock = (DockStyle)5;
		val5.Controls.Add(rosterInfo, 1, 0);
		val3.Controls.Add(val5, 0, 0);
		preview.ReadOnly = true;
		preview.CellPainting += new DataGridViewCellPaintingEventHandler(DrawLevel);
		tech.CellPainting += new DataGridViewCellPaintingEventHandler(DrawLevel);
		preview.Columns.Add("Move", "Compatible technique");
		preview.Columns.Add("Level", "Roster level");
		preview.Columns[1].FillWeight = 25f;
		preview.Columns[1].MinimumWidth = 108;
		TableLayoutPanel val6 = new TableLayoutPanel();
		val6.Dock = (DockStyle)5;
		val6.ColumnCount = 2;
		val6.Margin = Padding.Empty;
		TableLayoutPanel val7 = val6;
		val7.ColumnStyles.Add(new ColumnStyle((SizeType)1, 300f));
		val7.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		portrait.Dock = (DockStyle)5;
		portrait.BackColor = Ink.Black;
		portrait.Paint += new PaintEventHandler(PaintPortrait);
		val7.Controls.Add(portrait, 0, 0);
		val7.Controls.Add(preview, 1, 0);
		val3.Controls.Add(val7, 0, 1);
		val.Controls.Add(val3, 0, 1);
		FlowLayoutPanel val8 = new FlowLayoutPanel();
		val8.Dock = (DockStyle)5;
		val8.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val9 = val8;
		Button val10 = Btn("Preview merge", delegate
		{
			Guard(delegate
			{
				Stage(merge: true);
			});
		});
		val10.Dock = 0;
		val10.Width = 190;
		val10.BackColor = Red;
		val10.ForeColor = Color.White;
		val9.Controls.Add(val10);
		Button val11 = Btn("Preview replacement", delegate
		{
			Guard(delegate
			{
				Stage(merge: false);
			});
		});
		val11.Dock = 0;
		val11.Width = 190;
		val9.Controls.Add(val11);
		ToolTip styleTips = new ToolTip { InitialDelay = 350 };
		foreach (var (label, width, action, tip) in new (string, int, Action, string)[3]
		{
			("Copy stance & movement", 230, CopyStyle, "Gives the created fighter this roster fighter's stance and footwork. Saved straight away, with a backup."),
			("Default stance", 150, DefaultStyle, "Puts the created-fighter stance and movement back."),
			("Reset moves", 150, ResetMoves, "Gives back the moves the fighter had before the Companion first changed them.")
		})
		{
			Button button = Btn(label, delegate
			{
				Guard(action);
			});
			button.Dock = 0;
			button.Width = width;
			styleTips.SetToolTip(button, tip);
			val9.Controls.Add(button);
		}
		val.Controls.Add(val9, 0, 2);
	}

	private void PaintPortrait(object sender, PaintEventArgs e)
	{
		if (!(donors.SelectedItem is Donor donor))
		{
			return;
		}
		Graphics graphics = e.Graphics;
		int width = portrait.Width;
		int height = portrait.Height;
		if (width >= 5 && height >= 160)
		{
			graphics.Clear(Ink.Black);
			graphics.SmoothingMode = (SmoothingMode)4;
			Studio.Backdrop(graphics, new Rectangle(0, 0, width, height));
			Ink.Slant(graphics, Color.FromArgb(150, 156, 8, 32), 0, width + 50, height, 230);
			Ink.Slant(graphics, Color.FromArgb(255, 66, 72), width - 8, 3, height, 230);
			int num = Math.Max(width, Math.Min(width * 17 / 10, height + 32));
			object tag = portrait.Tag;
			Image val = (Image)((tag is Image) ? tag : null);
			bool flag = val != null && val.Width == 128;
			if (flag)
			{
				num = Math.Min(width, height - 82);
			}
			graphics.InterpolationMode = (InterpolationMode)7;
			if (val != null)
			{
				Ink.Photo(graphics, val, (width - num) / 2, flag ? (height - 80 - num) : (-num / 24), num, 0.94f);
			}
			else
			{
				Ink.Type(graphics, "NO PHOTO", "Segoe UI", 14f, Ink.Light, new Rectangle(18, height / 2 - 30, width - 36, 30), (FontStyle)1, 0);
			}
			int num2 = (flag ? (height - 136) : Math.Min(height - 148, num * 2 / 3));
			LinearGradientBrush val2 = new LinearGradientBrush(new Rectangle(0, num2 - 1, width, height - num2 - 79), Color.FromArgb(0, Ink.Black), Ink.Black, 90f);
			try
			{
				graphics.FillRectangle(val2, 0, num2, width, height - num2 - 80);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Ink.Fill(graphics, Ink.Black, 0, height - 80, width, 80);
			Ink.Type(graphics, donor.Name.ToUpperInvariant(), "Impact", 26f, Color.White, new Rectangle(15, height - 80, width - 26, 42), 0, 0);
			Ink.Type(graphics, "ROSTER    /    " + donor.Id.ToString("D3"), "Segoe UI", 12f, Ink.Gold, new Rectangle(17, height - 39, width - 25, 26), (FontStyle)1, 0);
		}
	}

	private void ShowDonor()
	{
		Donor donor = donors.SelectedItem as Donor;
		pickDonor.Text = "Search roster";
		preview.Rows.Clear();
		if (portrait.Tag != null)
		{
			((Image)portrait.Tag).Dispose();
		}
		portrait.Tag = ((donor == null) ? null : DonorPhoto(donor));
		portrait.Invalidate();
		if (donor == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in donor.Levels.OrderBy((KeyValuePair<int, int> x) => moves[x.Key].Name))
		{
			preview.Rows.Add(new object[2]
			{
				moves[item.Key].Name + "   #" + item.Key,
				item.Value
			});
		}
		pickDonor.Text = "Search roster    /    " + donor.Name + "     ▾";
		rosterInfo.Text = donor.Levels.Count + " compatible moves     /     " + donor.Levels.Count((KeyValuePair<int, int> x) => x.Value == 3) + " at max level";
	}

	private void Stage(bool merge)
	{
		Donor donor = donors.SelectedItem as Donor;
		Binary.Require(fighter != null && fighter.Career && donor != null, "Select a created career fighter and a roster donor.");
		tech.EndEdit();
		Dictionary<int, int> dictionary = tech.Rows.Cast<DataGridViewRow>().ToDictionary((DataGridViewRow r) => (int)r.Cells[0].Value, (DataGridViewRow r) => Cell(r, 3, 3));
		Dictionary<int, int> dictionary2 = (merge ? roster.Merge(dictionary, donor) : donor.Levels);
		int num = dictionary.Keys.Except(dictionary2.Keys).Count();
		tech.Rows.Clear();
		foreach (KeyValuePair<int, int> item in dictionary2.OrderBy((KeyValuePair<int, int> x) => x.Key))
		{
			int num2 = fighter.Caf[1368 + item.Key];
			tech.Rows.Add(new object[4]
			{
				item.Key,
				moves[item.Key].Name,
				(num2 == 255) ? "New" : num2.ToString(),
				item.Value
			});
		}
		stagedDonor = donor.Name;
		importing = true;
		fighterDirty = true;
		if (camps != null)
		{
			StageCamps(train: false);
		}
		tabs.SelectedIndex = 2;
		status.Text = donor.Name + " staged. " + dictionary2.Count + " techniques in total, " + num + " removed. Save to apply or reload saves to discard.";
	}

	private void StageCamps(bool train)
	{
		Binary.Require(camps != null && fighter != null && fighter.Career, "Load a created career with a supported camp table.");
		tech.EndEdit();
		Dictionary<int, int> dictionary = tech.Rows.Cast<DataGridViewRow>().ToDictionary((DataGridViewRow r) => (int)r.Cells[0].Value, (DataGridViewRow r) => Cell(r, 3, 3));
		pendingCamps = camps.Assign(fighter.Caf, dictionary.Keys);
		int num = (train ? camps.Train(dictionary, pendingCamps) : 0);
		foreach (DataGridViewRow item in tech.Rows)
		{
			DataGridViewRow val = item;
			int key = (int)val.Cells[0].Value;
			val.Cells[3].Value = dictionary[key];
			val.Cells[4].Value = (pendingCamps.ContainsKey(key) ? camps.Names[pendingCamps[key]] : "No camp");
		}
		fighterDirty = true;
		status.Text = pendingCamps.Count + " moves assigned across " + pendingCamps.Values.Distinct().Count() + " camps. " + num + " moves lowered to level 2. Choose Save fighter to apply.";
	}

	private void BuildCamps()
	{
		TableLayoutPanel val = Tab("Camp training", "A camp only trains moves below level 3. When all its moves are at level 3 (MAX LEVEL), the game says to learn a new move there first.\nTo keep training at a camp, use Lower one per camp on Techniques, or Update in-game message to explain it in the game.");
		campGrid.ReadOnly = true;
		campGrid.Columns.Add("Camp", "Training camp");
		campGrid.Columns[0].FillWeight = 160f;
		campGrid.Columns.Add("Owned", "Learned");
		campGrid.Columns.Add("Max", "Level 3");
		campGrid.Columns.Add("Available", "Can upgrade");
		campGrid.Columns.Add("State", "Status");
		campGrid.Columns[4].FillWeight = 130f;
		campBoard.Paint += new PaintEventHandler(DrawCamps);
		val.Controls.Add(campBoard, 0, 1);
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel row = val2;
		Action<string, int, EventHandler> action = delegate(string name, int w, EventHandler handler)
		{
			Button val3 = Btn(name, handler);
			val3.Dock = 0;
			val3.Width = w;
			row.Controls.Add(val3);
		};
		action("Repair camp records", 190, delegate
		{
			Guard(delegate
			{
				StageCamps(train: false);
				RefreshCamps();
			});
		});
		action("Save fighter", 150, delegate(object sender, EventArgs e)
		{
			SaveFighter(sender, e);
			RefreshCamps();
		});
		action("Update in-game message", 235, delegate
		{
			Guard(delegate
			{
				Binary.Require(camps != null, "Load the game folder first.");
				string text = Binary.Target(root, "DAT\\ytx\\EN\\system.ytx");
				byte[] array = Transactions.ReadMaybe(text);
				byte[] value = Camps.Message(array ?? File.ReadAllBytes(Path.Combine(root, "assets", "DAT\\ytx\\EN\\system.ytx")));
				if ((int)MessageBox.Show(this, "No upgrades available. Learned moves at level 3 are already at MAX LEVEL.\n\nUse this message for every English career, including camps with no learned moves? Close UFC Undisputed 3 first.", "Camp message", (MessageBoxButtons)4) == 6 && SharedFiles())
				{
					string text2 = Transactions.Apply(root, new Dictionary<string, byte[]> { { text, array } }, new Dictionary<string, byte[]> { { text, value } });
					status.Text = ((text2 == null) ? "Message already installed." : ("English camp message updated. Backup: " + Path.GetFileName(text2)));
				}
			});
		});
		val.Controls.Add(row, 0, 2);
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedIndex == 5)
			{
				Guard(RefreshCamps);
			}
		};
	}

	private void RefreshCamps()
	{
		campBoard.Invalidate();
		campGrid.Rows.Clear();
		if (camps == null || fighter == null || !fighter.Career)
		{
			return;
		}
		int[] array = new int[6];
		int[] array2 = new int[6];
		int num = 0;
		int num2 = 0;
		foreach (DataGridViewRow item in tech.Rows)
		{
			DataGridViewRow val = item;
			int num3 = (int)val.Cells[0].Value;
			int num4 = fighter.Caf[1880 + num3];
			if (camps.Options[num3].Count == 0)
			{
				num2++;
				continue;
			}
			if (pendingCamps != null && pendingCamps.ContainsKey(num3))
			{
				num4 = pendingCamps[num3];
			}
			if (!camps.Options[num3].Contains(num4))
			{
				num++;
				continue;
			}
			array[num4]++;
			if (Cell(val, 3, 3) == 3)
			{
				array2[num4]++;
			}
		}
		for (int i = 0; i < 6; i++)
		{
			campGrid.Rows.Add(new object[5]
			{
				camps.Names[i],
				array[i],
				array2[i],
				array[i] - array2[i],
				(array[i] == 0) ? "None recorded" : ((array2[i] == array[i]) ? "MAX LEVEL" : "Learned")
			});
		}
		if (num > 0)
		{
			campGrid.Rows.Add(new object[5] { "Missing camp records", num, "—", "—", "Repair needed" });
		}
		if (num2 > 0)
		{
			campGrid.Rows.Add(new object[5] { "Outside camp lists", num2, "—", "—", "Kept" });
		}
	}

	private void BuildTechniques()
	{
		TableLayoutPanel val = Tab("Techniques", "Repair camp records assigns missing camps and keeps levels. Level 3 moves cannot level up.\nOptional training lowers one move to level 2 per camp if needed. Review the target levels before saving.");
		tech.Columns.Add("ID", "ID");
		tech.Columns[0].FillWeight = 12f;
		tech.Columns.Add("Move", "Technique");
		tech.Columns[1].FillWeight = 70f;
		tech.Columns.Add("Current", "Current level");
		tech.Columns[2].FillWeight = 20f;
		DataGridViewComboBoxColumn val2 = new DataGridViewComboBoxColumn();
		val2.FlatStyle = 0;
		val2.Name = "Level";
		val2.HeaderText = "Target level";
		val2.FillWeight = 20f;
		DataGridViewComboBoxColumn val3 = val2;
		val3.Items.AddRange(new object[3] { 1, 2, 3 });
		tech.Columns.Add(val3);
		val3.MinimumWidth = 100;
		tech.Columns.Add("Camp", "Learned at");
		tech.Columns[4].ReadOnly = true;
		tech.Columns[4].FillWeight = 40f;
		for (int i = 0; i < 3; i++)
		{
			tech.Columns[i].ReadOnly = true;
		}
		tech.CurrentCellDirtyStateChanged += delegate
		{
			if (tech.IsCurrentCellDirty)
			{
				tech.CommitEdit((DataGridViewDataErrorContexts)512);
			}
		};
		Track(tech);
		val.Controls.Add(tech, 0, 1);
		FlowLayoutPanel val4 = new FlowLayoutPanel();
		val4.Dock = (DockStyle)5;
		val4.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val5 = val4;
		Button val6 = Btn("Max learned moves", delegate
		{
			foreach (DataGridViewRow item in tech.Rows)
			{
				DataGridViewRow val10 = item;
				val10.Cells[3].Value = 3;
			}
		});
		val6.Dock = 0;
		val6.Width = 175;
		val5.Controls.Add(val6);
		Button val7 = Btn("Repair camp records", delegate
		{
			Guard(delegate
			{
				StageCamps(train: false);
			});
		});
		val7.Dock = 0;
		val7.Width = 174;
		val5.Controls.Add(val7);
		Button val8 = Btn("Lower one per camp", delegate
		{
			Guard(delegate
			{
				StageCamps(train: true);
			});
		});
		val8.Dock = 0;
		val8.Width = 190;
		val5.Controls.Add(val8);
		Button val9 = Btn("Save fighter", SaveFighter);
		val9.Dock = 0;
		val9.Width = 160;
		val5.Controls.Add(val9);
		val.Controls.Add(val5, 0, 2);
	}

	private void BuildBackground()
	{
		TableLayoutPanel val = Tab("Starting stats", "Choose a fighting background by clicking its column. Type starting ratings from 0 to 255.\nThese ratings apply to new careers. The optional stat caps are shared across careers.");
		string[] styles = new string[9] { "Boxing", "Karate", "Muay Thai", "Kickboxing", "Wrestling", "Judo", "Sambo", "Jiu-Jitsu", "MMA" };
		background.Columns.Add("Stat", "Starting rating");
		background.Columns[0].ReadOnly = true;
		background.Columns[0].AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		background.Columns[0].Width = 224;
		background.Columns[0].Frozen = true;
		background.ColumnHeadersDefaultCellStyle.Padding = Padding.Empty;
		background.ColumnHeadersDefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		background.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		background.EditMode = 0;
		for (int i = 1; i <= 9; i++)
		{
			background.Columns.Add("B" + i, styles[i - 1]);
			DataGridViewColumn val2 = background.Columns[i];
			val2.MinimumWidth = TextRenderer.MeasureText(styles[i - 1], background.ColumnHeadersDefaultCellStyle.Font).Width + 14;
			val2.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
			val2.HeaderCell.ToolTipText = styles[i - 1] + "   /   Background " + i;
		}
		background.ColumnHeaderMouseClick += delegate (object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.ColumnIndex > 0 && background.Rows.Count > 0)
			{
				background.CurrentCell = background.Rows[Math.Max(0, background.FirstDisplayedScrollingRowIndex)].Cells[e.ColumnIndex];
			}
		};
		background.CurrentCellChanged += delegate
		{
			int num2 = ((background.CurrentCell == null) ? (-1) : background.CurrentCell.ColumnIndex);
			for (int k = 1; k <= 9; k++)
			{
				background.Columns[k].HeaderCell.Style.BackColor = ((k == num2) ? Red : Ink.Black);
			}
			background.Invalidate();
		};
		Track(background);
		val.Controls.Add(background, 0, 1);
		FlowLayoutPanel val3 = new FlowLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val4 = val3;
		useCap.Text = "Also set stat caps";
		useCap.AutoSize = true;
		useCap.Margin = new Padding(0, 10, 0, 0);
		cap.Minimum = 1m;
		cap.Maximum = 255m;
		cap.Value = 100m;
		cap.Width = 65;
		cap.Margin = new Padding(4, 8, 10, 0);
		useCap.CheckedChanged += delegate
		{
			if (!loading)
			{
				bgDirty = true;
			}
		};
		cap.ValueChanged += delegate
		{
			if (!loading && useCap.Checked)
			{
				bgDirty = true;
			}
		};
		val4.Controls.Add(useCap);
		val4.Controls.Add(cap);
		Button val5 = Btn("Max selected style", delegate
		{
			int num = ((background.CurrentCell == null) ? (-1) : background.CurrentCell.ColumnIndex);
			if (num < 1)
			{
				status.Text = "Select a fighting background first.";
			}
			else
			{
				background.EndEdit();
				foreach (DataGridViewRow item in background.Rows)
				{
					DataGridViewRow val9 = item;
					val9.Cells[num].Value = 255;
				}
				status.Text = styles[num - 1] + " set to 255. Apply new-career settings to save.";
			}
		});
		val5.Dock = 0;
		val5.Width = 150;
		val4.Controls.Add(val5);
		Button val6 = Btn("Max all 9 styles", delegate
		{
			foreach (DataGridViewRow item2 in background.Rows)
			{
				DataGridViewRow val8 = item2;
				for (int j = 1; j <= 9; j++)
				{
					val8.Cells[j].Value = 255;
				}
			}
		});
		val6.Dock = 0;
		val6.Width = 145;
		val4.Controls.Add(val6);
		Button val7 = Btn("Apply new-career settings", SaveBackground);
		val7.Dock = 0;
		val7.Width = 194;
		val7.BackColor = Red;
		val7.ForeColor = Color.White;
		val4.Controls.Add(val7);
		val.Controls.Add(val4, 0, 2);
	}

	private void LoadFighter()
	{
		if (!loading && (fighterDirty || saveRealismButton.Enabled) && fighters.SelectedItem != fighter)
		{
			if ((int)MessageBox.Show(this, "Discard unapplied changes to the current fighter?", "Switch fighter", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
			{
				loading = true;
				fighters.SelectedItem = fighter;
				loading = false;
				return;
			}
			fighterDirty = false;
		}
		bool flag = loading;
		loading = true;
		try
		{
			pendingCamps = null;
			importing = false;
			fighter = fighters.SelectedItem as Fighter;
			Button obj = liveRatingsButton;
			bool enabled = (unlockBodyButton.Enabled = fighter != null && fighter.Record == null && fighter.Career);
			obj.Enabled = enabled;
			stats.Rows.Clear();
			tech.Rows.Clear();
			save.Enabled = fighter != null && !fighter.Pending;
			actions.Enabled = fighter != null && fighter.Career;
			if (fighter == null)
			{
				fighterInfo.Text = "No supported fighter save found";
				return;
			}
			if (fighter.Pending)
			{
				actions.Value = 0m;
				fighterInfo.Text = fighter.Name + " • Setup pending";
				ShowDonor();
				return;
			}
			for (int i = 0; i < 22; i++)
			{
				stats.Rows.Add(new object[2]
				{
					Labels[i],
					fighter.Caf[172 + i]
				});
			}
			actions.Value = Math.Min(100, (int)fighter.Caf[119273]);
			fighterInfo.Text = fighter.Name + (fighter.Career ? " • Career" : " • Created fighter");
			ShowDonor();
			foreach (Move item in moves.Values.OrderBy((Move m) => m.Id))
			{
				int num = fighter.Caf[1368 + item.Id];
				if (num >= 1 && num <= 3)
				{
					tech.Rows.Add(new object[5]
					{
						item.Id,
						item.Name,
						num,
						num,
						(camps == null) ? "Unavailable" : ((fighter.Caf[1880 + item.Id] < 6) ? camps.Names[fighter.Caf[1880 + item.Id]] : ((camps.Options[item.Id].Count == 0) ? "No camp" : "Unassigned"))
					});
				}
			}
		}
		finally
		{
			RefreshLength();
			LoadRealism();
			SyncRatings();
			RefreshHome();
			loading = flag;
			ResetGear();
			if (tabs.SelectedIndex == 5)
			{
				RefreshCamps();
			}
		}
	}

	private int Cell(DataGridViewRow row, int col, int max)
	{
		Binary.Require(int.TryParse(Convert.ToString(row.Cells[col].Value), out var result) && result >= 0 && result <= max, string.Concat("Enter a whole number from 0 to ", max, " for ", row.Cells[0].Value, "."));
		return result;
	}

	private void SaveFighter(object sender, EventArgs e)
	{
		Guard(delegate
		{
			Binary.Require(this.fighter != null, "Load a fighter first.");
			stats.EndEdit();
			tech.EndEdit();
			int[] array = (from DataGridViewRow r in stats.Rows
						   select Cell(r, 1, 255)).ToArray();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (DataGridViewRow item in tech.Rows)
			{
				DataGridViewRow val = item;
				dictionary[(int)val.Cells[0].Value] = Cell(val, 3, 3);
			}
			Dictionary<string, byte[]> dictionary2 = this.fighter.Edit(array, (int)actions.Value, dictionary, moves, importing);
			if (pendingCamps != null)
			{
				camps.Apply(dictionary2[this.fighter.PathName], pendingCamps);
			}
			string text = Transactions.Apply(root, this.fighter.Expected(), this.fighter.Output(dictionary2), checkGame: true, Backups.Changes(this.fighter.Caf, dictionary2[this.fighter.PathName], importing ? stagedDonor : null), this.fighter.Name);
			if (this.fighter.Record != null)
			{
				LoadRoot(root);
				status.Text = ((text == null) ? "No changes." : "Roster career saved with backup.");
			}
			else
			{
				this.fighter.Caf = File.ReadAllBytes(this.fighter.PathName);
				this.fighter.List = File.ReadAllBytes(this.fighter.ListPath);
				Binary.VerifyCaf(this.fighter.Caf);
				Binary.VerifyList(this.fighter.List);
				foreach (Fighter item2 in fighters.Items)
				{
					if (item2.ListPath == fighter.ListPath)
					{
						item2.List = fighter.List;
					}
				}
				LoadFighter();
				fighterDirty = false;
				status.Text = ((text == null) ? "No fighter changes to save." : ("Fighter saved. Backup: " + Path.GetFileName(text)));
			}
		});
	}

	private void SaveBackground(object sender, EventArgs e)
	{
		Guard(delegate
		{
			Binary.Require(bgSource != null, "Load the game folder first.");
			background.EndEdit();
			byte[] array = (byte[])bgSource.Clone();
			for (int i = 0; i < 22; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					Binary.Put32(array, 16 + (i * 9 + j) * 4, Cell(background.Rows[i], j + 1, 255));
				}
			}
			byte[] array2 = (byte[])paramSource.Clone();
			string key = Binary.Target(root, "DAT\\careermode\\career_background.bin");
			string key2 = Binary.Target(root, "DAT\\careermode\\career_param.bin");
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]> { { key, bgExpected } };
			Dictionary<string, byte[]> dictionary2 = new Dictionary<string, byte[]> { { key, array } };
			if (useCap.Checked)
			{
				for (int k = 40; k <= 148; k += 4)
				{
					Binary.Put32(array2, k, (int)cap.Value);
				}
				for (int l = 2340; l <= 2368; l += 4)
				{
					Binary.Put32(array2, l, (int)cap.Value);
				}
				dictionary[key2] = paramExpected;
				dictionary2[key2] = array2;
			}
			if (SharedFiles())
			{
				string text = Transactions.Apply(root, dictionary, dictionary2, checkGame: true, useCap.Checked ? "New career and stat caps" : "New career ratings");
				bgExpected = array;
				bgSource = array;
				if (useCap.Checked)
				{
					paramExpected = array2;
					paramSource = array2;
				}
				bgDirty = false;
				status.Text = ((text == null) ? "No new-career changes to apply." : ("New-career overrides saved. Backup: " + Path.GetFileName(text)));
			}
		});
	}

	private void Restore(object sender, EventArgs e)
	{
		Guard(delegate
		{
			BackupPicker();
		});
	}

	private void SyncRatings()
	{
		syncing = true;
		try
		{
			for (int i = 0; i < 22; i++)
			{
				values[i].Enabled = stats.Rows.Count == 22;
				values[i].Text = (values[i].Enabled ? Convert.ToString(stats.Rows[i].Cells[1].Value) : "");
				values[i].Parent.Invalidate();
			}
		}
		finally
		{
			syncing = false;
		}
		banner.Current = fighter;
		banner.Invalidate();
	}

	private Control Rating(int id)
	{
		TextBox val = new TextBox();
		val.BorderStyle = 0;
		val.BackColor = Ink.Line;
		val.ForeColor = Color.White;
		val.TextAlign = (HorizontalAlignment)2;
		val.MaxLength = 3;
		val.Font = new Font("Segoe UI", (id < 4) ? 16 : 11, (FontStyle)1);
		val.AccessibleName = Labels[id];
		val.TabIndex = id;
		TextBox box = val;
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = (id < 4) ? new Padding(0, 0, (id != 3) ? 10 : 0, 10) : Padding.Empty;
		smoothPanel.BackColor = Ink.Card;
		SmoothPanel host = smoothPanel;
		values[id] = box;
		host.Controls.Add(box);
		host.Resize += delegate
		{
			int width2 = host.Width;
			int height2 = host.Height;
			box.SetBounds((id < 4) ? (width2 - 79) : ((id % 2 == 0) ? 13 : (width2 - 65)), Math.Max(0, (height2 - box.PreferredHeight) / 2), (id < 4) ? 64 : 51, box.PreferredHeight);
		};
		host.Paint += delegate (object s, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width = host.Width;
			int height = host.Height;
			int result;
			bool flag = int.TryParse(box.Text, out result) && result >= 0 && result <= 255;
			int num = ((id < 4) ? 15 : ((id % 2 == 0) ? 79 : 10));
			int num2 = ((id < 4) ? (width - 95) : ((id % 2 == 0) ? (width - 10) : (width - 79)));
			int y = ((id < 4) ? (height / 2 + 10) : (height / 2 - 3));
			if (id < 4)
			{
				Studio.Fade(graphics, host.ClientRectangle, Color.FromArgb(40, 45, 56), Ink.Card, 25f);
				Ink.Fill(graphics, Studio.Hot, 0, 0, 30, 3);
			}
			if (id < 4)
			{
				Ink.Type(graphics, Labels[id].ToUpperInvariant(), "Segoe UI", 12f, Ink.Light, new Rectangle(15, height / 2 - 20, width - 100, 22), (FontStyle)1, 0);
			}
			int num3 = Math.Max(0, num2 - num);
			int num4 = (flag ? (num3 * result / 255) : 0);
			Ink.Fill(graphics, Color.FromArgb(59, 64, 74), num, y, num3, 6);
			Ink.Fill(graphics, (id < 4) ? Ink.Gold : ((id % 2 == 0) ? Studio.Hot : Color.FromArgb(135, 174, 238)), (id >= 4 && id % 2 == 0) ? (num2 - num4) : num, y, num4, 6);
			for (int i = 1; i < 10; i++)
			{
				Ink.Fill(graphics, Ink.Card, num + i * num3 / 10, y, 2, 6);
			}
			Ink.Fill(graphics, (!flag) ? Ink.Red : (box.Focused ? Ink.Gold : Ink.Line), box.Left, box.Bottom, box.Width, 2);
		};
		box.Enter += delegate
		{
			box.SelectAll();
			host.Invalidate();
		};
		box.Leave += delegate
		{
			host.Invalidate();
		};
		box.KeyDown += delegate (object s, KeyEventArgs e)
		{
			if ((int)e.KeyCode == 13)
			{
				this.SelectNextControl(box, true, true, true, true);
				e.SuppressKeyPress = true;
			}
		};
		box.TextChanged += delegate
		{
			host.Invalidate();
			if (!syncing && !loading && stats.Rows.Count == 22)
			{
				stats.Rows[id].Cells[1].Value = box.Text;
				fighterDirty = true;
			}
		};
		return host;
	}

	private static string KeyOf(string text)
	{
		return new string(text.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
	}

	internal static bool Matches(string name, string query)
	{
		string value = KeyOf(query);
		if (!KeyOf(name).Contains(value))
		{
			return KeyOf(new string(name.Where(char.IsUpper).ToArray())).StartsWith(value);
		}
		return true;
	}

	private Bitmap DonorPhoto(Donor donor)
	{
		Bitmap val = Art.Read(root, donor.Id);
		if (val != null || roster == null || donor.Id < 1000)
		{
			return val;
		}
		Donor[] source = roster.Fighters.Where((Donor f) => f.Id < 1000 && f.Name == donor.Name).ToArray();
		foreach (Donor item in source.OrderBy((Donor f) => f.Id))
		{
			val = Art.Read(root, item.Id);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	private void PickRoster(object sender, EventArgs args)
	{
		if (roster == null)
		{
			return;
		}
		KeyEventHandler val = null;
		Form val2 = new Form();
		val2.Text = "UFC Undisputed 3   /   Roster";
		val2.ClientSize = new Size(515, 520);
		val2.StartPosition = (FormStartPosition)4;
		val2.BackColor = Ink.Page;
		val2.ForeColor = Ink.Light;
		val2.Font = this.Font;
		val2.Icon = this.Icon;
		val2.MinimizeBox = false;
		val2.MaximizeBox = false;
		val2.FormBorderStyle = (FormBorderStyle)3;
		Form window = val2;
		try
		{
			TextBox val3 = new TextBox();
			val3.Left = 20;
			val3.Top = 51;
			val3.Width = 475;
			val3.BackColor = Ink.Line;
			val3.ForeColor = Ink.Light;
			val3.BorderStyle = (BorderStyle)1;
			val3.Font = new Font("Segoe UI", 13f);
			TextBox query = val3;
			ListBox val4 = new ListBox();
			val4.Left = 20;
			val4.Top = 94;
			val4.Width = 475;
			val4.Height = 360;
			val4.BackColor = Ink.Card;
			val4.ForeColor = Ink.Light;
			val4.BorderStyle = 0;
			val4.DrawMode = (DrawMode)1;
			val4.ItemHeight = 51;
			ListBox list = val4;
			Dictionary<int, Bitmap> thumbs = new Dictionary<int, Bitmap>();
			(window).Disposed += delegate
			{
				foreach (Bitmap value2 in thumbs.Values)
				{
					if (value2 != null)
					{
						value2.Dispose();
					}
				}
			};
			list.DrawItem += delegate (object s, DrawItemEventArgs e)
			{
				if (e.Index >= 0)
				{
					Donor donor = (Donor)list.Items[e.Index];
					int top = e.Bounds.Top;
					Ink.Fill(e.Graphics, ((e.State & DrawItemState.Selected) != 0) ? Ink.Red : Ink.Card, 0, top, e.Bounds.Width, list.ItemHeight);
					if (!thumbs.TryGetValue(donor.Id, out var value))
					{
						Bitmap val7 = DonorPhoto(donor);
						try
						{
							if (val7 != null)
							{
								value = new Bitmap(90, 90);
								Graphics val8 = Graphics.FromImage(value);
								try
								{
									val8.InterpolationMode = (InterpolationMode)7;
									val8.DrawImage(val7, new Rectangle(0, 0, 90, 90));
								}
								finally
								{
									((IDisposable)val8)?.Dispose();
								}
							}
						}
						finally
						{
							((IDisposable)val7)?.Dispose();
						}
						thumbs[donor.Id] = value;
					}
					if (value != null)
					{
						e.Graphics.DrawImage(value, new Rectangle(5, top + 3, 45, 45));
					}
					Ink.Type(e.Graphics, donor.Name, "Segoe UI", 15f, Color.White, new Rectangle(57, top, e.Bounds.Width - 213, list.ItemHeight), (FontStyle)1, 0);
					Ink.Type(e.Graphics, "#" + donor.Id.ToString("D3") + "     /     " + donor.Levels.Count + " moves", "Segoe UI", 13f, Ink.Light, new Rectangle(e.Bounds.Width - 152, top, 150, list.ItemHeight), 0, 0);
				}
			};
			Button accept = Btn("Preview moves", delegate
			{
				if (list.SelectedItem != null)
				{
					donors.SelectedItem = list.SelectedItem;
					window.Close();
				}
			});
			accept.Dock = 0;
			accept.BackColor = Red;
			accept.SetBounds(335, 467, 160, 36);
			Label val5 = new Label();
			val5.Left = 20;
			val5.Top = 475;
			val5.Width = 300;
			val5.ForeColor = Ink.Dim;
			Label count = val5;
			Action filter = delegate
			{
				list.BeginUpdate();
				list.Items.Clear();
				foreach (Donor item in from Donor x in donors.Items
									   where Matches(x.Name, query.Text)
					select x)
				{
					list.Items.Add(item);
				}
				if (list.Items.Count > 0)
				{
					list.SelectedIndex = 0;
				}
				list.EndUpdate();
				accept.Enabled = list.Items.Count > 0;
				count.Text = ((list.Items.Count == 0) ? "No matching fighters" : (list.Items.Count + " matches"));
			};
			query.TextChanged += delegate
			{
				filter();
			};
			query.KeyDown += delegate (object s, KeyEventArgs e)
			{
				if ((int)e.KeyCode == 40)
				{
					list.Focus();
					e.SuppressKeyPress = true;
				}
			};
			window.AcceptButton = accept;
			window.KeyPreview = true;
			Form obj = window;
			if (val == null)
			{
				val = delegate (object s, KeyEventArgs e)
				{
					if ((int)e.KeyCode == 27)
					{
						window.Close();
					}
				};
			}
			obj.KeyDown += val;
			list.DoubleClick += delegate
			{
				accept.PerformClick();
			};
			Control.ControlCollection controls = window.Controls;
			Control[] array = new Control[5]
			{
				query,
				list,
				accept,
				count,
				default(Control)
			};
			Label val6 = new Label();
			val6.Left = 20;
			val6.Top = 19;
			val6.Width = 470;
			val6.Text = "Search by name or initials, such as GSP";
			val6.ForeColor = Ink.Light;
			array[4] = val6;
			controls.AddRange(array);
			filter();
			window.ShowDialog(this);
		}
		finally
		{
			if (window != null)
			{
				((IDisposable)window).Dispose();
			}
		}
	}

	private void DrawLevel(object sender, DataGridViewCellPaintingEventArgs e)
	{
		bool flag = sender == tech;
		if (e.RowIndex >= 0 && e.ColumnIndex == ((!flag) ? 1 : 3) && int.TryParse(Convert.ToString(e.Value), out var result))
		{
			e.PaintBackground(e.CellBounds, true);
			Graphics graphics = e.Graphics;
			Rectangle cellBounds = e.CellBounds;
			Ink.Type(graphics, result.ToString(), "Segoe UI", 14f, Ink.Light, new Rectangle(cellBounds.Left + 12, cellBounds.Top, 20, cellBounds.Height), (FontStyle)1, 0);
			for (int i = 0; i < 3; i++)
			{
				Ink.Fill(graphics, (i < result) ? ((result == 3) ? Ink.Gold : Ink.Light) : Ink.Line, cellBounds.Left + 31 + i * 12, cellBounds.Top + cellBounds.Height / 2 - 3, 10, 6);
			}
			if (flag)
			{
				Ink.Type(graphics, "▾", "Segoe UI", 15f, Ink.Dim, new Rectangle(cellBounds.Right - 22, cellBounds.Top, 20, cellBounds.Height), 0, 0);
			}
			(e).Handled = true;
		}
	}

	private void DrawCamps(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = campBoard.Width;
		int height = campBoard.Height;
		if (campGrid.Rows.Count < 6)
		{
			Ink.Type(graphics, "Select a career fighter to view camps.", "Segoe UI", 16f, Ink.Dim, new Rectangle(0, 0, width, height), 0, 0);
			return;
		}
		int num = (width - 24) / 3;
		int num2 = (height - 62) / 2;
		for (int i = 0; i < 6; i++)
		{
			int num3 = i % 3 * (num + 12);
			int num4 = i / 3 * (num2 + 12);
			DataGridViewCellCollection cells = campGrid.Rows[i].Cells;
			int num5 = (int)cells[1].Value;
			int num6 = (int)cells[2].Value;
			Color color = ((num5 == 0) ? Ink.Dim : ((num6 == num5) ? Ink.Gold : Ink.Light));
			Ink.Fill(graphics, Ink.Card, num3, num4, num, num2);
			Ink.Fill(graphics, color, num3 + 16, num4 + 17, 16, 3);
			Ink.Type(graphics, Convert.ToString(cells[4].Value).ToUpperInvariant(), "Segoe UI", 12f, color, new Rectangle(num3 + 41, num4 + 5, num - 51, 27), (FontStyle)1, 0);
			Ink.Type(graphics, Convert.ToString(cells[0].Value), "Arial Narrow", (num < 290) ? 20 : 23, Color.White, new Rectangle(num3 + 15, num4 + num2 / 3 - 12, num - 24, 36), (FontStyle)1, 0);
			Ink.Type(graphics, num5 + " learned     /     " + num6 + " at level 3", "Segoe UI", 14f, Ink.Light, new Rectangle(num3 + 16, num4 + num2 - 74, num - 32, 23), 0, 0);
			Ink.Fill(graphics, Ink.Line, num3 + 16, num4 + num2 - 45, num - 32, 5);
			if (num5 > 0)
			{
				Ink.Fill(graphics, color, num3 + 16, num4 + num2 - 45, (num - 32) * num6 / num5, 5);
			}
			Ink.Type(graphics, num5 - num6 + " available to upgrade", "Segoe UI", 13f, Ink.Dim, new Rectangle(num3 + 16, num4 + num2 - 35, num - 32, 26), 0, 0);
		}
		string text = string.Join("      /      ", from r in campGrid.Rows.Cast<DataGridViewRow>().Skip(6)
			select string.Concat(r.Cells[0].Value, "  ", r.Cells[1].Value));
		Ink.Type(graphics, text, "Segoe UI", 14f, Ink.Dim, new Rectangle(0, height - 38, width, 38), 0, 0);
	}
}
