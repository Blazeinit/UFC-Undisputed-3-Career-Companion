using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace UFC3Editor;

public partial class EditorForm
{
	/// <summary>A skin the tattoo studio can copy ink from: a roster fighter or another created fighter.</summary>
	private sealed class TattooSource
	{
		internal string Name;

		internal int Id = -1;

		internal Func<byte[]> Load;

		public override string ToString()
		{
			return Name;
		}
	}

	private List<TattooSource> TattooSources(Fighter target)
	{
		List<TattooSource> list = new List<TattooSource>();
		foreach (object item in fighters.Items)
		{
			if (!(item is Fighter fighter) || fighter == target || fighter.Record != null)
			{
				continue;
			}
			string tex = Path.Combine(Path.GetDirectoryName(fighter.PathName), "CAFTEX.DAT");
			if (File.Exists(tex))
			{
				list.Add(new TattooSource
				{
					Name = "My fighter   /   " + fighter.Name,
					Load = delegate
					{
						byte[] array = File.ReadAllBytes(tex);
						Shorts.Verify(array);
						return Binary.Slice(array, 64, 5570688);
					}
				});
			}
		}
		foreach (Shorts skin in Shorts.Skins(root, roster))
		{
			list.Add(new TattooSource
			{
				Name = skin.ToString(),
				Id = skin.id,
				Load = skin.Skin
			});
		}
		return list;
	}

	/// <summary>
	/// The fighter's skin from before the first tattoo-studio change: the "before" copy in the oldest complete
	/// Companion backup made by the studio for this CAFTEX.DAT. Null when the studio has never changed it.
	/// </summary>
	internal static byte[] CleanSkin(string game, string caftex, out DateTime when)
	{
		return CleanSkin(game, caftex, null, out when);
	}

