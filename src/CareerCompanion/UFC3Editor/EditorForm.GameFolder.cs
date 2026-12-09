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

	internal bool PickEdition()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("U3CC_SETUP_ROOT");
		if (!string.IsNullOrEmpty(environmentVariable) && File.Exists(Path.Combine(environmentVariable, "ufc3.exe")))
		{
			try
			{
				LoadRoot(environmentVariable);
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		ChooseFolder();
		if (!string.IsNullOrEmpty(root) && fighters != null)
		{
			return paramSource != null;
		}
		return false;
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
		menu.Items.Add("Launch game…", null, delegate
		{
			Guard(LaunchArena);
		});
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
		});
		menu.Items.Add("Remove arena patch…", null, delegate
		{
			Guard(RemoveArena);
		});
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
				MessageBox.Show(this, AppInfo.Name + " " + AppInfo.Version + "   /   Arena library\n" + (Integration.Installed ? "Installed edition" : "Portable edition") + "\n\nRecomp   " + (File.Exists(path) ? File.ReadAllText(path).Trim() : "Unknown version") + "     /     " + ((processesByName.Length > 0) ? "Running" : "Closed") + "\n" + root + "\nSHA-256   " + text + "\n\nLaunch profile   " + text2 + "\nPresentation   " + League.Current(text3) + "\nVenue request   " + (File.Exists(path3) ? File.ReadAllText(path3).Trim() : "None") + "\n" + (File.Exists(Path.Combine(root, "CareerCompanion", "Native", "ufc3.exe")) ? "Arena build detected. Verified at launch." : "Original game only. Install 3D arenas for extra venues.") + "\n\nCtrl+Shift+U   Overlay     /     Ctrl+Shift+J   Installed tray helper\nBackups   " + Path.Combine(root, "UFC3-Editor-Backups"), "About and diagnostics");
			});
		});
		menu.Items.Add("Use default Recomp folder", null, delegate
		{
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(DefaultRoot);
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
			menu.Items.Add("Reborn portrait settings…", null, delegate
			{
				Guard(ToggleXeniaReadback);
			});
		}
		menu.Items.Add("Choose another folder…", null, delegate
		{
			ChooseFolder();
		});
		menu.Closed += delegate
		{
			this.BeginInvoke(new Action((menu).Dispose));
		};
		Control val2 = (Control)sender;
		menu.Show(val2, new Point(0, 0), (ToolStripDropDownDirection)1);
	}

	private void ChooseFolder()
	{
		FolderBrowserDialog d = new FolderBrowserDialog();
		try
		{
			d.Description = "Choose the Recomp folder containing ufc3.exe";
			d.SelectedPath = rootBox.Text;
			if ((int)d.ShowDialog(this) != 1)
			{
				return;
			}
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(d.SelectedPath);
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
		string text = Path.GetFullPath(path.Trim()).TrimEnd(new char[1] { '\\' });
		Binary.Require(File.Exists(Binary.Asset(text, "DAT\\static_x.mpc")), "Select the Recomp folder containing assets.");
		Binary.Require(!Binary.Reborn(text), "This edition supports native Recomp only.");
		gameWindow = IntPtr.Zero;
		overlayNotice.Stop();
		root = text;
		PlatformControls();
		rootBox.Text = root;
		edition.Text = (Binary.Reborn(root) ? "REBORN  1.1    /    V" + AppInfo.Version : "RECOMP    /    V" + AppInfo.Version);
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
