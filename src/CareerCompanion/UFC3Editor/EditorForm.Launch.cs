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

	private string LaunchPreference()
	{
		return Path.Combine(root, "UFC3-Editor-Settings", "skip-launch-checklist.txt");
	}

	private string PackLabel()
	{
		string path = Path.Combine(root, "mods");
		if (!File.Exists(Path.Combine(path, "ufc3_modpack.marker")))
		{
			return "No pack detected";
		}
		string path2 = Path.Combine(path, "modpack-installed.json");
		if (File.Exists(path2))
		{
			string input = string.Join("\n", File.ReadLines(path2).Take(8));
			MatchCollection matchCollection = Regex.Matches(input, "\"(name|version)\"\\s*:\\s*\"([^\"]+)\"");
			if (matchCollection.Count >= 2)
			{
				return matchCollection[0].Groups[2].Value + "   " + matchCollection[1].Groups[2].Value;
			}
		}
		return "Mod pack detected";
	}

	private ProcessStartInfo GamePlan()
	{
		Transactions.GameClosed();
		Binary.Require(!string.IsNullOrEmpty(root) && !Binary.Reborn(root) && Directory.Exists(Path.Combine(root, "userdata")) && File.Exists(Path.Combine(root, "assets", "default.xex")), "Choose a native Recomp installation and run the game once.");
		string text = Standalone.Active(root);
		bool flag = text != "Current mods";
		string text2 = (flag ? text : League.Current(root));
		string text3 = root.TrimEnd(new char[1] { '\\' }).Replace('\\', '/');
		if (text2 == "WFA")
		{
			Binary.Require(!File.Exists(Binary.Target(root, "DAT\\stage\\u3cc-venue.txt")), "WFA has a leftover arena request. Restore WFA in Arenas & events.");
			string text4 = Path.Combine(root, "ufc3.exe");
			Binary.Require(File.Exists(text4), "The original ufc3.exe is missing.");
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text4, RecompConfig.LaunchArguments(root, RecompConfig.ReadLines(root)));
			processStartInfo.WorkingDirectory = root;
			processStartInfo.UseShellExecute = false;
			return processStartInfo;
		}
		Binary.Require(text2 == "Strikeforce" || text2 == "WEC", "Unrecognised promotion. Check Arenas & events before launching.");
		string text5 = ArenaGame();
		if (flag)
		{
			Standalone.Verify(root, text2);
		}
		else
		{
			League.Install(root, text2, check: true, verify: true);
		}
		string text6 = (flag ? Standalone.Folder(root, text2) : root).Replace('\\', '/') + "/mods";
		ProcessStartInfo processStartInfo2 = new ProcessStartInfo(text5, "\"--game_data_root=" + text3 + "/assets\" \"--user_data_root=" + text3 + "/userdata\" \"--mods_root=" + text6 + "\" \"--mods_enabled=true\" \"--ufc3_extra_venues=true\"");
		processStartInfo2.WorkingDirectory = Path.GetDirectoryName(text5);
		processStartInfo2.UseShellExecute = false;
		return processStartInfo2;
	}

	private bool LaunchPanel(ProcessStartInfo plan, string preview)
	{
		LinkLabelLinkClickedEventHandler val = null;
		bool flag = plan == null;
		string path = LaunchPreference();
		Form val2 = new Form();
		val2.Text = (flag ? "Companion options" : "Launch game");
		val2.ClientSize = new Size(550, flag ? 285 : 458);
		val2.FormBorderStyle = (FormBorderStyle)3;
		val2.MaximizeBox = false;
		val2.MinimizeBox = false;
		val2.StartPosition = (FormStartPosition)4;
		val2.BackColor = Ink.Page;
		val2.ForeColor = Ink.Light;
		val2.Font = this.Font;
		val2.Icon = this.Icon;
		Form f = val2;
		try
		{
			Action<string, int, int, int, Color> action = delegate(string text, int x, int top, int w, Color color)
			{
				Control.ControlCollection controls3 = f.Controls;
				Label val14 = new Label();
				val14.Left = x;
				val14.Top = top;
				val14.Width = w;
				val14.Height = 27;
				val14.Text = text;
				val14.ForeColor = color;
				val14.AutoEllipsis = true;
				val14.TextAlign = (ContentAlignment)16;
				controls3.Add(val14);
			};
			Control.ControlCollection controls = f.Controls;
			Panel val3 = new Panel();
			val3.BackColor = Ink.Red;
			val3.Left = 0;
			val3.Top = 0;
			val3.Height = 4;
			val3.Width = 550;
			controls.Add(val3);
			Control.ControlCollection controls2 = f.Controls;
			Label val4 = new Label();
			val4.Text = (flag ? "COMPANION OPTIONS" : "GAME CHECK");
			Theme.UseDisplay(val4, 21f);
			val4.Left = 24;
			val4.Top = 18;
			val4.Height = 42;
			val4.Width = 260;
			controls2.Add(val4);
			if (flag)
			{
				string text2 = Standalone.Active(root);
				action("Launch profile    /    " + text2, 26, 68, 300, Ink.Gold);
				Button val5 = Btn("Arena library", delegate
				{
					Guard(delegate
					{
						f.Close();
						this.BeginInvoke((Action)delegate
						{
							Guard(delegate
							{
								ArenaLibrary();
							});
						});
					});
				});
				val5.Dock = 0;
				val5.SetBounds(350, 64, 174, 36);
				val5.Enabled = !Binary.Reborn(root);
				f.Controls.Add(val5);
				CheckBox updates = new CheckBox
				{
					Text = "Look for updates on GitHub once a day",
					Bounds = new Rectangle(26, 112, 505, 25),
					Checked = Updater.Automatic,
					ForeColor = Ink.Light
				};
				updates.CheckedChanged += delegate
				{
					Updater.Automatic = updates.Checked;
				};
				f.Controls.Add(updates);
			}
			if (!flag)
			{
				string text3 = Standalone.Active(root);
				bool flag2 = text3 != "Current mods";
				string text4 = (flag2 ? text3 : League.Current(root));
				bool flag3 = text4 == "WFA";
				string[] array = new string[6] { "Game", "Mod pack", "Promotion", "3D arena patch", "Strikeforce", "WEC" };
				string[] array2 = new string[6]
				{
					flag3 ? "Original Recomp" : "Arena-enabled Recomp",
					flag2 ? "Standalone   /   other mods skipped" : PackLabel(),
					flag3 ? "WFA   /   original venue" : (text4 + "   /   files checked"),
					(!flag3) ? "Ready for this launch" : (File.Exists(Path.Combine(root, "CareerCompanion", "Native", "ufc3.exe")) ? "Installed, inactive" : "Not needed for WFA"),
					"",
					""
				};
				for (int i = 4; i < 6; i++)
				{
					try
					{
						Bitmap val6 = League.Badge(flag2 ? Standalone.Folder(root, array[i]) : root, array[i]);
						try
						{
							array2[i] = (flag2 ? "Private copy" : "Venue files verified");
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					}
					catch (Exception)
					{
						array2[i] = "Optional files missing";
					}
				}
				for (int j = 0; j < 6; j++)
				{
					action(array[j], 26, 65 + j * 38, 165, Ink.Dim);
					action(array2[j], 194, 65 + j * 38, 335, (array2[j] == "Optional files missing") ? Ink.Gold : Ink.Light);
				}
				action(flag2 ? "Shared saves   /   Use only base-roster compatible careers" : (flag3 ? "ufc3.exe    /    Original game" : "CareerCompanion\\Native\\ufc3.exe    /    Original saves and mods"), 26, 295, 505, Ink.Gold);
			}
			LinkLabel val7 = new LinkLabel();
			val7.Text = "What do these checks mean?";
			val7.LinkColor = Ink.Gold;
			val7.ActiveLinkColor = Color.White;
			val7.Left = 286;
			val7.Top = 26;
			val7.Width = 238;
			val7.Height = 28;
			val7.TextAlign = (ContentAlignment)64;
			LinkLabel val8 = val7;
			if (val == null)
			{
				val = delegate
				{
					CheckHelp();
				};
			}
			val8.LinkClicked += val;
			f.Controls.Add(val8);
			val8.BringToFront();
			int num = f.ClientSize.Height - 119;
			CheckBox val9 = new CheckBox();
			val9.Text = "Show this checklist before launching the game";
			val9.Left = 26;
			val9.Top = num;
			val9.Width = 505;
			val9.Height = 25;
			val9.Checked = !File.Exists(path);
			val9.ForeColor = Ink.Light;
			CheckBox val10 = val9;
			f.Controls.Add(val10);
			action("Compatibility checks always run. This setting applies to this game folder.", 26, num + 24, 510, Ink.Dim);
			Button val11 = Btn(flag ? "Save options" : "Launch game", null);
			val11.Dock = 0;
			val11.BackColor = Ink.Red;
			val11.ForeColor = Color.White;
			val11.SetBounds(350, num + 63, 174, 37);
			val11.DialogResult = (DialogResult)1;
			f.Controls.Add(val11);
			f.AcceptButton = val11;
			Button val12 = Btn("Cancel", null);
			val12.Dock = 0;
			val12.SetBounds(215, num + 63, 125, 37);
			val12.DialogResult = (DialogResult)2;
			f.Controls.Add(val12);
			f.CancelButton = val12;
			if (preview != null)
			{
				f.Show();
				Application.DoEvents();
				Bitmap val13 = new Bitmap(f.Width, f.Height);
				try
				{
					f.DrawToBitmap(val13, new Rectangle(0, 0, val13.Width, val13.Height));
					val13.Save(preview);
				}
				finally
				{
					((IDisposable)val13)?.Dispose();
				}
				f.Close();
				return false;
			}
			if ((int)f.ShowDialog(this) != 1)
			{
				return false;
			}
			if (val10.Checked)
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			else if (!File.Exists(path))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				File.WriteAllText(path, "skip");
			}
			return true;
		}
		finally
		{
			if (f != null)
			{
				((IDisposable)f).Dispose();
			}
		}
	}

	private void LaunchArena()
	{
		if ((PendingFighterEdits() || PendingBackgroundEdits()) && (int)MessageBox.Show(this, "Unsaved changes will not appear in the game. Launch with your last saved data?", "Launch game", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		if (Binary.Reborn(root))
		{
			Transactions.GameClosed();
			string text = GameEdition.IsMons(root) ? root : null;
			if (text != null && !GameEdition.MonsSources().Any((string x) => string.Equals(Path.GetFullPath(x).TrimEnd('\\'), text, StringComparison.OrdinalIgnoreCase)))
			{
				MessageBox.Show(this, "UFC3MONS isn't set to this Reborn folder. Choose it in Launcher-Config.exe, or it will start another game.", "Launch game");
			}
			Process.Start(GameEdition.Launch(root));
			status.Text = "Launching    /    " + GameEdition.Name(root);
			return;
		}
		ProcessStartInfo processStartInfo = GamePlan();
		if (!File.Exists(LaunchPreference()))
		{
			if (!LaunchPanel(processStartInfo, null))
			{
				return;
			}
			ProcessStartInfo processStartInfo2 = GamePlan();
			Binary.Require(processStartInfo2.FileName == processStartInfo.FileName && processStartInfo2.Arguments == processStartInfo.Arguments, "Promotion changed. Review the game check again.");
		}
		Process.Start(processStartInfo);
		status.Text = "Game launched    /    " + ((Standalone.Active(root) == "Current mods") ? League.Current(root) : ("Standalone " + Standalone.Active(root)));
	}
}
