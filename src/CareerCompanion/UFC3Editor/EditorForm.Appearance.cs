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

	internal static byte[] SkinHistory(string game, string path, byte[] current)
	{
		string path2 = Path.Combine(game, "UFC3-Editor-Backups");
		if (!Directory.Exists(path2))
		{
			return null;
		}
		byte[] array = current;
		foreach (string item in from x in Directory.GetDirectories(path2, "*Before Full skin*")
			orderby x descending
			select x)
		{
			string path3 = Path.Combine(item, "backup.txt");
			string path4 = Path.Combine(item, "0.bin");
			if (!File.Exists(path3) || !File.Exists(path4) || !File.Exists(Path.Combine(item, "complete.txt")))
			{
				continue;
			}
			string[] array2 = File.ReadAllLines(path3);
			if (array2.Length != 2 || array2[0] != "UFC3-EDITOR-BACKUP-1")
			{
				continue;
			}
			string[] array3 = array2[1].Split(new char[1] { '\t' });
			if (array3.Length != 3 || !string.Equals(array3[0], Convert.ToBase64String(Encoding.UTF8.GetBytes(path)), StringComparison.Ordinal))
			{
				continue;
			}
			byte[] array4 = File.ReadAllBytes(path4);
			if (!(Binary.Hex(array4) != array3[1]) && !(Binary.Hex(array) != array3[2]))
			{
				Shorts.Verify(array4);
				if (Shorts.SkinOK(array4, 64))
				{
					array = array4;
				}
			}
		}
		if (array != current)
		{
			return Binary.Slice(array, 64, 5570688);
		}
		return null;
	}

	private void SkinStudio()
	{
		Fighter target = fighter;
		string game = root;
		string path = Path.Combine(Path.GetDirectoryName(target.PathName), "CAFTEX.DAT");
		byte[] save = File.ReadAllBytes(path);
		Shorts.Verify(save);
		Binary.Require(Shorts.SkinOK(save, 64), "Unsupported saved skin.");
		List<Shorts> list2 = Shorts.Skins(game, roster);
		Binary.Require(list2.Count > 0, "No compatible roster skins found.");
		PaintEventHandler val = null;
		Form val2 = new Form();
		val2.Text = "Gear   /   Replace skin   /   Experimental";
		val2.Icon = this.Icon;
		val2.Font = this.Font;
		val2.BackColor = Ink.Page;
		val2.ForeColor = Ink.Light;
		val2.StartPosition = (FormStartPosition)4;
		val2.MinimumSize = new Size(925, 640);
		val2.Size = new Size(1080, 755);
		Form dlg = val2;
		try
		{
			Bitmap val3 = Art.Decode(Binary.Slice(save, 64, 5570688), skin: true);
			try
			{
				Studio.Dark(dlg);
				PictureBox val4 = new PictureBox();
				val4.SizeMode = (PictureBoxSizeMode)4;
				val4.Image = val3;
				val4.BackColor = Ink.Black;
				PictureBox first = val4;
				PictureBox val5 = new PictureBox();
				val5.SizeMode = (PictureBoxSizeMode)4;
				val5.BackColor = Ink.Black;
				PictureBox after = val5;
				ComboBox val6 = new ComboBox();
				val6.DropDownStyle = (ComboBoxStyle)2;
				val6.FlatStyle = 0;
				val6.BackColor = Ink.Line;
				val6.ForeColor = Ink.Light;
				val6.AccessibleName = "Roster skin";
				val6.MaxDropDownItems = 18;
				ComboBox list = val6;
				byte[] prior = SkinHistory(game, path, save);
				list.Items.Add("Current saved artwork");
				if (prior != null)
				{
					list.Items.Add("Before roster skin edits   /   Backup");
				}
				list.Items.AddRange(list2.ToArray());
				Button disk = Btn("Save to fighter", null);
				disk.BackColor = Ink.Red;
				disk.Dock = 0;
				RadioButton val7 = new RadioButton();
				val7.Text = "Sleeve ink";
				val7.Checked = true;
				val7.ForeColor = Ink.Gold;
				RadioButton sleeves = val7;
				RadioButton val8 = new RadioButton();
				val8.Text = "Body ink";
				val8.ForeColor = Ink.Gold;
				RadioButton full = val8;
				RadioButton val9 = new RadioButton();
				val9.Text = "Full texture";
				val9.ForeColor = Ink.Gold;
				RadioButton raw = val9;
				Label val10 = new Label();
				val10.ForeColor = Ink.Dim;
				val10.TextAlign = (ContentAlignment)16;
				Label info = val10;
				Label val11 = new Label();
				val11.ForeColor = Ink.Gold;
				val11.TextAlign = (ContentAlignment)16;
				Label note = val11;
				Button previewBtn = Btn("Preview on fighter", null);
				previewBtn.Dock = 0;
				dlg.Controls.AddRange(new Control[10]
				{
					first,
					after,
					list,
					sleeves,
					full,
					raw,
					info,
					note,
					previewBtn,
					disk
				});
				byte[] staged = null;
				Action invalidate = delegate
				{
					staged = null;
					disk.Enabled = false;
					info.Text = "Offline   /   Only " + target.Name + ". " + (raw.Checked ? "Replaces the entire face and body texture. Layouts may differ." : "Transfers dark artwork with soft edges. Preserves the face. Inspect shadows and seams.") + " Customize can regenerate saved textures.";
					note.Text = "Select a source and preview before saving.";
					if (after.Image != null)
					{
						after.Image.Dispose();
						after.Image = null;
					}
					try
					{
						if (list.SelectedIndex >= 0)
						{
							after.Image = Art.Decode((list.SelectedIndex == 0) ? Binary.Slice(save, 64, 5570688) : ((list.SelectedItem is Shorts) ? ((Shorts)list.SelectedItem).Skin() : prior), skin: true);
						}
					}
					catch (Exception ex3)
					{
						note.Text = ex3.Message;
					}
				};
				list.SelectedIndexChanged += delegate
				{
					invalidate();
				};
				RadioButton[] array = new RadioButton[3] { sleeves, full, raw };
				foreach (RadioButton r in array)
				{
					r.CheckedChanged += delegate
					{
						if (r.Checked)
						{
							invalidate();
						}
					};
				}
				previewBtn.Click += delegate
				{
					try
					{
						invalidate();
						Binary.Require(after.Image != null && list.SelectedIndex > 0, "Choose a different source first.");
						dlg.UseWaitCursor = true;
						staged = (raw.Checked ? Shorts.ReplaceSkin(save, (list.SelectedItem is Shorts) ? ((Shorts)list.SelectedItem).Skin() : prior) : TattooInk.Body(save, (Bitmap)after.Image, sleeves.Checked));
						Bitmap val12 = Art.Decode(Binary.Slice(staged, 64, 5570688), skin: true);
						after.Image.Dispose();
						after.Image = val12;
						disk.Enabled = val12 != null && !Binary.Same(save, staged);
						note.Text = (disk.Enabled ? "Preview ready. Check the artwork on the right." : "No changes detected.");
					}
					catch (Exception ex2)
					{
						note.Text = ex2.Message;
					}
					finally
					{
						dlg.UseWaitCursor = false;
					}
				};
				disk.Click += delegate
				{
					try
					{
						Transactions.GameClosed();
						Binary.Require(staged != null && fighter == target && root == game && Binary.Same(File.ReadAllBytes(target.PathName), target.Caf), "Fighter changed. Reload saves.");
						if ((int)MessageBox.Show(dlg, "Save the preview to " + target.Name + " only? This replaces the saved artwork. A backup is created first.", "Save offline", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							string text = Transactions.Apply(game, new Dictionary<string, byte[]> { { path, save } }, new Dictionary<string, byte[]> { { path, staged } }, checkGame: true, "Skin from " + list.SelectedItem, target.Name);
							status.Text = ((text == null) ? "No changes." : ("Saved to " + target.Name + ". In-game appearance remains unverified."));
							dlg.DialogResult = (DialogResult)1;
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show(dlg, ex.Message, "Save skin");
					}
				};
				Action layout = delegate
				{
					int width = dlg.ClientSize.Width;
					int height = dlg.ClientSize.Height;
					int num2 = width / 2;
					sleeves.SetBounds(20, 49, 115, 35);
					full.SetBounds(142, 49, 130, 35);
					list.SetBounds(num2 + 10, 53, num2 - 30, 30);
					first.SetBounds(20, 92, num2 - 30, height - 218);
					after.SetBounds(num2 + 10, 92, num2 - 30, height - 218);
					info.SetBounds(20, height - 122, width - 40, 54);
					note.SetBounds(20, height - 63, width - 380, 54);
					raw.SetBounds(274, 49, 140, 35);
					previewBtn.SetBounds(width - 350, height - 56, 178, 38);
					disk.SetBounds(width - 164, height - 56, 144, 38);
					dlg.Invalidate();
				};
				Form obj = dlg;
				if (val == null)
				{
					val = delegate (object sender, PaintEventArgs e)
					{
						int num = dlg.ClientSize.Width / 2;
						Studio.Display(e.Graphics, "SAVED SKIN   /   " + target.Name.ToUpperInvariant(), new Rectangle(20, 14, num - 32, 26), Ink.Light);
						Studio.Display(e.Graphics, "SOURCE   /   PREVIEW", new Rectangle(num + 10, 14, num - 32, 26), Ink.Light);
					};
				}
				obj.Paint += val;
				dlg.Resize += delegate
				{
					layout();
				};
				layout();
				try
				{
					list.SelectedIndex = 0;
					if ((int)dlg.ShowDialog(this) == 1)
					{
						ResetGear();
					}
				}
				finally
				{
					if (after.Image != null)
					{
						after.Image.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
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

	private void TattooStudio()
	{
		Fighter target = fighter;
		string game = root;
		string path = Path.Combine(Path.GetDirectoryName(target.PathName), "CAFTEX.DAT");
		byte[] save = File.ReadAllBytes(path);
		Shorts.Verify(save);
		Binary.Require(Shorts.SkinOK(save, 64), "Unsupported saved skin.");
		List<Shorts> list = Shorts.Skins(game, roster);
		Binary.Require(list.Count > 0, "No compatible uncompressed roster skins in this installation.");
		PaintEventHandler val = null;
		Form val2 = new Form();
		val2.Text = "Gear   /   Tattoo transfer   /   Experimental";
		val2.Icon = this.Icon;
		val2.Font = this.Font;
		val2.BackColor = Ink.Page;
		val2.ForeColor = Ink.Light;
		val2.StartPosition = (FormStartPosition)4;
		val2.MinimumSize = new Size(930, 635);
		val2.Size = new Size(1110, 765);
		Form dlg = val2;
		try
		{
			Bitmap baseline = Art.Decode(Binary.Slice(save, 64, 5570688), skin: true);
			try
			{
				Studio.Dark(dlg);
				InkCanvas left = new InkCanvas();
				InkCanvas right = new InkCanvas
				{
					Skin = baseline
				};
				ComboBox val3 = new ComboBox();
				val3.DropDownStyle = (ComboBoxStyle)2;
				val3.FlatStyle = 0;
				val3.BackColor = Ink.Line;
				val3.ForeColor = Ink.Light;
				val3.AccessibleName = "Roster skin";
				val3.MaxDropDownItems = 18;
				ComboBox choice = val3;
				choice.Items.AddRange(list.ToArray());
				NumericUpDown val4 = new NumericUpDown();
				val4.Minimum = 20m;
				val4.Maximum = 160m;
				val4.Value = 85m;
				val4.BackColor = Ink.Line;
				val4.ForeColor = Ink.Light;
				val4.AccessibleName = "Darkness threshold";
				NumericUpDown threshold = val4;
				NumericUpDown val5 = new NumericUpDown();
				val5.Minimum = 1m;
				val5.Maximum = 100m;
				val5.Value = 88m;
				val5.BackColor = Ink.Line;
				val5.ForeColor = Ink.Light;
				val5.AccessibleName = "Ink strength";
				NumericUpDown strength = val5;
				Button preview = Btn("Preview tattoo", null);
				Button commit = Btn("Save with backup", null);
				Button clear = Btn("Clear selection", null);
				Button[] array = new Button[3] { preview, commit, clear };
				foreach (Button val6 in array)
				{
					val6.Dock = 0;
				}
				commit.BackColor = Ink.Red;
				commit.Enabled = false;
				Label val7 = new Label();
				val7.ForeColor = Ink.Gold;
				val7.TextAlign = (ContentAlignment)16;
				Label text = val7;
				dlg.Controls.AddRange(new Control[9]
				{
					left,
					right,
					choice,
					threshold,
					strength,
					preview,
					commit,
					clear,
					text
				});
				byte[] staged = null;
				Bitmap result = null;
				Action invalidate = delegate
				{
					staged = null;
					commit.Enabled = false;
					right.Skin = baseline;
					if (result != null)
					{
						result.Dispose();
						result = null;
					}
					right.Invalidate();
					preview.Enabled = left.Skin != null && left.Area.Width >= 12 && left.Area.Height >= 12 && right.Area.Width >= 12 && right.Area.Height >= 12;
					text.Text = (preview.Enabled ? "Raise the threshold to pick up lighter ink. Check for shadows and body hair before saving." : "Drag a box around the tattoo on the left, then draw its placement on the right.");
				};
				left.Changed = (right.Changed = invalidate);
				clear.Click += delegate
				{
					InkCanvas inkCanvas = left;
					Rectangle area = (right.Area = Rectangle.Empty);
					inkCanvas.Area = area;
					left.Invalidate();
					invalidate();
				};
				choice.SelectedIndexChanged += delegate
				{
					if (left.Skin != null)
					{
						left.Skin.Dispose();
					}
					left.Skin = null;
					left.Area = Rectangle.Empty;
					try
					{
						left.Skin = Art.Decode(((Shorts)choice.SelectedItem).Skin(), skin: true);
						invalidate();
					}
					catch (Exception ex3)
					{
						invalidate();
						text.Text = ex3.Message;
					}
					left.Invalidate();
				};
				threshold.ValueChanged += delegate
				{
					invalidate();
				};
				strength.ValueChanged += delegate
				{
					invalidate();
				};
				preview.Click += delegate
				{
					try
					{
						invalidate();
						dlg.UseWaitCursor = true;
						staged = TattooInk.Transfer(save, left.Skin, left.Area, right.Area, (int)threshold.Value, (int)strength.Value);
						result = Art.Decode(Binary.Slice(staged, 64, 5570688), skin: true);
						right.Skin = result;
						right.Invalidate();
						commit.Enabled = result != null;
						text.Text = "Preview on " + target.Name + ". Close the game to save. The game may rebuild this skin after customization.";
					}
					catch (Exception ex2)
					{
						text.Text = ex2.Message;
					}
					finally
					{
						dlg.UseWaitCursor = false;
					}
				};
				commit.Click += delegate
				{
					try
					{
						Transactions.GameClosed();
						Binary.Require(staged != null && fighter == target && game == root && Binary.Same(File.ReadAllBytes(target.PathName), target.Caf), "The fighter changed. Reload saves and try again.");
						if ((int)MessageBox.Show(dlg, "Save the preview to " + target.Name + " only? This experimental edit changes the saved skin texture. The game may ignore or regenerate it. It does not add an editable tattoo slot. A backup will be created first.", "Confirm tattoo", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							string text2 = Transactions.Apply(game, new Dictionary<string, byte[]> { { path, save } }, new Dictionary<string, byte[]> { { path, staged } }, checkGame: true, "Tattoo from " + choice.SelectedItem, target.Name);
							status.Text = ((text2 == null) ? "No changes." : ("Tattoo texture saved. Backup  /  " + Path.GetFileName(text2)));
							dlg.DialogResult = (DialogResult)1;
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show(dlg, ex.Message, "Tattoo transfer");
					}
				};
				Action layout = delegate
				{
					int width2 = dlg.ClientSize.Width;
					int height2 = dlg.ClientSize.Height;
					int num = width2 / 2;
					choice.SetBounds(20, 55, num - 31, 28);
					left.SetBounds(20, 94, num - 30, height2 - 215);
					right.SetBounds(num + 10, 94, num - 30, height2 - 215);
					threshold.SetBounds(112, height2 - 101, 72, 28);
					strength.SetBounds(299, height2 - 101, 72, 28);
					clear.SetBounds(width2 - 492, height2 - 106, 143, 36);
					preview.SetBounds(width2 - 341, height2 - 106, 145, 36);
					commit.SetBounds(width2 - 188, height2 - 106, 168, 36);
					text.SetBounds(20, height2 - 64, width2 - 40, 48);
					dlg.Invalidate();
				};
				Form obj = dlg;
				if (val == null)
				{
					val = delegate (object sender, PaintEventArgs e)
					{
						int width = dlg.ClientSize.Width;
						int height = dlg.ClientSize.Height;
						Studio.Display(e.Graphics, "01   SELECT INK", new Rectangle(20, 14, width / 2 - 35, 26), Ink.Light);
						Studio.Display(e.Graphics, "02   PLACE ON " + target.Name.ToUpperInvariant(), new Rectangle(width / 2 + 10, 14, width / 2 - 35, 26), Ink.Light);
						Ink.Type(e.Graphics, "Flat skin preview   /   Dark ink only   /   Offline save", "Segoe UI", 14f, Ink.Dim, new Rectangle(width / 2 + 10, 52, width / 2 - 30, 29), 0, 0);
						Ink.Type(e.Graphics, "Threshold", "Segoe UI", 14f, Ink.Light, new Rectangle(20, height - 101, 90, 28), 0, 0);
						Ink.Type(e.Graphics, "Strength %", "Segoe UI", 14f, Ink.Light, new Rectangle(205, height - 101, 94, 28), 0, 0);
					};
				}
				obj.Paint += val;
				dlg.Resize += delegate
				{
					layout();
				};
				layout();
				try
				{
					choice.SelectedItem = list.FirstOrDefault((Shorts x) => x.id == 58) ?? list[0];
					if ((int)dlg.ShowDialog(this) == 1)
					{
						ResetGear();
					}
				}
				finally
				{
					if (left.Skin != null)
					{
						left.Skin.Dispose();
					}
					if (result != null)
					{
						result.Dispose();
					}
				}
			}
			finally
			{
				if (baseline != null)
				{
					baseline.Dispose();
				}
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

	private void BuildGear()
	{
		TabPage val = new TabPage("Gear");
		val.BackColor = Ink.Page;
		val.Padding = new Padding(23, 0, 23, 0);
		TabPage page = val;
		tabs.TabPages.Add(page);
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.BackColor = Ink.Page;
		gearHost = smoothPanel;
		page.Controls.Add(gearHost);
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedTab == page)
			{
				OpenGear();
			}
		};
	}

	private void ResetGear()
	{
		if (gearHost != null)
		{
			while (gearHost.Controls.Count > 0)
			{
				(gearHost.Controls[0]).Dispose();
			}
			if (tabs.SelectedIndex == 11)
			{
				OpenGear();
			}
		}
	}

	private void OpenGear()
	{
		if (gearHost.Controls.Count != 0)
		{
			return;
		}
		try
		{
			Binary.Require(fighter == null || fighter.Record == null, "Roster gear is shared with the original fighter. Individual gear requires a created fighter texture.");
			ShortsStudio();
		}
		catch (Exception ex)
		{
			while (gearHost.Controls.Count > 0)
			{
				(gearHost.Controls[0]).Dispose();
			}
			Control.ControlCollection controls = gearHost.Controls;
			Label val = new Label();
			val.Text = "GEAR" + Environment.NewLine + Environment.NewLine + ex.Message;
			val.Dock = (DockStyle)5;
			val.TextAlign = (ContentAlignment)32;
			val.ForeColor = Ink.Dim;
			controls.Add(val);
		}
	}

	private void ShortsStudio()
	{
		Binary.Require(fighter != null && !fighter.Pending && roster != null, "Choose a saved fighter with completed setup.");
		string path = Path.Combine(Path.GetDirectoryName(fighter.PathName), "CAFTEX.DAT");
		byte[] original = File.ReadAllBytes(path);
		Shorts.Verify(original);
		this.UseWaitCursor = true;
		List<Shorts> all;
		try
		{
			all = Shorts.Catalog(root, roster);
		}
		finally
		{
			this.UseWaitCursor = false;
		}
		Binary.Require(all.Count > 0, "No compatible 1024 × 512 shorts found in this installation.");
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.BackColor = Ink.Page;
		smoothPanel.ForeColor = Ink.Light;
		SmoothPanel form = smoothPanel;
		gearHost.Controls.Add(form);
		Bitmap before = Shorts.Preview(original);
		TextBox val = new TextBox();
		val.BackColor = Ink.Line;
		val.ForeColor = Ink.Light;
		val.BorderStyle = (BorderStyle)1;
		val.AccessibleName = "Search gear by fighter or number";
		TextBox query = val;
		ListBox val2 = new ListBox();
		val2.BackColor = Ink.Card;
		val2.ForeColor = Ink.Light;
		val2.BorderStyle = 0;
		val2.Font = new Font("Segoe UI", 10f);
		val2.IntegralHeight = false;
		val2.AccessibleName = "Roster shorts";
		ListBox list = val2;
		PictureBox val3 = new PictureBox();
		val3.BackColor = Ink.Black;
		val3.SizeMode = (PictureBoxSizeMode)4;
		PictureBox preview = val3;
		Button apply = Btn("Save shorts offline", null);
		apply.BackColor = Ink.Red;
		NumericUpDown val4 = new NumericUpDown();
		val4.Minimum = 55m;
		val4.Maximum = 100m;
		val4.Value = 100m;
		val4.BackColor = Ink.Line;
		val4.ForeColor = Ink.Light;
		val4.AccessibleName = "Hem position percent";
		NumericUpDown hem = val4;
		Button fit = Btn("Fit long shorts 76%", null);
		Button reset = Btn("100%", null);
		Button compare = Btn("Show fighter file", null);
		bool savedView = false;
		SmoothPanel smoothPanel2 = new SmoothPanel();
		smoothPanel2.BackColor = Ink.Black;
		SmoothPanel stage = smoothPanel2;
		Label val5 = new Label();
		val5.ForeColor = Ink.Dim;
		val5.TextAlign = (ContentAlignment)16;
		val5.Font = new Font("Segoe UI", 9f);
		val5.Text = "Only " + fighter.Name + "   /   Close Recomp to save. Customize may rebuild this texture.";
		Label note = val5;
		Button[] array = new Button[4] { apply, fit, reset, compare };
		foreach (Button val6 in array)
		{
			val6.Dock = 0;
		}
		Label val7 = new Label();
		val7.ForeColor = Ink.Gold;
		val7.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val7.TextAlign = (ContentAlignment)64;
		Label hands = val7;
		form.Controls.Add(hands);
		Action readHands = delegate
		{
			try
			{
				if (!Binary.Reborn(root))
				{
					string path3 = Path.Combine(root, "userdata", "game_settings.txt");
					string text2 = File.ReadLines(path3).LastOrDefault((string v) => v.TrimStart(new char[0]).StartsWith("ufc3_bare_knuckle ", StringComparison.Ordinal));
					string text3 = ((text2 == null) ? "" : text2.Split(new char[1] { '=' }).Last().Trim());
					Label obj2 = hands;
					object text4;
					switch (text3)
					{
					default:
						text4 = "";
						break;
					case "off":
						text4 = "GLOVES ON   /   R3 on Select Fighter";
						break;
					case "bare":
					case "wraps":
						text4 = "BARE KNUCKLE   /   R3 on Select Fighter";
						break;
					}
					obj2.Text = (string)text4;
				}
			}
			catch (IOException)
			{
				hands.Text = "";
			}
			catch (UnauthorizedAccessException)
			{
				hands.Text = "";
			}
		};
		readHands();
		form.VisibleChanged += delegate
		{
			if (form.Visible)
			{
				readHands();
			}
		};
		Button skins = Btn("Replace skin…", delegate
		{
			Guard(delegate
			{
				SkinStudio();
			});
		});
		skins.Dock = 0;
		skins.BackColor = Ink.Red;
		form.Controls.Add(skins);
		Button tattoos = Btn("Copy tattoos…", delegate
		{
			Guard(delegate
			{
				TattooStudio();
			});
		});
		tattoos.Dock = 0;
		form.Controls.Add(tattoos);
		ToolTip val8 = new ToolTip();
		val8.InitialDelay = 250;
		val8.AutoPopDelay = 15000;
		ToolTip hints = val8;
		(form).Disposed += delegate
		{
			(hints).Dispose();
		};
		hints.SetToolTip(apply, "Game closed. Writes only this fighter’s saved artwork at the selected hem. The game may display the shared design instead.");
		hints.SetToolTip(hem, "55% to 100%. A lower value moves the bottom trim up without changing the 3D model.");
		hints.SetToolTip(compare, "Compare against the image stored in this fighter’s save. Shared game artwork can differ.");
		hints.SetToolTip(reset, "Return to the original 100% height. This does not undo a saved change.");
		hints.SetToolTip(skins, "Preview sleeve ink, body ink or a full texture for this fighter only.");
		hints.SetToolTip(tattoos, "Select a tattoo from a compatible roster skin and preview it on this fighter. Offline only.");
		Dictionary<int, Bitmap> faces = new Dictionary<int, Bitmap>();
		(form).Disposed += delegate
		{
			foreach (Bitmap value2 in faces.Values)
			{
				if (value2 != null)
				{
					value2.Dispose();
				}
			}
			if (before != null)
			{
				before.Dispose();
			}
			if (preview.Image != null)
			{
				preview.Image.Dispose();
			}
		};
		list.DrawMode = (DrawMode)1;
		list.ItemHeight = 49;
		list.DrawItem += delegate (object sender, DrawItemEventArgs e)
		{
			if (e.Index >= 0 && e.Index < list.Items.Count)
			{
				Shorts shorts5 = (Shorts)list.Items[e.Index];
				int top = e.Bounds.Top;
				int width4 = e.Bounds.Width;
				Graphics graphics3 = e.Graphics;
				bool flag = (e.State & DrawItemState.Selected) != 0;
				Ink.Fill(graphics3, flag ? Color.FromArgb(65, 29, 40) : Ink.Card, 0, top, width4, 49);
				Ink.Fill(graphics3, Ink.Page, 0, top + 48, width4, 1);
				if (flag)
				{
					Ink.Fill(graphics3, Studio.Hot, 0, top, 3, 48);
				}
				if (!faces.TryGetValue(shorts5.id, out var value))
				{
					try
					{
						value = Art.Read(root, shorts5.id);
					}
					catch
					{
						value = null;
					}
					faces[shorts5.id] = value;
				}
				if (value != null)
				{
					Ink.Photo(graphics3, value, 9, top + 3, 45, flag ? 1f : 0.7f);
				}
				else
				{
					Ink.Type(graphics3, "#" + shorts5.id, "Segoe UI", 12f, Ink.Dim, new Rectangle(8, top, 48, 48), (FontStyle)1, 0);
				}
				Ink.Type(graphics3, shorts5.name.Split(new char[1] { '/' })[0].Trim(), "Segoe UI", 14f, Ink.Light, new Rectangle(62, top + 3, width4 - 75, 23), (FontStyle)1, 0);
				Ink.Type(graphics3, (shorts5.name.EndsWith("Home") ? "HOME" : "ALTERNATE") + "     /     " + shorts5.id.ToString("D3"), "Segoe UI", 11f, flag ? Ink.Gold : Ink.Dim, new Rectangle(62, top + 24, width4 - 75, 19), (FontStyle)1, 0);
			}
		};
		form.Controls.AddRange(new Control[9]
		{
			query,
			list,
			stage,
			apply,
			hem,
			fit,
			reset,
			compare,
			note
		});
		stage.Controls.Add(preview);
		stage.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics2 = e.Graphics;
			int width3 = stage.Width;
			int height2 = stage.Height;
			if (width3 >= 100 && height2 >= 100)
			{
				Studio.Backdrop(graphics2, new Rectangle(0, 0, width3, 72));
				Studio.Fade(graphics2, new Rectangle(0, 0, width3, 72), Ink.Black, Color.FromArgb(110, Ink.Black), 0f);
				Shorts shorts4 = list.SelectedItem as Shorts;
				string text = (savedView ? fighter.Name : ((shorts4 == null) ? "No matching design" : shorts4.name.Split(new char[1] { '/' })[0].Trim()));
				Studio.Display(graphics2, text.ToUpperInvariant(), new Rectangle(18, 11, width3 - 185, 25), Ink.Light);
				Ink.Type(graphics2, savedView ? "SAVED TEXTURE" : ((shorts4 == null) ? "SEARCH ROSTER" : ((shorts4.name.EndsWith("Home") ? "HOME" : "ALTERNATE") + "    /    FLAT ARTWORK")), "Segoe UI", 11f, Ink.Gold, new Rectangle(18, 40, width3 - 40, 19), (FontStyle)1, 0);
				Ink.Fill(graphics2, Ink.Line, 0, 67, width3, 1);
				if (savedView && before != null)
				{
					Rectangle bounds = preview.Bounds;
					float num6 = Math.Min(bounds.Width / (float)before.Width, bounds.Height / (float)before.Height);
					int num7 = (int)(before.Width * num6);
					int num8 = (int)(before.Height * num6);
					graphics2.DrawImage(before, bounds.X + (bounds.Width - num7) / 2, bounds.Y + (bounds.Height - num8) / 2, num7, num8);
				}
			}
		};
		compare.Click += delegate
		{
			savedView = !savedView;
			preview.Visible = !savedView;
			compare.Text = (savedView ? "Back to design" : "Show fighter file");
			stage.Invalidate();
		};
		form.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width2 = form.Width;
			int left = stage.Left;
			Studio.Display(graphics, "GEAR", new Rectangle(0, 13, 135, 28), Ink.Light);
			Ink.Type(graphics, list.Items.Count + " SHORTS DESIGNS", "Segoe UI", 12f, Ink.Dim, new Rectangle(85, 14, width2 - 672, 29), (FontStyle)1, 0);
			Ink.Type(graphics, "SEARCH ROSTER", "Segoe UI", 11f, Ink.Dim, new Rectangle(0, 54, query.Width, 20), (FontStyle)1, 0);
			Ink.Type(graphics, "HEM   %", "Segoe UI", 12f, Ink.Light, new Rectangle(left, fit.Top, 61, 34), (FontStyle)1, 0);
			Ink.Type(graphics, "Lower % lifts trim", "Segoe UI", 12f, Ink.Dim, new Rectangle(reset.Right + 12, fit.Top, Math.Max(0, width2 - reset.Right - 15), 34), 0, 0);
			Ink.Fill(graphics, Ink.Line, 0, note.Top - 4, width2, 1);
		};
		Action layout = delegate
		{
			int width = form.Width;
			int height = form.Height;
			if (width >= 500 && height >= 300)
			{
				int num = Math.Max(250, Math.Min(350, width * 31 / 100));
				int num2 = num + 18;
				int num3 = width - num2;
				int num4 = height - 54;
				query.SetBounds(0, 78, num, 28);
				list.SetBounds(0, 114, num, num4 - 128);
				stage.SetBounds(num2, 54, num3, num4 - 120);
				preview.SetBounds(12, 75, num3 - 24, stage.Height - 85);
				compare.SetBounds(width - 164, 70, 149, 34);
				compare.BringToFront();
				skins.SetBounds(width - 149, 9, 149, 35);
				tattoos.SetBounds(width - 298, 9, 141, 35);
				hands.SetBounds(width - 581, 9, 270, 35);
				hem.SetBounds(num2 + 62, num4 - 51, 76, 30);
				fit.SetBounds(num2 + 151, num4 - 55, 158, 35);
				reset.SetBounds(num2 + 317, num4 - 55, 68, 35);
				int num5 = Math.Min(175, (width - 305) / 3);
				apply.SetBounds(width - num5, num4 + 4, num5, 37);
				note.SetBounds(0, num4, apply.Left - 10, 48);
				stage.Invalidate();
				form.Invalidate();
			}
		};
		form.Resize += delegate
		{
			layout();
		};
		layout();
		byte[] staged = null;
		int fitPercent = 100;
		Action refreshFit = delegate
		{
			apply.Enabled = false;
			staged = null;
			Shorts shorts3 = list.SelectedItem as Shorts;
			Image image = preview.Image;
			preview.Image = null;
			if (image != null)
			{
				image.Dispose();
			}
			savedView = false;
			preview.Visible = true;
			compare.Text = "Show fighter file";
			stage.Invalidate();
			if (shorts3 == null)
			{
				return;
			}
			lastGearName = shorts3.name;
			lastGearRoot = root;
			try
			{
				fitPercent = (int)hem.Value;
				byte[] array3 = Shorts.FitHem(shorts3.ReadColor(), fitPercent);
				Bitmap val9 = Art.Decode(array3);
				try
				{
					if (val9 == null)
					{
						throw new InvalidDataException("Preview unavailable.");
					}
					preview.Image = val9.Clone(new Rectangle(0, 0, val9.Width, 4 * ((128 * fitPercent + 50) / 100)), val9.PixelFormat);
				}
				finally
				{
					((IDisposable)val9)?.Dispose();
				}
				staged = array3;
				apply.Enabled = true;
			}
			catch (Exception ex2)
			{
				status.Text = ex2.Message;
			}
		};
		list.SelectedIndexChanged += delegate
		{
			refreshFit();
		};
		hem.ValueChanged += delegate
		{
			refreshFit();
		};
		fit.Click += delegate
		{
			hem.Value = 76m;
		};
		reset.Click += delegate
		{
			hem.Value = 100m;
		};
		Action filter = delegate
		{
			list.BeginUpdate();
			list.Items.Clear();
			foreach (Shorts item in all)
			{
				if (Matches(item.name.Split(new char[1] { '/' })[0].Trim(), query.Text) || item.name.IndexOf(query.Text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					list.Items.Add(item);
				}
			}
			list.EndUpdate();
			stage.Invalidate();
			form.Invalidate();
			apply.Enabled = false;
			if (list.Items.Count > 0)
			{
				list.SelectedIndex = 0;
			}
			else
			{
				savedView = false;
				preview.Visible = true;
				compare.Text = "Show fighter file";
				if (preview.Image != null)
				{
					preview.Image.Dispose();
				}
				preview.Image = null;
			}
		};
		query.TextChanged += delegate
		{
			filter();
		};
		Shorts shorts = ((lastGearRoot == root) ? all.FirstOrDefault((Shorts x) => x.name == lastGearName) : null);
		filter();
		if (shorts != null)
		{
			list.SelectedItem = shorts;
		}
		apply.Click += delegate
		{
			try
			{
				if (savedView)
				{
					compare.PerformClick();
					status.Text = "Review the selected roster design before applying.";
				}
				else if (staged != null && list.SelectedItem != null)
				{
					Transactions.GameClosed();
					Binary.Require(Binary.Same(fighter.Caf, File.ReadAllBytes(fighter.PathName)), "Fighter changed. Reload saves first.");
					if ((int)MessageBox.Show(form, string.Concat("This only changes the saved texture. The shared design may still appear in-game. Copy ", list.SelectedItem, " to ", fighter.Name, "? This experimental edit replaces the shorts textures only. Restore backup can undo it before further gear changes."), "Copy shorts", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
					{
						Shorts shorts2 = (Shorts)list.SelectedItem;
						Binary.Require(Binary.Same(staged, Shorts.FitHem(shorts2.ReadColor(), fitPercent)), "The design changed. Reopen Gear.");
						byte[] array2 = shorts2.Patch(original);
						Buffer.BlockCopy(staged, 128, array2, 6963648, 696320);
						Binary.SignTexture(array2);
						Shorts.Verify(array2);
						Binary.Require(Binary.Same(Binary.Slice(array2, 6963648, 696320), Binary.Slice(staged, 128, 696320)), "Design changed. Reopen the preview.");
						Binary.Require(!Binary.Same(original, array2), "These shorts are already equipped.");
						string path2 = Transactions.Apply(root, new Dictionary<string, byte[]> { { path, original } }, new Dictionary<string, byte[]> { { path, array2 } }, checkGame: true, "Shorts - " + list.SelectedItem, fighter.Name);
						original = array2;
						if (before != null)
						{
							before.Dispose();
						}
						before = Shorts.Preview(original);
						stage.Invalidate();
						status.Text = "Shorts saved. Backup  /  " + Path.GetFileName(path2);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(form, ex.Message, "Equipment", 0, (MessageBoxIcon)48);
			}
		};
	}

	internal static byte[] StockOptions(byte[] mod, byte[] original)
	{
		Binary.Require(Binary.Hex(mod) == "F2BBF02D495ACDD0F36F43322D60109428C3593CB9201F0AF33842D4A3A26087" && Binary.Hex(original) == "6B02A0844FEBA9BBDC666A69FE771B7B41FBFF3DBD553B2E8BA355CEED159E80", "Menu files differ from the tested v1.2.2 pack. Restore your previous backup if already using original Options.");
		byte[] array = (byte[])mod.Clone();
		Binary.Require(Binary.Name(mod, 12556, 32) == "OFFLINE_OPTION.stt" && Binary.Name(original, 12556, 32) == "OFFLINE_OPTION.stt", "Options script missing.");
		int num;
		int num2;
		checked
		{
			num = (int)(Binary.U32(original, 12) + Binary.U32(original, 12588));
			num2 = (int)(Binary.U32(mod, 12) + Binary.U32(mod, 12588));
		}
		int num3 = (int)((Binary.U32(original, 12552) & 0xFFFFFF) * 32);
		int num4 = (int)((Binary.U32(mod, 12552) & 0xFFFFFF) * 32);
		Binary.Require(num == 5046272 && num2 == 5064704 && num4 == 225280 && num3 == 155648, "Unexpected Options layout.");
		Array.Clear(array, num2, num4);
		Array.Copy(original, num, array, num2, num3);
		Array.Copy(original, 12552, array, 12552, 4);
		Binary.Require(!Encoding.ASCII.GetString(array).Contains("OPT_GTAB\0"), "Recomp Options marker still present.");
		return array;
	}

	private void OptionsFallback()
	{
		Binary.Require(root != null && !dirty, "Load the game and save or discard pending changes first.");
		Transactions.GameClosed();
		Binary.Require(!Binary.Reborn(root), "Original Options is specific to Recomp 1.2.2.");
		string text = Path.Combine(root, "mods\\DAT\\menu\\Structure.mpc");
		byte[] array = File.ReadAllBytes(text);
		byte[] value = StockOptions(array, File.ReadAllBytes(Path.Combine(root, "assets\\DAT\\menu\\Structure.mpc")));
		if ((int)MessageBox.Show(this, "Only use this if Options is still blank after a clean restart. This test replaces the Options script in the mod pack. It disables Recomp Gameplay Settings and its saved sliders until restored. Other custom menu shortcuts may be unavailable too. Your settings file stays intact.\n\nApply and back up the menu pack?", "Test original Options", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]> { { text, array } }, new Dictionary<string, byte[]> { { text, value } });
			MessageBox.Show(this, "Start the game and open Options before editing a fighter. To undo, close the game and use Restore backup with\n" + Path.Combine(path, "backup.txt"), "Original Options test");
		}
	}

	private void BuildAppearance()
	{
		Timer val = new Timer();
		val.Interval = 250;
		Timer monitor = val;
		monitor.Tick += delegate
		{
			if (!Appearance.Watching)
			{
				return;
			}
			try
			{
				string text = Appearance.Poll();
				if (text != null)
				{
					status.Text = text;
				}
			}
			catch (Exception ex)
			{
				monitor.Stop();
				status.Text = "Automatic reset stopped. Use Restore menu. " + ex.Message;
			}
		};
		monitor.Start();
		this.FormClosed += delegate
		{
			(monitor).Dispose();
		};
		TableLayoutPanel val2 = Tab("Body & head", "Created fighters only. Open My Fighter before entering Customize.\nLeave this editor open for automatic reset. Test original Options disables Recomp sliders until restored.");
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.RowCount = 5;
		val3.ColumnCount = 1;
		val3.BackColor = Ink.Card;
		val3.Padding = new Padding(20);
		TableLayoutPanel val4 = val3;
		string[] array = new string[5] { "PHYSICAL APPEARANCE", "1    In Career, open My Fighter. If Customize is already open, back out one screen.", "2    Select the same fighter here and click Unlock body editor. A backup is created first.", "3    Open Customize in the game. Choose Physical Appearance, then Body or Head.\n      Use Height/Physique to change your build. Keep your weight class unchanged.", "4    Select Finished and return to My Fighter. Check for the reset message below.\n      If needed, click Relock menu before opening Options. Save your career in-game." };
		for (int i = 0; i < array.Length; i++)
		{
			val4.RowStyles.Add(new RowStyle((SizeType)2, (i == 0) ? 16 : ((i < 3) ? 17 : 25)));
			TableLayoutControlCollection controls = val4.Controls;
			Label val5 = new Label();
			val5.Text = array[i];
			val5.Dock = (DockStyle)5;
			val5.TextAlign = (ContentAlignment)16;
			val5.ForeColor = ((i == 0) ? Ink.Gold : Navy);
			val5.Font = new Font("Segoe UI", (i == 0) ? 15 : 11, ((i == 0) ? FontStyle.Bold : FontStyle.Regular));
			controls.Add(val5, 0, i);
		}
		val2.Controls.Add(val4, 0, 1);
		FlowLayoutPanel val6 = new FlowLayoutPanel();
		val6.Dock = (DockStyle)5;
		val6.Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val7 = val6;
		Button val8 = (unlockBodyButton = Btn("Unlock body editor", delegate
		{
			Guard(delegate
			{
				Binary.Require(fighter != null && fighter.Career, "Select a career fighter.");
				string path = Appearance.Run(root, fighter, enabled: true);
				monitor.Start();
				status.Text = "Career menu enabled. Open Customize now. Backup: " + Path.GetFileName(path);
			});
		}));
		val8.Dock = 0;
		val8.Width = 159;
		val8.BackColor = Red;
		val7.Controls.Add(val8);
		Button val9 = (relockBodyButton = Btn("Relock menu", delegate
		{
			Guard(delegate
			{
				Appearance.Run(root, fighter, enabled: false);
				status.Text = "Original career appearance menu restored.";
			});
		}));
		val9.Dock = 0;
		val9.Width = 166;
		val7.Controls.Add(val9);
		Button val10 = (originalOptionsButton = Btn("Test original Options…", delegate
		{
			Guard(OptionsFallback);
		}));
		val10.Dock = 0;
		val10.Width = 199;
		val7.Controls.Add(val10);
		val2.Controls.Add(val7, 0, 2);
	}
}
