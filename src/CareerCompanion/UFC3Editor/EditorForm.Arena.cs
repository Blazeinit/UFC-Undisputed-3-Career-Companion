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

	private void CheckHelp()
	{
		MessageBox.Show(this, "Game: Original Recomp runs WFA. Arena-enabled Recomp loads the career venue patch.\n\nMod pack: Current mods uses the normal mods folder. Standalone skips those files but shares your saves. Only use base-compatible careers there.\n\nPromotion: The organisation used for regular WFA events. The original launcher ignores the venue patch.\n\n3D arena patch: Not needed for WFA. For a replacement, open Arenas & events and choose Install 3D arenas.\n\nVenue files: Optional venues can be missing. Import the Dream 1.3.0 ZIP in Arena library to add a private copy. File checks cannot confirm what appears on screen.\n\nExhibition venues: Open More venues for a separate list. These do not change career events.", "What do these checks mean?", 0, (MessageBoxIcon)64);
	}

	private void MoreVenues(string preview = null)
	{
		string dir = Path.Combine(root, "mods", "DAT", "stage");
		string path = Path.Combine(dir, "venues.txt");
		string[] source = (File.Exists(path) ? (from x in File.ReadAllLines(path)
			select Regex.Replace(x.Split(new char[1] { '#' })[0].Trim(), "\\s+", " ")).ToArray() : new string[0]);
		Form val = new Form();
		val.Text = "More venues";
		val.ClientSize = new Size(708, 488);
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		val.Icon = this.Icon;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.StartPosition = (FormStartPosition)4;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form f = val;
		try
		{
			Action<string, int, int, int, Color> action = delegate(string s, int x, int y, int w, Color c)
			{
				Control.ControlCollection controls2 = f.Controls;
				Label val6 = new Label();
				val6.Left = x;
				val6.Top = y;
				val6.Width = w;
				val6.Height = 28;
				val6.Text = s;
				val6.ForeColor = c;
				val6.TextAlign = (ContentAlignment)16;
				controls2.Add(val6);
			};
			Control.ControlCollection controls = f.Controls;
			Label val2 = new Label();
			val2.Text = "EXHIBITION VENUES";
			val2.Font = new Font("Impact", 21f);
			val2.Left = 21;
			val2.Top = 14;
			val2.Width = 540;
			val2.Height = 40;
			controls.Add(val2);
			action("These venues use your normal mods folder. Career events stay unchanged.", 23, 55, 670, Ink.Dim);
			string[] array = new string[4] { "67 ufc 3 1 67 AFFLICTION", "58 pride 20 1 58 PRIDE FC", "66 pride 20 1 66 PRIDE BUSHIDO", "75 pride 20 1 75 PANCRASE 1995" };
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[1] { ' ' });
				string text = array2[0];
				string text2 = array2[2] + "00";
				if (text2.Length == 3)
				{
					text2 = "0" + text2;
				}
				string text3 = ((!source.Contains(array[i])) ? "venues.txt" : new string[3]
				{
					text2 + "_v" + text + ".pac",
					"octagon_02_v" + text + ".pac",
					text2 + "_" + text + "_octlogo.tex"
				}.FirstOrDefault(delegate(string n)
				{
					FileInfo fileInfo = new FileInfo(Path.Combine(dir, n));
					return !fileInfo.Exists || fileInfo.Length == 0;
				}));
				int num = 91 + i * 72;
				PictureBox val3 = new PictureBox();
				val3.Left = 23;
				val3.Top = num;
				val3.Width = 111;
				val3.Height = 65;
				val3.BackColor = Ink.Card;
				val3.SizeMode = (PictureBoxSizeMode)4;
				PictureBox pic = val3;
				f.Controls.Add(pic);
				string path2 = Path.Combine(dir, "venue_" + text + "_picture.dds");
				if (File.Exists(path2))
				{
					try
					{
						pic.Image = Art.Decode(File.ReadAllBytes(path2), skin: false, graphic: true);
					}
					catch (Exception)
					{
						pic.Image = null;
					}
				}
				(pic).Disposed += delegate
				{
					if (pic.Image != null)
					{
						pic.Image.Dispose();
					}
				};
				action(string.Join(" ", array2.Skip(5)), 150, num + 4, 274, Ink.Light);
				action((array2[1] == "ufc") ? "UFC exhibition" : "PRIDE exhibition", 150, num + 30, 260, Ink.Dim);
				action((text3 == null) ? "Venue files found" : ("Missing " + text3), 416, num + 15, 284, (text3 == null) ? Color.Turquoise : Ink.Gold);
				flag = flag || text3 == null;
			}
			action("Choose Exhibition in the game, then select the venue by name on the venue screen.", 23, 385, 670, Ink.Light);
			action(flag ? "Uses regular mods for this launch only." : "Enable Dream 1.3.0 in the original launcher first.", 23, 432, 430, Ink.Dim);
			Button val4 = Btn("Launch regular game", null);
			val4.Dock = 0;
			val4.SetBounds(476, 428, 209, 38);
			val4.Enabled = flag;
			val4.BackColor = Ink.Red;
			val4.ForeColor = Color.White;
			f.Controls.Add(val4);
			val4.Click += delegate
			{
				Guard(delegate
				{
					Transactions.GameClosed();
					if ((int)MessageBox.Show(f, "Start original Recomp with regular mods for Exhibition? Your saved career launch profile stays unchanged. Select the venue in-game.", "Launch exhibition", (MessageBoxButtons)1) == 1)
					{
						Process.Start(new ProcessStartInfo(Path.Combine(root, "ufc3.exe"), "--mods_enabled=true --ufc3_extra_venues=true")
						{
							WorkingDirectory = root,
							UseShellExecute = false
						});
						f.Close();
					}
				});
			};
			if (preview == null)
			{
				f.ShowDialog(this);
				return;
			}
			f.Show();
			Application.DoEvents();
			Bitmap val5 = new Bitmap(f.Width, f.Height);
			try
			{
				f.DrawToBitmap(val5, new Rectangle(0, 0, val5.Width, val5.Height));
				val5.Save(preview);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			f.Close();
		}
		finally
		{
			if (f != null)
			{
				((IDisposable)f).Dispose();
			}
		}
	}

	private void ArenaLibrary(string preview = null)
	{
		string game = root;
		Form val = new Form();
		val.Text = "Arena library";
		val.ClientSize = new Size(700, 486);
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		val.Icon = this.Icon;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.StartPosition = (FormStartPosition)4;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form f = val;
		try
		{
			Func<string, int, int, int, int, Label> func = delegate(string text, int x, int y, int w, int h)
			{
				Label val8 = new Label();
				val8.Text = text;
				val8.Left = x;
				val8.Top = y;
				val8.Width = w;
				val8.Height = h;
				val8.ForeColor = Ink.Light;
				val8.TextAlign = (ContentAlignment)16;
				Label val9 = val8;
				f.Controls.Add(val9);
				return val9;
			};
			Func<string, int, int, int, Button> func2 = delegate(string text, int x, int y, int w)
			{
				Button val7 = Btn(text, null);
				val7.Dock = 0;
				val7.SetBounds(x, y, w, 34);
				f.Controls.Add(val7);
				return val7;
			};
			func("ARENA LIBRARY", 22, 11, 400, 45).Font = new Font("Impact", 22f);
			Label active = func("", 310, 15, 366, 38);
			active.TextAlign = (ContentAlignment)64;
			active.ForeColor = Ink.Gold;
			func("Choose one venue to play without Dream. Standalone uses your original saves and skips all other mod overrides. Back up userdata before switching rosters.", 24, 58, 650, 50).ForeColor = Ink.Dim;
			Button normal = func2("Use current mods", 478, 113, 196);
			func("Use your usual mod folder and applied promotion.", 24, 111, 439, 38);
			Label progress = func("", 24, 393, 491, 72);
			progress.ForeColor = Ink.Gold;
			Button val2 = func2("Done", 536, 412, 138);
			val2.DialogResult = (DialogResult)1;
			f.CancelButton = val2;
			bool busy = false;
			f.FormClosing += delegate (object sender, FormClosingEventArgs e)
			{
				(e).Cancel = busy;
			};
			List<PictureBox> list = new List<PictureBox>();
			List<Action> updates = new List<Action>();
			Action refresh = delegate
			{
				string text3 = Standalone.Active(game);
				active.Text = "LAUNCH   /   " + text3.ToUpperInvariant();
				normal.Enabled = text3 != "Current mods";
				foreach (Action item in updates)
				{
					item();
				}
			};
			normal.Click += delegate
			{
				Guard(delegate
				{
					Standalone.Select(game, "Current mods");
					refresh();
					progress.Text = "Launch game now uses your normal mod folder.";
				});
			};
			for (int i = 0; i < 2; i++)
			{
				string name = ((i == 0) ? "Strikeforce" : "WEC");
				int num = 164 + i * 114;
				PictureBox val3 = new PictureBox();
				val3.Left = 24;
				val3.Top = num;
				val3.Width = 136;
				val3.Height = 96;
				val3.SizeMode = (PictureBoxSizeMode)4;
				val3.BackColor = Ink.Card;
				PictureBox art = val3;
				list.Add(art);
				f.Controls.Add(art);
				func(name.ToUpperInvariant(), 174, num, 175, 34).Font = new Font("Impact", 16f);
				Label state = func("", 351, num, 320, 34);
				state.ForeColor = Ink.Dim;
				state.TextAlign = (ContentAlignment)64;
				Button import = func2("Import files", 174, num + 44, 126);
				Button zip = func2("Import ZIP", 306, num + 44, 114);
				Button use = func2("Use arena", 426, num + 44, 126);
				use.BackColor = Ink.Red;
				use.ForeColor = Color.White;
				Button remove = func2("Remove", 558, num + 44, 116);
				updates.Add(delegate
				{
					bool flag = Standalone.Exists(game, name);
					state.Text = (flag ? ("LOCAL COPY    /    " + ((Standalone.Active(game) == name) ? "SELECTED" : "INSTALLED")) : "NO LOCAL COPY");
					import.Text = (flag ? "Repair files" : "Import files");
					zip.Text = (flag ? "Repair ZIP" : "Import ZIP");
					remove.Enabled = flag;
					use.Enabled = flag;
					if (art.Image != null)
					{
						art.Image.Dispose();
						art.Image = null;
					}
					try
					{
						art.Image = League.Badge(flag ? Standalone.Folder(game, name) : game, name);
					}
					catch (IOException)
					{
					}
					catch (InvalidDataException)
					{
					}
					catch (ArgumentException)
					{
					}
				});
				Action<string> run = delegate(string archive)
				{
					if ((int)MessageBox.Show(f, "Copy " + name + " from " + (archive ?? Path.Combine(game, "mods")) + "?\n\nThis builds a private arena profile. The source pack and original game files stay unchanged.", "Arena library", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
					{
						busy = true;
						foreach (Button item2 in f.Controls.OfType<Button>())
						{
							item2.Enabled = false;
						}
						BackgroundWorker worker = new BackgroundWorker
						{
							WorkerReportsProgress = true
						};
						worker.DoWork += delegate(object o, DoWorkEventArgs args)
						{
							args.Result = Standalone.Import(game, name, archive, delegate(string text)
							{
								worker.ReportProgress(0, text);
							});
						};
						worker.ProgressChanged += delegate(object o, ProgressChangedEventArgs args)
						{
							progress.Text = (string)args.UserState;
						};
						worker.RunWorkerCompleted += delegate(object o, RunWorkerCompletedEventArgs args)
						{
							busy = false;
							foreach (Button item3 in f.Controls.OfType<Button>())
							{
								item3.Enabled = true;
							}
							worker.Dispose();
							Guard(delegate
							{
								refresh();
								if (args.Error != null)
								{
									progress.Text = "Import stopped. Check the source pack.";
									throw args.Error;
								}
								progress.Text = ((args.Result == null) ? (name + " verified. Choose Use arena to set the launch profile.") : ("Changed files preserved in " + args.Result));
							});
						};
						worker.RunWorkerAsync();
					}
				};
				import.Click += delegate
				{
					Guard(delegate
					{
						run(null);
					});
				};
				zip.Click += delegate
				{
					Guard(delegate
					{
						OpenFileDialog val5 = new OpenFileDialog();
						val5.Filter = "Dream 1.3.0 archive|*.zip";
						val5.Title = "Choose UltimateDreamBattle-ModPack-1.3.0.zip";
						val5.InitialDirectory = Path.Combine(game, "mods");
						OpenFileDialog val6 = val5;
						try
						{
							if ((int)val6.ShowDialog(f) == 1)
							{
								run(val6.FileName);
							}
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					});
				};
				use.Click += delegate
				{
					Guard(delegate
					{
						Transactions.GameClosed();
						if (!File.Exists(Path.Combine(game, "CareerCompanion", "Native", "ufc3.exe")))
						{
							InstallArenaDialog();
							if (!File.Exists(Path.Combine(game, "CareerCompanion", "Native", "ufc3.exe")))
							{
								return;
							}
						}
						ArenaGame();
						if ((int)MessageBox.Show(f, "Launch " + name + " without Dream or other mods? Your original userdata is shared. Only load saves compatible with the base roster. Back up userdata first.", "Change launch profile", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							Standalone.Select(game, name);
							refresh();
							progress.Text = "Launch game will use standalone " + name + " until you switch back.";
						}
					});
				};
				remove.Click += delegate
				{
					Guard(delegate
					{
						if ((int)MessageBox.Show(f, "Remove the private " + name + " profile? An active profile switches back to current mods. Original pack files stay intact.", "Remove venue", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
						{
							string text2 = Standalone.Remove(game, name);
							refresh();
							progress.Text = ((text2 == null) ? ("Removed " + name + " from the library.") : ("Changed files preserved in " + text2));
						}
					});
				};
			}
			progress.Text = "Import files reads enabled Dream assets. Import ZIP also works with Dream disabled.";
			try
			{
				refresh();
				if (preview == null)
				{
					f.ShowDialog(this);
					return;
				}
				f.Show();
				Application.DoEvents();
				Bitmap val4 = new Bitmap(f.Width, f.Height);
				try
				{
					f.DrawToBitmap(val4, new Rectangle(0, 0, val4.Width, val4.Height));
					val4.Save(preview);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
				f.Close();
			}
			finally
			{
				foreach (PictureBox item4 in list)
				{
					if (item4.Image != null)
					{
						item4.Image.Dispose();
					}
				}
				if (preview == null && refreshArenaPage != null && tabs.SelectedIndex == 12)
				{
					refreshArenaPage();
				}
			}
		}
		finally
		{
			if (f != null)
			{
				((IDisposable)f).Dispose();
			}
		}
	}

	internal static void InstallArenaFiles(string game, Action<string> report)
	{
		Transactions.GameClosed();
		string text = Path.Combine(game, "CareerCompanion");
		string text2 = Path.Combine(text, "Native");
		Binary.Require(!Directory.Exists(text2), "Native already exists. Remove the previous patch or preserve the folder as Native.old before installing.");
		string[] array = new string[14]
		{
			"dxcompiler.dll|1220478C87AF97551D2342906C5A08D888EE9FA26F6F99B6072D674801F492D1|1220478C87AF97551D2342906C5A08D888EE9FA26F6F99B6072D674801F492D1", "dxil.dll|E038A9755387FC396A9A5F393D292B9318CF6AC7E520E9283BBC3088C5F8AC93|E038A9755387FC396A9A5F393D292B9318CF6AC7E520E9283BBC3088C5F8AC93", "msvcp140_atomic_wait.dll|640B2AEFCED484D0368EEA5BDD06ADDD0658A3A70A49256E560D6923B404A479|640B2AEFCED484D0368EEA5BDD06ADDD0658A3A70A49256E560D6923B404A479", "msvcp140.dll|0F885B509A685D2BBFA652FED26B5FB31D88FBDAB0A978C641D1C7B8AA460AA9|0F885B509A685D2BBFA652FED26B5FB31D88FBDAB0A978C641D1C7B8AA460AA9", "pipelines_seed.bin|1541A192DA52FFC557A66A43B0AF5539EA114E6C14F07B2D45A6436F4F3A4B22|1541A192DA52FFC557A66A43B0AF5539EA114E6C14F07B2D45A6436F4F3A4B22", "rexgpu-xenosrd.dll|8F9988BF6089A535B90DD8D5E59C8E8597253E6A9588BE18014789AC9EC37641|2D04FBEA84E064E9129083E364D605FB99249CC06D2F6836083037DD785B901C", "rexruntimerd.dll|DB9957F46EA41C172FACE277F7E2781FFAA0A419E5B9A2BE7794113B1DF62A0A|8279E514C1F31B3C0902786D538599B62B29E4A0D168A4EF970F6DE6DAF833D1", "shader_cache_linked.bin|249A534AE2473F513C976B1FD6B0931FCC902C4B94D77556CAE8B231B4B98D55|249A534AE2473F513C976B1FD6B0931FCC902C4B94D77556CAE8B231B4B98D55", "shader_cache.bin|0311827812560B17FFB6575A1602A00CC4477D5B42D51113DB8641543B238A2B|0311827812560B17FFB6575A1602A00CC4477D5B42D51113DB8641543B238A2B", "shader_cache.stamp|E575733E9A9BA30BE4DE83A101D69B12965B56339D5067C8C1A33CF3155EA13E|E575733E9A9BA30BE4DE83A101D69B12965B56339D5067C8C1A33CF3155EA13E",
			"TracyClientrd.dll|4562233ECBF1CF742E992F22140234975E529EFBB3CA6D1006899AA500FAAC0D|23600193161A94080A2AD154B63928DBBAAC35D398999A43A688E26D44150706", "ufc3.exe|A074037439D846B4626C473614EC92634521C275E580E289B794ADBF3B099FF2|B213430CAD58A30240C22F6C1F016E7D817A7D34533983BA9E526F68B7420501", "vcruntime140_1.dll|1F2D41C4AA5DB0BC33EBF7B66D72943A817D7CE6CBE880502A9403823633093F|1F2D41C4AA5DB0BC33EBF7B66D72943A817D7CE6CBE880502A9403823633093F", "vcruntime140.dll|D5E4D9A3E835FA679450145D6A7D94E36573A509317111904D9B3712C30D9066|D5E4D9A3E835FA679450145D6A7D94E36573A509317111904D9B3712C30D9066"
		};
		report("Checking Recomp compatibility...");
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string[] array3 = text3.Split(new char[1] { '|' });
			string text4 = Path.Combine(game, array3[0]);
			Binary.Require(File.Exists(text4), "Missing " + array3[0] + ". Repair Recomp first.");
			if (array3[1] != array3[2])
			{
				CheckArenaFile(text4, array3[1]);
			}
		}
		Directory.CreateDirectory(text);
		Binary.Require((File.GetAttributes(text) & FileAttributes.ReparsePoint) == 0, "Linked installation paths are unsupported.");
		string text5 = Path.Combine(text, "Native.build-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text5);
		List<string> list = new List<string>();
		try
		{
			report("Checking embedded patches...");
			string[] array4 = new string[10] { "0.delta|21B26A0FA811F30C6F81244D8C273EC07909CDF59B527CC4025423443711CED6", "1.delta|79E2077B0158E6A4930E6313EC3754144D34A028A70D30771C7E23C053E2B233", "2.delta|61564ACB6452FE541C35785EE0FA5C17BCF476452F53F2EA46A8179889E71036", "3.delta|DB5CEDF1794C66C7B12D942798E9CC4C09F226E81929AA7C6EAB03B141D15AE8", "4.delta|BA1BD31DC0118D4B9544941610FAA76734D0BB67098B4A86938A08EAB7A0A3A0", "5.delta|50840E79857B6660BACB175CA3D16CCFC6F8F02793FF216BFE0D6E14695F93BF", "6.delta|01BD826D06D1D0CE5DAC5519A00621EDE2E354FD8B890AFE5AEA7AF6E264926C", "rexgpu-xenosrd.dll.delta|8535CF272286AA9F633107D496C00181C5837B07293CC1DA3303CF231030A90C", "rexruntimerd.dll.delta|D51332FB863061DEB77FCCC06876137ED25994CEFC7BC0AB5A59456E2AC72D84", "TracyClientrd.dll.delta|8A15E024B60589F1B344688B1C7C88B31AD6C3D51AC2DD889BA48CD26494B135" };
			foreach (string text6 in array4)
			{
				string[] array5 = text6.Split(new char[1] { '|' });
				string text7 = Path.Combine(text5, array5[0]);
				list.Add(text7);
				using (Stream stream = typeof(EditorForm).Assembly.GetManifestResourceStream(array5[0]))
				{
					Binary.Require(stream != null, "Missing embedded patch. Download a fresh copy of Companion.");
					using FileStream destination = new FileStream(text7, FileMode.CreateNew);
					stream.CopyTo(destination);
				}
				CheckArenaFile(text7, array5[1]);
			}
			string[] array6 = array;
			foreach (string text8 in array6)
			{
				string[] array7 = text8.Split(new char[1] { '|' });
				string text9 = Path.Combine(game, array7[0]);
				string text10 = Path.Combine(text5, array7[0]);
				list.Add(text10);
				if (array7[1] == array7[2])
				{
					File.Copy(text9, text10);
					Binary.Require(Package.Digest(text9) == Package.Digest(text10), "Copy verification failed for " + array7[0]);
					continue;
				}
				report("Building and verifying " + array7[0] + "...");
				list.Add(text10 + ".src");
				list.Add(text10 + ".dst");
				ArenaDelta.Build(text9, text5, text10);
				CheckArenaFile(text10, array7[2]);
			}
			foreach (string item in list)
			{
				if (item.EndsWith(".delta"))
				{
					File.Delete(item);
				}
			}
			Transactions.GameClosed();
			Directory.Move(text5, text2);
		}
		finally
		{
			if (Directory.Exists(text5))
			{
				foreach (string item2 in list)
				{
					try
					{
						File.Delete(item2);
					}
					catch (IOException)
					{
					}
				}
				try
				{
					Directory.Delete(text5);
				}
				catch (IOException)
				{
				}
			}
		}
	}

	private void InstallArenaDialog()
	{
		Transactions.GameClosed();
		string game = root;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] array = new string[2] { "Strikeforce", "WEC" };
		foreach (string text2 in array)
		{
			try
			{
				if (Standalone.Exists(game, text2))
				{
					Standalone.Verify(game, text2);
				}
				else
				{
					Bitmap val = League.Badge(game, text2);
					try
					{
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				list.Add(text2);
			}
			catch (Exception ex)
			{
				list2.Add(text2 + " unavailable. " + ex.Message);
			}
		}
		Binary.Require(list.Count > 0, string.Join("\n", list2) + "\n\nImport a Dream 1.3.0 ZIP in Arena library, enable a compatible pack, or keep WFA.");
		if ((int)MessageBox.Show(this, "Install 3D arena support for " + string.Join(" and ", list) + "?\n\n" + game + "\n\nThis creates a separate game in CareerCompanion\\Native. Your original game and promotion selection stay unchanged.\n" + string.Join("\n", list2), "Install 3D arenas", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		Form val2 = new Form();
		val2.Text = "Arena Builder";
		val2.StartPosition = (FormStartPosition)4;
		val2.ClientSize = new Size(440, 110);
		val2.BackColor = Ink.Page;
		val2.ControlBox = false;
		val2.FormBorderStyle = (FormBorderStyle)3;
		val2.ShowInTaskbar = false;
		Form dialog = val2;
		try
		{
			BackgroundWorker worker = new BackgroundWorker
			{
				WorkerReportsProgress = true
			};
			try
			{
				Label val3 = new Label();
				val3.Left = 20;
				val3.Top = 22;
				val3.Width = 402;
				val3.Height = 34;
				val3.Font = this.Font;
				val3.ForeColor = Ink.Light;
				val3.Text = "Preparing arena support...";
				Label label = val3;
				dialog.Controls.Add(label);
				Control.ControlCollection controls = dialog.Controls;
				ProgressBar val4 = new ProgressBar();
				val4.Left = 20;
				val4.Top = 65;
				val4.Width = 400;
				val4.Height = 12;
				val4.Style = (ProgressBarStyle)2;
				controls.Add(val4);
				Exception failure = null;
				bool done = false;
				worker.DoWork += delegate
				{
					InstallArenaFiles(game, delegate(string text)
					{
						worker.ReportProgress(0, text);
					});
				};
				worker.ProgressChanged += delegate(object sender, ProgressChangedEventArgs e)
				{
					label.Text = (string)e.UserState;
				};
				worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
				{
					failure = e.Error;
					done = true;
					dialog.Close();
				};
				dialog.FormClosing += delegate (object sender, FormClosingEventArgs e)
				{
					(e).Cancel = !done;
				};
				dialog.Shown += delegate
				{
					worker.RunWorkerAsync();
				};
				dialog.ShowDialog(this);
				if (failure != null)
				{
					throw failure;
				}
			}
			finally
			{
				if (worker != null)
				{
					((IDisposable)worker).Dispose();
				}
			}
		}
		finally
		{
			if (dialog != null)
			{
				((IDisposable)dialog).Dispose();
			}
		}
		status.Text = "3D arenas installed. Select a promotion, apply it and use Launch game.";
		MessageBox.Show(this, status.Text, "Arena Builder", 0, (MessageBoxIcon)64);
	}

	private static IEnumerable<string> Files100(string game)
	{
		string path = Binary.Saves(game);
		if (!Directory.Exists(path))
		{
			yield break;
		}
		foreach (string account in (from x in Directory.GetDirectories(path)
			select Path.Combine(x, "5451087D\\00000001")).Concat(new string[1] { path }).Where(Directory.Exists))
		{
			try
			{
				string[] directories = Directory.GetDirectories(account, "UFC2012_CAF_???");
				foreach (string dir in directories)
				{
					string f = Path.Combine(dir, "CAFPRM.DAT");
					if (File.Exists(f))
					{
						yield return f;
					}
				}
			}
			finally
			{
			}
			string index = Path.Combine(account, "UFC2012_SYSTEM_DATA", "CAROLIST.DAT");
			if (File.Exists(index))
			{
				yield return index;
			}
		}
	}

	private string Stamp100()
	{
		return string.Join("|", from x in Files100(root)
			orderby x
			select x + "#" + ((Path.GetFileName(x) == "CAROLIST.DAT" || scanWarning.Length > 0) ? File.GetLastWriteTimeUtc(x).Ticks : File.GetCreationTimeUtc(x).Ticks));
	}

	private void Scan100(List<string> rejected)
	{
		careers.Clear();
		foreach (string item in from x in Files100(root)
			where Path.GetFileName(x) == "CAROLIST.DAT"
			select x)
		{
			try
			{
				careers.AddRange(CareerRecord.Read(item, File.ReadAllBytes(item)).ToArray());
			}
			catch (Exception ex)
			{
				rejected.Add(ex.Message);
			}
		}
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		CareerRecord[] array = careers.ToArray();
		foreach (CareerRecord careerRecord in array)
		{
			try
			{
				if (!dictionary.TryGetValue(careerRecord.FileData, out var value))
				{
					value = (dictionary[careerRecord.FileData] = File.ReadAllBytes(careerRecord.FileData));
				}
				Fighter f = careerRecord.Project(value, root);
				int[] array3 = ((roster == null) ? new int[0] : (from x in roster.NamesById
					where string.Equals(x.Value, f.Name, StringComparison.OrdinalIgnoreCase)
					select x.Key).ToArray());
				if (array3.Length > 0)
				{
					f.FaceId = (array3.Contains(careerRecord.Id) ? careerRecord.Id : array3[0]);
				}
				fighters.Items.Add(f);
			}
			catch (Exception ex2)
			{
				rejected.Add(careerRecord.Name + " / " + ex2.Message);
				careers.Remove(careerRecord);
			}
		}
		scanWarning = string.Join("   /   ", rejected);
		snapshot = Stamp100();
		pendingScan = "";
		Draw100();
		scanTimer.Start();
	}

	private void BuildLibrary()
	{
		TableLayoutPanel val = Tab("Fighter library", "Select a career to open its dashboard, move list, social feed and ratings.\nSearch by fighter name or slot. New saves appear after two checks, four seconds apart.");
		Panel val2 = new Panel();
		val2.Dock = (DockStyle)5;
		Panel val3 = val2;
		TextBox val4 = new TextBox();
		val4.Dock = (DockStyle)1;
		val4.BackColor = Ink.Line;
		val4.ForeColor = Ink.Light;
		val4.BorderStyle = (BorderStyle)1;
		val4.Font = new Font("Segoe UI", 12f);
		val4.AccessibleName = "Search by fighter name or slot";
		filter100 = val4;
		filter100.TextChanged += delegate
		{
			Draw100();
		};
		FlowLayoutPanel val5 = new FlowLayoutPanel();
		val5.Dock = (DockStyle)5;
		val5.AutoScroll = true;
		val5.WrapContents = false;
		val5.FlowDirection = (FlowDirection)1;
		val5.Padding = new Padding(0, 10, 0, 0);
		library = val5;
		val3.Controls.Add(library);
		val3.Controls.Add(filter100);
		val.Controls.Add(val3, 0, 1);
		Label val6 = new Label();
		val6.Dock = (DockStyle)5;
		val6.TextAlign = (ContentAlignment)16;
		val6.ForeColor = Ink.Dim;
		val6.AutoEllipsis = true;
		Label foot = val6;
		val.Controls.Add(foot, 0, 2);
		library.SizeChanged += delegate
		{
			foreach (Control item in (ArrangedElementCollection)library.Controls)
			{
				Control val7 = item;
				val7.Width = Math.Max(200, library.ClientSize.Width - 30);
			}
		};
		library.Layout += delegate
		{
			foot.Text = ((scanWarning.Length > 0) ? scanWarning : (fighters.Items.Count - careers.Count + " created    /    " + careers.Count + ((careers.Count == 1) ? " roster career" : " roster careers") + "      •      Search by name or slot above"));
		};
		scanTimer.Tick += delegate
		{
			if (loading || string.IsNullOrEmpty(root) || !this.Enabled || Application.OpenForms.Cast<Form>().Any((Form w) => w.Modal))
			{
				return;
			}
			try
			{
				string text = Stamp100();
				if (text == snapshot)
				{
					pendingScan = "";
				}
				else if (dirty || save65.Enabled)
				{
					status.Text = "Saves changed. Finish edits before reloading.";
				}
				else if (text != pendingScan)
				{
					pendingScan = text;
				}
				else
				{
					LoadRoot(root);
				}
			}
			catch (Exception ex)
			{
				status.Text = "Save scan paused until next check. " + ex.Message;
			}
		};
		this.Disposed += delegate
		{
			(scanTimer).Dispose();
		};
	}

	private void Draw100()
	{
		if (library == null)
		{
			return;
		}
		library.SuspendLayout();
		try
		{
			while (library.Controls.Count > 0)
			{
				(library.Controls[0]).Dispose();
			}
			Action<string, string, string, Image, Action> action = delegate(string name, string kind, string detail, Image photo, Action open)
			{
				if ((name + " " + detail).IndexOf(filter100.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (photo != null)
					{
						photo.Dispose();
					}
				}
				else
				{
					SmoothPanel smoothPanel = new SmoothPanel();
					smoothPanel.Height = 99;
					smoothPanel.Width = Math.Max(200, library.ClientSize.Width - 30);
					smoothPanel.BackColor = Ink.Black;
					smoothPanel.Margin = new Padding(0, 0, 0, 9);
					smoothPanel.Cursor = Cursors.Hand;
					smoothPanel.AccessibleName = name;
					SmoothPanel row = smoothPanel;
					(row).Disposed += delegate
					{
						if (photo != null)
						{
							photo.Dispose();
						}
					};
					row.MouseEnter += delegate
					{
						row.BackColor = Ink.Line;
					};
					row.MouseLeave += delegate
					{
						row.BackColor = Ink.Black;
					};
					row.Paint += delegate (object sender, PaintEventArgs e)
					{
						Graphics graphics = e.Graphics;
						int width = row.Width;
						Color c = ((kind == "ROSTER CAREER") ? Ink.Gold : Ink.Red);
						Ink.Fill(graphics, c, 0, 0, 4, 99);
						if (photo != null)
						{
							graphics.DrawImage(photo, new Rectangle(13, 6, 87, 87));
						}
						else
						{
							Studio.Display(graphics, name.Substring(0, 1).ToUpperInvariant(), new Rectangle(43, 24, 46, 46), Ink.Dim);
						}
						Ink.Type(graphics, kind, "Segoe UI", 12f, Ink.Gold, new Rectangle(115, 8, width - 305, 20), (FontStyle)1, 0);
						Studio.Display(graphics, name.ToUpperInvariant(), new Rectangle(114, 30, width - 305, 32), Ink.Light);
						Ink.Type(graphics, detail, "Segoe UI", 13f, Ink.Dim, new Rectangle(115, 66, width - 305, 24), 0, 0);
						Ink.Type(graphics, (kind == "ROSTER CAREER") ? "View ratings   ›" : "Open fighter   ›", "Segoe UI", 15f, Ink.Light, new Rectangle(width - 157, 33, 155, 34), (FontStyle)1, 0);
					};
					row.Click += delegate
					{
						Guard(open);
					};
					library.Controls.Add(row);
				}
			};
			foreach (Fighter item in fighters.Items)
			{
				Fighter f = item;
				action(f.Name, (f.Record != null) ? "ROSTER CAREER" : (f.Pending ? "SETUP PENDING" : (f.Career ? "CREATED CAREER" : "CREATED FIGHTER")), f.ProfileLabel + "    /    " + Account100(f.PathName), Portrait.For(f), delegate
				{
					fighters.SelectedItem = f;
					if (fighter == f)
					{
						tabs.SelectedIndex = 9;
					}
				});
			}
			if (library.Controls.Count == 0)
			{
				Control.ControlCollection controls = library.Controls;
				Label val = new Label();
				val.Text = ((filter100.Text.Length > 0) ? "No matching fighters." : "No profiles found. Save in Recomp or check Game folder.");
				val.ForeColor = Ink.Light;
				val.Width = 520;
				val.Height = 60;
				controls.Add(val);
			}
		}
		finally
		{
			library.ResumeLayout(true);
		}
	}

	private static string Account100(string p)
	{
		DirectoryInfo parent = Directory.GetParent(p);
		if (parent.Parent.Parent.Parent != null)
		{
			return parent.Parent.Parent.Parent.Name;
		}
		return "Local";
	}

	private void BuildPromotion()
	{
		TableLayoutPanel val = Tab("Arenas & events", "Arena library manages career venues. More venues shows Affliction, PRIDE and Pancrase for Exhibition.\nUse Launch game in Companion for 3D venues. Your regular launcher ignores the arena patch.");
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.BackColor = Ink.Page;
		SmoothPanel area = smoothPanel;
		Label val2 = new Label();
		val2.ForeColor = Ink.Dim;
		val2.TextAlign = (ContentAlignment)16;
		Label note = val2;
		string profile = "Current mods";
		string pick = "WFA";
		string current = "";
		string observed = "";
		string logos = "";
		Button install = Btn("Apply promotion", null);
		install.BackColor = Ink.Line;
		Button restore = Btn("Restore WFA", null);
		Button build = Btn("Install 3D arenas", null);
		build.BackColor = Ink.Red;
		Button removePatch = Btn("Remove patch", null);
		Button obj = build;
		Button obj2 = removePatch;
		DockStyle dock = 0;
		obj2.Dock = 0;
		obj.Dock = dock;
		area.Controls.Add(build);
		area.Controls.Add(removePatch);
		Button view = Btn("Launch game", delegate
		{
			Guard(LaunchArena);
		});
		view.BackColor = Ink.Red;
		Button extra = Btn("More venues", delegate
		{
			Guard(delegate
			{
				MoreVenues();
			});
		});
		extra.Dock = 0;
		area.Controls.Add(extra);
		Button val3 = Btn("Arena library", null);
		Button verify = Btn("Verify files", null);
		Button preview = Btn("Fight card", null);
		TableLayoutPanel val4 = new TableLayoutPanel();
		val4.Dock = (DockStyle)5;
		val4.ColumnCount = 6;
		val4.RowCount = 1;
		val4.Padding = new Padding(0, 5, 0, 5);
		TableLayoutPanel val5 = val4;
		Button[] array = new Button[6] { val3, preview, install, verify, view, restore };
		foreach (Button val6 in array)
		{
			val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 16.666666f));
			val5.Controls.Add(val6);
		}
		val.Controls.Add(val5, 0, 2);
		val.Controls.Add(area, 0, 1);
		area.Controls.Add(note);
		List<Button> cards = new List<Button>();
		Bitmap[] badges = new Bitmap[3];
		Bitmap[] photos = new Bitmap[3];
		string[] errors = new string[3];
		string[] names = new string[3] { "WFA", "Strikeforce", "WEC" };
		Action clear = delegate
		{
			for (int num4 = 0; num4 < 3; num4++)
			{
				if (badges[num4] != null)
				{
					badges[num4].Dispose();
				}
				if (photos[num4] != null)
				{
					photos[num4].Dispose();
				}
				badges[num4] = (photos[num4] = null);
			}
		};
		(area).Disposed += delegate
		{
			clear();
		};
		Action selection = delegate
		{
			bool flag = File.Exists(Path.Combine(root ?? "", "CareerCompanion", "Native", "ufc3.exe"));
			build.Enabled = !flag;
			removePatch.Enabled = flag;
			view.Enabled = (flag || current == "WFA") && current == pick;
			int num3 = Array.IndexOf(names, pick);
			preview.Enabled = badges[num3] != null;
			install.Enabled = profile == "Current mods" && flag && num3 > 0 && badges[num3] != null && current != "Legacy" && current != "Unknown";
			restore.Enabled = profile != "Current mods" || (current != "WFA" && current != "Unknown");
			verify.Enabled = current != "Legacy" && current != "Unknown";
			restore.Text = ((profile == "Current mods") ? "Restore WFA" : "Current mods");
			install.Text = ((profile != "Current mods") ? "Standalone" : ((current == pick && num3 > 0) ? "Repair graphics" : "Apply promotion"));
			foreach (Button item in cards)
			{
				item.Invalidate();
			}
			note.Text = ((profile != "Current mods") ? ("STANDALONE    /    " + profile + "\nShared saves. Other mods are skipped.\n" + observed) : (((fighter == null) ? "No fighter" : fighter.Name) + "    /    Text   " + current + "    •    Graphics   " + logos + "\n" + ((current == "Legacy") ? "Legacy files detected. Restore WFA first." : (errors[num3] ?? (pick + "   /   " + ((num3 == 0) ? "Original presentation" : ("Venue " + League.ID(pick) + " files found"))))) + "\n" + (flag ? ("Arena build found    /    " + observed) : "Standard Recomp    /    Select Install 3D arenas to enable venue changes")));
		};
		for (int l = 0; l < 3; l++)
		{
			int i = l;
			string j = names[i];
			Button val7 = new Button();
			val7.FlatStyle = 0;
			val7.BackColor = Ink.Card;
			val7.AccessibleName = j;
			val7.Cursor = Cursors.Hand;
			Button btn = val7;
			btn.FlatAppearance.BorderSize = 0;
			btn.Paint += delegate (object sender, PaintEventArgs e)
			{
				Graphics graphics2 = e.Graphics;
				int width2 = btn.Width;
				int height2 = btn.Height;
				if (width2 >= 20 && height2 >= 20)
				{
					if (photos[i] != null)
					{
						graphics2.DrawImage(photos[i], btn.ClientRectangle);
					}
					else
					{
						Studio.Backdrop(graphics2, btn.ClientRectangle);
					}
					Studio.Fade(graphics2, btn.ClientRectangle, Color.FromArgb(100, Ink.Black), Color.FromArgb(250, Ink.Black), 90f);
					if (badges[i] != null)
					{
						graphics2.TranslateTransform(16f, 7f + (height2 - 60) * 0.14f);
						League.Mark(graphics2, badges[i], width2 - 32, (int)((height2 - 60) * 0.72));
						graphics2.ResetTransform();
					}
					Ink.Fill(graphics2, (pick == j) ? Ink.Red : Ink.Line, 0, height2 - 4, width2, 4);
					Ink.Type(graphics2, j.ToUpperInvariant() + ((pick == j) ? "     /    SELECTED" : ""), "Segoe UI", 13f, (pick == j) ? Ink.Gold : Ink.Light, new Rectangle(12, height2 - 43, width2 - 22, 34), (FontStyle)1, 0);
					if (btn.Focused)
					{
						ControlPaint.DrawFocusRectangle(graphics2, new Rectangle(3, 3, width2 - 6, height2 - 6), Color.White, Ink.Black);
					}
				}
			};
			btn.Click += delegate
			{
				pick = j;
				selection();
			};
			cards.Add(btn);
			area.Controls.Add(btn);
		}
		Action layout = delegate
		{
			int width = area.Width;
			int height = area.Height;
			int num = Math.Max(90, height - 103);
			for (int num2 = 0; num2 < 3; num2++)
			{
				cards[num2].SetBounds(num2 * (width + 12) / 3, 8, Math.Max(1, (width - 24) / 3), num);
			}
			note.SetBounds(0, num + 10, Math.Max(1, width - 327), 91);
			extra.SetBounds(width - 315, num + 16, 130, 36);
			build.SetBounds(width - 176, num + 16, 176, 36);
			removePatch.SetBounds(width - 176, num + 58, 176, 36);
		};
		area.Resize += delegate
		{
			layout();
		};
		layout();
		Action refresh = delegate
		{
			clear();
			current = "Unknown";
			observed = "Use Launch game below";
			logos = "Unchecked";
			try
			{
				Binary.Require(!string.IsNullOrEmpty(root) && !Binary.Reborn(root), "Select native Recomp.");
				profile = Standalone.Active(root);
				current = ((profile == "Current mods") ? League.Current(root) : profile);
				for (int n = 0; n < 3; n++)
				{
					errors[n] = null;
					try
					{
						string text3 = ((n > 0 && profile != "Current mods") ? Standalone.Folder(root, names[n]) : root);
						badges[n] = League.Badge(text3, names[n]);
						if (n != 0)
						{
							photos[n] = Art.Decode(File.ReadAllBytes(Binary.Asset(text3, "DAT\\stage\\venue_" + League.ID(names[n]) + "_picture.dds")), skin: false, graphic: true);
						}
					}
					catch (Exception ex)
					{
						errors[n] = ex.Message;
					}
				}
				if (current != "WFA" && !File.Exists(Binary.Target(root, "DAT\\stage\\u3cc-venue.txt")))
				{
					logos = "Legacy • repair needed";
				}
				string path = Path.Combine(root, "CareerCompanion", "Native", "logs");
				if (Directory.Exists(path))
				{
					string text4 = Directory.GetFiles(path, "ufc3_*.log").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
					if (text4 != null)
					{
						using FileStream fileStream = File.Open(text4, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
						fileStream.Position = Math.Max(0L, fileStream.Length - 524288);
						using StreamReader streamReader = new StreamReader(fileStream);
						MatchCollection matchCollection = Regex.Matches(streamReader.ReadToEnd(), "\\[U3CC1\\] arena id=(60|69) file=(\\S+)");
						if (matchCollection.Count > 0)
						{
							observed = "Last patched request " + matchCollection[matchCollection.Count - 1].Groups[2].Value;
						}
					}
				}
				pick = ((Array.IndexOf(names, current) < 0) ? "WFA" : current);
				selection();
			}
			catch (Exception ex2)
			{
				selection();
				note.Text = ex2.Message;
			}
		};
		refreshArenaPage = refresh;
		area.VisibleChanged += delegate
		{
			if (area.Visible)
			{
				refresh();
			}
		};
		preview.Click += delegate
		{
			Guard(delegate
			{
				Form val8 = new Form();
				val8.Text = pick + "   /   WFA event preview";
				val8.BackColor = Ink.Black;
				val8.ClientSize = new Size(700, 386);
				val8.FormBorderStyle = (FormBorderStyle)3;
				val8.MaximizeBox = false;
				val8.StartPosition = (FormStartPosition)4;
				Form f = val8;
				try
				{
					Bitmap guest = ((booking == null) ? null : Art.Read(root, booking.id));
					try
					{
						int m = Array.IndexOf(names, pick);
						f.Paint += delegate (object o, PaintEventArgs e)
						{
							Graphics graphics = e.Graphics;
							Studio.Backdrop(graphics, f.ClientRectangle);
							Studio.Fade(graphics, f.ClientRectangle, Color.FromArgb(140, 105, 3, 24), Color.FromArgb(165, 11, 31, 69), 0f);
							if (face07 != null)
							{
								Ink.Photo(graphics, face07, 4, 41, 275, 0.95f);
							}
							if (guest != null)
							{
								Ink.Photo(graphics, guest, 421, 41, 275, 0.95f);
							}
							Studio.Fade(graphics, new Rectangle(0, 180, 700, 158), Color.Transparent, Ink.Black, 90f);
							Ink.Fill(graphics, Ink.Black, 0, 0, 700, 36);
							Ink.Fill(graphics, Ink.Red, 0, 0, 700, 3);
							Ink.Type(graphics, "PROMOTION PREVIEW     /     " + pick.ToUpperInvariant(), "Segoe UI", 13f, Ink.Light, new Rectangle(18, 4, 680, 30), (FontStyle)1, 0);
							GraphicsState val9 = graphics.Save();
							graphics.TranslateTransform(246f, 61f);
							League.Mark(graphics, badges[m], 208, 141);
							graphics.Restore(val9);
							Ink.Fill(graphics, Ink.Red, 0, 288, 700, 3);
							TextFormatFlags align = (TextFormatFlags)32769;
							Ink.Type(graphics, (fighter == null) ? "UNSELECTED" : fighter.Name.ToUpperInvariant(), "Impact", 24f, Color.White, new Rectangle(5, 293, 312, 48), 0, align);
							Ink.Type(graphics, (booking == null) ? "TBA" : booking.name.ToUpperInvariant(), "Impact", 24f, Color.White, new Rectangle(383, 293, 312, 48), 0, align);
							Ink.Type(graphics, "VS", "Impact", 27f, Ink.Gold, new Rectangle(318, 293, 64, 48), 0, align);
							Ink.Type(graphics, (booking == null) ? "NO CONFIRMED OPPONENT" : "PREVIEW ONLY    /    EVENT ORGANISATION UNCONFIRMED", "Segoe UI", 12f, Ink.Dim, new Rectangle(10, 345, 680, 30), (FontStyle)1, align);
						};
						f.ShowDialog(this);
					}
					finally
					{
						if (guest != null)
						{
							guest.Dispose();
						}
					}
				}
				finally
				{
					if (f != null)
					{
						((IDisposable)f).Dispose();
					}
				}
			});
		};
		val3.Click += delegate
		{
			Guard(delegate
			{
				ArenaLibrary();
				refresh();
			});
		};
		verify.Click += delegate
		{
			Guard(delegate
			{
				refresh();
				if (profile != "Current mods")
				{
					Standalone.Verify(root, profile);
					ArenaGame();
					status.Text = profile + " standalone files verified.";
				}
				else
				{
					League.Install(root, current, check: true, verify: true);
					logos = ((current == "WFA") ? "Original selection" : "25 regions verified");
					selection();
					status.Text = "Offline check complete. Arena rendering needs an in-game check.";
				}
			});
		};
		EventHandler eventHandler = delegate(object sender, EventArgs e)
		{
			Guard(delegate
			{
				if (profile != "Current mods")
				{
					Standalone.Select(root, "Current mods");
					refresh();
					status.Text = "Using current mods.";
				}
				else
				{
					string text = ((sender == restore) ? "WFA" : pick);
					if (text != "WFA")
					{
						ArenaGame();
					}
					if ((int)MessageBox.Show(this, (text == "WFA") ? "Restore the matching original WFA files and remove the venue request?" : ("Apply " + text + " to all WFA careers and shared screens? This edits six English tables, 25 graphics and the mat. The original game ignores the arena request. Close Recomp first."), "Shared promotion changes", (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
					{
						string text2 = League.Install(root, text);
						refresh();
						logos = ((text == "WFA") ? "Restored" : "Written");
						selection();
						status.Text = ((text2 == null) ? "Already up to date." : (text + " applied. Use Launch game. Backup   /   " + Path.GetFileName(text2)));
					}
				}
			});
		};
		build.Click += delegate
		{
			Guard(delegate
			{
				InstallArenaDialog();
				refresh();
			});
		};
		install.Click += eventHandler;
		restore.Click += eventHandler;
		removePatch.Click += delegate
		{
			Guard(delegate
			{
				RemoveArena();
				refresh();
			});
		};
	}

	private static void CheckArenaFile(string file, string expected)
	{
		Binary.Require(File.Exists(file), "Missing " + file + ". Select Install 3D arenas in Arenas & events.");
		using FileStream inputStream = File.OpenRead(file);
		using SHA256 sHA = SHA256.Create();
		Binary.Require(BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "") == expected, "Incompatible " + file + ". Keep WFA if your Recomp build is unsupported.");
	}

	private string ArenaGame()
	{
		string path = Path.Combine(root, "CareerCompanion", "Native");
		CheckArenaFile(Path.Combine(root, "rexgpu-xenosrd.dll"), "8F9988BF6089A535B90DD8D5E59C8E8597253E6A9588BE18014789AC9EC37641");
		CheckArenaFile(Path.Combine(path, "rexgpu-xenosrd.dll"), "2D04FBEA84E064E9129083E364D605FB99249CC06D2F6836083037DD785B901C");
		CheckArenaFile(Path.Combine(root, "rexruntimerd.dll"), "DB9957F46EA41C172FACE277F7E2781FFAA0A419E5B9A2BE7794113B1DF62A0A");
		CheckArenaFile(Path.Combine(path, "rexruntimerd.dll"), "8279E514C1F31B3C0902786D538599B62B29E4A0D168A4EF970F6DE6DAF833D1");
		CheckArenaFile(Path.Combine(root, "TracyClientrd.dll"), "4562233ECBF1CF742E992F22140234975E529EFBB3CA6D1006899AA500FAAC0D");
		CheckArenaFile(Path.Combine(path, "TracyClientrd.dll"), "23600193161A94080A2AD154B63928DBBAAC35D398999A43A688E26D44150706");
		CheckArenaFile(Path.Combine(root, "ufc3.exe"), "A074037439D846B4626C473614EC92634521C275E580E289B794ADBF3B099FF2");
		CheckArenaFile(Path.Combine(path, "ufc3.exe"), "B213430CAD58A30240C22F6C1F016E7D817A7D34533983BA9E526F68B7420501");
		return Path.Combine(path, "ufc3.exe");
	}

	internal static void RemoveBuiltFiles(string root)
	{
		string text = Path.Combine(root, "CareerCompanion");
		string text2 = Path.Combine(text, "Native");
		string[] array = new string[2] { text, text2 };
		foreach (string path in array)
		{
			Binary.Require((File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0, "Linked folders cannot be removed.");
		}
		List<string> list = new List<string>();
		string[] array2 = new string[14]
		{
			"dxcompiler.dll|copy", "dxil.dll|copy", "msvcp140_atomic_wait.dll|copy", "msvcp140.dll|copy", "pipelines_seed.bin|copy", "rexgpu-xenosrd.dll|2D04FBEA84E064E9129083E364D605FB99249CC06D2F6836083037DD785B901C", "rexruntimerd.dll|8279E514C1F31B3C0902786D538599B62B29E4A0D168A4EF970F6DE6DAF833D1", "shader_cache_linked.bin|copy", "shader_cache.bin|copy", "shader_cache.stamp|copy",
			"TracyClientrd.dll|23600193161A94080A2AD154B63928DBBAAC35D398999A43A688E26D44150706", "ufc3.exe|B213430CAD58A30240C22F6C1F016E7D817A7D34533983BA9E526F68B7420501", "vcruntime140_1.dll|copy", "vcruntime140.dll|copy"
		};
		foreach (string text3 in array2)
		{
			string[] array3 = text3.Split(new char[1] { '|' });
			string text4 = Path.Combine(text2, array3[0]);
			if (!File.Exists(text4))
			{
				continue;
			}
			Binary.Require((File.GetAttributes(text4) & FileAttributes.ReparsePoint) == 0, "Linked file detected.");
			if (array3[1] == "copy")
			{
				string path2 = Path.Combine(root, array3[0]);
				if (!File.Exists(path2) || !Binary.Same(File.ReadAllBytes(path2), File.ReadAllBytes(text4)))
				{
					continue;
				}
			}
			else
			{
				CheckArenaFile(text4, array3[1]);
			}
			list.Add(text4);
		}
		Binary.Require(list.Contains(Path.Combine(text2, "ufc3.exe")), "No verified arena executable found.");
		string text5 = Path.Combine(text2, "ufc3.exe.sha256");
		if (File.Exists(text5) && File.ReadAllText(text5).Trim() == "B213430CAD58A30240C22F6C1F016E7D817A7D34533983BA9E526F68B7420501")
		{
			list.Add(text5);
		}
		string text6 = text2 + ".removed-" + Guid.NewGuid().ToString("N");
		Directory.Move(text2, text6);
		foreach (string item in list)
		{
			File.Delete(Path.Combine(text6, Path.GetFileName(item)));
		}
		if (!Directory.EnumerateFileSystemEntries(text6).Any())
		{
			Directory.Delete(text6);
		}
	}

	private void RemoveArena()
	{
		Transactions.GameClosed();
		if ((int)MessageBox.Show(this, "Restore WFA and remove the separate arena build? Your original Recomp, saves and Dream pack stay installed. Changed support files and logs are kept.", "Remove arena patch", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
		{
			if (League.Current(root) != "WFA" || File.Exists(Binary.Target(root, "DAT\\stage\\u3cc-venue.txt")))
			{
				League.Install(root, "WFA");
			}
			Standalone.Select(root, "Current mods");
			RemoveBuiltFiles(root);
			status.Text = "Arena patch removed. Launch the original game for WFA.";
		}
	}
}