	/// <summary>
	/// As above, but with <paramref name="current"/> given, only a backup that matches the current skin
	/// everywhere outside the tattoo areas qualifies (oldest first), so starting from it removes studio
	/// ink without undoing other appearance changes made since.
	/// </summary>
	internal static byte[] CleanSkin(string game, string caftex, byte[] current, out DateTime when)
	{
		when = DateTime.MinValue;
		SkinMap now = (current == null) ? null : SkinMap.Read(current, 64);
		string path = Path.Combine(game, "UFC3-Editor-Backups");
		if (!Directory.Exists(path))
		{
			return null;
		}
		string text = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(caftex)));
		foreach (string item in from d in Directory.GetDirectories(path)
			where Path.GetFileName(d).IndexOf("Tattoo", StringComparison.OrdinalIgnoreCase) >= 0 || Path.GetFileName(d).IndexOf("Skin from", StringComparison.OrdinalIgnoreCase) >= 0
			orderby Path.GetFileName(d)
			select d)
		{
			try
			{
				string path2 = Path.Combine(item, "backup.txt");
				string path3 = Path.Combine(item, "0.bin");
				if (!File.Exists(path2) || !File.Exists(path3) || !File.Exists(Path.Combine(item, "complete.txt")))
				{
					continue;
				}
				string[] array = File.ReadAllLines(path2);
				string[] array2 = ((array.Length >= 2) ? array[1].Split('\t') : new string[0]);
				if (array[0] != "UFC3-EDITOR-BACKUP-1" || array2.Length != 3 || !string.Equals(array2[0], text, StringComparison.Ordinal))
				{
					continue;
				}
				byte[] array3 = File.ReadAllBytes(path3);
				if (Binary.Hex(array3) != array2[1])
				{
					continue;
				}
				Shorts.Verify(array3);
				if (Shorts.SkinOK(array3, 64) && (now == null || TattooInk.SameOutsideParts(now, SkinMap.Read(array3, 64))))
				{
					when = Directory.GetCreationTime(item);
					return array3;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
			{
			}
		}
		return null;
	}

	/// <summary>
	/// Tattoo studio: copy ink from a roster or created-fighter skin onto this fighter, by body part or
	/// by drawing a box on each side. With <paramref name="preview"/>, renders the dialog with roster
	/// fighter <paramref name="previewId"/> to that PNG and closes, without saving anything.
	/// </summary>
	private void TattooStudio(string preview = null, int previewId = 58, string previewParts = null)
	{
		Fighter target = fighter;
		string game = root;
		Binary.Require(target != null && !target.Pending && target.Record == null, "Choose a created fighter with completed setup.");
		string path = Path.Combine(Path.GetDirectoryName(target.PathName), "CAFTEX.DAT");
		byte[] save = File.ReadAllBytes(path);
		Shorts.Verify(save);
		Binary.Require(Shorts.SkinOK(save, 64), "Unsupported saved skin.");
		List<TattooSource> sources = TattooSources(target);
		Binary.Require(sources.Count > 0, "No compatible skins found in this installation.");
		int partCount = TattooInk.Names.Length;
		Form dlg = new Form
		{
			Text = "Gear   /   Tattoo studio",
			Icon = this.Icon,
			Font = this.Font,
			BackColor = Ink.Page,
			ForeColor = Ink.Light,
			StartPosition = FormStartPosition.CenterParent,
			MinimumSize = new Size(1040, 720),
			Size = new Size(1220, 860)
		};
		Bitmap baseline = SkinMap.Read(save, 64).ToBitmap();
		Bitmap sourceImage = null;
		Bitmap result = null;
		try
		{
			Studio.Dark(dlg);
			InkCanvas left = new InkCanvas
			{
				Placeholder = "Choose a skin to copy from."
			};
			InkCanvas right = new InkCanvas
			{
				Skin = baseline
			};
			ComboBox choice = new ComboBox
			{
				DropDownStyle = ComboBoxStyle.DropDownList,
				FlatStyle = FlatStyle.Flat,
				BackColor = Ink.Line,
				ForeColor = Ink.Light,
				AccessibleName = "Copy ink from",
				MaxDropDownItems = 20
			};
			choice.Items.AddRange(sources.ToArray());
			RadioButton byPart = new RadioButton
			{
				Text = "Body parts",
				Checked = true,
				ForeColor = Ink.Gold
			};
			RadioButton byBox = new RadioButton
			{
				Text = "Draw a box",
				ForeColor = Ink.Gold
			};
			CheckBox[] parts = new CheckBox[partCount];
			for (int i = 0; i < partCount; i++)
			{
				parts[i] = new CheckBox
				{
					Text = TattooInk.Names[i],
					ForeColor = Ink.Light,
					AutoEllipsis = true
				};
			}
			CheckBox swap = new CheckBox
			{
				Text = "Swap sides",
				ForeColor = Ink.Light
			};
			NumericUpDown sensitivity = new NumericUpDown
			{
				Minimum = 1m,
				Maximum = 100m,
				Value = TattooInk.DefaultSensitivity,
				BackColor = Ink.Line,
				ForeColor = Ink.Light,
				AccessibleName = "Sensitivity"
			};
			NumericUpDown strength = new NumericUpDown
			{
				Minimum = 1m,
				Maximum = 100m,
				Value = TattooInk.DefaultStrength,
				BackColor = Ink.Line,
				ForeColor = Ink.Light,
				AccessibleName = "Strength"
			};
			Button inked = Btn("Select inked parts", null);
			Button clear = Btn("Clear", null);
			Button commit = Btn("Save with backup", null);
			Button[] buttons = new Button[3] { inked, clear, commit };
			foreach (Button button in buttons)
			{
				button.Dock = DockStyle.None;
			}
			commit.BackColor = Ink.Red;
			commit.Enabled = false;
			Label note = new Label
			{
				ForeColor = Ink.Gold,
				TextAlign = ContentAlignment.MiddleLeft
			};
			ToolTip hints = new ToolTip
			{
				InitialDelay = 250,
				AutoPopDelay = 15000
			};
			dlg.Disposed += delegate
			{
				hints.Dispose();
			};
			hints.SetToolTip(sensitivity, "How faint a mark still counts as ink. Lower it if body hair or shadows come across; raise it for faded or light ink.");
			hints.SetToolTip(strength, "How dark the copied ink is on this fighter.");
			hints.SetToolTip(swap, "Put each part's ink on the other side of the body, mirrored.");
			byte[] cleanSkin = CleanSkin(game, path, save, out DateTime cleanWhen);
			if (cleanSkin != null && Binary.Same(cleanSkin, save))
			{
				cleanSkin = null;
			}
			CheckBox clean = new CheckBox
			{
				Text = "Start from clean skin",
				ForeColor = Ink.Light,
				Enabled = cleanSkin != null
			};
			hints.SetToolTip(clean, (cleanSkin == null) ? "Available once the tattoo studio has changed this fighter, as long as a backup from before that still matches the face, hair and shorts line." : ("Start from the skin as it was before the first tattoo-studio change (" + cleanWhen.ToString("g") + "). New ink replaces earlier studio tattoos instead of stacking; with no parts ticked, all of them are removed. The face, hair and shorts line are unchanged."));
			Func<byte[]> baseSkin = () => (clean.Checked && cleanSkin != null) ? cleanSkin : save;
			CheckBox live = new CheckBox
			{
				Text = "Live in game",
				ForeColor = Ink.Gold
			};
			hints.SetToolTip(live, "Writes every preview straight to this fighter's save (one backup first), even while the game is running. In game, back out of the fighter screen and go back in to see the change.");
			// The game's Customize screen (also in career) builds the body from the shared base skin and, on
			// Finished, re-bakes the saved skin from it. Ink only in CAFTEX.DAT is lost then; ink also in the
			// shared skin survives. Checked by default; needs the game closed.
			CheckBox keep = new CheckBox
			{
				Text = "Keep after in-game Customize",
				ForeColor = Ink.Light,
				// Reborn's shared files are its live game files, also used online: opt in there.
				Checked = !Binary.Reborn(game)
			};
			hints.SetToolTip(keep, "Also puts this ink into the shared base skin that the game's Customize screen (in career too) builds fighters from, so pressing Finished there keeps it. The shared skin is used by every created fighter and holds the latest studio ink (earlier shared ink is replaced). Needs the game closed; a backup of the 390 MB shared file is made.");
			hints.SetToolTip(inked, "Tick every part where this skin has ink.");
			hints.SetToolTip(byBox, "Drag a box around a tattoo on the left, then drag where it goes on the right.");
			hints.SetToolTip(byPart, "Click parts on either image or tick them below. Ink keeps its place on the body.");
			List<Control> list = new List<Control> { left, right, choice, byPart, byBox, clean, swap, live, keep, sensitivity, strength, inked, clear, commit, note };
			// Live mode: what is on disk now, whether the one backup has been made, and whether the user kept it.
			byte[] onDisk = save;
			SkinMap targetMap = null;
			bool liveStarted = false;
			bool kept = false;
			Action<byte[]> writeLive = delegate(byte[] bytes)
			{
				Binary.Require(fighter == target && game == root, "The fighter changed. Reload saves and try again.");
				Binary.Require(Binary.Same(File.ReadAllBytes(path), onDisk), "The saved skin changed outside the studio (for example a shorts save). Close and reopen the studio.");
				if (Binary.Same(onDisk, bytes))
				{
					return;
				}
				if (!liveStarted)
				{
					Transactions.Apply(game, new Dictionary<string, byte[]> { { path, onDisk } }, new Dictionary<string, byte[]> { { path, bytes } }, checkGame: false, "Live tattoos from " + choice.SelectedItem, target.Name);
					liveStarted = true;
				}
				else
				{
					// The game opens the save only while loading the fighter; if it has the file open right
					// now the atomic replace is refused, so try again shortly.
					for (int attempt = 0; ; attempt++)
					{
						try
						{
							Transactions.WriteAtomic(path, bytes);
							break;
						}
						catch (IOException) when (attempt < 5)
						{
							System.Threading.Thread.Sleep(250);
						}
					}
				}
				Binary.Require(Binary.Same(File.ReadAllBytes(path), bytes), "Write verification failed.");
				onDisk = bytes;
			};
			list.AddRange(parts);
			dlg.Controls.AddRange(list.ToArray());
			SkinMap source = null;
			double[] coverage = null;
			byte[] staged = null;
			bool quiet = false;
			Timer timer = new Timer
			{
				Interval = 350
			};
			dlg.Disposed += delegate
			{
				timer.Dispose();
			};
			Func<IEnumerable<TattooPart>> chosen = () => from i in Enumerable.Range(0, partCount)
				where parts[i].Checked
				select (TattooPart)i;
			Action guides = delegate
			{
				bool flag = source != null && source.Created;
				left.Drawing = (right.Drawing = byBox.Checked);
				left.Guides = ((source != null && !source.Known) ? null : Enumerable.Range(0, partCount).Select((int i) => TattooInk.Box(flag, (TattooPart)i)).ToArray());
				left.GuideOn = parts.Select((CheckBox p) => p.Checked).ToArray();
				left.GuideNames = TattooInk.Names;
				right.Guides = Enumerable.Range(0, partCount).Select((int i) => TattooInk.Box(created: true, (TattooPart)i)).ToArray();
				right.GuideOn = Enumerable.Range(0, partCount).Select((int i) => parts[(int)(swap.Checked ? TattooInk.Partner((TattooPart)i) : ((TattooPart)i))].Checked).ToArray();
				right.GuideNames = TattooInk.Names;
				for (int j = 0; j < partCount; j++)
				{
					parts[j].Enabled = byPart.Checked && source != null;
					parts[j].Text = TattooInk.Names[j] + ((coverage == null) ? "" : ("   " + ((coverage[j] >= TattooInk.AutoSelect) ? ((coverage[j] < 0.01) ? "<1%" : ((int)Math.Round(coverage[j] * 100.0) + "%")) : "–")));
					parts[j].ForeColor = ((coverage != null && coverage[j] >= TattooInk.AutoSelectFor((TattooPart)j)) ? Ink.Gold : Ink.Light);
				}
				inked.Enabled = byPart.Checked && coverage != null;
				left.Invalidate();
				right.Invalidate();
			};
			Action reset = delegate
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
			};
			Action run = delegate
			{
				timer.Stop();
				reset();
				if (source == null)
				{
					note.Text = "Choose a skin to copy from.";
					return;
				}
				if (byPart.Checked && !chosen().Any() && clean.Checked && cleanSkin != null)
				{
					// Clean skin with nothing ticked: remove every tattoo-studio change.
					staged = cleanSkin;
					result = SkinMap.Read(staged, 64).ToBitmap();
					right.Skin = result;
					right.Invalidate();
					commit.Enabled = true;
					note.Text = "Preview: the clean skin from " + cleanWhen.ToString("g") + ", with every tattoo-studio change removed.";
					if (live.Checked)
					{
						try
						{
							writeLive(staged);
							note.Text = "LIVE   /   Clean skin written to " + target.Name + "'s save. In game, back out of the fighter screen and go back in to see it.";
						}
						catch (Exception ex8)
						{
							note.Text = "Live update failed: " + ex8.Message;
						}
					}
					return;
				}
				if (byPart.Checked && !chosen().Any())
				{
					note.Text = ((coverage != null && Enumerable.Range(0, partCount).All((int c) => coverage[c] < TattooInk.AutoSelectFor((TattooPart)c))) ? "No clear ink found on this skin's body. Tick parts to copy faint marks anyway, or choose another skin." : "Click the parts to copy, on either image or below.");
					return;
				}
				if (byBox.Checked && !source.Known && (left.Area.Width < 12 || right.Area.Width < 12))
				{
					note.Text = "This skin uses an older layout, so body parts can't be matched. Drag a box around a tattoo on the left, then drag where it goes on the right.";
					return;
				}
				try
				{
					dlg.UseWaitCursor = true;
					int num;
					if (byPart.Checked)
					{
						staged = TattooInk.Apply(baseSkin(), source, chosen().ToList(), (int)sensitivity.Value, (int)strength.Value, swap.Checked, out num);
					}
					else
					{
						Binary.Require(left.Area.Width >= 12 && left.Area.Height >= 12 && right.Area.Width >= 12 && right.Area.Height >= 12, "Drag a box around a tattoo on the left, then drag where it goes on the right.");
						staged = TattooInk.Area(baseSkin(), source, left.Area, right.Area, (int)sensitivity.Value, (int)strength.Value, swap.Checked);
						num = -1;
					}
					result = SkinMap.Read(staged, 64).ToBitmap();
					right.Skin = result;
					commit.Enabled = true;
					note.Text = "Preview on " + target.Name + ((num > 0) ? ("   /   " + num.ToString("N0") + " pixels of ink") : "") + ". Saving makes a backup first" + (keep.Checked ? " and also keeps the ink through in-game Customize." : ".");
					if (byPart.Checked)
					{
						// Ink is added on top of what is there, so copying onto an inked part darkens it twice.
						targetMap = targetMap ?? SkinMap.Read(baseSkin(), 64);
						string[] array5 = (from p in chosen()
							let d = swap.Checked ? TattooInk.Partner(p) : p
							where TattooInk.ExtractPart(targetMap, d, (int)sensitivity.Value).Coverage >= TattooInk.AutoSelectFor(d)
							select TattooInk.Names[(int)d]).Distinct().ToArray();
						if (array5.Length != 0)
						{
							note.Text = target.Name + " already has ink on: " + string.Join(", ", array5) + ". New ink goes on top of it; restore a backup first to start clean.";
						}
					}
					if (live.Checked)
					{
						try
						{
							writeLive(staged);
							note.Text = "LIVE   /   " + ((num > 0) ? (num.ToString("N0") + " pixels of ink written to ") : "Written to ") + target.Name + "'s save. In game, back out of the fighter screen and go back in to see it.";
						}
						catch (Exception ex4)
						{
							note.Text = "Live update failed: " + ex4.Message;
						}
					}
				}
				catch (Exception ex)
				{
					staged = null;
					note.Text = ex.Message;
				}
				finally
				{
					dlg.UseWaitCursor = false;
					right.Invalidate();
				}
			};
			Action schedule = delegate
			{
				reset();
				guides();
				if (!quiet)
				{
					timer.Stop();
					timer.Start();
				}
			};
			timer.Tick += delegate
			{
				run();
			};
			Action<bool> measure = delegate(bool pick)
			{
				coverage = ((source == null) ? null : TattooInk.Coverage(source, (int)sensitivity.Value));
				if (pick && coverage != null)
				{
					quiet = true;
					for (int k = 0; k < partCount; k++)
					{
						parts[k].Checked = coverage[k] >= TattooInk.AutoSelectFor((TattooPart)k);
					}
					quiet = false;
				}
			};
			choice.SelectedIndexChanged += delegate
			{
				reset();
				source = null;
				coverage = null;
				left.Skin = null;
				left.Area = Rectangle.Empty;
				if (sourceImage != null)
				{
					sourceImage.Dispose();
					sourceImage = null;
				}
				try
				{
					dlg.UseWaitCursor = true;
					source = SkinMap.Read(((TattooSource)choice.SelectedItem).Load(), 0);
					sourceImage = source.ToBitmap();
					left.Skin = sourceImage;
					byPart.Enabled = source.Known;
					if (!source.Known)
					{
						quiet = true;
						byBox.Checked = true;
						quiet = false;
					}
					measure(true);
				}
				catch (Exception ex2)
				{
					note.Text = ex2.Message;
				}
				finally
				{
					dlg.UseWaitCursor = false;
				}
				schedule();
			};
			foreach (CheckBox part in parts)
			{
				part.CheckedChanged += delegate
				{
					schedule();
				};
			}
			left.GuideClicked = delegate(int i)
			{
				parts[i].Checked = !parts[i].Checked;
			};
			right.GuideClicked = delegate(int i)
			{
				int num2 = (int)(swap.Checked ? TattooInk.Partner((TattooPart)i) : ((TattooPart)i));
				parts[num2].Checked = !parts[num2].Checked;
			};
			left.Changed = (right.Changed = delegate
			{
				schedule();
			});
			byPart.CheckedChanged += delegate
			{
				schedule();
			};
			swap.CheckedChanged += delegate
			{
				schedule();
			};
			clean.CheckedChanged += delegate
			{
				targetMap = null;
				schedule();
			};
			strength.ValueChanged += delegate
			{
				schedule();
			};
			sensitivity.ValueChanged += delegate
			{
				measure(false);
				schedule();
			};
			inked.Click += delegate
			{
				measure(true);
				schedule();
			};
			clear.Click += delegate
			{
				quiet = true;
				CheckBox[] array2 = parts;
				foreach (CheckBox checkBox in array2)
				{
					checkBox.Checked = false;
				}
				quiet = false;
				left.Area = (right.Area = Rectangle.Empty);
				schedule();
				timer.Stop();
				note.Text = (byPart.Checked ? "Click the parts to copy, on either image." : "Drag a box around a tattoo on the left, then drag where it goes on the right.");
			};
			live.CheckedChanged += delegate
			{
				commit.Text = (live.Checked ? "Keep live tattoos" : "Save with backup");
				if (live.Checked)
				{
					if (staged != null)
					{
						try
						{
							writeLive(staged);
							note.Text = "LIVE   /   Written to " + target.Name + "'s save. In game, back out of the fighter screen and go back in to see it.";
						}
						catch (Exception ex5)
						{
							note.Text = "Live update failed: " + ex5.Message;
						}
					}
					else
					{
						note.Text = "LIVE   /   Each preview is written to " + target.Name + "'s save as you go.";
					}
				}
				else if (liveStarted && !Binary.Same(onDisk, save) && MessageBox.Show(dlg, "Put " + target.Name + "'s original skin back now?", "Live tattoos", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					try
					{
						writeLive(save);
						note.Text = "Live off. The original skin is back in the save.";
					}
					catch (Exception ex6)
					{
						note.Text = "Could not put the original back: " + ex6.Message;
					}
				}
			};
			commit.Click += delegate
			{
				try
				{
					Binary.Require(staged != null && fighter == target && game == root && Binary.Same(File.ReadAllBytes(target.PathName), target.Caf), "The fighter changed. Reload saves and try again.");
					if (live.Checked)
					{
						writeLive(staged);
						kept = true;
						status.Text = "Live tattoos kept on " + target.Name + ".";
						dlg.DialogResult = DialogResult.OK;
						return;
					}
					Binary.Require(Binary.Same(File.ReadAllBytes(path), onDisk), "The saved skin changed outside the studio. Close and reopen the studio.");
					bool running = GameEdition.Running();
					bool shared = keep.Checked && !running;
					string question = "Save these tattoos to " + target.Name + "? A backup is made first." + (shared ? "\n\nThe ink also goes into the shared base skin, so the game's Customize screen (career included) shows it and Finished keeps it. Every created fighter is built on that skin." : "\n\nOnly the saved skin changes. Pressing Finished in the game's Customize screen rebuilds it and drops this ink" + (keep.Checked ? " (close the game first to keep it through Customize)." : ".")) + (running ? "\n\nThe game is running: back out of the fighter screen and go back in to see the change." : "");
					if (MessageBox.Show(dlg, question, "Save tattoos", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
					{
						Dictionary<string, byte[]> expected = new Dictionary<string, byte[]> { { path, onDisk } };
						Dictionary<string, byte[]> next = new Dictionary<string, byte[]> { { path, staged } };
						if (shared)
						{
							dlg.UseWaitCursor = true;
							Application.DoEvents();
							// The same ink, stamped on the game's own base skin; with nothing ticked (clean skin) the shared parts go back to stock.
							bool any = byPart.Checked ? chosen().Any() : (left.Area.Width >= 12 && right.Area.Width >= 12);
							SkinMap src = source;
							List<TattooPart> picked = chosen().ToList();
							int sens = (int)sensitivity.Value;
							int str = (int)strength.Value;
							bool mirror = swap.Checked;
							bool parts = byPart.Checked;
							Rectangle from = left.Area;
							Rectangle to = right.Area;
							Func<byte[], byte[]> stamp = (!any || src == null) ? null : ((Func<byte[], byte[]>)((byte[] atlas) => parts ? TattooInk.Apply(atlas, src, picked, sens, str, mirror) : TattooInk.Area(atlas, src, from, to, sens, str, mirror)));
							List<int> inkParts = parts ? picked.Select((TattooPart p) => CareerLook.PartIndex(mirror ? TattooInk.Partner(p) : p)).Distinct().ToList() : CareerLook.InkParts.ToList();
							byte[] sharedBefore;
							byte[] sharedAfter = CareerLook.Skin(game, stamp, inkParts, out sharedBefore);
							string key = CareerLook.ArchivePath(game);
							CareerLook.KeepOriginal(game);
							expected[key] = sharedBefore;
							next[key] = sharedAfter;
						}
						// Safe with the game running: the write is an atomic replace, refused if the game has the file open.
						string text = Transactions.Apply(game, expected, next, checkGame: false, "Tattoos from " + choice.SelectedItem, target.Name);
						onDisk = staged;
						kept = true;
						status.Text = ((text == null) ? "No changes." : ("Tattoos saved to " + target.Name + (shared ? " and the shared base skin" : "") + ". Backup  /  " + Path.GetFileName(text)));
						dlg.DialogResult = DialogResult.OK;
					}
				}
				catch (Exception ex3)
				{
					MessageBox.Show(dlg, ex3.Message, "Save tattoos");
				}
			};
			dlg.FormClosing += delegate(object sender, FormClosingEventArgs e)
			{
				if (!liveStarted || kept || Binary.Same(onDisk, save))
				{
					return;
				}
				DialogResult dialogResult = MessageBox.Show(dlg, "Keep the live tattoos on " + target.Name + "?\n\nNo puts the original skin back.", "Live tattoos", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Cancel)
				{
					e.Cancel = true;
					return;
				}
				if (dialogResult == DialogResult.Yes)
				{
					kept = true;
					return;
				}
				try
				{
					writeLive(save);
				}
				catch (Exception ex7)
				{
					MessageBox.Show(dlg, "Could not put the original skin back: " + ex7.Message + "\n\nUse Restore backup on the Backups page.", "Live tattoos");
				}
			};
			Action layout = delegate
			{
				int width = dlg.ClientSize.Width;
				int height = dlg.ClientSize.Height;
				int num3 = width / 2;
				choice.SetBounds(20, 50, num3 - 30, 28);
				byPart.SetBounds(num3 + 10, 50, 120, 28);
				byBox.SetBounds(num3 + 135, 50, 130, 28);
				clean.SetBounds(num3 + 275, 50, Math.Max(120, num3 - 295), 28);
				left.SetBounds(20, 88, num3 - 30, height - 88 - 196);
				right.SetBounds(num3 + 10, 88, num3 - 30, height - 88 - 196);
				int num4 = (width - 40) / partCount;
				for (int l = 0; l < partCount; l++)
				{
					parts[l].SetBounds(20 + l * num4, height - 196 + 8, num4 - 6, 28);
				}
				sensitivity.SetBounds(118, height - 148, 64, 28);
				strength.SetBounds(282, height - 148, 64, 28);
				swap.SetBounds(372, height - 148, 128, 28);
				live.SetBounds(506, height - 148, 140, 28);
				keep.SetBounds(20, height - 108, 300, 28);
				inked.SetBounds(width - 540, height - 152, 160, 36);
				clear.SetBounds(width - 372, height - 152, 100, 36);
				commit.SetBounds(width - 264, height - 152, 244, 36);
				note.SetBounds(330, height - 112, width - 350, 48);
				dlg.Invalidate();
			};
			dlg.Paint += delegate(object sender, PaintEventArgs e)
			{
				int width2 = dlg.ClientSize.Width;
				int height2 = dlg.ClientSize.Height;
				Studio.Display(e.Graphics, "01   COPY INK FROM", new Rectangle(20, 14, width2 / 2 - 35, 26), Ink.Light);
				Studio.Display(e.Graphics, "02   RESULT ON " + target.Name.ToUpperInvariant(), new Rectangle(width2 / 2 + 10, 14, width2 / 2 - 35, 26), Ink.Light);
				Ink.Type(e.Graphics, "Sensitivity", "Segoe UI", 14f, Ink.Light, new Rectangle(20, height2 - 148, 96, 28), 0, 0);
				Ink.Type(e.Graphics, "Strength %", "Segoe UI", 14f, Ink.Light, new Rectangle(192, height2 - 148, 90, 28), 0, 0);
				Ink.Type(e.Graphics, "Created fighters only   /   The face is never changed   /   Left and right are the fighter's own sides", "Segoe UI", 12f, Ink.Dim, new Rectangle(20, height2 - 48, width2 - 40, 28), 0, 0);
			};
			dlg.Resize += delegate
			{
				layout();
			};
			layout();
			guides();
			note.Text = "Choose a skin to copy from.";
			TattooSource tattooSource = sources.FirstOrDefault((TattooSource s) => s.Id == previewId) ?? sources.FirstOrDefault((TattooSource s) => s.Id == 58) ?? sources[0];
			if (preview != null)
			{
				dlg.StartPosition = FormStartPosition.Manual;
				dlg.Location = new Point(0, 0);
				dlg.Show(this);
				choice.SelectedItem = tattooSource;
				// previewParts: part digits ("01" = both arms), "s" to swap sides,
				// or "box:x,y,w,h:x,y,w,h" for a box copy from source to target.
				if (previewParts != null)
				{
					quiet = true;
					if (previewParts.StartsWith("box:", StringComparison.Ordinal))
					{
						string[] array3 = previewParts.Split(':');
						Func<string, Rectangle> func = delegate(string s)
						{
							int[] array4 = s.Split(',').Select(int.Parse).ToArray();
							return new Rectangle(array4[0], array4[1], array4[2], array4[3]);
						};
						byBox.Checked = true;
						left.Area = func(array3[1]);
						right.Area = func(array3[2]);
					}
					else
					{
						for (int m = 0; m < partCount; m++)
						{
							parts[m].Checked = previewParts.Contains(m.ToString());
						}
						swap.Checked = previewParts.Contains("s");
						clean.Checked = previewParts.Contains("c") && clean.Enabled;
					}
					quiet = false;
				}
				run();
				guides();
				Application.DoEvents();
				using (Bitmap bitmap = new Bitmap(dlg.Width, dlg.Height))
				{
					dlg.DrawToBitmap(bitmap, new Rectangle(0, 0, dlg.Width, dlg.Height));
					bitmap.Save(preview);
				}
				if (staged != null)
				{
					File.WriteAllBytes(Path.ChangeExtension(preview, ".caftex"), staged);
				}
				dlg.Close();
				return;
			}
			choice.SelectedItem = tattooSource;
			if (dlg.ShowDialog(this) == DialogResult.OK || kept || !Binary.Same(onDisk, save))
			{
				ResetGear();
			}
		}
		finally
		{
			dlg.Dispose();
			baseline.Dispose();
			sourceImage?.Dispose();
			result?.Dispose();
		}
	}

	/// <summary>Renders the tattoo studio for <c>--preview-tattoo</c>. Writes only the PNG (and the staged texture beside it).</summary>
	public void TattooPreview(string png, int id, string parts)
	{
		TattooStudio(png, id, parts);
	}
}
