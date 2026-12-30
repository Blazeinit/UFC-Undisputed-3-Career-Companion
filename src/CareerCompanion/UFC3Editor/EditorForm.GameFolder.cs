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

	/// <summary>
	/// Opens a game folder at start-up. The first start on a PC asks for both games ("Find your games"); after that
	/// it opens the last game without asking (see <see cref="RootMemory.Candidates"/>) and only shows the folder
	/// picker when none of them holds a game any more.
	/// </summary>
	internal bool PickEdition()
	{
		string text = null;
		IEnumerable<string> candidates = RootMemory.Candidates(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'), DefaultRoot);
		if (!RootMemory.GamesChosen() && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("U3CC_SETUP_ROOT")))
		{
			List<string> games = FindGames(firstStart: true);
			if (games == null)
			{
				return false;
			}
			string last = RootMemory.Load();
			candidates = games.Where((string x) => string.Equals(x, last, StringComparison.OrdinalIgnoreCase)).Concat(games).ToList();
		}
		foreach (string item in candidates)
		{
			try
			{
				LoadRoot(item);
				RootMemory.Save(root);
				return paramSource != null;
			}
			catch (Exception ex)
			{
				text = text ?? ex.Message;
			}
		}
		if (text != null)
		{
			MessageBox.Show(this, text + "\n\nChoose the game folder.", "Game folder");
		}
		ChooseFolder(startup: true);
		if (!string.IsNullOrEmpty(root) && fighters != null)
		{
			return paramSource != null;
		}
		return false;
	}

	/// <summary>The games on this PC, the open one ticked. Picking another one switches to it and remembers it.</summary>
	private void AddGames(ContextMenuStrip menu)
	{
		foreach (string item in GameEdition.Detect(Library, KnownGames()))
		{
			string folder = item;
			bool current = string.Equals(folder, root, StringComparison.OrdinalIgnoreCase);
			ToolStripItem toolStripItem = menu.Items.Add((current ? "✓  " : "      ") + GameEdition.Name(folder), null, delegate
			{
				Guard(delegate
				{
					SwitchGame(folder);
				});
			});
			toolStripItem.ToolTipText = folder;
			if (current)
			{
				toolStripItem.Font = new Font(this.Font, FontStyle.Bold);
			}
		}
	}

	/// <summary>For --preview-games: the menu's game list, then a switch through every game and back, one picture each.</summary>
	internal void SwitchPreview(string folder)
	{
		List<string> lines = new List<string>();
		string first = root;
		using (ContextMenuStrip menu = new ContextMenuStrip())
		{
			menu.BackColor = Ink.Card;
			menu.ForeColor = Ink.Light;
			menu.Renderer = new ToolStripProfessionalRenderer(new PopupColors());
			menu.ShowImageMargin = false;
			menu.Font = this.Font;
			AddGames(menu);
			menu.Show(this, new Point(220, 200));
			Application.DoEvents();
			using Bitmap bitmap = new Bitmap(menu.Width, menu.Height);
			menu.DrawToBitmap(bitmap, new Rectangle(0, 0, menu.Width, menu.Height));
			bitmap.Save(Path.Combine(folder, "menu.png"));
			lines.AddRange(from ToolStripItem x in menu.Items
				select x.Text.Trim() + "   " + x.ToolTipText);
		}
		List<string> games = GameEdition.Detect(Library, KnownGames());
		foreach (string item in games.Where((string x) => !string.Equals(x, first, StringComparison.OrdinalIgnoreCase)).Concat(new string[1] { first }))
		{
			SwitchGame(item, remember: false);
			Application.DoEvents();
			lines.Add("switched to " + GameEdition.Name(root) + ": " + status.Text);
			using Bitmap bitmap2 = new Bitmap(this.Width, this.Height);
			this.DrawToBitmap(bitmap2, new Rectangle(0, 0, this.Width, this.Height));
			bitmap2.Save(Path.Combine(folder, GameEdition.Kind(root) + ".png"));
		}
		File.WriteAllLines(Path.Combine(folder, "games.txt"), lines);
	}

	private void SwitchGame(string folder, bool remember = true)
	{
		if (string.Equals(folder, root, StringComparison.OrdinalIgnoreCase) || !Discard())
		{
			return;
		}
		string back = root;
		try
		{
			LoadRoot(folder);
			if (remember)
			{
				RootMemory.Save(root);
			}
		}
		catch (Exception)
		{
			// Never leave half of one game and half of another on screen.
			if (!string.IsNullOrEmpty(back) && !string.Equals(back, folder, StringComparison.OrdinalIgnoreCase))
			{
				LoadRoot(back);
			}
			throw;
		}
	}

	private void Browse(object sender, EventArgs e)
	{
		ContextMenuStrip val = new ContextMenuStrip();
		val.BackColor = Ink.Card;
		val.ForeColor = Ink.Light;
		val.Renderer = new ToolStripProfessionalRenderer(new PopupColors());
		val.ShowImageMargin = false;
		val.Font = this.Font;
		ContextMenuStrip menu = val;
		AddGames(menu);
		menu.Items.Add("Find your games…", null, delegate
		{
			Guard(delegate
			{
				List<string> games = FindGames(firstStart: false);
				if (games != null && !games.Contains(root, StringComparer.OrdinalIgnoreCase) && games.Count > 0)
				{
					SwitchGame(games[0]);
				}
			});
		});
		menu.Items.Add("Choose another folder…", null, delegate
		{
			ChooseFolder();
		});
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add("Launch game…", null, delegate
		{
			Guard(LaunchArena);
		});
		bool native = !Binary.Reborn(root);
		menu.Items.Add("Explain launch checks", null, delegate
		{
			CheckHelp();
		});
		menu.Items.Add("Arena library…", null, delegate
		{
			Guard(delegate
			{
				ArenaLibrary();
			});
		}).Enabled = native;
		menu.Items.Add("Remove arena patch…", null, delegate
		{
			Guard(RemoveArena);
		}).Enabled = native;
		menu.Items.Add("About and installation diagnostics", null, delegate
		{
			Guard(delegate
			{
				string path = Path.Combine(root, "version.txt");
				string path2 = Path.Combine(root, "ufc3.exe");
				string text = "Missing executable";
				if (File.Exists(path2))
				{
					using FileStream inputStream = File.OpenRead(path2);
					using SHA256 sHA = SHA256.Create();
					text = BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "");
				}
				Process[] processesByName = Process.GetProcessesByName("ufc3");
				Process[] array = processesByName;
				foreach (Process process in array)
				{
					process.Dispose();
				}
				string text2 = Standalone.Active(root);
				string text3 = ((text2 == "Current mods") ? root : Standalone.Folder(root, text2));
				string path3 = Binary.Target(text3, "DAT\\stage\\u3cc-venue.txt");
				MessageBox.Show(this, AppInfo.Name + " " + AppInfo.Display + "   /   Arena library\n" + (Integration.Installed ? "Installed edition" : "Portable edition") + "\n\nRecomp   " + (File.Exists(path) ? File.ReadAllText(path).Trim() : "Unknown version") + "     /     " + ((processesByName.Length > 0) ? "Running" : "Closed") + "\n" + root + "\nSHA-256   " + text + "\n\nLaunch profile   " + text2 + "\nPresentation   " + League.Current(text3) + "\nVenue request   " + (File.Exists(path3) ? File.ReadAllText(path3).Trim() : "None") + "\n" + (File.Exists(Path.Combine(root, "CareerCompanion", "Native", "ufc3.exe")) ? "Arena build detected. Verified at launch." : "Original game only. Install 3D arenas for extra venues.") + "\n\nCtrl+Shift+U   Overlay     /     Ctrl+Shift+J   Installed tray helper\nBackups   " + Path.Combine(root, "UFC3-Editor-Backups"), "About and diagnostics");
			});
		});
		menu.Items.Add("Use default Recomp folder", null, delegate
		{
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(DefaultRoot);
					RootMemory.Save(root);
				}
			});
		}).Enabled = Directory.Exists(DefaultRoot);
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add((gamepadOn ? "✓ " : "") + "Controller overlay   /   Back + Start", null, delegate
		{
			gamepadOn = !gamepadOn;
			gamepadPrior = 0;
			status.Text = (gamepadOn ? "Hold Back and tap Start to toggle, A for Mini or D-pad left/right for posts. The game also receives these inputs." : "Controller shortcuts off.");
		});
		if (Binary.Reborn(root))
		{
			menu.Items.Add("Fix fighter cards…", null, delegate { Guard(() => CardsDialog(null)); });
			menu.Items.Add("Career magazine artwork…", null, delegate { Guard(MagazineOptions); });
		}
		if (GameEdition.Kind(root) == GameKind.Reborn && GameEdition.ClientData(root) == null)
		{
			menu.Items.Add("Reborn portrait settings…", null, delegate
			{
				Guard(ToggleXeniaReadback);
			});
		}
		menu.Closed += delegate
		{
			this.BeginInvoke(new Action((menu).Dispose));
		};
		Control val2 = (Control)sender;
		menu.Show(val2, new Point(0, 0), (ToolStripDropDownDirection)1);
	}

	/// <param name="startup">At start-up nothing can have been edited yet, so there is nothing to discard.</param>
	private void ChooseFolder(bool startup = false)
	{
		FolderBrowserDialog d = new FolderBrowserDialog();
		try
		{
			d.Description = "Choose a game folder: the Recomp (with ufc3.exe), UFC3MONS, or Undisputed Reborn 1.1";
			d.SelectedPath = (string.IsNullOrEmpty(rootBox.Text) ? (RootMemory.Load() ?? (Directory.Exists(DefaultRoot) ? DefaultRoot : "")) : rootBox.Text);
			if ((int)d.ShowDialog(this) != 1)
			{
				return;
			}
			Guard(delegate
			{
				if (startup || Discard())
				{
					LoadRoot(d.SelectedPath);
					RootMemory.Save(root);
				}
			});
		}
		finally
		{
			if (d != null)
			{
				d.Dispose();
			}
		}
	}

	public void LoadRoot(string path)
	{
		string previousPath = ((this.fighter == null) ? null : this.fighter.SelectionKey);
		string text = GameEdition.Resolve(path.Trim());
		Binary.Require(text != null, "No supported game in this folder. Choose the Recomp folder (with ufc3.exe and assets), the UFC3MONS folder, or the Undisputed Reborn 1.1 folder.");
		gameWindow = IntPtr.Zero;
		overlayNotice.Stop();
		root = text;
		PlatformControls();
		rootBox.Text = root;
		edition.Text = (GameEdition.Kind(root) switch
		{
			GameKind.Mons => "UFC3MONS    /    V",
			GameKind.Reborn => "REBORN  " + GameEdition.Version(root) + "    /    V",
			_ => "RECOMP    /    V"
		}) + AppInfo.Display;
		loading = true;
		try
		{
			ReadShop();
			bgSource = null;
			paramSource = null;
			useCap.Checked = false;
			fighters.Items.Clear();
			this.fighter = null;
			stats.Rows.Clear();
			tech.Rows.Clear();
			background.Rows.Clear();
			moves.Clear();
			moveError = null;
			camps = null;
			try
			{
				moves = MoveCatalog.Load(root);
				camps = new Camps(root);
			}
			catch (Exception ex)
			{
				moveError = ex.Message;
			}
			importing = false;
			donors.Items.Clear();
			roster = null;
			preview.Rows.Clear();
			try
			{
				roster = Roster.Load(root, moves);
				foreach (Donor item in roster.Fighters.OrderBy((Donor x) => x.Name))
				{
					donors.Items.Add(item);
				}
				if (donors.Items.Count > 0)
				{
					donors.SelectedIndex = 0;
				}
			}
			catch (Exception ex2)
			{
				rosterInfo.Text = "Roster unavailable. " + ex2.Message;
			}
			banner.LoadArt(root, new string[3] { "Silva", "Jones", "St-Pierre" }.Select((string name, int i) => ((roster == null) ? null : roster.Fighters.FirstOrDefault((Donor x) => x.Name.Contains((i == 0) ? "Anderson Silva" : ((i == 1) ? "Jon Jones" : name))))?.Id ?? (i + 1)).ToArray());
			List<string> list = new List<string>();
			string path2 = Binary.Saves(root);
			if (Directory.Exists(path2))
			{
				foreach (string item2 in from f in SaveFiles(root)
					where Path.GetFileName(f).Equals("CAFPRM.DAT", StringComparison.OrdinalIgnoreCase)
					select f)
				{
					try
					{
						Fighter fighter = Fighter.Open(item2);
						fighter.PhotoFile = Path.Combine(root, "UFC3-Editor-Settings", Binary.Identity(root, fighter) + ".portrait.png");
						fighters.Items.Add(fighter);
					}
					catch (Exception ex3)
					{
						list.Add(Directory.GetParent(item2).Name + ": " + ex3.Message);
					}
				}
			}
			string p = Binary.Target(root, "DAT\\careermode\\career_background.bin");
			bgExpected = Transactions.ReadMaybe(p);
			bgSource = File.ReadAllBytes(Binary.Asset(root, "DAT\\careermode\\career_background.bin"));
			Binary.BackgroundCheck(bgSource);
			string p2 = Binary.Target(root, "DAT\\careermode\\career_param.bin");
			paramExpected = Transactions.ReadMaybe(p2);
			paramSource = File.ReadAllBytes(Binary.Asset(root, "DAT\\careermode\\career_param.bin"));
			Binary.Require(paramSource.Length == 4032, "Unsupported career_param.bin size.");
			string[] array = (string[])Labels.Clone();
			array[0] = "Strength";
			array[1] = "Speed";
			array[2] = "Cardio";
			array[3] = "Footwork";
			array[8] = Labels[10];
			array[9] = Labels[11];
			array[10] = Labels[8];
			array[11] = Labels[9];
			for (int j = 0; j < 22; j++)
			{
				object[] array2 = new object[10]
				{
					array[j],
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				for (int k = 0; k < 9; k++)
				{
					array2[k + 1] = Binary.U32(bgSource, 16 + (j * 9 + k) * 4);
				}
				background.Rows.Add(array2);
			}
			ScanCareers(list);
			if (fighters.Items.Count > 0)
			{
				fighters.SelectedItem = fighters.Items.Cast<Fighter>().FirstOrDefault((Fighter f) => f.SelectionKey == previousPath) ?? fighters.Items[0];
			}
			LoadFighter();
			dirty = false;
			if (fighters.Items.Count == 0)
			{
				tabs.SelectedIndex = 13;
			}
			status.Text = ((moveError == null) ? ("Loaded " + (fighters.Items.Count - careers.Count) + " created fighter" + ((fighters.Items.Count - careers.Count == 1) ? "" : "s") + "     /     " + ((roster != null) ? roster.Fighters.Count : 0) + " donors     /     " + careers.Count + " roster careers     /     " + moves.Count + " techniques") : ("Techniques unavailable: " + moveError));
			if (this.fighter != null && this.fighter.Pending)
			{
				status.Text = "Finish career setup and save in-game, then click Reload saves.    /    " + rosterCount() + " donors    /    " + moves.Count + " techniques";
			}
			if (list.Count > 0)
			{
				Label obj = status;
				obj.Text = obj.Text + " Skipped: " + string.Join("; ", list);
			}
			try
			{
				List<string> moved = RecompConfig.MovedFolders(root, RecompConfig.ReadLines(root));
				if (moved.Count > 0)
				{
					status.Text = "ufc3.toml moves game folders (" + string.Join("; ", moved) + "). The Companion only reads and edits userdata, assets and mods beside ufc3.exe, so edits may not reach the game. " + status.Text;
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		finally
		{
			loading = false;
		}
	}

	public void RenderPreviews(string path)
	{
		// For the README pictures: U3CC_PREVIEW_FIGHTER picks the fighter by name.
		string wanted = Environment.GetEnvironmentVariable("U3CC_PREVIEW_FIGHTER");
		Fighter chosen = string.IsNullOrEmpty(wanted) ? null : fighters.Items.OfType<Fighter>().FirstOrDefault((Fighter x) => x.Name == wanted);
		if (chosen != null && chosen != fighter)
		{
			fighters.SelectedItem = chosen;
			Application.DoEvents();
		}
		if (fighter != null && !fighter.Pending)
		{
			RatingsDialog(new Appearance.Ratings
			{
				Data = Binary.Slice(fighter.Caf, 172, 22)
			}, path + ".live.png");
			byte[] a = (byte[])(fighter.RawBank ?? fighter.Caf).Clone();
			for (int j = 0; j < 22; j++)
			{
				values[j].Text = (200 + j).ToString();
			}
			Binary.Require(Enumerable.Range(0, 22).All((int i) => Cell(stats.Rows[i], 1, 255) == 200 + i), "Rating entry failed");
			values[0].Text = "256";
			bool flag = false;
			try
			{
				Cell(stats.Rows[0], 1, 255);
			}
			catch (InvalidDataException)
			{
				flag = true;
			}
			Binary.Require(flag && Matches("Georges St-Pierre", "GSP") && Matches("Georges St-Pierre", "st pierre"), "Rating or search validation failed");
			LoadFighter();
			dirty = false;
			Binary.Require(Binary.Same(a, File.ReadAllBytes(fighter.PathName)), "Preview changed save");
		}
		if (roster != null)
		{
			donors.SelectedItem = roster.Fighters.FirstOrDefault((Donor x) => x.Name.Contains("St-Pierre"));
		}
		for (int k = 0; k < tabs.TabPages.Count; k++)
		{
			if (k == 9)
			{
				LoadFighter();
				dirty = false;
				if (fighter != null && fighter.Career)
				{
					status.Text = "Tracking the selected career. Save in-game to refresh fight history.";
				}
			}
			if (k == 2 && fighter != null && fighter.Career && donors.SelectedItem != null)
			{
				Stage(merge: false);
				foreach (DataGridViewRow item in tech.Rows)
				{
					DataGridViewRow val = item;
					val.Cells[3].Value = 3;
				}
				dirty = false;
			}
			tabs.SelectedIndex = k;
			Application.DoEvents();
			Bitmap val2 = new Bitmap(this.Width, this.Height);
			try
			{
				this.DrawToBitmap(val2, new Rectangle(0, 0, this.Width, this.Height));
				val2.Save((k == 0) ? path : Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "-" + k + ".png"));
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}
}
