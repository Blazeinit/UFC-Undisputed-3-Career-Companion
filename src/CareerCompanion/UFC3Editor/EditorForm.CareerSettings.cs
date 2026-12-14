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

	private void BuildShop()
	{
		TableLayoutPanel val = Tab("CRED shop", "Make all 12 training and skill upgrades free for every career. Your CRED balance stays the same.\nClose the game first. Buy upgrades in order after restarting. Other purchase conditions still apply.");
		shopGrid.ReadOnly = true;
		shopGrid.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex > 0 && Convert.ToString(e.Value) == "0")
			{
				e.Value = "FREE";
				e.CellStyle.ForeColor = Ink.Gold;
				e.FormattingApplied = true;
			}
		};
		shopGrid.Columns.Add("Upgrade", "Upgrade");
		shopGrid.Columns.Add("Cost", "Current CRED cost");
		shopGrid.Columns.Add("Target", "After applying");
		val.Controls.Add(shopGrid, 0, 1);
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val3 = val2;
		freeShop = Btn("Free training programs", delegate
		{
			Guard(ApplyShop);
		});
		freeShop.Width = 235;
		freeShop.Dock = 0;
		freeShop.BackColor = Red;
		freeShop.ForeColor = Color.White;
		freeShop.Enabled = false;
		val3.Controls.Add(freeShop);
		Control.ControlCollection controls = val3.Controls;
		Label val4 = new Label();
		val4.Text = "Applies immediately. Use Restore backup to undo the price change.";
		val4.AutoSize = true;
		val4.Margin = new Padding(10, 11, 0, 0);
		controls.Add(val4);
		val.Controls.Add(val3, 0, 2);
	}

	private void ReadShop()
	{
		shopGrid.Rows.Clear();
		freeShop.Enabled = false;
		shopRoot = null;
		try
		{
			shopOverride = Transactions.ReadMaybe(Binary.Target(root, "DAT\\shop\\CredShop.pac"));
			shopOriginal = shopOverride ?? File.ReadAllBytes(Path.Combine(root, "assets", "DAT\\shop\\CredShop.pac"));
			int[] array = Shop.Prices(shopOriginal);
			string[] array2 = new string[5] { "Strength", "Speed", "Cardio", "Footwork", "Skills" };
			for (int i = 0; i < 12; i++)
			{
				shopGrid.Rows.Add(new object[3]
				{
					array2[Math.Min(i / 2, 4)] + ((i < 8) ? (" training  /  Level " + (2 + i % 2)) : ("  /  Upgrade " + (i - 7))),
					Binary.U32(shopOriginal, array[i]).ToString("N0"),
					"0"
				});
			}
			shopRoot = root;
			freeShop.Enabled = array.Any((int o) => Binary.U32(shopOriginal, o) != 0);
			freeShop.BackColor = (freeShop.Enabled ? Red : Ink.Gold);
			freeShop.Text = (freeShop.Enabled ? "Free training programs" : "Already free");
		}
		catch (Exception ex)
		{
			shopGrid.Rows.Add(new object[3] { "Shop unavailable", ex.Message, "" });
		}
	}

	private bool SharedFiles()
	{
		if (Binary.Reborn(root))
		{
			return (int)MessageBox.Show(this, "Reborn loads this file directly from its shared DAT folder. This affects all fighters. The updater may replace edits. Restore the backup before online play. Continue with a backup?", "Reborn offline edit", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6;
		}
		return true;
	}

	private void ApplyShop()
	{
		Binary.Require(root == shopRoot && rootBox.Text == root, "Load the selected game folder first.");
		string key = Binary.Target(root, "DAT\\shop\\CredShop.pac");
		if (SharedFiles())
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]> { { key, shopOverride } }, new Dictionary<string, byte[]> { 
			{
				key,
				Shop.Free(shopOriginal)
			} });
			ReadShop();
			status.Text = "Free upgrades applied. Restart UFC Undisputed 3 and open the shop. Backup folder " + Path.GetFileName(path);
		}
	}

	private void BuildLength()
	{
		TableLayoutPanel val = Tab("Career length", "Change the retirement schedule for all active and new careers. The game schedules four fights per year.\nClose the game before applying. Extending the schedule cannot reopen a retired save.");
		TableLayoutPanel val2 = new TableLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.ColumnCount = 4;
		val2.RowCount = 5;
		val2.BackColor = Ink.Page;
		TableLayoutPanel val3 = val2;
		for (int i = 0; i < 4; i++)
		{
			val3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 25f));
		}
		val3.RowStyles.Add(new RowStyle((SizeType)1, 48f));
		for (int j = 0; j < 3; j++)
		{
			val3.RowStyles.Add(new RowStyle((SizeType)2, 33.333332f));
		}
		val3.RowStyles.Add(new RowStyle((SizeType)1, 67f));
		lengthInfo.Font = new Font("Segoe UI", 12f, (FontStyle)1);
		lengthInfo.Dock = (DockStyle)5;
		lengthInfo.TextAlign = (ContentAlignment)16;
		lengthInfo.ForeColor = Ink.Gold;
		val3.Controls.Add(lengthInfo, 0, 0);
		val3.SetColumnSpan(lengthInfo, 4);
		for (int k = 0; k < lengths.Length; k++)
		{
			int num = CareerLength.Presets[k];
			RadioButton val4 = new RadioButton();
			val4.Appearance = System.Windows.Forms.Appearance.Button;
			val4.Dock = (DockStyle)5;
			val4.FlatStyle = 0;
			val4.TextAlign = (ContentAlignment)32;
			val4.BackColor = Ink.Card;
			val4.ForeColor = Color.White;
			val4.Cursor = Cursors.Hand;
			val4.Text = num + " FIGHTS\n" + num / 4 + " years" + ((k == 0) ? "   /   Original" : "");
			val4.Font = new Font("Arial Narrow", 14f, (FontStyle)1);
			val4.Margin = new Padding(3, 4, 6, 4);
			RadioButton item = val4;
			item.FlatAppearance.BorderSize = 0;
			item.FlatAppearance.CheckedBackColor = Red;
			item.FlatAppearance.MouseOverBackColor = Ink.Line;
			item.CheckedChanged += delegate
			{
				if (item.Checked)
				{
					PreviewLength();
				}
			};
			lengths[k] = item;
			val3.Controls.Add(item, k % 4, 1 + k / 4);
		}
		lengthNote.Dock = (DockStyle)5;
		lengthNote.TextAlign = (ContentAlignment)16;
		lengthNote.ForeColor = Ink.Dim;
		val3.Controls.Add(lengthNote, 0, 4);
		val3.SetColumnSpan(lengthNote, 4);
		val.Controls.Add(val3, 0, 1);
		startAge.ValueChanged += delegate
		{
			PreviewLength();
		};
		FlowLayoutPanel val5 = new FlowLayoutPanel();
		val5.Dock = (DockStyle)5;
		val5.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val6 = val5;
		Button val7 = Btn("Apply career length", delegate
		{
			Guard(SaveLength);
		});
		val7.Dock = 0;
		val7.BackColor = Red;
		val7.Width = 200;
		val6.Controls.Add(val7);
		val.Controls.Add(val6, 0, 2);
	}

	/// <summary>True when the installed Recomp has its own career-length setting.</summary>
	private bool RecompCareerLength()
	{
		return root != null && !Binary.Reborn(root) && RecompConfig.Supports(root, RecompConfig.CareerFightsKey);
	}

	/// <summary>
	/// Career length the game will actually use: the Recomp's own setting when it has one and it is
	/// not stock, otherwise the schedule in career_param.bin.
	/// </summary>
	private int EffectiveCareerFights()
	{
		int fromFile = CareerLength.Count(paramSource);
		if (fromFile > 0 && RecompCareerLength())
		{
			int fromRecomp = RecompConfig.CareerFights(RecompConfig.ReadLines(root));
			if (fromRecomp != 48)
			{
				return fromRecomp;
			}
		}
		return fromFile;
	}

	private void PreviewLength()
	{
		int num = Array.FindIndex(lengths, (RadioButton x) => x != null && x.Checked);
		if (num < 0)
		{
			lengthNote.Text = "";
			return;
		}
		int num2 = CareerLength.Presets[num];
		string how;
		if (RecompCareerLength())
		{
			how = (Array.IndexOf(RecompConfig.RecompLengths, num2) >= 0) ? "Uses the Recomp's own career-length setting, with year awards and an automatic career backup." : ((num2 > RecompConfig.StockAwardFights) ? "Not a Recomp setting: year awards after year 20 won't be recorded. 96, 144 or 192 avoid this." : "Edits the shared schedule file. The Recomp's own setting stays at 48.");
		}
		else
		{
			how = (num2 > RecompConfig.StockAwardFights) ? "This Recomp has no extended-career support. Seasons past year 20 are experimental. Update the Recomp for 96, 144 or 192." : "Keep the extension installed for any career that has passed the original limit.";
		}
		if (Binary.Reborn(root))
			how = "Shared Reborn schedule. Close Xenia and MONS before applying." + (num2 > 80 ? " Seasons beyond year 20 are experimental." : "");
		lengthNote.Text = "Final season   /   Fights " + (num2 - 3) + "–" + num2 + ((fighter != null && fighter.Career) ? ("     •     Simulated age " + (startAge.Value + num2 / 4 - 1m)) : "") + "\n" + how;
	}

	private void RefreshLength()
	{
		int num = EffectiveCareerFights();
		bool viaRecomp = num > 0 && num != CareerLength.Count(paramSource);
		lengthInfo.Text = ((num == 0) ? "Unsupported schedule" : ("Current limit   /   " + num + " fights" + (viaRecomp ? " (Recomp setting)" : "") + ((fighter != null && fighter.Career) ? ("        " + fighter.Name + "   /   Year " + (fighter.Caf[119277] + 1)) : "")));
		bool recomp = RecompCareerLength();
		for (int i = 0; i < lengths.Length; i++)
		{
			int fights = CareerLength.Presets[i];
			lengths[i].Enabled = num > 0;
			lengths[i].Checked = num == fights;
			lengths[i].Text = fights + " FIGHTS\n" + fights / 4 + " years" + ((i == 0) ? "   /   Original" : ((recomp && Array.IndexOf(RecompConfig.RecompLengths, fights) >= 0) ? "   /   Recomp" : ""));
		}
		PreviewLength();
	}

	private void SaveLength()
	{
		int num = Array.FindIndex(lengths, (RadioButton x) => x.Checked);
		Binary.Require(num >= 0, "Load a supported career schedule first.");
		Transactions.GameClosed();
		int num2 = CareerLength.Presets[num];
		bool recomp = RecompCareerLength();
		bool viaRecomp = recomp && Array.IndexOf(RecompConfig.RecompLengths, num2) >= 0;
		// Through the Recomp setting, the schedule file stays stock (48) so the setting applies;
		// otherwise the file carries the length and the Recomp setting goes back to stock.
		int fileFights = viaRecomp ? 48 : num2;
		byte[] array = (CareerLength.Count(paramSource) == fileFights) ? paramSource : CareerLength.Change(paramSource, fileFights);
		string tomlKey = RecompConfig.TomlPath(root);
		byte[] tomlBefore = Transactions.ReadMaybe(tomlKey);
		byte[] tomlAfter = tomlBefore;
		if (recomp)
		{
			string[] lines = RecompConfig.ReadLines(root);
			int want = viaRecomp ? num2 : 48;
			if (RecompConfig.CareerFights(lines) != want)
			{
				tomlAfter = RecompConfig.Encode(RecompConfig.Set(lines, RecompConfig.CareerFightsKey, want.ToString()));
			}
		}
		if (Binary.Same(array, paramSource) && Binary.Same(tomlAfter, tomlBefore))
		{
			status.Text = "Already set to " + num2 + " fights.";
			return;
		}
		CareerLength.CheckSaves(root, num2);
		string warning = "";
		if (num2 > RecompConfig.StockAwardFights && !viaRecomp)
		{
			warning = recomp ? "\n\nThis length isn't a Recomp setting, so year awards after year 20 won't be recorded. Choose 96, 144 or 192 to avoid this." : "\n\nThis edition has no extended award tracking. Seasons past year 20 are experimental.";
		}
		if ((int)MessageBox.Show(this, "Set the shared schedule to " + num2 + " fights? This affects all careers. Backups will be made before applying." + warning, "Career length", (MessageBoxButtons)4) != 6)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Fighter item in fighters.Items)
		{
			if (item.Career)
			{
				Fighter fighter2 = item.Reopen();
				Binary.Require(fighter2.Caf[119277] < num2 / 4, "This schedule is too short for " + fighter2.Name + ".");
				if (item.Record == null || hashSet.Add(item.ListPath))
				{
					Appearance.Snapshot(root, fighter2, "Career length to " + num2);
				}
			}
		}
		string key = Binary.Target(root, "DAT\\careermode\\career_param.bin");
		byte[] paramNext = Binary.Same(array, paramSource) ? paramExpected : array;
		if (SharedFiles())
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]>
			{
				{ key, paramExpected },
				{ tomlKey, tomlBefore }
			}, new Dictionary<string, byte[]>
			{
				{ key, paramNext },
				{ tomlKey, tomlAfter }
			}, checkGame: true, "Career length to " + num2);
			Binary.Require(CareerLength.Count(File.ReadAllBytes(Binary.Asset(root, CareerLength.Asset))) == fileFights, "Schedule verification failed. Reload and check your backup.");
			paramExpected = paramNext;
			paramSource = array;
			RefreshLength();
			RefreshHome();
			status.Text = "Career length set to " + num2 + " fights" + (viaRecomp ? " with the Recomp setting" : "") + ". Restart the game. Backup: " + Path.GetFileName(path);
		}
	}

	private string RuleText()
	{
		return string.Concat(string.Concat(switches.Select((CheckBox x) => (!x.Checked) ? "0" : "1")), " ", startAge.Value);
	}

	private void BuildRealism()
	{
		TableLayoutPanel val = Tab("Career realism", "Optional rules for the selected career. The dashboard tracks new saves while the editor is open.\nReview the latest result and apply changes with the game closed. Each edit creates a backup.");
		TableLayoutPanel val2 = new TableLayoutPanel();
		val2.Dock = (DockStyle)5;
		val2.ColumnCount = 2;
		val2.RowCount = 1;
		TableLayoutPanel val3 = val2;
		val3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 49f));
		val3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 51f));
		val.Controls.Add(val3, 0, 1);
		FlowLayoutPanel val4 = new FlowLayoutPanel();
		val4.Dock = (DockStyle)5;
		val4.FlowDirection = (FlowDirection)1;
		val4.WrapContents = false;
		val4.AutoScroll = true;
		val4.Padding = new Padding(14, 10, 0, 0);
		val4.BackColor = Ink.Card;
		FlowLayoutPanel val5 = val4;
		val3.Controls.Add(val5, 0, 0);
		string[] array = new string[7] { "Enable realism for this fighter", "Count TKO losses too", "2+ KO losses   /   −2 speed and cardio per loss", "3+ KO losses   /   limit training to 1 action", "4 losses   /   warn me     •     5   /   advise retirement", "Age 35+   /   −1 speed and footwork per year", "Every 3 straight wins   /   +1 training action" };
		for (int i = 0; i < 7; i++)
		{
			CheckBox[] array2 = switches;
			int num = i;
			CheckBox val6 = new CheckBox();
			val6.Text = array[i];
			val6.AutoSize = true;
			val6.ForeColor = ((i == 0) ? Ink.Gold : Ink.Light);
			val6.Font = new Font("Segoe UI", (i == 0) ? 11f : 9.5f, ((i == 0) ? FontStyle.Bold : FontStyle.Regular));
			val6.Margin = new Padding(3, 6, 0, 6);
			CheckBox val7 = (array2[num] = val6);
			val5.Controls.Add(val7);
			val7.CheckedChanged += delegate
			{
				PreviewRealism();
			};
		}
		FlowLayoutPanel val8 = new FlowLayoutPanel();
		val8.AutoSize = true;
		FlowLayoutPanel val9 = val8;
		Control.ControlCollection controls = val9.Controls;
		Label val10 = new Label();
		val10.AutoSize = true;
		val10.Text = "Starting age (simulated)";
		val10.ForeColor = Ink.Dim;
		val10.Margin = new Padding(0, 4, 12, 0);
		controls.Add(val10);
		val9.Controls.Add(startAge);
		val5.Controls.Add(val9);
		startAge.ValueChanged += delegate
		{
			PreviewRealism();
		};
		TableLayoutPanel val11 = new TableLayoutPanel();
		val11.Dock = (DockStyle)5;
		val11.RowCount = 3;
		val11.ColumnCount = 1;
		val11.Padding = new Padding(16, 12, 12, 4);
		val11.BackColor = Ink.Card;
		TableLayoutPanel val12 = val11;
		val3.Controls.Add(val12, 1, 0);
		val12.RowStyles.Add(new RowStyle((SizeType)1, 46f));
		val12.RowStyles.Add(new RowStyle((SizeType)1, 95f));
		val12.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		Label val13 = new Label();
		val13.Dock = (DockStyle)5;
		val13.Font = new Font("Segoe UI", 14f, (FontStyle)1);
		val13.ForeColor = Ink.Light;
		realismRecord = val13;
		Label val14 = new Label();
		val14.Dock = (DockStyle)5;
		val14.ForeColor = Ink.Dim;
		realismSummary = val14;
		Label val15 = new Label();
		val15.Dock = (DockStyle)5;
		val15.ForeColor = Ink.Gold;
		realismPreview = val15;
		val12.Controls.Add(realismRecord, 0, 0);
		val12.Controls.Add(realismSummary, 0, 1);
		val12.Controls.Add(realismPreview, 0, 2);
		FlowLayoutPanel val16 = new FlowLayoutPanel();
		val16.Dock = (DockStyle)5;
		val16.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val17 = val16;
		saveRealismButton = Btn("Save rules", delegate
		{
			Guard(SaveRealism);
		});
		applyRealismButton = Btn("Apply effects", delegate
		{
			Guard(ApplyRealism);
		});
		Button[] array3 = new Button[2] { saveRealismButton, applyRealismButton };
		foreach (Button val18 in array3)
		{
			val18.Dock = 0;
			val18.Width = 165;
			val18.Paint += delegate (object sender, PaintEventArgs e)
			{
				Button val19 = (Button)sender;
				if (!val19.Enabled)
				{
					e.Graphics.Clear(Ink.Card);
					TextRenderer.DrawText(e.Graphics, val19.Text, val19.Font, val19.ClientRectangle, Ink.Dim, (TextFormatFlags)5);
				}
			};
			val17.Controls.Add(val18);
		}
		applyRealismButton.BackColor = Red;
		val.Controls.Add(val17, 0, 2);
	}

	private void LoadRealism()
	{
		if (saveRealismButton == null)
		{
			return;
		}
		readingRealism = true;
		ruleFile = null;
		appliedRealism.Clear();
		storedRealism = "0011110 23";
		try
		{
			if (fighter != null && fighter.Career)
			{
				string text = Binary.Identity(root, fighter);
				string path = Path.Combine(root, "UFC3-Editor-Settings", text + ".txt");
				if (File.Exists(path))
				{
					string[] array = File.ReadAllLines(path);
					Binary.Require(array.Length > 0 && Regex.IsMatch(array[0], "^[01]{7} (1[89]|[23]\\d|4[0-5])$"), "Invalid realism settings.");
					storedRealism = array[0];
					appliedRealism.UnionWith(array.Skip(1));
				}
				ruleFile = path;
			}
			for (int i = 0; i < 7; i++)
			{
				switches[i].Checked = storedRealism[i] == '1';
			}
			startAge.Value = int.Parse(storedRealism.Substring(8));
		}
		catch (Exception ex)
		{
			status.Text = ex.Message;
		}
		finally
		{
			readingRealism = false;
			PreviewRealism();
		}
	}

	private Season CurrentSeason()
	{
		return new Season(fighter.Caf, switches.Select((CheckBox x) => x.Checked).ToArray(), (int)startAge.Value, appliedRealism, ruleFile);
	}

	private void PreviewRealism()
	{
		if (readingRealism || applyRealismButton == null)
		{
			return;
		}
		bool flag = ruleFile != null;
		for (int i = 0; i < 7; i++)
		{
			switches[i].Enabled = flag;
		}
		startAge.Enabled = flag;
		applyRealismButton.Enabled = false;
		saveRealismButton.Enabled = flag && RuleText() != storedRealism;
		realismRecord.Text = "Select a career save";
		Label obj = realismSummary;
		string text2 = (realismPreview.Text = "");
		obj.Text = text2;
		if (!flag)
		{
			return;
		}
		try
		{
			Season season = CurrentSeason();
			realismRecord.Text = season.w + " – " + season.l + " – " + season.draw + "    /    " + ((season.n == 60) ? "Last 60 fights" : "Saved fights");
			realismSummary.Text = "Year " + (season.year + 1) + "     •     Modeled age " + (startAge.Value + season.year) + "\n" + season.ko + " consecutive " + (switches[1].Checked ? "KO / TKO" : "KO") + " losses     •     " + season.wins + " straight wins\n\n" + season.recent;
			realismPreview.Text = (saveRealismButton.Enabled ? "UNSAVED RULES" : "LATEST RESULT") + "\n\n" + season.effects;
			applyRealismButton.Enabled = season.changed && !saveRealismButton.Enabled;
		}
		catch (Exception ex)
		{
			realismPreview.Text = ex.Message;
		}
	}

	private void WriteRealismRules(IEnumerable<string> entries)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(ruleFile));
		string text = ruleFile + "." + Guid.NewGuid().ToString("N");
		File.WriteAllLines(text, new string[1] { RuleText() }.Concat(entries));
		if (File.Exists(ruleFile))
		{
			File.Replace(text, ruleFile, null);
		}
		else
		{
			File.Move(text, ruleFile);
		}
	}

	private void SaveRealism()
	{
		WriteRealismRules(appliedRealism);
		storedRealism = RuleText();
		PreviewRealism();
		RefreshHome();
		status.Text = "Rules saved for " + fighter.Name + ". No fighter data changed.";
	}

	private void ApplyRealism()
	{
		Binary.Require(!fighterDirty, "Save or discard pending fighter edits first.");
		Season season = CurrentSeason();
		Binary.Require(season.changed && RuleText() == storedRealism, "Reload and review the latest result first.");
		if ((int)MessageBox.Show(this, this.fighter.Name + "\n\n" + season.effects + "\n\nApply these changes to the save? Disabling realism later keeps applied edits.", "Career realism", (MessageBoxButtons)4) != 6)
		{
			return;
		}
		Transactions.GameClosed();
		Dictionary<string, byte[]> change = this.fighter.Edit(season.ratings, season.actions, new Dictionary<int, int>(), moves);
		HashSet<string> hashSet = new HashSet<string>(appliedRealism);
		hashSet.Add(season.key);
		if (season.aged)
		{
			hashSet.Add("year" + season.year);
		}
		Binary.Require(File.ReadAllLines(ruleFile).SequenceEqual(new string[1] { storedRealism }.Concat(appliedRealism)), "Rules changed. Reload saves.");
		WriteRealismRules(hashSet);
		string path;
		try
		{
			path = Transactions.Apply(root, this.fighter.Expected(), this.fighter.Output(change), checkGame: true, "Career realism - " + this.fighter.Name);
		}
		catch
		{
			WriteRealismRules(appliedRealism);
			throw;
		}
		if (this.fighter.Record != null)
		{
			LoadRoot(root);
			status.Text = "Roster career effects saved.";
			return;
		}
		this.fighter.Caf = File.ReadAllBytes(this.fighter.PathName);
		this.fighter.List = File.ReadAllBytes(this.fighter.ListPath);
		foreach (Fighter item in fighters.Items)
		{
			if (item.ListPath == fighter.ListPath)
			{
				item.List = fighter.List;
			}
		}
		LoadFighter();
		fighterDirty = false;
		status.Text = "Effects applied. Backup: " + Path.GetFileName(path);
	}
}
