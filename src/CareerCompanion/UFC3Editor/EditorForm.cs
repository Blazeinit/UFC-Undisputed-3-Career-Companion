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

public class EditorForm : Form
{
	private class PopupColors : ProfessionalColorTable
	{
		public override Color MenuItemSelected => Ink.Red;

		public override Color MenuItemBorder => Ink.Red;

		public override Color ToolStripDropDownBackground => Ink.Card;
	}

	private struct Bounds09
	{
		public int x;

		public int y;

		public int right;

		public int bottom;
	}

	private class Overlay09 : Form
	{
		internal TextBox box;

		internal Button send;

		internal Button prev;

		internal Button next;

		internal Button respond;

		internal Label result;

		protected override bool ShowWithoutActivation => true;

		internal Overlay09()
		{
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)0;
			((Form)this).FormBorderStyle = (FormBorderStyle)0;
			((Form)this).ShowInTaskbar = false;
			((Form)this).TopMost = true;
			((Form)this).StartPosition = (FormStartPosition)0;
			((Control)this).BackColor = Ink.Black;
			((Form)this).ClientSize = new Size(360, 420);
			this.DoubleBuffered = true;
			((Form)this).KeyPreview = true;
			((Control)this).Text = "Career Companion overlay";
			((Form)this).Opacity = 0.98;
		}
	}

	private struct PadState10
	{
		public uint packet;

		public ushort keys;

		public byte lt;

		public byte rt;

		public short lx;

		public short ly;

		public short rx;

		public short ry;
	}

	private const int hot09 = 17713;

	private readonly List<CareerRecord> careers;

	private readonly Timer scanTimer;

	private string snapshot;

	private string pendingScan;

	private string scanWarning;

	private FlowLayoutPanel library;

	private TextBox filter100;

	private Action refreshArenaPage;

	private SmoothPanel gearHost;

	private string lastGearRoot;

	private string lastGearName;

	public static readonly string Library = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "UNDISPUTED 3 Recomps");

	public static readonly string RebornRoot = Path.Combine(Library, "UFC3MONS-1.9-PGO-Windows\\Undisputed Reborn 1.1");

	public static readonly string LegacyRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "UFC3-Recomp-v1.2.2");

	private static Color Navy = Ink.Light;

	private static Color Red = Ink.Red;

	private static Color Paper = Ink.Page;

	private static string[] Labels = new string[22]
	{
		"Footwork", "Speed", "Strength", "Cardio", "Standing strikes / offense", "Standing strikes / defense", "Standing kicks / offense", "Standing kicks / defense", "Ground striking / offense", "Ground striking / defense",
		"Clinch striking / offense", "Clinch striking / defense", "Clinch grapple / offense", "Clinch grapple / defense", "Takedown / offense", "Takedown / defense", "Ground grapple top / offense", "Ground grapple top / defense", "Ground grapple bottom / offense", "Ground grapple bottom / defense",
		"Submission / offense", "Submission / defense"
	};

	private TextBox rootBox;

	private ComboBox fighters;

	private Label status;

	private Label fighterInfo;

	private DataGridView stats;

	private DataGridView tech;

	private DataGridView background;

	private NumericUpDown actions;

	private NumericUpDown cap;

	private CheckBox useCap;

	private Button save;

	private TabControl tabs;

	private Banner banner;

	private PictureBox portrait;

	private Fighter fighter;

	private Dictionary<int, Move> moves;

	private string root;

	private byte[] bgSource;

	private byte[] paramSource;

	private byte[] bgExpected;

	private byte[] paramExpected;

	private bool fighterDirty;

	private bool bgDirty;

	private bool loading;

	private string moveError;

	private Roster roster;

	private bool importing;

	private string stagedDonor;

	private ComboBox donors;

	private DataGridView preview;

	private Label rosterInfo;

	private Camps camps;

	private Dictionary<int, int> pendingCamps;

	private DataGridView campGrid;

	private DataGridView shopGrid;

	private Button freeShop;

	private byte[] shopOriginal;

	private byte[] shopOverride;

	private string shopRoot;

	private readonly RadioButton[] lengths;

	private readonly Label lengthInfo;

	private readonly Label lengthNote;

	private Button live094;

	private Button career094;

	private Button reset094;

	private Button test094;

	private Label edition;

	private CheckBox[] switches;

	private NumericUpDown startAge;

	private Label record65;

	private Label summary65;

	private Label preview65;

	private Button apply65;

	private Button save65;

	private bool reading65;

	private string ruleFile;

	private string stored65;

	private HashSet<string> applied65;

	private RailButton[] nav;

	private TextBox[] values;

	private bool syncing;

	private Button pickDonor;

	private SmoothPanel campBoard;

	private SaveWatch watch07;

	private SmoothPanel bio07;

	private SmoothPanel metrics07;

	private SmoothPanel breakdown07;

	private Label tracking07;

	private Label note07;

	private DataGridView history07;

	private Button story07;

	private Button review07;

	private CheckBox auto07;

	private Bitmap face07;

	private Season season07;

	private string storyText;

	private string storyFile;

	private string watchText;

	private int limit07;

	private int age07;

	private bool dan07;

	private static readonly Color Mint07 = Color.FromArgb(103, 222, 177);

	private SmoothPanel debut100;

	private Label historyTitle100;

	private Button view10;

	private Button press10;

	private bool card10;

	private int row10;

	private Bitmap guest10;

	private string opponent10;

	private Timer motion10;

	private float phase10;

	private long start10;

	private Bitmap opponentPhoto;

	private int photoId;

	private Match09 booking;

	private Buzz answering;

	private SocialStore social;

	private List<Buzz> timeline;

	private Dictionary<string, string> drafts;

	private TextBox composer;

	private Label counter;

	private Label handle08;

	private Label info08;

	private Button post08;

	private FlowLayoutPanel feed08;

	private SmoothPanel profileCard08;

	private string anchor08;

	private string player08;

	private string current08;

	private int followers08;

	private static Color[] accents = new Color[5]
	{
		Color.FromArgb(61, 105, 149),
		Color.FromArgb(127, 63, 104),
		Color.FromArgb(68, 114, 99),
		Color.FromArgb(128, 88, 54),
		Color.FromArgb(95, 78, 152)
	};

	private Button signing;

	private bool registered09;

	private bool hudOn09;

	private RailButton hudButton;

	private Overlay09 overlay09;

	private IntPtr game09;

	private int page09;

	private string selected09;

	private string top09;

	private Buzz reply09;

	private bool compact10;

	private bool pad10;

	private Button compactButton10;

	private readonly Timer fade10;

	private readonly Timer notice10;

	private readonly Stopwatch fadeClock10;

	private int prior10;

	private FanRoom room;

	private string model094;

	private Button mode094;

	private bool busy094;

	public static string DefaultRoot
	{
		get
		{
			string text = Path.Combine(Library, "UFC3-Recomp-v1.2.2");
			if (!Directory.Exists(text))
			{
				return LegacyRoot;
			}
			return text;
		}
	}

	private bool dirty
	{
		get
		{
			if (!fighterDirty)
			{
				return bgDirty;
			}
			return true;
		}
		set
		{
			fighterDirty = value;
			bgDirty = value;
		}
	}

	private void CheckHelp()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MessageBox.Show((IWin32Window)(object)this, "Game: Original Recomp runs WFA. Arena-enabled Recomp loads the career venue patch.\n\nMod pack: Current mods uses the normal mods folder. Standalone skips those files but shares your saves. Only use base-compatible careers there.\n\nPromotion: The organisation used for regular WFA events. The original launcher ignores the venue patch.\n\n3D arena patch: Not needed for WFA. For a replacement, open Arenas & events and choose Install 3D arenas.\n\nVenue files: Optional venues can be missing. Import the Dream 1.3.0 ZIP in Arena library to add a private copy. File checks cannot confirm what appears on screen.\n\nExhibition venues: Open More venues for a separate list. These do not change career events.", "What do these checks mean?", (MessageBoxButtons)0, (MessageBoxIcon)64);
	}

	private void MoreVenues(string preview = null)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected O, but got Unknown
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		string dir = Path.Combine(root, "mods", "DAT", "stage");
		string path = Path.Combine(dir, "venues.txt");
		string[] source = (File.Exists(path) ? (from x in File.ReadAllLines(path)
			select Regex.Replace(x.Split(new char[1] { '#' })[0].Trim(), "\\s+", " ")).ToArray() : new string[0]);
		Form val = new Form();
		((Control)val).Text = "More venues";
		val.ClientSize = new Size(708, 488);
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		val.Icon = ((Form)this).Icon;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.StartPosition = (FormStartPosition)4;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form f = val;
		try
		{
			Action<string, int, int, int, Color> action = delegate(string s, int x, int y, int w, Color c)
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				Control.ControlCollection controls2 = ((Control)f).Controls;
				Label val6 = new Label();
				((Control)val6).Left = x;
				((Control)val6).Top = y;
				((Control)val6).Width = w;
				((Control)val6).Height = 28;
				((Control)val6).Text = s;
				((Control)val6).ForeColor = c;
				val6.TextAlign = (ContentAlignment)16;
				controls2.Add((Control)(object)val6);
			};
			Control.ControlCollection controls = ((Control)f).Controls;
			Label val2 = new Label();
			((Control)val2).Text = "EXHIBITION VENUES";
			((Control)val2).Font = new Font("Impact", 21f);
			((Control)val2).Left = 21;
			((Control)val2).Top = 14;
			((Control)val2).Width = 540;
			((Control)val2).Height = 40;
			controls.Add((Control)(object)val2);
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
				((Control)val3).Left = 23;
				((Control)val3).Top = num;
				((Control)val3).Width = 111;
				((Control)val3).Height = 65;
				((Control)val3).BackColor = Ink.Card;
				val3.SizeMode = (PictureBoxSizeMode)4;
				PictureBox pic = val3;
				((Control)f).Controls.Add((Control)(object)pic);
				string path2 = Path.Combine(dir, "venue_" + text + "_picture.dds");
				if (File.Exists(path2))
				{
					try
					{
						pic.Image = (Image)(object)Art.Decode(File.ReadAllBytes(path2), skin: false, graphic: true);
					}
					catch (Exception)
					{
						pic.Image = null;
					}
				}
				((Component)(object)pic).Disposed += delegate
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
			((Control)val4).Dock = (DockStyle)0;
			((Control)val4).SetBounds(476, 428, 209, 38);
			((Control)val4).Enabled = flag;
			((Control)val4).BackColor = Ink.Red;
			((Control)val4).ForeColor = Color.White;
			((Control)f).Controls.Add((Control)(object)val4);
			((Control)val4).Click += delegate
			{
				Guard(delegate
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Invalid comparison between Unknown and I4
					Transactions.GameClosed();
					if ((int)MessageBox.Show((IWin32Window)(object)f, "Start original Recomp with regular mods for Exhibition? Your saved career launch profile stays unchanged. Select the venue in-game.", "Launch exhibition", (MessageBoxButtons)1) == 1)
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
				f.ShowDialog((IWin32Window)(object)this);
				return;
			}
			((Control)f).Show();
			Application.DoEvents();
			Bitmap val5 = new Bitmap(((Control)f).Width, ((Control)f).Height);
			try
			{
				((Control)f).DrawToBitmap(val5, new Rectangle(0, 0, ((Image)val5).Width, ((Image)val5).Height));
				((Image)val5).Save(preview);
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
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected O, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Expected O, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		string game = root;
		Form val = new Form();
		((Control)val).Text = "Arena library";
		val.ClientSize = new Size(700, 486);
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		val.Icon = ((Form)this).Icon;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.StartPosition = (FormStartPosition)4;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form f = val;
		try
		{
			Func<string, int, int, int, int, Label> func = delegate(string text, int x, int y, int w, int h)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				Label val8 = new Label();
				((Control)val8).Text = text;
				((Control)val8).Left = x;
				((Control)val8).Top = y;
				((Control)val8).Width = w;
				((Control)val8).Height = h;
				((Control)val8).ForeColor = Ink.Light;
				val8.TextAlign = (ContentAlignment)16;
				Label val9 = val8;
				((Control)f).Controls.Add((Control)(object)val9);
				return val9;
			};
			Func<string, int, int, int, Button> func2 = delegate(string text, int x, int y, int w)
			{
				Button val7 = Btn(text, null);
				((Control)val7).Dock = (DockStyle)0;
				((Control)val7).SetBounds(x, y, w, 34);
				((Control)f).Controls.Add((Control)(object)val7);
				return val7;
			};
			((Control)func("ARENA LIBRARY", 22, 11, 400, 45)).Font = new Font("Impact", 22f);
			Label active = func("", 310, 15, 366, 38);
			active.TextAlign = (ContentAlignment)64;
			((Control)active).ForeColor = Ink.Gold;
			((Control)func("Choose one venue to play without Dream. Standalone uses your original saves and skips all other mod overrides. Back up userdata before switching rosters.", 24, 58, 650, 50)).ForeColor = Ink.Dim;
			Button normal = func2("Use current mods", 478, 113, 196);
			func("Use your usual mod folder and applied promotion.", 24, 111, 439, 38);
			Label progress = func("", 24, 393, 491, 72);
			((Control)progress).ForeColor = Ink.Gold;
			Button val2 = func2("Done", 536, 412, 138);
			val2.DialogResult = (DialogResult)1;
			f.CancelButton = (IButtonControl)(object)val2;
			bool busy = false;
			f.FormClosing += (FormClosingEventHandler)delegate(object sender, FormClosingEventArgs e)
			{
				((CancelEventArgs)(object)e).Cancel = busy;
			};
			List<PictureBox> list = new List<PictureBox>();
			List<Action> updates = new List<Action>();
			Action refresh = delegate
			{
				string text3 = Standalone.Active(game);
				((Control)active).Text = "LAUNCH   /   " + text3.ToUpperInvariant();
				((Control)normal).Enabled = text3 != "Current mods";
				foreach (Action item in updates)
				{
					item();
				}
			};
			((Control)normal).Click += delegate
			{
				Guard(delegate
				{
					Standalone.Select(game, "Current mods");
					refresh();
					((Control)progress).Text = "Launch game now uses your normal mod folder.";
				});
			};
			for (int i = 0; i < 2; i++)
			{
				string name = ((i == 0) ? "Strikeforce" : "WEC");
				int num = 164 + i * 114;
				PictureBox val3 = new PictureBox();
				((Control)val3).Left = 24;
				((Control)val3).Top = num;
				((Control)val3).Width = 136;
				((Control)val3).Height = 96;
				val3.SizeMode = (PictureBoxSizeMode)4;
				((Control)val3).BackColor = Ink.Card;
				PictureBox art = val3;
				list.Add(art);
				((Control)f).Controls.Add((Control)(object)art);
				((Control)func(name.ToUpperInvariant(), 174, num, 175, 34)).Font = new Font("Impact", 16f);
				Label state = func("", 351, num, 320, 34);
				((Control)state).ForeColor = Ink.Dim;
				state.TextAlign = (ContentAlignment)64;
				Button import = func2("Import files", 174, num + 44, 126);
				Button zip = func2("Import ZIP", 306, num + 44, 114);
				Button use = func2("Use arena", 426, num + 44, 126);
				((Control)use).BackColor = Ink.Red;
				((Control)use).ForeColor = Color.White;
				Button remove = func2("Remove", 558, num + 44, 116);
				updates.Add(delegate
				{
					bool flag = Standalone.Exists(game, name);
					((Control)state).Text = (flag ? ("LOCAL COPY    /    " + ((Standalone.Active(game) == name) ? "SELECTED" : "INSTALLED")) : "NO LOCAL COPY");
					((Control)import).Text = (flag ? "Repair files" : "Import files");
					((Control)zip).Text = (flag ? "Repair ZIP" : "Import ZIP");
					((Control)remove).Enabled = flag;
					((Control)use).Enabled = flag;
					if (art.Image != null)
					{
						art.Image.Dispose();
						art.Image = null;
					}
					try
					{
						art.Image = (Image)(object)League.Badge(flag ? Standalone.Folder(game, name) : game, name);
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
					//IL_009b: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a1: Invalid comparison between Unknown and I4
					if ((int)MessageBox.Show((IWin32Window)(object)f, "Copy " + name + " from " + (archive ?? Path.Combine(game, "mods")) + "?\n\nThis builds a private arena profile. The source pack and original game files stay unchanged.", "Arena library", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
					{
						busy = true;
						foreach (Button item2 in ((IEnumerable)((Control)f).Controls).OfType<Button>())
						{
							((Control)item2).Enabled = false;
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
							((Control)progress).Text = (string)args.UserState;
						};
						worker.RunWorkerCompleted += delegate(object o, RunWorkerCompletedEventArgs args)
						{
							busy = false;
							foreach (Button item3 in ((IEnumerable)((Control)f).Controls).OfType<Button>())
							{
								((Control)item3).Enabled = true;
							}
							worker.Dispose();
							Guard(delegate
							{
								refresh();
								if (args.Error != null)
								{
									((Control)progress).Text = "Import stopped. Check the source pack.";
									throw args.Error;
								}
								((Control)progress).Text = ((args.Result == null) ? (name + " verified. Choose Use arena to set the launch profile.") : ("Changed files preserved in " + args.Result));
							});
						};
						worker.RunWorkerAsync();
					}
				};
				((Control)import).Click += delegate
				{
					Guard(delegate
					{
						run(null);
					});
				};
				((Control)zip).Click += delegate
				{
					Guard(delegate
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0006: Expected O, but got Unknown
						//IL_0045: Unknown result type (might be due to invalid IL or missing references)
						//IL_004b: Invalid comparison between Unknown and I4
						OpenFileDialog val5 = new OpenFileDialog();
						((FileDialog)val5).Filter = "Dream 1.3.0 archive|*.zip";
						((FileDialog)val5).Title = "Choose UltimateDreamBattle-ModPack-1.3.0.zip";
						((FileDialog)val5).InitialDirectory = Path.Combine(game, "mods");
						OpenFileDialog val6 = val5;
						try
						{
							if ((int)((CommonDialog)val6).ShowDialog((IWin32Window)(object)f) == 1)
							{
								run(((FileDialog)val6).FileName);
							}
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					});
				};
				((Control)use).Click += delegate
				{
					Guard(delegate
					{
						//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a6: Invalid comparison between Unknown and I4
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
						if ((int)MessageBox.Show((IWin32Window)(object)f, "Launch " + name + " without Dream or other mods? Your original userdata is shared. Only load saves compatible with the base roster. Back up userdata first.", "Change launch profile", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							Standalone.Select(game, name);
							refresh();
							((Control)progress).Text = "Launch game will use standalone " + name + " until you switch back.";
						}
					});
				};
				((Control)remove).Click += delegate
				{
					Guard(delegate
					{
						//IL_0028: Unknown result type (might be due to invalid IL or missing references)
						//IL_002e: Invalid comparison between Unknown and I4
						if ((int)MessageBox.Show((IWin32Window)(object)f, "Remove the private " + name + " profile? An active profile switches back to current mods. Original pack files stay intact.", "Remove venue", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
						{
							string text2 = Standalone.Remove(game, name);
							refresh();
							((Control)progress).Text = ((text2 == null) ? ("Removed " + name + " from the library.") : ("Changed files preserved in " + text2));
						}
					});
				};
			}
			((Control)progress).Text = "Import files reads enabled Dream assets. Import ZIP also works with Dream disabled.";
			try
			{
				refresh();
				if (preview == null)
				{
					f.ShowDialog((IWin32Window)(object)this);
					return;
				}
				((Control)f).Show();
				Application.DoEvents();
				Bitmap val4 = new Bitmap(((Control)f).Width, ((Control)f).Height);
				try
				{
					((Control)f).DrawToBitmap(val4, new Rectangle(0, 0, ((Image)val4).Width, ((Image)val4).Height));
					((Image)val4).Save(preview);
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
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected O, but got Unknown
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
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
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Install 3D arena support for " + string.Join(" and ", list) + "?\n\n" + game + "\n\nThis creates a separate game in CareerCompanion\\Native. Your original game and promotion selection stay unchanged.\n" + string.Join("\n", list2), "Install 3D arenas", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		Form val2 = new Form();
		((Control)val2).Text = "Arena Builder";
		val2.StartPosition = (FormStartPosition)4;
		val2.ClientSize = new Size(440, 110);
		((Control)val2).BackColor = Ink.Page;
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
				((Control)val3).Left = 20;
				((Control)val3).Top = 22;
				((Control)val3).Width = 402;
				((Control)val3).Height = 34;
				((Control)val3).Font = ((Control)this).Font;
				((Control)val3).ForeColor = Ink.Light;
				((Control)val3).Text = "Preparing arena support...";
				Label label = val3;
				((Control)dialog).Controls.Add((Control)(object)label);
				Control.ControlCollection controls = ((Control)dialog).Controls;
				ProgressBar val4 = new ProgressBar();
				((Control)val4).Left = 20;
				((Control)val4).Top = 65;
				((Control)val4).Width = 400;
				((Control)val4).Height = 12;
				val4.Style = (ProgressBarStyle)2;
				controls.Add((Control)(object)val4);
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
					((Control)label).Text = (string)e.UserState;
				};
				worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
				{
					failure = e.Error;
					done = true;
					dialog.Close();
				};
				dialog.FormClosing += (FormClosingEventHandler)delegate(object sender, FormClosingEventArgs e)
				{
					((CancelEventArgs)(object)e).Cancel = !done;
				};
				dialog.Shown += delegate
				{
					worker.RunWorkerAsync();
				};
				dialog.ShowDialog((IWin32Window)(object)this);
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
		((Control)status).Text = "3D arenas installed. Select a promotion, apply it and use Launch game.";
		MessageBox.Show((IWin32Window)(object)this, ((Control)status).Text, "Arena Builder", (MessageBoxButtons)0, (MessageBoxIcon)64);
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
				fighters.Items.Add((object)f);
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		TableLayoutPanel val = Tab("Fighter library", "Select a career to open its dashboard, move list, social feed and ratings.\nSearch by fighter name or slot. New saves appear after two checks, four seconds apart.");
		Panel val2 = new Panel();
		((Control)val2).Dock = (DockStyle)5;
		Panel val3 = val2;
		TextBox val4 = new TextBox();
		((Control)val4).Dock = (DockStyle)1;
		((Control)val4).BackColor = Ink.Line;
		((Control)val4).ForeColor = Ink.Light;
		((TextBoxBase)val4).BorderStyle = (BorderStyle)1;
		((Control)val4).Font = new Font("Segoe UI", 12f);
		((Control)val4).AccessibleName = "Search by fighter name or slot";
		filter100 = val4;
		((Control)filter100).TextChanged += delegate
		{
			Draw100();
		};
		FlowLayoutPanel val5 = new FlowLayoutPanel();
		((Control)val5).Dock = (DockStyle)5;
		((ScrollableControl)val5).AutoScroll = true;
		val5.WrapContents = false;
		val5.FlowDirection = (FlowDirection)1;
		((Control)val5).Padding = new Padding(0, 10, 0, 0);
		library = val5;
		((Control)val3).Controls.Add((Control)(object)library);
		((Control)val3).Controls.Add((Control)(object)filter100);
		val.Controls.Add((Control)(object)val3, 0, 1);
		Label val6 = new Label();
		((Control)val6).Dock = (DockStyle)5;
		val6.TextAlign = (ContentAlignment)16;
		((Control)val6).ForeColor = Ink.Dim;
		val6.AutoEllipsis = true;
		Label foot = val6;
		val.Controls.Add((Control)(object)foot, 0, 2);
		((Control)library).SizeChanged += delegate
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			foreach (Control item in (ArrangedElementCollection)((Control)library).Controls)
			{
				Control val7 = item;
				val7.Width = Math.Max(200, ((Control)library).ClientSize.Width - 30);
			}
		};
		((Control)library).Layout += (LayoutEventHandler)delegate
		{
			((Control)foot).Text = ((scanWarning.Length > 0) ? scanWarning : (fighters.Items.Count - careers.Count + " created    /    " + careers.Count + ((careers.Count == 1) ? " roster career" : " roster careers") + "      •      Search by name or slot above"));
		};
		scanTimer.Tick += delegate
		{
			if (loading || string.IsNullOrEmpty(root) || !((Control)this).Enabled || ((IEnumerable)Application.OpenForms).Cast<Form>().Any((Form w) => w.Modal))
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
				else if (dirty || ((Control)save65).Enabled)
				{
					((Control)status).Text = "Saves changed. Finish edits before reloading.";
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
				((Control)status).Text = "Save scan paused until next check. " + ex.Message;
			}
		};
		((Component)this).Disposed += delegate
		{
			((Component)(object)scanTimer).Dispose();
		};
	}

	private void Draw100()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		if (library == null)
		{
			return;
		}
		((Control)library).SuspendLayout();
		try
		{
			while (((ArrangedElementCollection)((Control)library).Controls).Count > 0)
			{
				((Component)(object)((Control)library).Controls[0]).Dispose();
			}
			Action<string, string, string, Image, Action> action = delegate(string name, string kind, string detail, Image photo, Action open)
			{
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0134: Unknown result type (might be due to invalid IL or missing references)
				//IL_013e: Expected O, but got Unknown
				if ((name + " " + detail).IndexOf(((Control)filter100).Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (photo != null)
					{
						photo.Dispose();
					}
				}
				else
				{
					SmoothPanel smoothPanel = new SmoothPanel();
					((Control)smoothPanel).Height = 99;
					((Control)smoothPanel).Width = Math.Max(200, ((Control)library).ClientSize.Width - 30);
					((Control)smoothPanel).BackColor = Ink.Black;
					((Control)smoothPanel).Margin = new Padding(0, 0, 0, 9);
					((Control)smoothPanel).Cursor = Cursors.Hand;
					((Control)smoothPanel).AccessibleName = name;
					SmoothPanel row = smoothPanel;
					((Component)(object)row).Disposed += delegate
					{
						if (photo != null)
						{
							photo.Dispose();
						}
					};
					((Control)row).MouseEnter += delegate
					{
						((Control)row).BackColor = Ink.Line;
					};
					((Control)row).MouseLeave += delegate
					{
						((Control)row).BackColor = Ink.Black;
					};
					((Control)row).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
					{
						Graphics graphics = e.Graphics;
						int width = ((Control)row).Width;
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
						Ink.Type(graphics, kind, "Segoe UI", 12f, Ink.Gold, new Rectangle(115, 8, width - 305, 20), (FontStyle)1, (TextFormatFlags)0);
						Studio.Display(graphics, name.ToUpperInvariant(), new Rectangle(114, 30, width - 305, 32), Ink.Light);
						Ink.Type(graphics, detail, "Segoe UI", 13f, Ink.Dim, new Rectangle(115, 66, width - 305, 24), (FontStyle)0, (TextFormatFlags)0);
						Ink.Type(graphics, (kind == "ROSTER CAREER") ? "View ratings   ›" : "Open fighter   ›", "Segoe UI", 15f, Ink.Light, new Rectangle(width - 157, 33, 155, 34), (FontStyle)1, (TextFormatFlags)0);
					};
					((Control)row).Click += delegate
					{
						Guard(open);
					};
					((Control)library).Controls.Add((Control)(object)row);
				}
			};
			foreach (Fighter item in fighters.Items)
			{
				Fighter f = item;
				action(f.Name, (f.Record != null) ? "ROSTER CAREER" : (f.Pending ? "SETUP PENDING" : (f.Career ? "CREATED CAREER" : "CREATED FIGHTER")), f.ProfileLabel + "    /    " + Account100(f.PathName), (Image)(object)Portrait.For(f), delegate
				{
					fighters.SelectedItem = f;
					if (fighter == f)
					{
						tabs.SelectedIndex = 9;
					}
				});
			}
			if (((ArrangedElementCollection)((Control)library).Controls).Count == 0)
			{
				Control.ControlCollection controls = ((Control)library).Controls;
				Label val = new Label();
				((Control)val).Text = ((((Control)filter100).Text.Length > 0) ? "No matching fighters." : "No profiles found. Save in Recomp or check Game folder.");
				((Control)val).ForeColor = Ink.Light;
				((Control)val).Width = 520;
				((Control)val).Height = 60;
				controls.Add((Control)(object)val);
			}
		}
		finally
		{
			((Control)library).ResumeLayout(true);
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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		TableLayoutPanel val = Tab("Arenas & events", "Arena library manages career venues. More venues shows Affliction, PRIDE and Pancrase for Exhibition.\nUse Launch game in Companion for 3D venues. Your regular launcher ignores the arena patch.");
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).BackColor = Ink.Page;
		SmoothPanel area = smoothPanel;
		Label val2 = new Label();
		((Control)val2).ForeColor = Ink.Dim;
		val2.TextAlign = (ContentAlignment)16;
		Label note = val2;
		string profile = "Current mods";
		string pick = "WFA";
		string current = "";
		string observed = "";
		string logos = "";
		Button install = Btn("Apply promotion", null);
		((Control)install).BackColor = Ink.Line;
		Button restore = Btn("Restore WFA", null);
		Button build = Btn("Install 3D arenas", null);
		((Control)build).BackColor = Ink.Red;
		Button removePatch = Btn("Remove patch", null);
		Button obj = build;
		Button obj2 = removePatch;
		DockStyle dock = (DockStyle)0;
		((Control)obj2).Dock = (DockStyle)0;
		((Control)obj).Dock = dock;
		((Control)area).Controls.Add((Control)(object)build);
		((Control)area).Controls.Add((Control)(object)removePatch);
		Button view = Btn("Launch game", delegate
		{
			Guard(LaunchArena);
		});
		((Control)view).BackColor = Ink.Red;
		Button extra = Btn("More venues", delegate
		{
			Guard(delegate
			{
				MoreVenues();
			});
		});
		((Control)extra).Dock = (DockStyle)0;
		((Control)area).Controls.Add((Control)(object)extra);
		Button val3 = Btn("Arena library", null);
		Button verify = Btn("Verify files", null);
		Button preview = Btn("Fight card", null);
		TableLayoutPanel val4 = new TableLayoutPanel();
		((Control)val4).Dock = (DockStyle)5;
		val4.ColumnCount = 6;
		val4.RowCount = 1;
		((Control)val4).Padding = new Padding(0, 5, 0, 5);
		TableLayoutPanel val5 = val4;
		Button[] array = (Button[])(object)new Button[6] { val3, preview, install, verify, view, restore };
		foreach (Button val6 in array)
		{
			val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 16.666666f));
			((Control.ControlCollection)val5.Controls).Add((Control)(object)val6);
		}
		val.Controls.Add((Control)(object)val5, 0, 2);
		val.Controls.Add((Control)(object)area, 0, 1);
		((Control)area).Controls.Add((Control)(object)note);
		List<Button> cards = new List<Button>();
		Bitmap[] badges = (Bitmap[])(object)new Bitmap[3];
		Bitmap[] photos = (Bitmap[])(object)new Bitmap[3];
		string[] errors = new string[3];
		string[] names = new string[3] { "WFA", "Strikeforce", "WEC" };
		Action clear = delegate
		{
			for (int num4 = 0; num4 < 3; num4++)
			{
				if (badges[num4] != null)
				{
					((Image)badges[num4]).Dispose();
				}
				if (photos[num4] != null)
				{
					((Image)photos[num4]).Dispose();
				}
				badges[num4] = (photos[num4] = null);
			}
		};
		((Component)(object)area).Disposed += delegate
		{
			clear();
		};
		Action selection = delegate
		{
			bool flag = File.Exists(Path.Combine(root ?? "", "CareerCompanion", "Native", "ufc3.exe"));
			((Control)build).Enabled = !flag;
			((Control)removePatch).Enabled = flag;
			((Control)view).Enabled = (flag || current == "WFA") && current == pick;
			int num3 = Array.IndexOf(names, pick);
			((Control)preview).Enabled = badges[num3] != null;
			((Control)install).Enabled = profile == "Current mods" && flag && num3 > 0 && badges[num3] != null && current != "Legacy" && current != "Unknown";
			((Control)restore).Enabled = profile != "Current mods" || (current != "WFA" && current != "Unknown");
			((Control)verify).Enabled = current != "Legacy" && current != "Unknown";
			((Control)restore).Text = ((profile == "Current mods") ? "Restore WFA" : "Current mods");
			((Control)install).Text = ((profile != "Current mods") ? "Standalone" : ((current == pick && num3 > 0) ? "Repair graphics" : "Apply promotion"));
			foreach (Button item in cards)
			{
				((Control)item).Invalidate();
			}
			((Control)note).Text = ((profile != "Current mods") ? ("STANDALONE    /    " + profile + "\nShared saves. Other mods are skipped.\n" + observed) : (((fighter == null) ? "No fighter" : fighter.Name) + "    /    Text   " + current + "    •    Graphics   " + logos + "\n" + ((current == "Legacy") ? "Legacy files detected. Restore WFA first." : (errors[num3] ?? (pick + "   /   " + ((num3 == 0) ? "Original presentation" : ("Venue " + League.ID(pick) + " files found"))))) + "\n" + (flag ? ("Arena build found    /    " + observed) : "Standard Recomp    /    Select Install 3D arenas to enable venue changes")));
		};
		for (int l = 0; l < 3; l++)
		{
			int i = l;
			string j = names[i];
			Button val7 = new Button();
			((ButtonBase)val7).FlatStyle = (FlatStyle)0;
			((Control)val7).BackColor = Ink.Card;
			((Control)val7).AccessibleName = j;
			((Control)val7).Cursor = Cursors.Hand;
			Button btn = val7;
			((ButtonBase)btn).FlatAppearance.BorderSize = 0;
			((Control)btn).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
			{
				Graphics graphics2 = e.Graphics;
				int width2 = ((Control)btn).Width;
				int height2 = ((Control)btn).Height;
				if (width2 >= 20 && height2 >= 20)
				{
					if (photos[i] != null)
					{
						graphics2.DrawImage((Image)(object)photos[i], ((Control)btn).ClientRectangle);
					}
					else
					{
						Studio.Backdrop(graphics2, ((Control)btn).ClientRectangle);
					}
					Studio.Fade(graphics2, ((Control)btn).ClientRectangle, Color.FromArgb(100, Ink.Black), Color.FromArgb(250, Ink.Black), 90f);
					if (badges[i] != null)
					{
						graphics2.TranslateTransform(16f, 7f + (float)(height2 - 60) * 0.14f);
						League.Mark(graphics2, badges[i], width2 - 32, (int)((double)(height2 - 60) * 0.72));
						graphics2.ResetTransform();
					}
					Ink.Fill(graphics2, (pick == j) ? Ink.Red : Ink.Line, 0, height2 - 4, width2, 4);
					Ink.Type(graphics2, j.ToUpperInvariant() + ((pick == j) ? "     /    SELECTED" : ""), "Segoe UI", 13f, (pick == j) ? Ink.Gold : Ink.Light, new Rectangle(12, height2 - 43, width2 - 22, 34), (FontStyle)1, (TextFormatFlags)0);
					if (((Control)btn).Focused)
					{
						ControlPaint.DrawFocusRectangle(graphics2, new Rectangle(3, 3, width2 - 6, height2 - 6), Color.White, Ink.Black);
					}
				}
			};
			((Control)btn).Click += delegate
			{
				pick = j;
				selection();
			};
			cards.Add(btn);
			((Control)area).Controls.Add((Control)(object)btn);
		}
		Action layout = delegate
		{
			int width = ((Control)area).Width;
			int height = ((Control)area).Height;
			int num = Math.Max(90, height - 103);
			for (int num2 = 0; num2 < 3; num2++)
			{
				((Control)cards[num2]).SetBounds(num2 * (width + 12) / 3, 8, Math.Max(1, (width - 24) / 3), num);
			}
			((Control)note).SetBounds(0, num + 10, Math.Max(1, width - 327), 91);
			((Control)extra).SetBounds(width - 315, num + 16, 130, 36);
			((Control)build).SetBounds(width - 176, num + 16, 176, 36);
			((Control)removePatch).SetBounds(width - 176, num + 58, 176, 36);
		};
		((Control)area).Resize += delegate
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
				((Control)note).Text = ex2.Message;
			}
		};
		refreshArenaPage = refresh;
		((Control)area).VisibleChanged += delegate
		{
			if (((Control)area).Visible)
			{
				refresh();
			}
		};
		((Control)preview).Click += delegate
		{
			Guard(delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Expected O, but got Unknown
				//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
				Form val8 = new Form();
				((Control)val8).Text = pick + "   /   WFA event preview";
				((Control)val8).BackColor = Ink.Black;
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
						((Control)f).Paint += (PaintEventHandler)delegate(object o, PaintEventArgs e)
						{
							//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
							//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
							//IL_025f: Unknown result type (might be due to invalid IL or missing references)
							//IL_028e: Unknown result type (might be due to invalid IL or missing references)
							//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
							Graphics graphics = e.Graphics;
							Studio.Backdrop(graphics, ((Control)f).ClientRectangle);
							Studio.Fade(graphics, ((Control)f).ClientRectangle, Color.FromArgb(140, 105, 3, 24), Color.FromArgb(165, 11, 31, 69), 0f);
							if (face07 != null)
							{
								Ink.Photo(graphics, (Image)(object)face07, 4, 41, 275, 0.95f);
							}
							if (guest != null)
							{
								Ink.Photo(graphics, (Image)(object)guest, 421, 41, 275, 0.95f);
							}
							Studio.Fade(graphics, new Rectangle(0, 180, 700, 158), Color.Transparent, Ink.Black, 90f);
							Ink.Fill(graphics, Ink.Black, 0, 0, 700, 36);
							Ink.Fill(graphics, Ink.Red, 0, 0, 700, 3);
							Ink.Type(graphics, "PROMOTION PREVIEW     /     " + pick.ToUpperInvariant(), "Segoe UI", 13f, Ink.Light, new Rectangle(18, 4, 680, 30), (FontStyle)1, (TextFormatFlags)0);
							GraphicsState val9 = graphics.Save();
							graphics.TranslateTransform(246f, 61f);
							League.Mark(graphics, badges[m], 208, 141);
							graphics.Restore(val9);
							Ink.Fill(graphics, Ink.Red, 0, 288, 700, 3);
							TextFormatFlags align = (TextFormatFlags)32769;
							Ink.Type(graphics, (fighter == null) ? "UNSELECTED" : fighter.Name.ToUpperInvariant(), "Impact", 24f, Color.White, new Rectangle(5, 293, 312, 48), (FontStyle)0, align);
							Ink.Type(graphics, (booking == null) ? "TBA" : booking.name.ToUpperInvariant(), "Impact", 24f, Color.White, new Rectangle(383, 293, 312, 48), (FontStyle)0, align);
							Ink.Type(graphics, "VS", "Impact", 27f, Ink.Gold, new Rectangle(318, 293, 64, 48), (FontStyle)0, align);
							Ink.Type(graphics, (booking == null) ? "NO CONFIRMED OPPONENT" : "PREVIEW ONLY    /    EVENT ORGANISATION UNCONFIRMED", "Segoe UI", 12f, Ink.Dim, new Rectangle(10, 345, 680, 30), (FontStyle)1, align);
						};
						f.ShowDialog((IWin32Window)(object)this);
					}
					finally
					{
						if (guest != null)
						{
							((IDisposable)guest).Dispose();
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
		((Control)val3).Click += delegate
		{
			Guard(delegate
			{
				ArenaLibrary();
				refresh();
			});
		};
		((Control)verify).Click += delegate
		{
			Guard(delegate
			{
				refresh();
				if (profile != "Current mods")
				{
					Standalone.Verify(root, profile);
					ArenaGame();
					((Control)status).Text = profile + " standalone files verified.";
				}
				else
				{
					League.Install(root, current, check: true, verify: true);
					logos = ((current == "WFA") ? "Original selection" : "25 regions verified");
					selection();
					((Control)status).Text = "Offline check complete. Arena rendering needs an in-game check.";
				}
			});
		};
		EventHandler eventHandler = delegate(object sender, EventArgs e)
		{
			Guard(delegate
			{
				//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Invalid comparison between Unknown and I4
				if (profile != "Current mods")
				{
					Standalone.Select(root, "Current mods");
					refresh();
					((Control)status).Text = "Using current mods.";
				}
				else
				{
					string text = ((sender == restore) ? "WFA" : pick);
					if (text != "WFA")
					{
						ArenaGame();
					}
					if ((int)MessageBox.Show((IWin32Window)(object)this, (text == "WFA") ? "Restore the matching original WFA files and remove the venue request?" : ("Apply " + text + " to all WFA careers and shared screens? This edits six English tables, 25 graphics and the mat. The original game ignores the arena request. Close Recomp first."), "Shared promotion changes", (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
					{
						string text2 = League.Install(root, text);
						refresh();
						logos = ((text == "WFA") ? "Restored" : "Written");
						selection();
						((Control)status).Text = ((text2 == null) ? "Already up to date." : (text + " applied. Use Launch game. Backup   /   " + Path.GetFileName(text2)));
					}
				}
			});
		};
		((Control)build).Click += delegate
		{
			Guard(delegate
			{
				InstallArenaDialog();
				refresh();
			});
		};
		((Control)install).Click += eventHandler;
		((Control)restore).Click += eventHandler;
		((Control)removePatch).Click += delegate
		{
			Guard(delegate
			{
				RemoveArena();
				refresh();
			});
		};
	}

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
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Expected O, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected O, but got Unknown
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected O, but got Unknown
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Invalid comparison between Unknown and I4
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
		((Control)val2).Text = "Gear   /   Replace skin   /   Experimental";
		val2.Icon = ((Form)this).Icon;
		((Control)val2).Font = ((Control)this).Font;
		((Control)val2).BackColor = Ink.Page;
		((Control)val2).ForeColor = Ink.Light;
		val2.StartPosition = (FormStartPosition)4;
		((Control)val2).MinimumSize = new Size(925, 640);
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
				val4.Image = (Image)(object)val3;
				((Control)val4).BackColor = Ink.Black;
				PictureBox first = val4;
				PictureBox val5 = new PictureBox();
				val5.SizeMode = (PictureBoxSizeMode)4;
				((Control)val5).BackColor = Ink.Black;
				PictureBox after = val5;
				ComboBox val6 = new ComboBox();
				val6.DropDownStyle = (ComboBoxStyle)2;
				val6.FlatStyle = (FlatStyle)0;
				((Control)val6).BackColor = Ink.Line;
				((Control)val6).ForeColor = Ink.Light;
				((Control)val6).AccessibleName = "Roster skin";
				val6.MaxDropDownItems = 18;
				ComboBox list = val6;
				byte[] prior = SkinHistory(game, path, save);
				list.Items.Add((object)"Current saved artwork");
				if (prior != null)
				{
					list.Items.Add((object)"Before roster skin edits   /   Backup");
				}
				list.Items.AddRange((object[])list2.ToArray());
				Button disk = Btn("Save to fighter", null);
				((Control)disk).BackColor = Ink.Red;
				((Control)disk).Dock = (DockStyle)0;
				RadioButton val7 = new RadioButton();
				((Control)val7).Text = "Sleeve ink";
				val7.Checked = true;
				((Control)val7).ForeColor = Ink.Gold;
				RadioButton sleeves = val7;
				RadioButton val8 = new RadioButton();
				((Control)val8).Text = "Body ink";
				((Control)val8).ForeColor = Ink.Gold;
				RadioButton full = val8;
				RadioButton val9 = new RadioButton();
				((Control)val9).Text = "Full texture";
				((Control)val9).ForeColor = Ink.Gold;
				RadioButton raw = val9;
				Label val10 = new Label();
				((Control)val10).ForeColor = Ink.Dim;
				val10.TextAlign = (ContentAlignment)16;
				Label info = val10;
				Label val11 = new Label();
				((Control)val11).ForeColor = Ink.Gold;
				val11.TextAlign = (ContentAlignment)16;
				Label note = val11;
				Button previewBtn = Btn("Preview on fighter", null);
				((Control)previewBtn).Dock = (DockStyle)0;
				((Control)dlg).Controls.AddRange((Control[])(object)new Control[10]
				{
					(Control)first,
					(Control)after,
					(Control)list,
					(Control)sleeves,
					(Control)full,
					(Control)raw,
					(Control)info,
					(Control)note,
					(Control)previewBtn,
					(Control)disk
				});
				byte[] staged = null;
				Action invalidate = delegate
				{
					staged = null;
					((Control)disk).Enabled = false;
					((Control)info).Text = "Offline   /   Only " + target.Name + ". " + (raw.Checked ? "Replaces the entire face and body texture. Layouts may differ." : "Transfers dark artwork with soft edges. Preserves the face. Inspect shadows and seams.") + " Customize can regenerate saved textures.";
					((Control)note).Text = "Select a source and preview before saving.";
					if (after.Image != null)
					{
						after.Image.Dispose();
						after.Image = null;
					}
					try
					{
						if (((ListControl)list).SelectedIndex >= 0)
						{
							after.Image = (Image)(object)Art.Decode((((ListControl)list).SelectedIndex == 0) ? Binary.Slice(save, 64, 5570688) : ((list.SelectedItem is Shorts) ? ((Shorts)list.SelectedItem).Skin() : prior), skin: true);
						}
					}
					catch (Exception ex3)
					{
						((Control)note).Text = ex3.Message;
					}
				};
				list.SelectedIndexChanged += delegate
				{
					invalidate();
				};
				RadioButton[] array = (RadioButton[])(object)new RadioButton[3] { sleeves, full, raw };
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
				((Control)previewBtn).Click += delegate
				{
					//IL_0068: Unknown result type (might be due to invalid IL or missing references)
					//IL_007d: Expected O, but got Unknown
					try
					{
						invalidate();
						Binary.Require(after.Image != null && ((ListControl)list).SelectedIndex > 0, "Choose a different source first.");
						((Control)dlg).UseWaitCursor = true;
						staged = (raw.Checked ? Shorts.ReplaceSkin(save, (list.SelectedItem is Shorts) ? ((Shorts)list.SelectedItem).Skin() : prior) : TattooInk.Body(save, (Bitmap)after.Image, sleeves.Checked));
						Bitmap val12 = Art.Decode(Binary.Slice(staged, 64, 5570688), skin: true);
						after.Image.Dispose();
						after.Image = (Image)(object)val12;
						((Control)disk).Enabled = val12 != null && !Binary.Same(save, staged);
						((Control)note).Text = (((Control)disk).Enabled ? "Preview ready. Check the artwork on the right." : "No changes detected.");
					}
					catch (Exception ex2)
					{
						((Control)note).Text = ex2.Message;
					}
					finally
					{
						((Control)dlg).UseWaitCursor = false;
					}
				};
				((Control)disk).Click += delegate
				{
					//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_00c0: Invalid comparison between Unknown and I4
					try
					{
						Transactions.GameClosed();
						Binary.Require(staged != null && fighter == target && root == game && Binary.Same(File.ReadAllBytes(target.PathName), target.Caf), "Fighter changed. Reload saves.");
						if ((int)MessageBox.Show((IWin32Window)(object)dlg, "Save the preview to " + target.Name + " only? This replaces the saved artwork. A backup is created first.", "Save offline", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							string text = Transactions.Apply(game, new Dictionary<string, byte[]> { { path, save } }, new Dictionary<string, byte[]> { { path, staged } }, checkGame: true, "Skin from " + list.SelectedItem, target.Name);
							((Control)status).Text = ((text == null) ? "No changes." : ("Saved to " + target.Name + ". In-game appearance remains unverified."));
							dlg.DialogResult = (DialogResult)1;
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show((IWin32Window)(object)dlg, ex.Message, "Save skin");
					}
				};
				Action layout = delegate
				{
					int width = dlg.ClientSize.Width;
					int height = dlg.ClientSize.Height;
					int num2 = width / 2;
					((Control)sleeves).SetBounds(20, 49, 115, 35);
					((Control)full).SetBounds(142, 49, 130, 35);
					((Control)list).SetBounds(num2 + 10, 53, num2 - 30, 30);
					((Control)first).SetBounds(20, 92, num2 - 30, height - 218);
					((Control)after).SetBounds(num2 + 10, 92, num2 - 30, height - 218);
					((Control)info).SetBounds(20, height - 122, width - 40, 54);
					((Control)note).SetBounds(20, height - 63, width - 380, 54);
					((Control)raw).SetBounds(274, 49, 140, 35);
					((Control)previewBtn).SetBounds(width - 350, height - 56, 178, 38);
					((Control)disk).SetBounds(width - 164, height - 56, 144, 38);
					((Control)dlg).Invalidate();
				};
				Form obj = dlg;
				if (val == null)
				{
					val = (PaintEventHandler)delegate(object sender, PaintEventArgs e)
					{
						int num = dlg.ClientSize.Width / 2;
						Studio.Display(e.Graphics, "SAVED SKIN   /   " + target.Name.ToUpperInvariant(), new Rectangle(20, 14, num - 32, 26), Ink.Light);
						Studio.Display(e.Graphics, "SOURCE   /   PREVIEW", new Rectangle(num + 10, 14, num - 32, 26), Ink.Light);
					};
				}
				((Control)obj).Paint += val;
				((Control)dlg).Resize += delegate
				{
					layout();
				};
				layout();
				try
				{
					((ListControl)list).SelectedIndex = 0;
					if ((int)dlg.ShowDialog((IWin32Window)(object)this) == 1)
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
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected O, but got Unknown
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected O, but got Unknown
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Invalid comparison between Unknown and I4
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
		((Control)val2).Text = "Gear   /   Tattoo transfer   /   Experimental";
		val2.Icon = ((Form)this).Icon;
		((Control)val2).Font = ((Control)this).Font;
		((Control)val2).BackColor = Ink.Page;
		((Control)val2).ForeColor = Ink.Light;
		val2.StartPosition = (FormStartPosition)4;
		((Control)val2).MinimumSize = new Size(930, 635);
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
				val3.FlatStyle = (FlatStyle)0;
				((Control)val3).BackColor = Ink.Line;
				((Control)val3).ForeColor = Ink.Light;
				((Control)val3).AccessibleName = "Roster skin";
				val3.MaxDropDownItems = 18;
				ComboBox choice = val3;
				choice.Items.AddRange((object[])list.ToArray());
				NumericUpDown val4 = new NumericUpDown();
				val4.Minimum = 20m;
				val4.Maximum = 160m;
				val4.Value = 85m;
				((Control)val4).BackColor = Ink.Line;
				((Control)val4).ForeColor = Ink.Light;
				((Control)val4).AccessibleName = "Darkness threshold";
				NumericUpDown threshold = val4;
				NumericUpDown val5 = new NumericUpDown();
				val5.Minimum = 1m;
				val5.Maximum = 100m;
				val5.Value = 88m;
				((Control)val5).BackColor = Ink.Line;
				((Control)val5).ForeColor = Ink.Light;
				((Control)val5).AccessibleName = "Ink strength";
				NumericUpDown strength = val5;
				Button preview = Btn("Preview tattoo", null);
				Button commit = Btn("Save with backup", null);
				Button clear = Btn("Clear selection", null);
				Button[] array = (Button[])(object)new Button[3] { preview, commit, clear };
				foreach (Button val6 in array)
				{
					((Control)val6).Dock = (DockStyle)0;
				}
				((Control)commit).BackColor = Ink.Red;
				((Control)commit).Enabled = false;
				Label val7 = new Label();
				((Control)val7).ForeColor = Ink.Gold;
				val7.TextAlign = (ContentAlignment)16;
				Label text = val7;
				((Control)dlg).Controls.AddRange((Control[])(object)new Control[9]
				{
					left,
					right,
					(Control)choice,
					(Control)threshold,
					(Control)strength,
					(Control)preview,
					(Control)commit,
					(Control)clear,
					(Control)text
				});
				byte[] staged = null;
				Bitmap result = null;
				Action invalidate = delegate
				{
					staged = null;
					((Control)commit).Enabled = false;
					right.Skin = baseline;
					if (result != null)
					{
						((Image)result).Dispose();
						result = null;
					}
					((Control)right).Invalidate();
					((Control)preview).Enabled = left.Skin != null && left.Area.Width >= 12 && left.Area.Height >= 12 && right.Area.Width >= 12 && right.Area.Height >= 12;
					((Control)text).Text = (((Control)preview).Enabled ? "Raise the threshold to pick up lighter ink. Check for shadows and body hair before saving." : "Drag a box around the tattoo on the left, then draw its placement on the right.");
				};
				left.Changed = (right.Changed = invalidate);
				((Control)clear).Click += delegate
				{
					InkCanvas inkCanvas = left;
					Rectangle area = (right.Area = Rectangle.Empty);
					inkCanvas.Area = area;
					((Control)left).Invalidate();
					invalidate();
				};
				choice.SelectedIndexChanged += delegate
				{
					if (left.Skin != null)
					{
						((Image)left.Skin).Dispose();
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
						((Control)text).Text = ex3.Message;
					}
					((Control)left).Invalidate();
				};
				threshold.ValueChanged += delegate
				{
					invalidate();
				};
				strength.ValueChanged += delegate
				{
					invalidate();
				};
				((Control)preview).Click += delegate
				{
					try
					{
						invalidate();
						((Control)dlg).UseWaitCursor = true;
						staged = TattooInk.Transfer(save, left.Skin, left.Area, right.Area, (int)threshold.Value, (int)strength.Value);
						result = Art.Decode(Binary.Slice(staged, 64, 5570688), skin: true);
						right.Skin = result;
						((Control)right).Invalidate();
						((Control)commit).Enabled = result != null;
						((Control)text).Text = "Preview on " + target.Name + ". Close the game to save. The game may rebuild this skin after customization.";
					}
					catch (Exception ex2)
					{
						((Control)text).Text = ex2.Message;
					}
					finally
					{
						((Control)dlg).UseWaitCursor = false;
					}
				};
				((Control)commit).Click += delegate
				{
					//IL_0199: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_00c0: Invalid comparison between Unknown and I4
					try
					{
						Transactions.GameClosed();
						Binary.Require(staged != null && fighter == target && game == root && Binary.Same(File.ReadAllBytes(target.PathName), target.Caf), "The fighter changed. Reload saves and try again.");
						if ((int)MessageBox.Show((IWin32Window)(object)dlg, "Save the preview to " + target.Name + " only? This experimental edit changes the saved skin texture. The game may ignore or regenerate it. It does not add an editable tattoo slot. A backup will be created first.", "Confirm tattoo", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
						{
							string text2 = Transactions.Apply(game, new Dictionary<string, byte[]> { { path, save } }, new Dictionary<string, byte[]> { { path, staged } }, checkGame: true, "Tattoo from " + choice.SelectedItem, target.Name);
							((Control)status).Text = ((text2 == null) ? "No changes." : ("Tattoo texture saved. Backup  /  " + Path.GetFileName(text2)));
							dlg.DialogResult = (DialogResult)1;
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show((IWin32Window)(object)dlg, ex.Message, "Tattoo transfer");
					}
				};
				Action layout = delegate
				{
					int width2 = dlg.ClientSize.Width;
					int height2 = dlg.ClientSize.Height;
					int num = width2 / 2;
					((Control)choice).SetBounds(20, 55, num - 31, 28);
					((Control)left).SetBounds(20, 94, num - 30, height2 - 215);
					((Control)right).SetBounds(num + 10, 94, num - 30, height2 - 215);
					((Control)threshold).SetBounds(112, height2 - 101, 72, 28);
					((Control)strength).SetBounds(299, height2 - 101, 72, 28);
					((Control)clear).SetBounds(width2 - 492, height2 - 106, 143, 36);
					((Control)preview).SetBounds(width2 - 341, height2 - 106, 145, 36);
					((Control)commit).SetBounds(width2 - 188, height2 - 106, 168, 36);
					((Control)text).SetBounds(20, height2 - 64, width2 - 40, 48);
					((Control)dlg).Invalidate();
				};
				Form obj = dlg;
				if (val == null)
				{
					val = (PaintEventHandler)delegate(object sender, PaintEventArgs e)
					{
						int width = dlg.ClientSize.Width;
						int height = dlg.ClientSize.Height;
						Studio.Display(e.Graphics, "01   SELECT INK", new Rectangle(20, 14, width / 2 - 35, 26), Ink.Light);
						Studio.Display(e.Graphics, "02   PLACE ON " + target.Name.ToUpperInvariant(), new Rectangle(width / 2 + 10, 14, width / 2 - 35, 26), Ink.Light);
						Ink.Type(e.Graphics, "Flat skin preview   /   Dark ink only   /   Offline save", "Segoe UI", 14f, Ink.Dim, new Rectangle(width / 2 + 10, 52, width / 2 - 30, 29), (FontStyle)0, (TextFormatFlags)0);
						Ink.Type(e.Graphics, "Threshold", "Segoe UI", 14f, Ink.Light, new Rectangle(20, height - 101, 90, 28), (FontStyle)0, (TextFormatFlags)0);
						Ink.Type(e.Graphics, "Strength %", "Segoe UI", 14f, Ink.Light, new Rectangle(205, height - 101, 94, 28), (FontStyle)0, (TextFormatFlags)0);
					};
				}
				((Control)obj).Paint += val;
				((Control)dlg).Resize += delegate
				{
					layout();
				};
				layout();
				try
				{
					choice.SelectedItem = list.FirstOrDefault((Shorts x) => x.id == 58) ?? list[0];
					if ((int)dlg.ShowDialog((IWin32Window)(object)this) == 1)
					{
						ResetGear();
					}
				}
				finally
				{
					if (left.Skin != null)
					{
						((Image)left.Skin).Dispose();
					}
					if (result != null)
					{
						((Image)result).Dispose();
					}
				}
			}
			finally
			{
				if (baseline != null)
				{
					((IDisposable)baseline).Dispose();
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TabPage val = new TabPage("Gear");
		((Control)val).BackColor = Ink.Page;
		((Control)val).Padding = new Padding(23, 0, 23, 0);
		TabPage page = val;
		tabs.TabPages.Add(page);
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).BackColor = Ink.Page;
		gearHost = smoothPanel;
		((Control)page).Controls.Add((Control)(object)gearHost);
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
			while (((ArrangedElementCollection)((Control)gearHost).Controls).Count > 0)
			{
				((Component)(object)((Control)gearHost).Controls[0]).Dispose();
			}
			if (tabs.SelectedIndex == 11)
			{
				OpenGear();
			}
		}
	}

	private void OpenGear()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		if (((ArrangedElementCollection)((Control)gearHost).Controls).Count != 0)
		{
			return;
		}
		try
		{
			Binary.Require(fighter == null || fighter.Record == null, "Roster gear is shared with the original fighter. Individual gear requires a created fighter texture.");
			Shorts10();
		}
		catch (Exception ex)
		{
			while (((ArrangedElementCollection)((Control)gearHost).Controls).Count > 0)
			{
				((Component)(object)((Control)gearHost).Controls[0]).Dispose();
			}
			Control.ControlCollection controls = ((Control)gearHost).Controls;
			Label val = new Label();
			((Control)val).Text = "GEAR" + Environment.NewLine + Environment.NewLine + ex.Message;
			((Control)val).Dock = (DockStyle)5;
			val.TextAlign = (ContentAlignment)32;
			((Control)val).ForeColor = Ink.Dim;
			controls.Add((Control)(object)val);
		}
	}

	private void Shorts10()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected O, but got Unknown
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Expected O, but got Unknown
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Expected O, but got Unknown
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		Binary.Require(fighter != null && !fighter.Pending && roster != null, "Choose a saved fighter with completed setup.");
		string path = Path.Combine(Path.GetDirectoryName(fighter.PathName), "CAFTEX.DAT");
		byte[] original = File.ReadAllBytes(path);
		Shorts.Verify(original);
		((Control)this).UseWaitCursor = true;
		List<Shorts> all;
		try
		{
			all = Shorts.Catalog(root, roster);
		}
		finally
		{
			((Control)this).UseWaitCursor = false;
		}
		Binary.Require(all.Count > 0, "No compatible 1024 × 512 shorts found in this installation.");
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).BackColor = Ink.Page;
		((Control)smoothPanel).ForeColor = Ink.Light;
		SmoothPanel form = smoothPanel;
		((Control)gearHost).Controls.Add((Control)(object)form);
		Bitmap before = Shorts.Preview(original);
		TextBox val = new TextBox();
		((Control)val).BackColor = Ink.Line;
		((Control)val).ForeColor = Ink.Light;
		((TextBoxBase)val).BorderStyle = (BorderStyle)1;
		((Control)val).AccessibleName = "Search gear by fighter or number";
		TextBox query = val;
		ListBox val2 = new ListBox();
		((Control)val2).BackColor = Ink.Card;
		((Control)val2).ForeColor = Ink.Light;
		val2.BorderStyle = (BorderStyle)0;
		((Control)val2).Font = new Font("Segoe UI", 10f);
		val2.IntegralHeight = false;
		((Control)val2).AccessibleName = "Roster shorts";
		ListBox list = val2;
		PictureBox val3 = new PictureBox();
		((Control)val3).BackColor = Ink.Black;
		val3.SizeMode = (PictureBoxSizeMode)4;
		PictureBox preview = val3;
		Button apply = Btn("Save shorts offline", null);
		((Control)apply).BackColor = Ink.Red;
		NumericUpDown val4 = new NumericUpDown();
		val4.Minimum = 55m;
		val4.Maximum = 100m;
		val4.Value = 100m;
		((Control)val4).BackColor = Ink.Line;
		((Control)val4).ForeColor = Ink.Light;
		((Control)val4).AccessibleName = "Hem position percent";
		NumericUpDown hem = val4;
		Button fit = Btn("Fit long shorts 76%", null);
		Button reset = Btn("100%", null);
		Button compare = Btn("Show fighter file", null);
		bool savedView = false;
		SmoothPanel smoothPanel2 = new SmoothPanel();
		((Control)smoothPanel2).BackColor = Ink.Black;
		SmoothPanel stage = smoothPanel2;
		Label val5 = new Label();
		((Control)val5).ForeColor = Ink.Dim;
		val5.TextAlign = (ContentAlignment)16;
		((Control)val5).Font = new Font("Segoe UI", 9f);
		((Control)val5).Text = "Only " + fighter.Name + "   /   Close Recomp to save. Customize may rebuild this texture.";
		Label note = val5;
		Button[] array = (Button[])(object)new Button[4] { apply, fit, reset, compare };
		foreach (Button val6 in array)
		{
			((Control)val6).Dock = (DockStyle)0;
		}
		Label val7 = new Label();
		((Control)val7).ForeColor = Ink.Gold;
		((Control)val7).Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val7.TextAlign = (ContentAlignment)64;
		Label hands = val7;
		((Control)form).Controls.Add((Control)(object)hands);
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
					((Control)obj2).Text = (string)text4;
				}
			}
			catch (IOException)
			{
				((Control)hands).Text = "";
			}
			catch (UnauthorizedAccessException)
			{
				((Control)hands).Text = "";
			}
		};
		readHands();
		((Control)form).VisibleChanged += delegate
		{
			if (((Control)form).Visible)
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
		((Control)skins).Dock = (DockStyle)0;
		((Control)skins).BackColor = Ink.Red;
		((Control)form).Controls.Add((Control)(object)skins);
		Button tattoos = Btn("Copy tattoos…", delegate
		{
			Guard(delegate
			{
				TattooStudio();
			});
		});
		((Control)tattoos).Dock = (DockStyle)0;
		((Control)form).Controls.Add((Control)(object)tattoos);
		ToolTip val8 = new ToolTip();
		val8.InitialDelay = 250;
		val8.AutoPopDelay = 15000;
		ToolTip hints = val8;
		((Component)(object)form).Disposed += delegate
		{
			((Component)(object)hints).Dispose();
		};
		hints.SetToolTip((Control)(object)apply, "Game closed. Writes only this fighter’s saved artwork at the selected hem. The game may display the shared design instead.");
		hints.SetToolTip((Control)(object)hem, "55% to 100%. A lower value moves the bottom trim up without changing the 3D model.");
		hints.SetToolTip((Control)(object)compare, "Compare against the image stored in this fighter’s save. Shared game artwork can differ.");
		hints.SetToolTip((Control)(object)reset, "Return to the original 100% height. This does not undo a saved change.");
		hints.SetToolTip((Control)(object)skins, "Preview sleeve ink, body ink or a full texture for this fighter only.");
		hints.SetToolTip((Control)(object)tattoos, "Select a tattoo from a compatible roster skin and preview it on this fighter. Offline only.");
		Dictionary<int, Bitmap> faces = new Dictionary<int, Bitmap>();
		((Component)(object)form).Disposed += delegate
		{
			foreach (Bitmap value2 in faces.Values)
			{
				if (value2 != null)
				{
					((Image)value2).Dispose();
				}
			}
			if (before != null)
			{
				((Image)before).Dispose();
			}
			if (preview.Image != null)
			{
				preview.Image.Dispose();
			}
		};
		list.DrawMode = (DrawMode)1;
		list.ItemHeight = 49;
		list.DrawItem += (DrawItemEventHandler)delegate(object sender, DrawItemEventArgs e)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Invalid comparison between Unknown and I4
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
					Ink.Photo(graphics3, (Image)(object)value, 9, top + 3, 45, flag ? 1f : 0.7f);
				}
				else
				{
					Ink.Type(graphics3, "#" + shorts5.id, "Segoe UI", 12f, Ink.Dim, new Rectangle(8, top, 48, 48), (FontStyle)1, (TextFormatFlags)0);
				}
				Ink.Type(graphics3, shorts5.name.Split(new char[1] { '/' })[0].Trim(), "Segoe UI", 14f, Ink.Light, new Rectangle(62, top + 3, width4 - 75, 23), (FontStyle)1, (TextFormatFlags)0);
				Ink.Type(graphics3, (shorts5.name.EndsWith("Home") ? "HOME" : "ALTERNATE") + "     /     " + shorts5.id.ToString("D3"), "Segoe UI", 11f, flag ? Ink.Gold : Ink.Dim, new Rectangle(62, top + 24, width4 - 75, 19), (FontStyle)1, (TextFormatFlags)0);
			}
		};
		((Control)form).Controls.AddRange((Control[])(object)new Control[9]
		{
			(Control)query,
			(Control)list,
			(Control)stage,
			(Control)apply,
			(Control)hem,
			(Control)fit,
			(Control)reset,
			(Control)compare,
			(Control)note
		});
		((Control)stage).Controls.Add((Control)(object)preview);
		((Control)stage).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			Graphics graphics2 = e.Graphics;
			int width3 = ((Control)stage).Width;
			int height2 = ((Control)stage).Height;
			if (width3 >= 100 && height2 >= 100)
			{
				Studio.Backdrop(graphics2, new Rectangle(0, 0, width3, 72));
				Studio.Fade(graphics2, new Rectangle(0, 0, width3, 72), Ink.Black, Color.FromArgb(110, Ink.Black), 0f);
				Shorts shorts4 = list.SelectedItem as Shorts;
				string text = (savedView ? fighter.Name : ((shorts4 == null) ? "No matching design" : shorts4.name.Split(new char[1] { '/' })[0].Trim()));
				Studio.Display(graphics2, text.ToUpperInvariant(), new Rectangle(18, 11, width3 - 185, 25), Ink.Light);
				Ink.Type(graphics2, savedView ? "SAVED TEXTURE" : ((shorts4 == null) ? "SEARCH ROSTER" : ((shorts4.name.EndsWith("Home") ? "HOME" : "ALTERNATE") + "    /    FLAT ARTWORK")), "Segoe UI", 11f, Ink.Gold, new Rectangle(18, 40, width3 - 40, 19), (FontStyle)1, (TextFormatFlags)0);
				Ink.Fill(graphics2, Ink.Line, 0, 67, width3, 1);
				if (savedView && before != null)
				{
					Rectangle bounds = ((Control)preview).Bounds;
					float num6 = Math.Min((float)bounds.Width / (float)((Image)before).Width, (float)bounds.Height / (float)((Image)before).Height);
					int num7 = (int)((float)((Image)before).Width * num6);
					int num8 = (int)((float)((Image)before).Height * num6);
					graphics2.DrawImage((Image)(object)before, bounds.X + (bounds.Width - num7) / 2, bounds.Y + (bounds.Height - num8) / 2, num7, num8);
				}
			}
		};
		((Control)compare).Click += delegate
		{
			savedView = !savedView;
			((Control)preview).Visible = !savedView;
			((Control)compare).Text = (savedView ? "Back to design" : "Show fighter file");
			((Control)stage).Invalidate();
		};
		((Control)form).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width2 = ((Control)form).Width;
			int left = ((Control)stage).Left;
			Studio.Display(graphics, "GEAR", new Rectangle(0, 13, 135, 28), Ink.Light);
			Ink.Type(graphics, list.Items.Count + " SHORTS DESIGNS", "Segoe UI", 12f, Ink.Dim, new Rectangle(85, 14, width2 - 672, 29), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, "SEARCH ROSTER", "Segoe UI", 11f, Ink.Dim, new Rectangle(0, 54, ((Control)query).Width, 20), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, "HEM   %", "Segoe UI", 12f, Ink.Light, new Rectangle(left, ((Control)fit).Top, 61, 34), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, "Lower % lifts trim", "Segoe UI", 12f, Ink.Dim, new Rectangle(((Control)reset).Right + 12, ((Control)fit).Top, Math.Max(0, width2 - ((Control)reset).Right - 15), 34), (FontStyle)0, (TextFormatFlags)0);
			Ink.Fill(graphics, Ink.Line, 0, ((Control)note).Top - 4, width2, 1);
		};
		Action layout = delegate
		{
			int width = ((Control)form).Width;
			int height = ((Control)form).Height;
			if (width >= 500 && height >= 300)
			{
				int num = Math.Max(250, Math.Min(350, width * 31 / 100));
				int num2 = num + 18;
				int num3 = width - num2;
				int num4 = height - 54;
				((Control)query).SetBounds(0, 78, num, 28);
				((Control)list).SetBounds(0, 114, num, num4 - 128);
				((Control)stage).SetBounds(num2, 54, num3, num4 - 120);
				((Control)preview).SetBounds(12, 75, num3 - 24, ((Control)stage).Height - 85);
				((Control)compare).SetBounds(width - 164, 70, 149, 34);
				((Control)compare).BringToFront();
				((Control)skins).SetBounds(width - 149, 9, 149, 35);
				((Control)tattoos).SetBounds(width - 298, 9, 141, 35);
				((Control)hands).SetBounds(width - 581, 9, 270, 35);
				((Control)hem).SetBounds(num2 + 62, num4 - 51, 76, 30);
				((Control)fit).SetBounds(num2 + 151, num4 - 55, 158, 35);
				((Control)reset).SetBounds(num2 + 317, num4 - 55, 68, 35);
				int num5 = Math.Min(175, (width - 305) / 3);
				((Control)apply).SetBounds(width - num5, num4 + 4, num5, 37);
				((Control)note).SetBounds(0, num4, ((Control)apply).Left - 10, 48);
				((Control)stage).Invalidate();
				((Control)form).Invalidate();
			}
		};
		((Control)form).Resize += delegate
		{
			layout();
		};
		layout();
		byte[] staged = null;
		int fitPercent = 100;
		Action refreshFit = delegate
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			((Control)apply).Enabled = false;
			staged = null;
			Shorts shorts3 = list.SelectedItem as Shorts;
			Image image = preview.Image;
			preview.Image = null;
			if (image != null)
			{
				image.Dispose();
			}
			savedView = false;
			((Control)preview).Visible = true;
			((Control)compare).Text = "Show fighter file";
			((Control)stage).Invalidate();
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
					preview.Image = (Image)(object)val9.Clone(new Rectangle(0, 0, ((Image)val9).Width, 4 * ((128 * fitPercent + 50) / 100)), ((Image)val9).PixelFormat);
				}
				finally
				{
					((IDisposable)val9)?.Dispose();
				}
				staged = array3;
				((Control)apply).Enabled = true;
			}
			catch (Exception ex2)
			{
				((Control)status).Text = ex2.Message;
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
		((Control)fit).Click += delegate
		{
			hem.Value = 76m;
		};
		((Control)reset).Click += delegate
		{
			hem.Value = 100m;
		};
		Action filter = delegate
		{
			list.BeginUpdate();
			list.Items.Clear();
			foreach (Shorts item in all)
			{
				if (Matches(item.name.Split(new char[1] { '/' })[0].Trim(), ((Control)query).Text) || item.name.IndexOf(((Control)query).Text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					list.Items.Add((object)item);
				}
			}
			list.EndUpdate();
			((Control)stage).Invalidate();
			((Control)form).Invalidate();
			((Control)apply).Enabled = false;
			if (list.Items.Count > 0)
			{
				((ListControl)list).SelectedIndex = 0;
			}
			else
			{
				savedView = false;
				((Control)preview).Visible = true;
				((Control)compare).Text = "Show fighter file";
				if (preview.Image != null)
				{
					preview.Image.Dispose();
				}
				preview.Image = null;
			}
		};
		((Control)query).TextChanged += delegate
		{
			filter();
		};
		Shorts shorts = ((lastGearRoot == root) ? all.FirstOrDefault((Shorts x) => x.name == lastGearName) : null);
		filter();
		if (shorts != null)
		{
			list.SelectedItem = shorts;
		}
		((Control)apply).Click += delegate
		{
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Invalid comparison between Unknown and I4
			try
			{
				if (savedView)
				{
					compare.PerformClick();
					((Control)status).Text = "Review the selected roster design before applying.";
				}
				else if (staged != null && list.SelectedItem != null)
				{
					Transactions.GameClosed();
					Binary.Require(Binary.Same(fighter.Caf, File.ReadAllBytes(fighter.PathName)), "Fighter changed. Reload saves first.");
					if ((int)MessageBox.Show((IWin32Window)(object)form, string.Concat("This only changes the saved texture. The shared design may still appear in-game. Copy ", list.SelectedItem, " to ", fighter.Name, "? This experimental edit replaces the shorts textures only. Restore backup can undo it before further gear changes."), "Copy shorts", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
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
							((Image)before).Dispose();
						}
						before = Shorts.Preview(original);
						((Control)stage).Invalidate();
						((Control)status).Text = "Shorts saved. Backup  /  " + Path.GetFileName(path2);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show((IWin32Window)(object)form, ex.Message, "Equipment", (MessageBoxButtons)0, (MessageBoxIcon)48);
			}
		};
	}

	public EditorForm()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Expected O, but got Unknown
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected O, but got Unknown
		FormClosedEventHandler val = null;
		FormClosingEventHandler val2 = null;
		careers = new List<CareerRecord>();
		Timer val3 = new Timer();
		val3.Interval = 4000;
		scanTimer = val3;
		snapshot = "";
		pendingScan = "";
		scanWarning = "";
		rootBox = new TextBox();
		fighters = new ComboBox();
		status = new Label();
		fighterInfo = new Label();
		stats = Grid();
		tech = Grid();
		background = Grid();
		actions = new NumericUpDown();
		cap = new NumericUpDown();
		useCap = new CheckBox();
		tabs = (TabControl)(object)new Pages();
		banner = new Banner();
		portrait = new PictureBox();
		moves = new Dictionary<int, Move>();
		donors = new ComboBox();
		preview = Grid();
		rosterInfo = new Label();
		campGrid = Grid();
		shopGrid = Grid();
		lengths = (RadioButton[])(object)new RadioButton[CareerLength.Presets.Length];
		lengthInfo = new Label();
		lengthNote = new Label();
		edition = new Label();
		switches = (CheckBox[])(object)new CheckBox[7];
		NumericUpDown val4 = new NumericUpDown();
		val4.Minimum = 18m;
		val4.Maximum = 45m;
		val4.Value = 23m;
		((Control)val4).Width = 64;
		startAge = val4;
		applied65 = new HashSet<string>();
		nav = new RailButton[14];
		values = (TextBox[])(object)new TextBox[22];
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		campBoard = smoothPanel;
		watch07 = new SaveWatch();
		history07 = Grid();
		storyText = "";
		storyFile = "";
		watchText = "";
		opponent10 = "";
		Timer val5 = new Timer();
		val5.Interval = 16;
		motion10 = val5;
		phase10 = 1f;
		photoId = -1;
		timeline = new List<Buzz>();
		drafts = new Dictionary<string, string>();
		anchor08 = "";
		player08 = "";
		current08 = "";
		selected09 = "";
		top09 = "";
		Timer val6 = new Timer();
		val6.Interval = 16;
		fade10 = val6;
		Timer val7 = new Timer();
		val7.Interval = 8000;
		notice10 = val7;
		fadeClock10 = new Stopwatch();
		model094 = "";
		ComboBox[] array = (ComboBox[])(object)new ComboBox[2] { donors, fighters };
		foreach (ComboBox val8 in array)
		{
			((Control)val8).BackColor = Ink.Card;
			((Control)val8).ForeColor = Ink.Light;
			val8.FlatStyle = (FlatStyle)0;
			val8.DrawMode = (DrawMode)1;
			val8.ItemHeight = 23;
			val8.DrawItem += (DrawItemEventHandler)delegate(object sender, DrawItemEventArgs e)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected O, but got Unknown
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Invalid comparison between Unknown and I4
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				ComboBox val9 = (ComboBox)sender;
				int num = ((e.Index < 0) ? ((ListControl)val9).SelectedIndex : e.Index);
				SolidBrush val10 = new SolidBrush(((e.State & DrawItemState.Selected) != 0) ? Ink.Line : Ink.Card);
				try
				{
					e.Graphics.FillRectangle((Brush)(object)val10, e.Bounds);
				}
				finally
				{
					((IDisposable)val10)?.Dispose();
				}
				if (num >= 0 && num < val9.Items.Count)
				{
					TextRenderer.DrawText((IDeviceContext)(object)e.Graphics, val9.Items[num].ToString(), ((Control)val9).Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Navy, (TextFormatFlags)34820);
				}
			};
		}
		Studio.Dark((Form)(object)this);
		((Form)this).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		((Control)this).Text = "UFC Undisputed 3 Career Companion v1.0.5";
		((Control)this).MinimumSize = new Size(1100, 725);
		Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
		((Form)this).Size = new Size(Math.Min(1340, workingArea.Width - 24), Math.Min(920, workingArea.Height - 24));
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Font = new Font("Segoe UI", 10f);
		((Control)this).BackColor = Paper;
		Shell();
		((Form)this).ClientSize = new Size(Math.Min(1280, Screen.PrimaryScreen.WorkingArea.Width - 20), Math.Min(876, Screen.PrimaryScreen.WorkingArea.Height - 44));
		if (val == null)
		{
			val = (FormClosedEventHandler)delegate
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				if (((Control)portrait).Tag != null)
				{
					((Image)((Control)portrait).Tag).Dispose();
				}
			};
		}
		((Form)this).FormClosed += val;
		if (val2 == null)
		{
			val2 = (FormClosingEventHandler)delegate(object s, FormClosingEventArgs e)
			{
				if (!Discard())
				{
					((CancelEventArgs)(object)e).Cancel = true;
				}
			};
		}
		((Form)this).FormClosing += val2;
	}

	private static DataGridView Grid()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		DataGridView val = new DataGridView();
		((Control)val).Dock = (DockStyle)5;
		val.AllowUserToAddRows = false;
		val.AllowUserToDeleteRows = false;
		val.AllowUserToResizeRows = false;
		val.RowHeadersVisible = false;
		val.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		val.BackgroundColor = Ink.Card;
		val.BorderStyle = (BorderStyle)0;
		val.SelectionMode = (DataGridViewSelectionMode)0;
		val.MultiSelect = false;
		val.RowTemplate.Height = 35;
		val.ColumnHeadersHeight = 38;
		val.EnableHeadersVisualStyles = false;
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		val2.BackColor = Ink.Black;
		val2.ForeColor = Ink.Dim;
		val2.SelectionBackColor = Ink.Black;
		val2.SelectionForeColor = Ink.Light;
		val.ColumnHeadersDefaultCellStyle = val2;
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		val3.BackColor = Color.FromArgb(28, 32, 41);
		val.AlternatingRowsDefaultCellStyle = val3;
		DataGridView val4 = val;
		val4.CellBorderStyle = (DataGridViewCellBorderStyle)8;
		val4.GridColor = Ink.Page;
		val4.DefaultCellStyle.BackColor = Ink.Card;
		val4.DefaultCellStyle.ForeColor = Ink.Light;
		val4.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
		val4.DefaultCellStyle.SelectionBackColor = Color.FromArgb(93, 34, 48);
		val4.DefaultCellStyle.SelectionForeColor = Navy;
		val4.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
		val4.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val4.ColumnHeadersBorderStyle = (DataGridViewHeaderBorderStyle)4;
		val4.ColumnAdded += (DataGridViewColumnEventHandler)delegate(object sender, DataGridViewColumnEventArgs e)
		{
			e.Column.SortMode = (DataGridViewColumnSortMode)0;
		};
		return val4;
	}

	private Button Btn(string label, EventHandler click)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		Action09 action = new Action09();
		((Control)action).Text = label;
		((Control)action).Dock = (DockStyle)5;
		((Control)action).Height = 34;
		((ButtonBase)action).FlatStyle = (FlatStyle)0;
		((Control)action).BackColor = ((label == "Save fighter") ? Red : Ink.Line);
		((Control)action).Margin = new Padding(4);
		Action09 action2 = action;
		((ButtonBase)action2).FlatAppearance.BorderSize = 0;
		((Control)action2).Cursor = Cursors.Hand;
		((Control)action2).Font = new Font("Segoe UI", 9f, (FontStyle)1);
		((Control)action2).ForeColor = Navy;
		((Control)action2).Click += click;
		return (Button)(object)action2;
	}

	private TableLayoutPanel Tab(string title, string description)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		TabPage val = new TabPage(title);
		((Control)val).BackColor = Paper;
		((Control)val).Padding = new Padding(23, 0, 23, 0);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		val3.ColumnCount = 1;
		val3.RowCount = 3;
		TableLayoutPanel val4 = val3;
		val4.RowStyles.Add(new RowStyle((SizeType)1, 83f));
		val4.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val4.RowStyles.Add(new RowStyle((SizeType)1, 62f));
		((Control)val2).Controls.Add((Control)(object)val4);
		Panel val5 = new Panel();
		((Control)val5).Dock = (DockStyle)5;
		((Control)val5).Margin = Padding.Empty;
		Panel heading = val5;
		((Control)heading).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Ink.Slant(graphics, Ink.Red, 8, 5, 24, 7);
			Studio.Display(graphics, title.ToUpperInvariant(), new Rectangle(20, 6, ((Control)heading).Width - 35, 25), Ink.Light);
			Ink.Fill(graphics, Ink.Line, 0, ((Control)heading).Height - 4, ((Control)heading).Width, 1);
		};
		Control.ControlCollection controls = ((Control)heading).Controls;
		Label val6 = new Label();
		((Control)val6).Text = description;
		((Control)val6).ForeColor = Ink.Dim;
		((Control)val6).Font = new Font("Segoe UI", 9f);
		((Control)val6).Dock = (DockStyle)2;
		((Control)val6).Height = 44;
		controls.Add((Control)(object)val6);
		val4.Controls.Add((Control)(object)heading, 0, 0);
		return val4;
	}

	private void Track(DataGridView g)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		g.CellValueChanged += (DataGridViewCellEventHandler)delegate
		{
			if (!loading)
			{
				if (g == background)
				{
					bgDirty = true;
				}
				else
				{
					fighterDirty = true;
				}
			}
		};
		g.DataError += (DataGridViewDataErrorEventHandler)delegate(object s, DataGridViewDataErrorEventArgs e)
		{
			e.ThrowException = false;
			((Control)status).Text = "Enter a whole number in the supported range.";
		};
	}

	private void PaintScale(object sender, DataGridViewCellPaintingEventArgs e)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (e.ColumnIndex == 2 && e.RowIndex >= 0)
		{
			int.TryParse(Convert.ToString(stats.Rows[e.RowIndex].Cells[1].Value), out var result);
			e.PaintBackground(e.ClipBounds, false);
			Rectangle cellBounds = e.CellBounds;
			cellBounds.Inflate(-15, 0);
			cellBounds.Y += cellBounds.Height / 2 - 3;
			cellBounds.Height = 6;
			e.Graphics.FillRectangle(Brushes.Gainsboro, cellBounds);
			cellBounds.Width = cellBounds.Width * Math.Max(0, Math.Min(255, result)) / 255;
			SolidBrush val = new SolidBrush(Red);
			try
			{
				e.Graphics.FillRectangle((Brush)(object)val, cellBounds);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			((HandledEventArgs)(object)e).Handled = true;
		}
	}

	private void BuildStats()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Fighter attributes", "Edit offline ratings from 0 to 255. Saving includes pending technique changes.\nClose the game before saving. Live ratings require a supported created fighter.");
		stats.Columns.Add("Stat", "Rating");
		((DataGridViewBand)stats.Columns[0]).ReadOnly = true;
		stats.Columns[0].FillWeight = 75f;
		stats.Columns.Add("Value", "Edit value");
		stats.EditMode = (DataGridViewEditMode)0;
		stats.Columns[1].FillWeight = 32f;
		((DataGridViewBand)stats.Columns[1]).DefaultCellStyle.Font = new Font("Segoe UI", 10f, (FontStyle)1);
		stats.Columns.Add("Scale", "Rating scale   /   255");
		((DataGridViewBand)stats.Columns[2]).ReadOnly = true;
		stats.CellPainting += new DataGridViewCellPaintingEventHandler(PaintScale);
		stats.CellValueChanged += (DataGridViewCellEventHandler)delegate
		{
			stats.InvalidateColumn(2);
		};
		Track(stats);
		val.Controls.Add(Board(), 0, 1);
		stats.CellValueChanged += (DataGridViewCellEventHandler)delegate(object sender, DataGridViewCellEventArgs e)
		{
			if (!loading && e.RowIndex >= 0 && e.ColumnIndex == 1 && stats.Rows.Count == 22 && ((Control)values[e.RowIndex]).Text != Convert.ToString(stats.Rows[e.RowIndex].Cells[1].Value))
			{
				SyncRatings();
			}
		};
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		((Control)val2).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val3 = val2;
		Control.ControlCollection controls = ((Control)val3).Controls;
		Label val4 = new Label();
		((Control)val4).Text = "Training actions  /  100";
		((Control)val4).AutoSize = true;
		((Control)val4).Margin = new Padding(0, 12, 8, 0);
		controls.Add((Control)(object)val4);
		actions.Maximum = 100m;
		((Control)actions).Width = 72;
		((Control)actions).Margin = new Padding(0, 8, 20, 0);
		actions.ValueChanged += delegate
		{
			if (!loading)
			{
				fighterDirty = true;
			}
		};
		((Control)val3).Controls.Add((Control)(object)actions);
		Button val5 = Btn("Set ratings to 255", delegate
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (fighter != null)
			{
				foreach (DataGridViewRow item in (IEnumerable)stats.Rows)
				{
					DataGridViewRow val7 = item;
					val7.Cells[1].Value = 255;
				}
			}
		});
		((Control)val5).Dock = (DockStyle)0;
		((Control)val5).Width = 165;
		((Control)val3).Controls.Add((Control)(object)val5);
		save = Btn("Save fighter", SaveFighter);
		((Control)save).Dock = (DockStyle)0;
		((Control)save).Width = 160;
		((Control)save).BackColor = Red;
		((Control)save).ForeColor = Color.White;
		((Control)val3).Controls.Add((Control)(object)save);
		live094 = Btn("Live ratings", delegate
		{
			Guard(LiveWindow);
		});
		Button val6 = live094;
		((Control)val6).Dock = (DockStyle)0;
		((Control)val6).Width = 138;
		((Control)val6).BackColor = Ink.Gold;
		((Control)val6).ForeColor = Ink.Black;
		((Control)val3).Controls.Add((Control)(object)val6);
		val.Controls.Add((Control)(object)val3, 0, 2);
	}

	private void BuildRoster()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected O, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Copy moves", "Choose a fighter. Both buttons send changes to Techniques for review. Save fighter commits them.\\nMerge keeps compatible moves and higher levels. Replacement removes moves missing from the roster list.".Replace("\\n", Environment.NewLine));
		TableLayoutPanel val2 = new TableLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		val2.ColumnCount = 1;
		val2.RowCount = 2;
		TableLayoutPanel val3 = val2;
		val3.RowStyles.Add(new RowStyle((SizeType)1, 40f));
		val3.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		TableLayoutPanel val4 = new TableLayoutPanel();
		((Control)val4).Dock = (DockStyle)5;
		val4.ColumnCount = 2;
		TableLayoutPanel val5 = val4;
		val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		((Control)donors).Dock = (DockStyle)5;
		donors.DropDownStyle = (ComboBoxStyle)2;
		donors.AutoCompleteSource = (AutoCompleteSource)256;
		donors.AutoCompleteMode = (AutoCompleteMode)3;
		donors.SelectedIndexChanged += delegate
		{
			ShowDonor();
		};
		pickDonor = Btn("Search roster", PickRoster);
		((ButtonBase)pickDonor).TextAlign = (ContentAlignment)16;
		((Control)pickDonor).Padding = new Padding(9, 0, 0, 0);
		val5.Controls.Add((Control)(object)pickDonor, 0, 0);
		rosterInfo.TextAlign = (ContentAlignment)16;
		((Control)rosterInfo).Dock = (DockStyle)5;
		val5.Controls.Add((Control)(object)rosterInfo, 1, 0);
		val3.Controls.Add((Control)(object)val5, 0, 0);
		preview.ReadOnly = true;
		preview.CellPainting += new DataGridViewCellPaintingEventHandler(DrawLevel);
		tech.CellPainting += new DataGridViewCellPaintingEventHandler(DrawLevel);
		preview.Columns.Add("Move", "Compatible technique");
		preview.Columns.Add("Level", "Roster level");
		preview.Columns[1].FillWeight = 25f;
		preview.Columns[1].MinimumWidth = 108;
		TableLayoutPanel val6 = new TableLayoutPanel();
		((Control)val6).Dock = (DockStyle)5;
		val6.ColumnCount = 2;
		((Control)val6).Margin = Padding.Empty;
		TableLayoutPanel val7 = val6;
		val7.ColumnStyles.Add(new ColumnStyle((SizeType)1, 300f));
		val7.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		((Control)portrait).Dock = (DockStyle)5;
		((Control)portrait).BackColor = Ink.Black;
		((Control)portrait).Paint += new PaintEventHandler(PaintPortrait);
		val7.Controls.Add((Control)(object)portrait, 0, 0);
		val7.Controls.Add((Control)(object)preview, 1, 0);
		val3.Controls.Add((Control)(object)val7, 0, 1);
		val.Controls.Add((Control)(object)val3, 0, 1);
		FlowLayoutPanel val8 = new FlowLayoutPanel();
		((Control)val8).Dock = (DockStyle)5;
		((Control)val8).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val9 = val8;
		Button val10 = Btn("Preview merge", delegate
		{
			Guard(delegate
			{
				Stage(merge: true);
			});
		});
		((Control)val10).Dock = (DockStyle)0;
		((Control)val10).Width = 190;
		((Control)val10).BackColor = Red;
		((Control)val10).ForeColor = Color.White;
		((Control)val9).Controls.Add((Control)(object)val10);
		Button val11 = Btn("Preview replacement", delegate
		{
			Guard(delegate
			{
				Stage(merge: false);
			});
		});
		((Control)val11).Dock = (DockStyle)0;
		((Control)val11).Width = 190;
		((Control)val9).Controls.Add((Control)(object)val11);
		Control.ControlCollection controls = ((Control)val9).Controls;
		Label val12 = new Label();
		((Control)val12).Text = "Review moves in Techniques.";
		((Control)val12).AutoSize = true;
		((Control)val12).Margin = new Padding(12, 11, 0, 0);
		controls.Add((Control)(object)val12);
		val.Controls.Add((Control)(object)val9, 0, 2);
	}

	private void PaintPortrait(object sender, PaintEventArgs e)
	{
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		if (!(donors.SelectedItem is Donor donor))
		{
			return;
		}
		Graphics graphics = e.Graphics;
		int width = ((Control)portrait).Width;
		int height = ((Control)portrait).Height;
		if (width >= 5 && height >= 160)
		{
			graphics.Clear(Ink.Black);
			graphics.SmoothingMode = (SmoothingMode)4;
			Studio.Backdrop(graphics, new Rectangle(0, 0, width, height));
			Ink.Slant(graphics, Color.FromArgb(150, 156, 8, 32), 0, width + 50, height, 230);
			Ink.Slant(graphics, Color.FromArgb(255, 66, 72), width - 8, 3, height, 230);
			int num = Math.Max(width, Math.Min(width * 17 / 10, height + 32));
			object tag = ((Control)portrait).Tag;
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
				Ink.Type(graphics, "NO PHOTO", "Segoe UI", 14f, Ink.Light, new Rectangle(18, height / 2 - 30, width - 36, 30), (FontStyle)1, (TextFormatFlags)0);
			}
			int num2 = (flag ? (height - 136) : Math.Min(height - 148, num * 2 / 3));
			LinearGradientBrush val2 = new LinearGradientBrush(new Rectangle(0, num2 - 1, width, height - num2 - 79), Color.FromArgb(0, Ink.Black), Ink.Black, 90f);
			try
			{
				graphics.FillRectangle((Brush)(object)val2, 0, num2, width, height - num2 - 80);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Ink.Fill(graphics, Ink.Black, 0, height - 80, width, 80);
			Ink.Type(graphics, donor.Name.ToUpperInvariant(), "Impact", 26f, Color.White, new Rectangle(15, height - 80, width - 26, 42), (FontStyle)0, (TextFormatFlags)0);
			Ink.Type(graphics, "ROSTER    /    " + donor.Id.ToString("D3"), "Segoe UI", 12f, Ink.Gold, new Rectangle(17, height - 39, width - 25, 26), (FontStyle)1, (TextFormatFlags)0);
		}
	}

	private void ShowDonor()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Donor donor = donors.SelectedItem as Donor;
		((Control)pickDonor).Text = "Search roster";
		preview.Rows.Clear();
		if (((Control)portrait).Tag != null)
		{
			((Image)((Control)portrait).Tag).Dispose();
		}
		((Control)portrait).Tag = ((donor == null) ? null : DonorPhoto(donor));
		((Control)portrait).Invalidate();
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
		((Control)pickDonor).Text = "Search roster    /    " + donor.Name + "     ▾";
		((Control)rosterInfo).Text = donor.Levels.Count + " compatible moves     /     " + donor.Levels.Count((KeyValuePair<int, int> x) => x.Value == 3) + " at max level";
	}

	private void Stage(bool merge)
	{
		Donor donor = donors.SelectedItem as Donor;
		Binary.Require(fighter != null && fighter.Career && donor != null, "Select a created career fighter and a roster donor.");
		tech.EndEdit();
		Dictionary<int, int> dictionary = ((IEnumerable)tech.Rows).Cast<DataGridViewRow>().ToDictionary((DataGridViewRow r) => (int)r.Cells[0].Value, (DataGridViewRow r) => Cell(r, 3, 3));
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
		((Control)status).Text = donor.Name + " staged. " + dictionary2.Count + " techniques in total, " + num + " removed. Save to apply or reload saves to discard.";
	}

	private void StageCamps(bool train)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		Binary.Require(camps != null && fighter != null && fighter.Career, "Load a created career with a supported camp table.");
		tech.EndEdit();
		Dictionary<int, int> dictionary = ((IEnumerable)tech.Rows).Cast<DataGridViewRow>().ToDictionary((DataGridViewRow r) => (int)r.Cells[0].Value, (DataGridViewRow r) => Cell(r, 3, 3));
		pendingCamps = camps.Assign(fighter.Caf, dictionary.Keys);
		int num = (train ? camps.Train(dictionary, pendingCamps) : 0);
		foreach (DataGridViewRow item in (IEnumerable)tech.Rows)
		{
			DataGridViewRow val = item;
			int key = (int)val.Cells[0].Value;
			val.Cells[3].Value = dictionary[key];
			val.Cells[4].Value = (pendingCamps.ContainsKey(key) ? camps.Names[pendingCamps[key]] : "No camp");
		}
		fighterDirty = true;
		((Control)status).Text = pendingCamps.Count + " moves assigned across " + pendingCamps.Values.Distinct().Count() + " camps. " + num + " moves lowered to level 2. Choose Save fighter to apply.";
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
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Binary.Require(root != null && !dirty, "Load the game and save or discard pending changes first.");
		Transactions.GameClosed();
		Binary.Require(!Binary.Reborn(root), "Original Options is specific to Recomp 1.2.2.");
		string text = Path.Combine(root, "mods\\DAT\\menu\\Structure.mpc");
		byte[] array = File.ReadAllBytes(text);
		byte[] value = StockOptions(array, File.ReadAllBytes(Path.Combine(root, "assets\\DAT\\menu\\Structure.mpc")));
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Only use this if Options is still blank after a clean restart. This test replaces the Options script in the mod pack. It disables Recomp Gameplay Settings and its saved sliders until restored. Other custom menu shortcuts may be unavailable too. Your settings file stays intact.\n\nApply and back up the menu pack?", "Test original Options", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]> { { text, array } }, new Dictionary<string, byte[]> { { text, value } });
			MessageBox.Show((IWin32Window)(object)this, "Start the game and open Options before editing a fighter. To undo, close the game and use Restore backup with\n" + Path.Combine(path, "backup.txt"), "Original Options test");
		}
	}

	private void BuildAppearance()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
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
					((Control)status).Text = text;
				}
			}
			catch (Exception ex)
			{
				monitor.Stop();
				((Control)status).Text = "Automatic reset stopped. Use Restore menu. " + ex.Message;
			}
		};
		monitor.Start();
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)monitor).Dispose();
		};
		TableLayoutPanel val2 = Tab("Body & head", "Created fighters only. Open My Fighter before entering Customize.\nLeave this editor open for automatic reset. Test original Options disables Recomp sliders until restored.");
		TableLayoutPanel val3 = new TableLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		val3.RowCount = 5;
		val3.ColumnCount = 1;
		((Control)val3).BackColor = Ink.Card;
		((Control)val3).Padding = new Padding(20);
		TableLayoutPanel val4 = val3;
		string[] array = new string[5] { "PHYSICAL APPEARANCE", "1    In Career, open My Fighter. If Customize is already open, back out one screen.", "2    Select the same fighter here and click Unlock body editor. A backup is created first.", "3    Open Customize in the game. Choose Physical Appearance, then Body or Head.\n      Use Height/Physique to change your build. Keep your weight class unchanged.", "4    Select Finished and return to My Fighter. Check for the reset message below.\n      If needed, click Relock menu before opening Options. Save your career in-game." };
		for (int i = 0; i < array.Length; i++)
		{
			val4.RowStyles.Add(new RowStyle((SizeType)2, (float)((i == 0) ? 16 : ((i < 3) ? 17 : 25))));
			TableLayoutControlCollection controls = val4.Controls;
			Label val5 = new Label();
			((Control)val5).Text = array[i];
			((Control)val5).Dock = (DockStyle)5;
			val5.TextAlign = (ContentAlignment)16;
			((Control)val5).ForeColor = ((i == 0) ? Ink.Gold : Navy);
			((Control)val5).Font = new Font("Segoe UI", (float)((i == 0) ? 15 : 11), ((i == 0) ? FontStyle.Bold : FontStyle.Regular));
			controls.Add((Control)(object)val5, 0, i);
		}
		val2.Controls.Add((Control)(object)val4, 0, 1);
		FlowLayoutPanel val6 = new FlowLayoutPanel();
		((Control)val6).Dock = (DockStyle)5;
		((Control)val6).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val7 = val6;
		Button val8 = (career094 = Btn("Unlock body editor", delegate
		{
			Guard(delegate
			{
				Binary.Require(fighter != null && fighter.Career, "Select a career fighter.");
				string path = Appearance.Run(root, fighter, enabled: true);
				monitor.Start();
				((Control)status).Text = "Career menu enabled. Open Customize now. Backup: " + Path.GetFileName(path);
			});
		}));
		((Control)val8).Dock = (DockStyle)0;
		((Control)val8).Width = 159;
		((Control)val8).BackColor = Red;
		((Control)val7).Controls.Add((Control)(object)val8);
		Button val9 = (reset094 = Btn("Relock menu", delegate
		{
			Guard(delegate
			{
				Appearance.Run(root, fighter, enabled: false);
				((Control)status).Text = "Original career appearance menu restored.";
			});
		}));
		((Control)val9).Dock = (DockStyle)0;
		((Control)val9).Width = 166;
		((Control)val7).Controls.Add((Control)(object)val9);
		Button val10 = (test094 = Btn("Test original Options…", delegate
		{
			Guard(OptionsFallback);
		}));
		((Control)val10).Dock = (DockStyle)0;
		((Control)val10).Width = 199;
		((Control)val7).Controls.Add((Control)(object)val10);
		val2.Controls.Add((Control)(object)val7, 0, 2);
	}

	private void BuildCamps()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Camp training", "Counts include your pending technique changes. Repair missing camp records, then save the fighter.\nThe optional English message applies to every career. The game uses one message for empty and maxed camps.");
		campGrid.ReadOnly = true;
		campGrid.Columns.Add("Camp", "Training camp");
		campGrid.Columns[0].FillWeight = 160f;
		campGrid.Columns.Add("Owned", "Learned");
		campGrid.Columns.Add("Max", "Level 3");
		campGrid.Columns.Add("Available", "Can upgrade");
		campGrid.Columns.Add("State", "Status");
		campGrid.Columns[4].FillWeight = 130f;
		((Control)campBoard).Paint += new PaintEventHandler(DrawCamps);
		val.Controls.Add((Control)(object)campBoard, 0, 1);
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		((Control)val2).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel row = val2;
		Action<string, int, EventHandler> action = delegate(string name, int w, EventHandler handler)
		{
			Button val3 = Btn(name, handler);
			((Control)val3).Dock = (DockStyle)0;
			((Control)val3).Width = w;
			((Control)row).Controls.Add((Control)(object)val3);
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
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Invalid comparison between Unknown and I4
				Binary.Require(camps != null, "Load the game folder first.");
				string text = Binary.Target(root, "DAT\\ytx\\EN\\system.ytx");
				byte[] array = Transactions.ReadMaybe(text);
				byte[] value = Camps.Message(array ?? File.ReadAllBytes(Path.Combine(root, "assets", "DAT\\ytx\\EN\\system.ytx")));
				if ((int)MessageBox.Show((IWin32Window)(object)this, "No upgrades available. Learned moves at level 3 are already at MAX LEVEL.\n\nUse this message for every English career, including camps with no learned moves? Close UFC Undisputed 3 first.", "Camp message", (MessageBoxButtons)4) == 6 && SharedFiles())
				{
					string text2 = Transactions.Apply(root, new Dictionary<string, byte[]> { { text, array } }, new Dictionary<string, byte[]> { { text, value } });
					((Control)status).Text = ((text2 == null) ? "Message already installed." : ("English camp message updated. Backup: " + Path.GetFileName(text2)));
				}
			});
		});
		val.Controls.Add((Control)(object)row, 0, 2);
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		((Control)campBoard).Invalidate();
		campGrid.Rows.Clear();
		if (camps == null || fighter == null || !fighter.Career)
		{
			return;
		}
		int[] array = new int[6];
		int[] array2 = new int[6];
		int num = 0;
		int num2 = 0;
		foreach (DataGridViewRow item in (IEnumerable)tech.Rows)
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
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Techniques", "Repair camp records assigns missing camps and keeps levels. Level 3 moves cannot level up.\nOptional training lowers one move to level 2 per camp if needed. Review the target levels before saving.");
		tech.Columns.Add("ID", "ID");
		tech.Columns[0].FillWeight = 12f;
		tech.Columns.Add("Move", "Technique");
		tech.Columns[1].FillWeight = 70f;
		tech.Columns.Add("Current", "Current level");
		tech.Columns[2].FillWeight = 20f;
		DataGridViewComboBoxColumn val2 = new DataGridViewComboBoxColumn();
		val2.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)val2).Name = "Level";
		((DataGridViewColumn)val2).HeaderText = "Target level";
		((DataGridViewColumn)val2).FillWeight = 20f;
		DataGridViewComboBoxColumn val3 = val2;
		val3.Items.AddRange(new object[3] { 1, 2, 3 });
		tech.Columns.Add((DataGridViewColumn)(object)val3);
		((DataGridViewColumn)val3).MinimumWidth = 100;
		tech.Columns.Add("Camp", "Learned at");
		((DataGridViewBand)tech.Columns[4]).ReadOnly = true;
		tech.Columns[4].FillWeight = 40f;
		for (int i = 0; i < 3; i++)
		{
			((DataGridViewBand)tech.Columns[i]).ReadOnly = true;
		}
		tech.CurrentCellDirtyStateChanged += delegate
		{
			if (tech.IsCurrentCellDirty)
			{
				tech.CommitEdit((DataGridViewDataErrorContexts)512);
			}
		};
		Track(tech);
		val.Controls.Add((Control)(object)tech, 0, 1);
		FlowLayoutPanel val4 = new FlowLayoutPanel();
		((Control)val4).Dock = (DockStyle)5;
		((Control)val4).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val5 = val4;
		Button val6 = Btn("Max learned moves", delegate
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			foreach (DataGridViewRow item in (IEnumerable)tech.Rows)
			{
				DataGridViewRow val10 = item;
				val10.Cells[3].Value = 3;
			}
		});
		((Control)val6).Dock = (DockStyle)0;
		((Control)val6).Width = 175;
		((Control)val5).Controls.Add((Control)(object)val6);
		Button val7 = Btn("Repair camp records", delegate
		{
			Guard(delegate
			{
				StageCamps(train: false);
			});
		});
		((Control)val7).Dock = (DockStyle)0;
		((Control)val7).Width = 174;
		((Control)val5).Controls.Add((Control)(object)val7);
		Button val8 = Btn("Lower one per camp", delegate
		{
			Guard(delegate
			{
				StageCamps(train: true);
			});
		});
		((Control)val8).Dock = (DockStyle)0;
		((Control)val8).Width = 190;
		((Control)val5).Controls.Add((Control)(object)val8);
		Button val9 = Btn("Save fighter", SaveFighter);
		((Control)val9).Dock = (DockStyle)0;
		((Control)val9).Width = 160;
		((Control)val5).Controls.Add((Control)(object)val9);
		val.Controls.Add((Control)(object)val5, 0, 2);
	}

	private void BuildShop()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		TableLayoutPanel val = Tab("CRED shop", "Make all 12 training and skill upgrades free for every career. Your CRED balance stays the same.\nClose the game first. Buy upgrades in order after restarting. Other purchase conditions still apply.");
		shopGrid.ReadOnly = true;
		shopGrid.CellFormatting += (DataGridViewCellFormattingEventHandler)delegate(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex > 0 && Convert.ToString(((ConvertEventArgs)e).Value) == "0")
			{
				((ConvertEventArgs)e).Value = "FREE";
				e.CellStyle.ForeColor = Ink.Gold;
				e.FormattingApplied = true;
			}
		};
		shopGrid.Columns.Add("Upgrade", "Upgrade");
		shopGrid.Columns.Add("Cost", "Current CRED cost");
		shopGrid.Columns.Add("Target", "After applying");
		val.Controls.Add((Control)(object)shopGrid, 0, 1);
		FlowLayoutPanel val2 = new FlowLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		((Control)val2).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val3 = val2;
		freeShop = Btn("Free training programs", delegate
		{
			Guard(ApplyShop);
		});
		((Control)freeShop).Width = 235;
		((Control)freeShop).Dock = (DockStyle)0;
		((Control)freeShop).BackColor = Red;
		((Control)freeShop).ForeColor = Color.White;
		((Control)freeShop).Enabled = false;
		((Control)val3).Controls.Add((Control)(object)freeShop);
		Control.ControlCollection controls = ((Control)val3).Controls;
		Label val4 = new Label();
		((Control)val4).Text = "Applies immediately. Use Restore backup to undo the price change.";
		((Control)val4).AutoSize = true;
		((Control)val4).Margin = new Padding(10, 11, 0, 0);
		controls.Add((Control)(object)val4);
		val.Controls.Add((Control)(object)val3, 0, 2);
	}

	private void ReadShop()
	{
		shopGrid.Rows.Clear();
		((Control)freeShop).Enabled = false;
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
			((Control)freeShop).Enabled = array.Any((int o) => Binary.U32(shopOriginal, o) != 0);
			((Control)freeShop).BackColor = (((Control)freeShop).Enabled ? Red : Ink.Gold);
			((Control)freeShop).Text = (((Control)freeShop).Enabled ? "Free training programs" : "Already free");
		}
		catch (Exception ex)
		{
			shopGrid.Rows.Add(new object[3] { "Shop unavailable", ex.Message, "" });
		}
	}

	private bool SharedFiles()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (Binary.Reborn(root))
		{
			return (int)MessageBox.Show((IWin32Window)(object)this, "Reborn loads this file directly from its shared DAT folder. This affects all fighters. The updater may replace edits. Restore the backup before online play. Continue with a backup?", "Reborn offline edit", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6;
		}
		return true;
	}

	private void ApplyShop()
	{
		Binary.Require(root == shopRoot && ((Control)rootBox).Text == root, "Load the selected game folder first.");
		string key = Binary.Target(root, "DAT\\shop\\CredShop.pac");
		if (SharedFiles())
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]> { { key, shopOverride } }, new Dictionary<string, byte[]> { 
			{
				key,
				Shop.Free(shopOriginal)
			} });
			ReadShop();
			((Control)status).Text = "Free upgrades applied. Restart UFC Undisputed 3 and open the shop. Backup folder " + Path.GetFileName(path);
		}
	}

	private void BuildLength()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Career length", "Change the retirement schedule for all active and new careers. The game schedules four fights per year.\nClose the game before applying. Extending the schedule cannot reopen a retired save.");
		TableLayoutPanel val2 = new TableLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		val2.ColumnCount = 4;
		val2.RowCount = 5;
		((Control)val2).BackColor = Ink.Page;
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
		((Control)lengthInfo).Font = new Font("Segoe UI", 12f, (FontStyle)1);
		((Control)lengthInfo).Dock = (DockStyle)5;
		lengthInfo.TextAlign = (ContentAlignment)16;
		((Control)lengthInfo).ForeColor = Ink.Gold;
		val3.Controls.Add((Control)(object)lengthInfo, 0, 0);
		val3.SetColumnSpan((Control)(object)lengthInfo, 4);
		for (int k = 0; k < lengths.Length; k++)
		{
			int num = CareerLength.Presets[k];
			RadioButton val4 = new RadioButton();
			val4.Appearance = System.Windows.Forms.Appearance.Button;
			((Control)val4).Dock = (DockStyle)5;
			((ButtonBase)val4).FlatStyle = (FlatStyle)0;
			((ButtonBase)val4).TextAlign = (ContentAlignment)32;
			((Control)val4).BackColor = Ink.Card;
			((Control)val4).ForeColor = Color.White;
			((Control)val4).Cursor = Cursors.Hand;
			((Control)val4).Text = num + " FIGHTS\n" + num / 4 + " years" + ((k == 0) ? "   /   Original" : "");
			((Control)val4).Font = new Font("Arial Narrow", 14f, (FontStyle)1);
			((Control)val4).Margin = new Padding(3, 4, 6, 4);
			RadioButton item = val4;
			((ButtonBase)item).FlatAppearance.BorderSize = 0;
			((ButtonBase)item).FlatAppearance.CheckedBackColor = Red;
			((ButtonBase)item).FlatAppearance.MouseOverBackColor = Ink.Line;
			item.CheckedChanged += delegate
			{
				if (item.Checked)
				{
					PreviewLength();
				}
			};
			lengths[k] = item;
			val3.Controls.Add((Control)(object)item, k % 4, 1 + k / 4);
		}
		((Control)lengthNote).Dock = (DockStyle)5;
		lengthNote.TextAlign = (ContentAlignment)16;
		((Control)lengthNote).ForeColor = Ink.Dim;
		val3.Controls.Add((Control)(object)lengthNote, 0, 4);
		val3.SetColumnSpan((Control)(object)lengthNote, 4);
		val.Controls.Add((Control)(object)val3, 0, 1);
		startAge.ValueChanged += delegate
		{
			PreviewLength();
		};
		FlowLayoutPanel val5 = new FlowLayoutPanel();
		((Control)val5).Dock = (DockStyle)5;
		((Control)val5).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val6 = val5;
		Button val7 = Btn("Apply career length", delegate
		{
			Guard(SaveLength);
		});
		((Control)val7).Dock = (DockStyle)0;
		((Control)val7).BackColor = Red;
		((Control)val7).Width = 200;
		((Control)val6).Controls.Add((Control)(object)val7);
		val.Controls.Add((Control)(object)val6, 0, 2);
	}

	private void PreviewLength()
	{
		int num = Array.FindIndex(lengths, (RadioButton x) => x != null && x.Checked);
		if (num < 0)
		{
			((Control)lengthNote).Text = "";
			return;
		}
		int num2 = CareerLength.Presets[num];
		((Control)lengthNote).Text = "Final season   /   Fights " + (num2 - 3) + "–" + num2 + ((fighter != null && fighter.Career) ? ("     •     Simulated age " + (startAge.Value + (decimal)(num2 / 4) - 1m)) : "") + "\nKeep the extension installed for any career that has passed the original limit.";
	}

	private void RefreshLength()
	{
		int num = CareerLength.Count(paramSource);
		((Control)lengthInfo).Text = ((num == 0) ? "Unsupported schedule" : ("Current limit   /   " + num + " fights" + ((fighter != null && fighter.Career) ? ("        " + fighter.Name + "   /   Year " + (fighter.Caf[119277] + 1)) : "")));
		for (int i = 0; i < lengths.Length; i++)
		{
			((Control)lengths[i]).Enabled = num > 0;
			lengths[i].Checked = num == CareerLength.Presets[i];
		}
		PreviewLength();
	}

	private void SaveLength()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		int num = Array.FindIndex(lengths, (RadioButton x) => x.Checked);
		Binary.Require(num >= 0, "Load a supported career schedule first.");
		Transactions.GameClosed();
		int num2 = CareerLength.Presets[num];
		byte[] array = CareerLength.Change(paramSource, num2);
		if (Binary.Same(array, paramSource))
		{
			((Control)status).Text = "Already set to " + num2 + " fights.";
			return;
		}
		CareerLength.CheckSaves(root, num2);
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Set the shared schedule to " + num2 + " fights? This affects all careers. Extended seasons are experimental. Backups will be made before applying.", "Career length", (MessageBoxButtons)4) != 6)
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
		if (SharedFiles())
		{
			string path = Transactions.Apply(root, new Dictionary<string, byte[]> { { key, paramExpected } }, new Dictionary<string, byte[]> { { key, array } }, checkGame: true, "Career length to " + num2);
			paramExpected = array;
			paramSource = array;
			RefreshLength();
			RefreshHome();
			((Control)status).Text = "Career length set to " + num2 + " fights. Restart the game. Backup: " + Path.GetFileName(path);
		}
	}

	private void BuildBackground()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Starting stats", "Choose a fighting background by clicking its column. Type starting ratings from 0 to 255.\nThese ratings apply to new careers. The optional stat caps are shared across careers.");
		string[] styles = new string[9] { "Boxing", "Karate", "Muay Thai", "Kickboxing", "Wrestling", "Judo", "Sambo", "Jiu-Jitsu", "MMA" };
		background.Columns.Add("Stat", "Starting rating");
		((DataGridViewBand)background.Columns[0]).ReadOnly = true;
		background.Columns[0].AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		background.Columns[0].Width = 224;
		((DataGridViewBand)background.Columns[0]).Frozen = true;
		background.ColumnHeadersDefaultCellStyle.Padding = Padding.Empty;
		background.ColumnHeadersDefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		background.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		background.EditMode = (DataGridViewEditMode)0;
		for (int i = 1; i <= 9; i++)
		{
			background.Columns.Add("B" + i, styles[i - 1]);
			DataGridViewColumn val2 = background.Columns[i];
			val2.MinimumWidth = TextRenderer.MeasureText(styles[i - 1], background.ColumnHeadersDefaultCellStyle.Font).Width + 14;
			((DataGridViewBand)val2).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
			((DataGridViewCell)val2.HeaderCell).ToolTipText = styles[i - 1] + "   /   Background " + i;
		}
		background.ColumnHeaderMouseClick += (DataGridViewCellMouseEventHandler)delegate(object sender, DataGridViewCellMouseEventArgs e)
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
				((DataGridViewCell)background.Columns[k].HeaderCell).Style.BackColor = ((k == num2) ? Red : Ink.Black);
			}
			((Control)background).Invalidate();
		};
		Track(background);
		val.Controls.Add((Control)(object)background, 0, 1);
		FlowLayoutPanel val3 = new FlowLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		((Control)val3).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val4 = val3;
		((Control)useCap).Text = "Also set stat caps";
		((Control)useCap).AutoSize = true;
		((Control)useCap).Margin = new Padding(0, 10, 0, 0);
		cap.Minimum = 1m;
		cap.Maximum = 255m;
		cap.Value = 100m;
		((Control)cap).Width = 65;
		((Control)cap).Margin = new Padding(4, 8, 10, 0);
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
		((Control)val4).Controls.Add((Control)(object)useCap);
		((Control)val4).Controls.Add((Control)(object)cap);
		Button val5 = Btn("Max selected style", delegate
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected O, but got Unknown
			int num = ((background.CurrentCell == null) ? (-1) : background.CurrentCell.ColumnIndex);
			if (num < 1)
			{
				((Control)status).Text = "Select a fighting background first.";
			}
			else
			{
				background.EndEdit();
				foreach (DataGridViewRow item in (IEnumerable)background.Rows)
				{
					DataGridViewRow val9 = item;
					val9.Cells[num].Value = 255;
				}
				((Control)status).Text = styles[num - 1] + " set to 255. Apply new-career settings to save.";
			}
		});
		((Control)val5).Dock = (DockStyle)0;
		((Control)val5).Width = 150;
		((Control)val4).Controls.Add((Control)(object)val5);
		Button val6 = Btn("Max all 9 styles", delegate
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			foreach (DataGridViewRow item2 in (IEnumerable)background.Rows)
			{
				DataGridViewRow val8 = item2;
				for (int j = 1; j <= 9; j++)
				{
					val8.Cells[j].Value = 255;
				}
			}
		});
		((Control)val6).Dock = (DockStyle)0;
		((Control)val6).Width = 145;
		((Control)val4).Controls.Add((Control)(object)val6);
		Button val7 = Btn("Apply new-career settings", SaveBackground);
		((Control)val7).Dock = (DockStyle)0;
		((Control)val7).Width = 194;
		((Control)val7).BackColor = Red;
		((Control)val7).ForeColor = Color.White;
		((Control)val4).Controls.Add((Control)(object)val7);
		val.Controls.Add((Control)(object)val4, 0, 2);
	}

	private void Guard(Action action)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			action();
		}
		catch (Exception ex)
		{
			((Control)status).Text = "Stopped: " + ex.Message;
			MessageBox.Show((IWin32Window)(object)this, ex.Message, "Editor", (MessageBoxButtons)0, (MessageBoxIcon)48);
		}
	}

	private bool Discard()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (dirty || ((Control)save65).Enabled)
		{
			return (int)MessageBox.Show((IWin32Window)(object)this, "Discard unapplied edits?", "Unapplied edits", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6;
		}
		return true;
	}

	private int rosterCount()
	{
		if (roster != null)
		{
			return roster.Fighters.Count;
		}
		return 0;
	}

	private void PlatformControls()
	{
		bool flag = !Binary.Reborn(root);
		Button obj = live094;
		Button obj2 = career094;
		Button obj3 = reset094;
		bool flag3 = (((Control)test094).Enabled = flag);
		bool flag5 = (((Control)obj3).Enabled = flag3);
		bool enabled = (((Control)obj2).Enabled = flag5);
		((Control)obj).Enabled = enabled;
		photoId = -2;
	}

	internal bool PickEdition()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		Transactions.GameClosed();
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Restore WFA and remove the separate arena build? Your original Recomp, saves and Dream pack stay installed. Changed support files and logs are kept.", "Remove arena patch", (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6)
		{
			if (League.Current(root) != "WFA" || File.Exists(Binary.Target(root, "DAT\\stage\\u3cc-venue.txt")))
			{
				League.Install(root, "WFA");
			}
			Standalone.Select(root, "Current mods");
			RemoveBuiltFiles(root);
			((Control)status).Text = "Arena patch removed. Launch the original game for WFA.";
		}
	}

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
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text4);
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Expected O, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Expected O, but got Unknown
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Invalid comparison between Unknown and I4
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected O, but got Unknown
		LinkLabelLinkClickedEventHandler val = null;
		bool flag = plan == null;
		string path = LaunchPreference();
		Form val2 = new Form();
		((Control)val2).Text = (flag ? "Companion options" : "Launch game");
		val2.ClientSize = new Size(550, flag ? 255 : 458);
		val2.FormBorderStyle = (FormBorderStyle)3;
		val2.MaximizeBox = false;
		val2.MinimizeBox = false;
		val2.StartPosition = (FormStartPosition)4;
		((Control)val2).BackColor = Ink.Page;
		((Control)val2).ForeColor = Ink.Light;
		((Control)val2).Font = ((Control)this).Font;
		val2.Icon = ((Form)this).Icon;
		Form f = val2;
		try
		{
			Action<string, int, int, int, Color> action = delegate(string text, int x, int top, int w, Color color)
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				Control.ControlCollection controls3 = ((Control)f).Controls;
				Label val14 = new Label();
				((Control)val14).Left = x;
				((Control)val14).Top = top;
				((Control)val14).Width = w;
				((Control)val14).Height = 27;
				((Control)val14).Text = text;
				((Control)val14).ForeColor = color;
				val14.AutoEllipsis = true;
				val14.TextAlign = (ContentAlignment)16;
				controls3.Add((Control)(object)val14);
			};
			Control.ControlCollection controls = ((Control)f).Controls;
			Panel val3 = new Panel();
			((Control)val3).BackColor = Ink.Red;
			((Control)val3).Left = 0;
			((Control)val3).Top = 0;
			((Control)val3).Height = 4;
			((Control)val3).Width = 550;
			controls.Add((Control)(object)val3);
			Control.ControlCollection controls2 = ((Control)f).Controls;
			Label val4 = new Label();
			((Control)val4).Text = (flag ? "COMPANION OPTIONS" : "GAME CHECK");
			((Control)val4).Font = new Font("Impact", 21f);
			((Control)val4).Left = 24;
			((Control)val4).Top = 18;
			((Control)val4).Height = 42;
			((Control)val4).Width = 260;
			controls2.Add((Control)(object)val4);
			if (flag)
			{
				string text2 = Standalone.Active(root);
				action("Launch profile    /    " + text2, 26, 68, 300, Ink.Gold);
				Button val5 = Btn("Arena library", delegate
				{
					Guard(delegate
					{
						f.Close();
						((Control)this).BeginInvoke((Delegate)(Action)delegate
						{
							Guard(delegate
							{
								ArenaLibrary();
							});
						});
					});
				});
				((Control)val5).Dock = (DockStyle)0;
				((Control)val5).SetBounds(350, 64, 174, 36);
				((Control)f).Controls.Add((Control)(object)val5);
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
			((Control)val7).Text = "What do these checks mean?";
			val7.LinkColor = Ink.Gold;
			val7.ActiveLinkColor = Color.White;
			((Control)val7).Left = 286;
			((Control)val7).Top = 26;
			((Control)val7).Width = 238;
			((Control)val7).Height = 28;
			((Label)val7).TextAlign = (ContentAlignment)64;
			LinkLabel val8 = val7;
			if (val == null)
			{
				val = (LinkLabelLinkClickedEventHandler)delegate
				{
					CheckHelp();
				};
			}
			val8.LinkClicked += val;
			((Control)f).Controls.Add((Control)(object)val8);
			((Control)val8).BringToFront();
			int num = f.ClientSize.Height - 119;
			CheckBox val9 = new CheckBox();
			((Control)val9).Text = "Show this checklist before launching the game";
			((Control)val9).Left = 26;
			((Control)val9).Top = num;
			((Control)val9).Width = 505;
			((Control)val9).Height = 25;
			val9.Checked = !File.Exists(path);
			((Control)val9).ForeColor = Ink.Light;
			CheckBox val10 = val9;
			((Control)f).Controls.Add((Control)(object)val10);
			action("Compatibility checks always run. This setting applies to this game folder.", 26, num + 24, 510, Ink.Dim);
			Button val11 = Btn(flag ? "Save options" : "Launch game", null);
			((Control)val11).Dock = (DockStyle)0;
			((Control)val11).BackColor = Ink.Red;
			((Control)val11).ForeColor = Color.White;
			((Control)val11).SetBounds(350, num + 63, 174, 37);
			val11.DialogResult = (DialogResult)1;
			((Control)f).Controls.Add((Control)(object)val11);
			f.AcceptButton = (IButtonControl)(object)val11;
			Button val12 = Btn("Cancel", null);
			((Control)val12).Dock = (DockStyle)0;
			((Control)val12).SetBounds(215, num + 63, 125, 37);
			val12.DialogResult = (DialogResult)2;
			((Control)f).Controls.Add((Control)(object)val12);
			f.CancelButton = (IButtonControl)(object)val12;
			if (preview != null)
			{
				((Control)f).Show();
				Application.DoEvents();
				Bitmap val13 = new Bitmap(((Control)f).Width, ((Control)f).Height);
				try
				{
					((Control)f).DrawToBitmap(val13, new Rectangle(0, 0, ((Image)val13).Width, ((Image)val13).Height));
					((Image)val13).Save(preview);
				}
				finally
				{
					((IDisposable)val13)?.Dispose();
				}
				f.Close();
				return false;
			}
			if ((int)f.ShowDialog((IWin32Window)(object)this) != 1)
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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (dirty && (int)MessageBox.Show((IWin32Window)(object)this, "Unsaved changes will not appear in the game. Launch with your last saved data?", "Launch game", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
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
		((Control)status).Text = "Game launched    /    " + ((Standalone.Active(root) == "Current mods") ? League.Current(root) : ("Standalone " + Standalone.Active(root)));
	}

	private void Browse(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		ContextMenuStrip val = new ContextMenuStrip();
		((ToolStrip)val).BackColor = Ink.Card;
		((ToolStrip)val).ForeColor = Ink.Light;
		((ToolStrip)val).Renderer = (ToolStripRenderer)new ToolStripProfessionalRenderer((ProfessionalColorTable)(object)new PopupColors());
		((ToolStripDropDownMenu)val).ShowImageMargin = false;
		((Control)val).Font = ((Control)this).Font;
		ContextMenuStrip menu = val;
		((ToolStrip)menu).Items.Add("Launch game…", (Image)null, (EventHandler)delegate
		{
			Guard(LaunchArena);
		});
		((ToolStrip)menu).Items.Add("Explain launch checks", (Image)null, (EventHandler)delegate
		{
			CheckHelp();
		});
		((ToolStrip)menu).Items.Add("Arena library…", (Image)null, (EventHandler)delegate
		{
			Guard(delegate
			{
				ArenaLibrary();
			});
		});
		((ToolStrip)menu).Items.Add("Remove arena patch…", (Image)null, (EventHandler)delegate
		{
			Guard(RemoveArena);
		});
		((ToolStrip)menu).Items.Add("About and installation diagnostics", (Image)null, (EventHandler)delegate
		{
			Guard(delegate
			{
				//IL_0232: Unknown result type (might be due to invalid IL or missing references)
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
				MessageBox.Show((IWin32Window)(object)this, "UFC Undisputed 3 Career Companion 1.0.5   /   Arena library\n" + (Integration.Installed ? "Installed edition" : "Portable edition") + "\n\nRecomp   " + (File.Exists(path) ? File.ReadAllText(path).Trim() : "Unknown version") + "     /     " + ((processesByName.Length > 0) ? "Running" : "Closed") + "\n" + root + "\nSHA-256   " + text + "\n\nLaunch profile   " + text2 + "\nPresentation   " + League.Current(text3) + "\nVenue request   " + (File.Exists(path3) ? File.ReadAllText(path3).Trim() : "None") + "\n" + (File.Exists(Path.Combine(root, "CareerCompanion", "Native", "ufc3.exe")) ? "Arena build detected. Verified at launch." : "Original game only. Install 3D arenas for extra venues.") + "\n\nCtrl+Shift+U   Overlay     /     Ctrl+Shift+J   Installed tray helper\nBackups   " + Path.Combine(root, "UFC3-Editor-Backups"), "About and diagnostics");
			});
		});
		((ToolStrip)menu).Items.Add("Use default Recomp folder", (Image)null, (EventHandler)delegate
		{
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(DefaultRoot);
				}
			});
		}).Enabled = Directory.Exists(DefaultRoot);
		((ToolStrip)menu).Items.Add((ToolStripItem)new ToolStripSeparator());
		((ToolStrip)menu).Items.Add((pad10 ? "✓ " : "") + "Controller overlay   /   Back + Start", (Image)null, (EventHandler)delegate
		{
			pad10 = !pad10;
			prior10 = 0;
			((Control)status).Text = (pad10 ? "Hold Back and tap Start to toggle, A for Mini or D-pad left/right for posts. The game also receives these inputs." : "Controller shortcuts off.");
		});
		if (Binary.Reborn(root))
		{
			((ToolStrip)menu).Items.Add("Reborn portrait settings…", (Image)null, (EventHandler)delegate
			{
				Guard(Readback10);
			});
		}
		((ToolStrip)menu).Items.Add("Choose another folder…", (Image)null, (EventHandler)delegate
		{
			ChooseFolder();
		});
		((ToolStripDropDown)menu).Closed += (ToolStripDropDownClosedEventHandler)delegate
		{
			((Control)this).BeginInvoke((Delegate)new Action(((Component)(object)menu).Dispose));
		};
		Control val2 = (Control)sender;
		((ToolStripDropDown)menu).Show(val2, new Point(0, 0), (ToolStripDropDownDirection)1);
	}

	private void ChooseFolder()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		FolderBrowserDialog d = new FolderBrowserDialog();
		try
		{
			d.Description = "Choose the Recomp folder containing ufc3.exe";
			d.SelectedPath = ((Control)rootBox).Text;
			if ((int)((CommonDialog)d).ShowDialog((IWin32Window)(object)this) != 1)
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
				((IDisposable)d).Dispose();
			}
		}
	}

	public void LoadRoot(string path)
	{
		string previousPath = ((this.fighter == null) ? null : this.fighter.SelectionKey);
		string text = Path.GetFullPath(path.Trim()).TrimEnd(new char[1] { '\\' });
		Binary.Require(File.Exists(Binary.Asset(text, "DAT\\static_x.mpc")), "Select the Recomp folder containing assets.");
		Binary.Require(!Binary.Reborn(text), "This edition supports native Recomp only.");
		game09 = IntPtr.Zero;
		notice10.Stop();
		root = text;
		PlatformControls();
		((Control)rootBox).Text = root;
		((Control)edition).Text = (Binary.Reborn(root) ? "REBORN  1.1    /    V1.0.5" : "RECOMP    /    V1.0.5");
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
					donors.Items.Add((object)item);
				}
				if (donors.Items.Count > 0)
				{
					((ListControl)donors).SelectedIndex = 0;
				}
			}
			catch (Exception ex2)
			{
				((Control)rosterInfo).Text = "Roster unavailable. " + ex2.Message;
			}
			banner.LoadArt(root, new string[3] { "Silva", "Jones", "St-Pierre" }.Select((string name, int i) => ((roster == null) ? null : roster.Fighters.FirstOrDefault((Donor x) => x.Name.Contains((i == 0) ? "Anderson Silva" : ((i == 1) ? "Jon Jones" : name))))?.Id ?? (i + 1)).ToArray());
			List<string> list = new List<string>();
			string path2 = Binary.Saves(root);
			if (Directory.Exists(path2))
			{
				foreach (string item2 in from f in Files100(root)
					where Path.GetFileName(f).Equals("CAFPRM.DAT", StringComparison.OrdinalIgnoreCase)
					select f)
				{
					try
					{
						Fighter fighter = Fighter.Open(item2);
						fighter.PhotoFile = Path.Combine(root, "UFC3-Editor-Settings", Binary.Identity(root, fighter) + ".portrait.png");
						fighters.Items.Add((object)fighter);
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
			Scan100(list);
			if (fighters.Items.Count > 0)
			{
				fighters.SelectedItem = ((IEnumerable)fighters.Items).Cast<Fighter>().FirstOrDefault((Fighter f) => f.SelectionKey == previousPath) ?? fighters.Items[0];
			}
			LoadFighter();
			dirty = false;
			if (fighters.Items.Count == 0)
			{
				tabs.SelectedIndex = 13;
			}
			((Control)status).Text = ((moveError == null) ? ("Loaded " + (fighters.Items.Count - careers.Count) + " created fighter" + ((fighters.Items.Count - careers.Count == 1) ? "" : "s") + "     /     " + ((roster != null) ? roster.Fighters.Count : 0) + " donors     /     " + careers.Count + " roster careers     /     " + moves.Count + " techniques") : ("Techniques unavailable: " + moveError));
			if (this.fighter != null && this.fighter.Pending)
			{
				((Control)status).Text = "Finish career setup and save in-game, then click Reload saves.    /    " + rosterCount() + " donors    /    " + moves.Count + " techniques";
			}
			if (list.Count > 0)
			{
				Label obj = status;
				((Control)obj).Text = ((Control)obj).Text + " Skipped: " + string.Join("; ", list);
			}
		}
		finally
		{
			loading = false;
		}
	}

	public void RenderPreviews(string path)
	{
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		if (fighter != null && !fighter.Pending)
		{
			RatingsDialog(new Appearance.Ratings
			{
				Data = Binary.Slice(fighter.Caf, 172, 22)
			}, path + ".live.png");
			byte[] a = (byte[])(fighter.RawBank ?? fighter.Caf).Clone();
			for (int j = 0; j < 22; j++)
			{
				((Control)values[j]).Text = (200 + j).ToString();
			}
			Binary.Require(Enumerable.Range(0, 22).All((int i) => Cell(stats.Rows[i], 1, 255) == 200 + i), "Rating entry failed");
			((Control)values[0]).Text = "256";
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
					((Control)status).Text = "Tracking the selected career. Save in-game to refresh fight history.";
				}
			}
			if (k == 2 && fighter != null && fighter.Career && donors.SelectedItem != null)
			{
				Stage(merge: false);
				foreach (DataGridViewRow item in (IEnumerable)tech.Rows)
				{
					DataGridViewRow val = item;
					val.Cells[3].Value = 3;
				}
				dirty = false;
			}
			tabs.SelectedIndex = k;
			Application.DoEvents();
			Bitmap val2 = new Bitmap(((Control)this).Width, ((Control)this).Height);
			try
			{
				((Control)this).DrawToBitmap(val2, new Rectangle(0, 0, ((Control)this).Width, ((Control)this).Height));
				((Image)val2).Save((k == 0) ? path : Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "-" + k + ".png"));
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	private void LoadFighter()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (!loading && (fighterDirty || ((Control)save65).Enabled) && fighters.SelectedItem != fighter)
		{
			if ((int)MessageBox.Show((IWin32Window)(object)this, "Discard unapplied changes to the current fighter?", "Switch fighter", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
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
			Button obj = live094;
			bool enabled = (((Control)career094).Enabled = fighter != null && fighter.Record == null && !Binary.Reborn(root));
			((Control)obj).Enabled = enabled;
			stats.Rows.Clear();
			tech.Rows.Clear();
			((Control)save).Enabled = fighter != null && !fighter.Pending;
			((Control)actions).Enabled = fighter != null && fighter.Career;
			if (fighter == null)
			{
				((Control)fighterInfo).Text = "No supported fighter save found";
				return;
			}
			if (fighter.Pending)
			{
				actions.Value = 0m;
				((Control)fighterInfo).Text = fighter.Name + " • Setup pending";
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
			((Control)fighterInfo).Text = fighter.Name + (fighter.Career ? " • Career" : " • Created fighter");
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
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected O, but got Unknown
			Binary.Require(this.fighter != null, "Load a fighter first.");
			stats.EndEdit();
			tech.EndEdit();
			int[] array = (from DataGridViewRow r in (IEnumerable)stats.Rows
				select Cell(r, 1, 255)).ToArray();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (DataGridViewRow item in (IEnumerable)tech.Rows)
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
				((Control)status).Text = ((text == null) ? "No changes." : "Roster career saved with backup.");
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
				((Control)status).Text = ((text == null) ? "No fighter changes to save." : ("Fighter saved. Backup: " + Path.GetFileName(text)));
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
				((Control)status).Text = ((text == null) ? "No new-career changes to apply." : ("New-career overrides saved. Backup: " + Path.GetFileName(text)));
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

	internal static string ReadbackValue10(string text)
	{
		MatchCollection matchCollection = Regex.Matches(text, "(?m)^readback_resolve = \"(none|full)\"[ \\t]*(?:#[^\\r\\n]*)?\\r?$");
		Binary.Require(matchCollection.Count == 1, "Unrecognized Xenia readback setting. No changes made.");
		return matchCollection[0].Groups[1].Value;
	}

	internal static void WriteMode10(string folder, string target)
	{
		Binary.Require(target == "none" || target == "full", "Unknown portrait mode.");
		string[] array = new string[2]
		{
			Path.Combine(folder, "xenia-offline.config.toml"),
			Path.Combine(folder, "config\\5451087D.config.toml")
		};
		byte[][] array2 = array.Select(File.ReadAllBytes).ToArray();
		Encoding enc = Encoding.GetEncoding(28591);
		byte[][] array3 = array2.Select(delegate(byte[] b)
		{
			string @string = enc.GetString(b);
			string text3 = ReadbackValue10(@string);
			return enc.GetBytes(Regex.Replace(@string, "(?m)^readback_resolve = \"" + text3 + "\"", "readback_resolve = \"" + target + "\""));
		}).ToArray();
		string text = Path.Combine(folder, "Readback backup " + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
		Directory.CreateDirectory(text);
		for (int i = 0; i < 2; i++)
		{
			File.WriteAllBytes(Path.Combine(text, Path.GetFileName(array[i])), array2[i]);
		}
		List<int> list = new List<int>();
		try
		{
			for (int j = 0; j < 2; j++)
			{
				Binary.Require(Binary.Same(array2[j], File.ReadAllBytes(array[j])), "Config changed. Try again.");
				if (!Binary.Same(array2[j], array3[j]))
				{
					string text2 = array[j] + "." + Guid.NewGuid().ToString("N") + ".tmp";
					File.WriteAllBytes(text2, array3[j]);
					File.Replace(text2, array[j], null);
					list.Add(j);
					Binary.Require(Binary.Same(array3[j], File.ReadAllBytes(array[j])), "Could not verify readback.");
				}
			}
		}
		catch
		{
			foreach (int item in list)
			{
				File.WriteAllBytes(array[item], array2[item]);
			}
			throw;
		}
	}

	private void Readback10()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		string text = Path.Combine(root, "Xenia Canary");
		string text2 = ReadbackValue10(File.ReadAllText(Path.Combine(text, "xenia-offline.config.toml")));
		string text3 = ReadbackValue10(File.ReadAllText(Path.Combine(text, "config\\5451087D.config.toml")));
		bool flag = text2 == "full" || text3 == "full";
		string text4 = (flag ? "Restore performance mode? This disables GPU readback. Existing saved portraits are left intact." : "Enable full GPU readback temporarily? This can severely reduce performance. Resave your appearance in Customize, close Xenia, then return here to restore performance mode.");
		if ((int)MessageBox.Show((IWin32Window)(object)this, "Offline   /   " + text2 + "      UFC   /   " + text3 + "\n\n" + text4 + "\n\nBoth settings files will be backed up.", "Reborn portrait settings", (MessageBoxButtons)4, (MessageBoxIcon)64, (MessageBoxDefaultButton)256) == 6)
		{
			Transactions.GameClosed();
			WriteMode10(text, flag ? "none" : "full");
			((Control)status).Text = (flag ? "Performance mode restored." : "Full readback on. Restore performance mode after saving your appearance.");
		}
	}

	private void LiveWindow()
	{
		RatingsDialog(Appearance.Live(root, fighter), null);
	}

	private void RatingsDialog(Appearance.Ratings live, string previewPath)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected O, but got Unknown
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		byte[] undo = null;
		Form val = new Form();
		((Control)val).Text = "UFC Undisputed 3    /    Live ratings";
		val.Icon = ((Form)this).Icon;
		val.StartPosition = (FormStartPosition)4;
		val.ClientSize = new Size(850, 630);
		val.FormBorderStyle = (FormBorderStyle)3;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		Form dlg = val;
		try
		{
			Label val2 = new Label();
			((Control)val2).Left = 22;
			((Control)val2).Top = 12;
			((Control)val2).Width = 805;
			((Control)val2).Height = 35;
			((Control)val2).Text = fighter.Name.ToUpperInvariant() + "    /    LIVE RATINGS";
			((Control)val2).Font = new Font("Arial Narrow", 18f, (FontStyle)1);
			Label val3 = val2;
			Label val4 = new Label();
			((Control)val4).Left = 24;
			((Control)val4).Top = 53;
			((Control)val4).Width = 805;
			((Control)val4).Height = 44;
			((Control)val4).ForeColor = Ink.Dim;
			((Control)val4).Text = "Stay on Career > My Fighter while applying. Only the 22 ratings below change.\\nReopen My Fighter to refresh the display. Save in-game to keep your changes.".Replace("\\n", Environment.NewLine);
			Label val5 = val4;
			Label val6 = new Label();
			((Control)val6).Left = 23;
			((Control)val6).Top = 588;
			((Control)val6).Width = 810;
			((Control)val6).Height = 36;
			((Control)val6).ForeColor = Ink.Gold;
			((Control)val6).Text = "Read from the running game. Offline edits are separate.";
			Label info = val6;
			((Control)dlg).Controls.AddRange((Control[])(object)new Control[3]
			{
				(Control)val3,
				(Control)val5,
				(Control)info
			});
			NumericUpDown[] fields = (NumericUpDown[])(object)new NumericUpDown[22];
			for (int i = 0; i < 22; i++)
			{
				int left = 23 + i / 11 * 410;
				int top = 99 + i % 11 * 38;
				Panel val7 = new Panel();
				((Control)val7).Left = left;
				((Control)val7).Top = top;
				((Control)val7).Width = 393;
				((Control)val7).Height = 36;
				((Control)val7).BackColor = Ink.Card;
				Panel val8 = val7;
				Control.ControlCollection controls = ((Control)val8).Controls;
				Label val9 = new Label();
				((Control)val9).Left = 10;
				((Control)val9).Top = 7;
				((Control)val9).Width = 292;
				((Control)val9).Height = 25;
				((Control)val9).Text = Labels[i];
				controls.Add((Control)(object)val9);
				NumericUpDown val10 = new NumericUpDown();
				((Control)val10).Left = 303;
				((Control)val10).Top = 5;
				((Control)val10).Width = 78;
				val10.Minimum = 0m;
				val10.Maximum = 255m;
				val10.Value = live.Data[i];
				((UpDownBase)val10).TextAlign = (HorizontalAlignment)2;
				((Control)val10).BackColor = Ink.Line;
				((Control)val10).ForeColor = Color.White;
				((Control)val10).Font = new Font("Segoe UI", 10f, (FontStyle)1);
				((Control)val10).AccessibleName = Labels[i];
				NumericUpDown val11 = val10;
				fields[i] = val11;
				((Control)val8).Controls.Add((Control)(object)val11);
				((Control)dlg).Controls.Add((Control)(object)val8);
			}
			Action sync = delegate
			{
				for (int l = 0; l < 22; l++)
				{
					fields[l].Value = live.Data[l];
				}
			};
			Button revert = null;
			Action<byte[]> commit = delegate(byte[] target)
			{
				if (Binary.Same(live.Data, target))
				{
					((Control)info).Text = "Ratings already match.";
				}
				else
				{
					byte[] data = live.Data;
					live = Appearance.Live(root, fighter, live, target);
					undo = data;
					sync();
					((Control)revert).Enabled = true;
					((Control)info).Text = "Verified in memory. Reopen My Fighter, check the values, then save in-game.";
				}
			};
			Button val12 = Btn("Read live", delegate
			{
				Guard(delegate
				{
					live = Appearance.Live(root, fighter);
					sync();
					undo = null;
					((Control)revert).Enabled = false;
					((Control)info).Text = "Refreshed from the running game.";
				});
			});
			Button val13 = Btn("Set all to 255", delegate
			{
				NumericUpDown[] array2 = fields;
				foreach (NumericUpDown val17 in array2)
				{
					val17.Value = 255m;
				}
			});
			revert = Btn("Undo last apply", delegate
			{
				Guard(delegate
				{
					commit(undo);
				});
			});
			((Control)revert).Enabled = false;
			Button val14 = Btn("Apply live", delegate
			{
				Guard(delegate
				{
					commit(fields.Select((NumericUpDown n) => (byte)n.Value).ToArray());
				});
			});
			((Control)val14).BackColor = Red;
			int num = 23;
			Button[] array = (Button[])(object)new Button[4] { val12, val13, revert, val14 };
			foreach (Button val15 in array)
			{
				((Control)val15).Dock = (DockStyle)0;
				((Control)val15).SetBounds(num, 537, 189, 38);
				num += 205;
				((Control)dlg).Controls.Add((Control)(object)val15);
			}
			if (previewPath != null)
			{
				dlg.Shown += delegate
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Expected O, but got Unknown
					Bitmap val16 = new Bitmap(((Control)dlg).Width, ((Control)dlg).Height);
					try
					{
						((Control)dlg).DrawToBitmap(val16, new Rectangle(0, 0, ((Control)dlg).Width, ((Control)dlg).Height));
						((Image)val16).Save(previewPath);
					}
					finally
					{
						((IDisposable)val16)?.Dispose();
					}
					dlg.Close();
				};
				dlg.ShowDialog((IWin32Window)(object)this);
			}
			else
			{
				dlg.ShowDialog((IWin32Window)(object)this);
				((Control)status).Text = "Live ratings are separate. After saving in-game, use Reload saves to refresh offline values.";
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

	internal void BackupPicker(string testRoot = null, string preview = null)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Expected O, but got Unknown
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		Binary.Require(root != null, "Load a game folder first.");
		string parent = Path.Combine(testRoot ?? root, "UFC3-Editor-Backups");
		List<Backups.Entry> list = new List<Backups.Entry>();
		int num = 0;
		if (Directory.Exists(parent))
		{
			string[] directories = Directory.GetDirectories(parent);
			foreach (string folder in directories)
			{
				try
				{
					Backups.Entry entry = Backups.Describe(folder);
					if (entry != null)
					{
						list.Add(entry);
					}
					else
					{
						num++;
					}
				}
				catch
				{
					num++;
				}
			}
		}
		Form val = new Form();
		((Control)val).Text = "UFC Undisputed 3   /   Backups";
		val.Icon = ((Form)this).Icon;
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		val.ClientSize = new Size(950, 510);
		val.StartPosition = (FormStartPosition)4;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		((Control)val).Font = ((Control)this).Font;
		Form dlg = val;
		try
		{
			DataGridView grid = Grid();
			((Control)grid).Dock = (DockStyle)0;
			((Control)grid).SetBounds(20, 56, 910, 335);
			grid.ReadOnly = true;
			grid.SelectionMode = (DataGridViewSelectionMode)1;
			grid.Columns.Add("When", "Saved");
			grid.Columns.Add("Fighter", "Fighter / scope");
			grid.Columns.Add("Action", "Backup reason");
			grid.Columns.Add("Type", "Recovery");
			grid.Columns[0].FillWeight = 95f;
			grid.Columns[1].FillWeight = 125f;
			grid.Columns[2].FillWeight = 160f;
			grid.Columns[3].FillWeight = 60f;
			Label val2 = new Label();
			((Control)val2).Left = 20;
			((Control)val2).Top = 401;
			((Control)val2).Width = 910;
			((Control)val2).Height = 42;
			((Control)val2).ForeColor = Ink.Dim;
			Label info = val2;
			Label val3 = new Label();
			((Control)val3).Left = 20;
			((Control)val3).Top = 16;
			((Control)val3).Width = 910;
			((Control)val3).Height = 32;
			((Control)val3).Text = "BACKUPS     /     " + list.Count + " available" + ((num > 0) ? ("     /     " + num + " incomplete or unreadable") : "");
			((Control)val3).Font = new Font("Segoe UI", 12f, (FontStyle)1);
			Label val4 = val3;
			string chosen = null;
			Func<Backups.Entry> selected = () => (grid.CurrentRow != null) ? (((DataGridViewBand)grid.CurrentRow).Tag as Backups.Entry) : null;
			Button use = Btn("Restore selected", delegate
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Invalid comparison between Unknown and I4
				Backups.Entry entry4 = selected();
				if (entry4 != null && (int)MessageBox.Show((IWin32Window)(object)dlg, entry4.Who + "\n" + entry4.Action + "\n" + entry4.Time.ToString("dd MMM yyyy HH:mm:ss") + "\n\nRestore this backup? The editor will check for newer progress first.", "Restore backup", (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
				{
					chosen = Path.Combine(entry4.Folder, "backup.txt");
					dlg.Close();
				}
			});
			((Control)use).BackColor = Ink.Red;
			((Control)use).Dock = (DockStyle)0;
			((Control)use).SetBounds(747, 452, 183, 38);
			Button val5 = Btn("Browse backup.txt…", delegate
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Invalid comparison between Unknown and I4
				OpenFileDialog val8 = new OpenFileDialog();
				((FileDialog)val8).InitialDirectory = parent;
				((FileDialog)val8).Filter = "Editor manifest (backup.txt)|backup.txt";
				OpenFileDialog val9 = val8;
				try
				{
					if ((int)((CommonDialog)val9).ShowDialog((IWin32Window)(object)dlg) == 1)
					{
						chosen = ((FileDialog)val9).FileName;
						dlg.Close();
					}
				}
				finally
				{
					((IDisposable)val9)?.Dispose();
				}
			});
			((Control)val5).Dock = (DockStyle)0;
			((Control)val5).SetBounds(20, 452, 185, 38);
			Button val6 = Btn("Open folder", delegate
			{
				Guard(delegate
				{
					Backups.Entry entry3 = selected();
					Process.Start("explorer.exe", "\"" + ((entry3 == null) ? parent : entry3.Folder) + "\"");
				});
			});
			((Control)val6).Dock = (DockStyle)0;
			((Control)val6).SetBounds(216, 452, 140, 38);
			((Control)val6).Enabled = Directory.Exists(parent);
			Action update = delegate
			{
				Backups.Entry entry2 = selected();
				((Control)use).Enabled = entry2 != null && !entry2.Manual;
				((Control)info).Text = ((entry2 == null) ? "No completed backups found. New backups will appear here." : (Path.GetFileName(entry2.Folder) + (entry2.Manual ? "\nOpen the folder and follow RESTORE.txt. Manual recovery can replace newer shared data." : "")));
			};
			foreach (Backups.Entry item in list.OrderByDescending((Backups.Entry x) => x.Time))
			{
				int num2 = grid.Rows.Add(new object[4]
				{
					item.Time.ToString("dd MMM yy  HH:mm:ss"),
					item.Who,
					item.Action,
					item.Manual ? "Manual" : "Editor"
				});
				((DataGridViewBand)grid.Rows[num2]).Tag = item;
			}
			grid.SelectionChanged += delegate
			{
				update();
			};
			dlg.Shown += delegate
			{
				update();
			};
			((Control)dlg).Controls.AddRange((Control[])(object)new Control[6]
			{
				(Control)grid,
				(Control)val4,
				(Control)info,
				(Control)use,
				(Control)val5,
				(Control)val6
			});
			if (preview != null)
			{
				dlg.Shown += delegate
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Expected O, but got Unknown
					Bitmap val7 = new Bitmap(((Control)dlg).Width, ((Control)dlg).Height);
					try
					{
						((Control)dlg).DrawToBitmap(val7, new Rectangle(0, 0, ((Control)dlg).Width, ((Control)dlg).Height));
						((Image)val7).Save(preview);
					}
					finally
					{
						((IDisposable)val7)?.Dispose();
					}
					dlg.Close();
				};
			}
			dlg.ShowDialog((IWin32Window)(object)this);
			if (chosen != null && Discard())
			{
				Transactions.Restore(root, chosen);
				LoadRoot(root);
				((Control)status).Text = "Backup restored. Previous state saved under Before Restore.";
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

	private string RuleText()
	{
		return string.Concat(string.Concat(switches.Select((CheckBox x) => (!x.Checked) ? "0" : "1")), " ", startAge.Value);
	}

	private void BuildRealism()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected O, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = Tab("Career realism", "Optional rules for the selected career. The dashboard tracks new saves while the editor is open.\nReview the latest result and apply changes with the game closed. Each edit creates a backup.");
		TableLayoutPanel val2 = new TableLayoutPanel();
		((Control)val2).Dock = (DockStyle)5;
		val2.ColumnCount = 2;
		val2.RowCount = 1;
		TableLayoutPanel val3 = val2;
		val3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 49f));
		val3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 51f));
		val.Controls.Add((Control)(object)val3, 0, 1);
		FlowLayoutPanel val4 = new FlowLayoutPanel();
		((Control)val4).Dock = (DockStyle)5;
		val4.FlowDirection = (FlowDirection)1;
		val4.WrapContents = false;
		((ScrollableControl)val4).AutoScroll = true;
		((Control)val4).Padding = new Padding(14, 10, 0, 0);
		((Control)val4).BackColor = Ink.Card;
		FlowLayoutPanel val5 = val4;
		val3.Controls.Add((Control)(object)val5, 0, 0);
		string[] array = new string[7] { "Enable realism for this fighter", "Count TKO losses too", "2+ KO losses   /   −2 speed and cardio per loss", "3+ KO losses   /   limit training to 1 action", "4 losses   /   warn me     •     5   /   advise retirement", "Age 35+   /   −1 speed and footwork per year", "Every 3 straight wins   /   +1 training action" };
		for (int i = 0; i < 7; i++)
		{
			CheckBox[] array2 = switches;
			int num = i;
			CheckBox val6 = new CheckBox();
			((Control)val6).Text = array[i];
			((Control)val6).AutoSize = true;
			((Control)val6).ForeColor = ((i == 0) ? Ink.Gold : Ink.Light);
			((Control)val6).Font = new Font("Segoe UI", (i == 0) ? 11f : 9.5f, ((i == 0) ? FontStyle.Bold : FontStyle.Regular));
			((Control)val6).Margin = new Padding(3, 6, 0, 6);
			CheckBox val7 = (array2[num] = val6);
			((Control)val5).Controls.Add((Control)(object)val7);
			val7.CheckedChanged += delegate
			{
				Preview65();
			};
		}
		FlowLayoutPanel val8 = new FlowLayoutPanel();
		((Control)val8).AutoSize = true;
		FlowLayoutPanel val9 = val8;
		Control.ControlCollection controls = ((Control)val9).Controls;
		Label val10 = new Label();
		((Control)val10).AutoSize = true;
		((Control)val10).Text = "Starting age (simulated)";
		((Control)val10).ForeColor = Ink.Dim;
		((Control)val10).Margin = new Padding(0, 4, 12, 0);
		controls.Add((Control)(object)val10);
		((Control)val9).Controls.Add((Control)(object)startAge);
		((Control)val5).Controls.Add((Control)(object)val9);
		startAge.ValueChanged += delegate
		{
			Preview65();
		};
		TableLayoutPanel val11 = new TableLayoutPanel();
		((Control)val11).Dock = (DockStyle)5;
		val11.RowCount = 3;
		val11.ColumnCount = 1;
		((Control)val11).Padding = new Padding(16, 12, 12, 4);
		((Control)val11).BackColor = Ink.Card;
		TableLayoutPanel val12 = val11;
		val3.Controls.Add((Control)(object)val12, 1, 0);
		val12.RowStyles.Add(new RowStyle((SizeType)1, 46f));
		val12.RowStyles.Add(new RowStyle((SizeType)1, 95f));
		val12.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		Label val13 = new Label();
		((Control)val13).Dock = (DockStyle)5;
		((Control)val13).Font = new Font("Segoe UI", 14f, (FontStyle)1);
		((Control)val13).ForeColor = Ink.Light;
		record65 = val13;
		Label val14 = new Label();
		((Control)val14).Dock = (DockStyle)5;
		((Control)val14).ForeColor = Ink.Dim;
		summary65 = val14;
		Label val15 = new Label();
		((Control)val15).Dock = (DockStyle)5;
		((Control)val15).ForeColor = Ink.Gold;
		preview65 = val15;
		val12.Controls.Add((Control)(object)record65, 0, 0);
		val12.Controls.Add((Control)(object)summary65, 0, 1);
		val12.Controls.Add((Control)(object)preview65, 0, 2);
		FlowLayoutPanel val16 = new FlowLayoutPanel();
		((Control)val16).Dock = (DockStyle)5;
		((Control)val16).Padding = new Padding(0, 7, 0, 0);
		FlowLayoutPanel val17 = val16;
		save65 = Btn("Save rules", delegate
		{
			Guard(Save65);
		});
		apply65 = Btn("Apply effects", delegate
		{
			Guard(Apply65);
		});
		Button[] array3 = (Button[])(object)new Button[2] { save65, apply65 };
		foreach (Button val18 in array3)
		{
			((Control)val18).Dock = (DockStyle)0;
			((Control)val18).Width = 165;
			((Control)val18).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected O, but got Unknown
				Button val19 = (Button)sender;
				if (!((Control)val19).Enabled)
				{
					e.Graphics.Clear(Ink.Card);
					TextRenderer.DrawText((IDeviceContext)(object)e.Graphics, ((Control)val19).Text, ((Control)val19).Font, ((Control)val19).ClientRectangle, Ink.Dim, (TextFormatFlags)5);
				}
			};
			((Control)val17).Controls.Add((Control)(object)val18);
		}
		((Control)apply65).BackColor = Red;
		val.Controls.Add((Control)(object)val17, 0, 2);
	}

	private void LoadRealism()
	{
		if (save65 == null)
		{
			return;
		}
		reading65 = true;
		ruleFile = null;
		applied65.Clear();
		stored65 = "0011110 23";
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
					stored65 = array[0];
					applied65.UnionWith(array.Skip(1));
				}
				ruleFile = path;
			}
			for (int i = 0; i < 7; i++)
			{
				switches[i].Checked = stored65[i] == '1';
			}
			startAge.Value = int.Parse(stored65.Substring(8));
		}
		catch (Exception ex)
		{
			((Control)status).Text = ex.Message;
		}
		finally
		{
			reading65 = false;
			Preview65();
		}
	}

	private Season Current65()
	{
		return new Season(fighter.Caf, switches.Select((CheckBox x) => x.Checked).ToArray(), (int)startAge.Value, applied65, ruleFile);
	}

	private void Preview65()
	{
		if (reading65 || apply65 == null)
		{
			return;
		}
		bool flag = ruleFile != null;
		for (int i = 0; i < 7; i++)
		{
			((Control)switches[i]).Enabled = flag;
		}
		((Control)startAge).Enabled = flag;
		((Control)apply65).Enabled = false;
		((Control)save65).Enabled = flag && RuleText() != stored65;
		((Control)record65).Text = "Select a career save";
		Label obj = summary65;
		string text2 = (((Control)preview65).Text = "");
		((Control)obj).Text = text2;
		if (!flag)
		{
			return;
		}
		try
		{
			Season season = Current65();
			((Control)record65).Text = season.w + " – " + season.l + " – " + season.draw + "    /    " + ((season.n == 60) ? "Last 60 fights" : "Saved fights");
			((Control)summary65).Text = "Year " + (season.year + 1) + "     •     Modeled age " + (startAge.Value + (decimal)season.year) + "\n" + season.ko + " consecutive " + (switches[1].Checked ? "KO / TKO" : "KO") + " losses     •     " + season.wins + " straight wins\n\n" + season.recent;
			((Control)preview65).Text = (((Control)save65).Enabled ? "UNSAVED RULES" : "LATEST RESULT") + "\n\n" + season.effects;
			((Control)apply65).Enabled = season.changed && !((Control)save65).Enabled;
		}
		catch (Exception ex)
		{
			((Control)preview65).Text = ex.Message;
		}
	}

	private void Write65(IEnumerable<string> entries)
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

	private void Save65()
	{
		Write65(applied65);
		stored65 = RuleText();
		Preview65();
		RefreshHome();
		((Control)status).Text = "Rules saved for " + fighter.Name + ". No fighter data changed.";
	}

	private void Apply65()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		Binary.Require(!fighterDirty, "Save or discard pending fighter edits first.");
		Season season = Current65();
		Binary.Require(season.changed && RuleText() == stored65, "Reload and review the latest result first.");
		if ((int)MessageBox.Show((IWin32Window)(object)this, this.fighter.Name + "\n\n" + season.effects + "\n\nApply these changes to the save? Disabling realism later keeps applied edits.", "Career realism", (MessageBoxButtons)4) != 6)
		{
			return;
		}
		Transactions.GameClosed();
		Dictionary<string, byte[]> change = this.fighter.Edit(season.ratings, season.actions, new Dictionary<int, int>(), moves);
		HashSet<string> hashSet = new HashSet<string>(applied65);
		hashSet.Add(season.key);
		if (season.aged)
		{
			hashSet.Add("year" + season.year);
		}
		Binary.Require(File.ReadAllLines(ruleFile).SequenceEqual(new string[1] { stored65 }.Concat(applied65)), "Rules changed. Reload saves.");
		Write65(hashSet);
		string path;
		try
		{
			path = Transactions.Apply(root, this.fighter.Expected(), this.fighter.Output(change), checkGame: true, "Career realism - " + this.fighter.Name);
		}
		catch
		{
			Write65(applied65);
			throw;
		}
		if (this.fighter.Record != null)
		{
			LoadRoot(root);
			((Control)status).Text = "Roster career effects saved.";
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
		((Control)status).Text = "Effects applied. Backup: " + Path.GetFileName(path);
	}

	private static void Brand10(Graphics g, float x, float y, float width)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		GraphicsState val = g.Save();
		g.TranslateTransform(x, y);
		g.ScaleTransform(width / 200f, width / 200f);
		g.SmoothingMode = (SmoothingMode)4;
		Matrix val2 = new Matrix(1f, 0f, -0.22f, 1f, 17f, 0f);
		try
		{
			g.MultiplyTransform(val2);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		LinearGradientBrush val3 = new LinearGradientBrush(new Rectangle(0, 0, 140, 49), Color.White, Color.FromArgb(204, 207, 215), 90f);
		try
		{
			LinearGradientBrush val4 = new LinearGradientBrush(new Rectangle(0, 8, 1, 92), Color.FromArgb(255, 46, 54), Color.FromArgb(161, 0, 15), 90f);
			try
			{
				Action<Brush, int[]> action = delegate(Brush brush, int[] coords)
				{
					g.FillPolygon(brush, (from i in Enumerable.Range(0, coords.Length / 2)
						select new Point(coords[2 * i], coords[2 * i + 1])).ToArray());
				};
				action((Brush)(object)val3, new int[20]
				{
					0, 3, 15, 3, 15, 37, 29, 37, 29, 3,
					44, 3, 44, 39, 36, 48, 6, 48, 0, 41
				});
				action((Brush)(object)val3, new int[20]
				{
					49, 3, 90, 3, 90, 14, 64, 14, 64, 22,
					86, 22, 86, 32, 64, 32, 64, 48, 49, 48
				});
				action((Brush)(object)val3, new int[20]
				{
					101, 3, 137, 3, 137, 14, 108, 14, 108, 37,
					137, 37, 137, 48, 100, 48, 93, 41, 93, 11
				});
				action((Brush)(object)val4, new int[32]
				{
					142, 12, 187, 12, 187, 33, 176, 40, 187, 46,
					187, 61, 178, 70, 140, 70, 140, 58, 171, 58,
					171, 47, 151, 47, 151, 37, 171, 27, 171, 24,
					142, 24
				});
				Action<string, float, float, float, float, Brush> action2 = delegate(string word, float left, float top, float w, float h, Brush brush)
				{
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					//IL_000b: Expected O, but got Unknown
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Expected O, but got Unknown
					//IL_0076: Unknown result type (might be due to invalid IL or missing references)
					//IL_007c: Expected O, but got Unknown
					FontFamily val5 = new FontFamily("Impact");
					try
					{
						GraphicsPath val6 = new GraphicsPath();
						try
						{
							val6.AddString(word, val5, 0, 48f, Point.Empty, StringFormat.GenericTypographic);
							RectangleF bounds = val6.GetBounds();
							Matrix val7 = new Matrix(w / bounds.Width, 0f, 0f, h / bounds.Height, left - bounds.Left * w / bounds.Width, top - bounds.Top * h / bounds.Height);
							try
							{
								val6.Transform(val7);
							}
							finally
							{
								((IDisposable)val7)?.Dispose();
							}
							g.FillPath(brush, val6);
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				};
				action2("UNDISPUTED", 1f, 52f, 134f, 18f, (Brush)(object)val4);
				action((Brush)(object)val4, new int[8] { 0, 75, 187, 75, 187, 79, 0, 79 });
				action2("CAREER", 1f, 83f, 68f, 18f, Brushes.White);
				action2("COMPANION", 74f, 83f, 113f, 18f, Brushes.White);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		g.Restore(val);
	}

	private void Shell()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Expected O, but got Unknown
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected O, but got Unknown
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Expected O, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Expected O, but got Unknown
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Expected O, but got Unknown
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Expected O, but got Unknown
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Expected O, but got Unknown
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Expected O, but got Unknown
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Expected O, but got Unknown
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Expected O, but got Unknown
		((Control)this).ForeColor = Ink.Light;
		((Control)this).BackColor = Paper;
		((Control)rootBox).Text = "";
		TableLayoutPanel val = new TableLayoutPanel();
		((Control)val).Dock = (DockStyle)5;
		val.ColumnCount = 2;
		val.RowCount = 1;
		((Control)val).Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)1, 212f));
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		((Control)this).Controls.Add((Control)(object)val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		((Control)val3).BackColor = Ink.Black;
		val3.ColumnCount = 1;
		((Control)val3).Margin = Padding.Empty;
		TableLayoutPanel rail = val3;
		val2.Controls.Add((Control)(object)rail, 0, 0);
		Action<Control, int> add = delegate(Control c, int h)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			rail.RowStyles.Add(new RowStyle((SizeType)((h != 0) ? 1 : 2), (float)((h == 0) ? 100 : h)));
			rail.Controls.Add(c, 0, ((TableLayoutStyleCollection)rail.RowStyles).Count - 1);
		};
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).Margin = Padding.Empty;
		SmoothPanel smoothPanel2 = smoothPanel;
		((Control)smoothPanel2).Paint += (PaintEventHandler)delegate(object s, PaintEventArgs e)
		{
			Brand10(e.Graphics, 26f, 4f, 154f);
			Ink.Fill(e.Graphics, Ink.Line, 16, 87, 180, 1);
		};
		add((Control)(object)smoothPanel2, 90);
		Action<string> action = delegate(string t)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			SmoothPanel smoothPanel3 = new SmoothPanel();
			((Control)smoothPanel3).Dock = (DockStyle)5;
			((Control)smoothPanel3).Margin = Padding.Empty;
			SmoothPanel smoothPanel4 = smoothPanel3;
			((Control)smoothPanel4).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
			{
				Graphics graphics = e.Graphics;
				Ink.Fill(graphics, Studio.Hot, 15, 11, 10, 2);
				Ink.Type(graphics, t, "Segoe UI", 11f, Ink.Dim, new Rectangle(31, 0, 150, 24), (FontStyle)1, (TextFormatFlags)0);
				Ink.Fill(graphics, Ink.Line, 152, 12, 44, 1);
			};
			add((Control)(object)smoothPanel4, 24);
		};
		string[] icons = new string[14]
		{
			"\ue9d9", "\ue8c8", "\ue8fd", "\ue7bf", "\ue710", "\ue7c1", "\ue77b", "\ue787", "\ue9d2", "\ue80f",
			"\ue8f2", "\ue790", "\ue7c1", "\ue716"
		};
		string[] names = new string[14]
		{
			"Attributes", "Copy moves", "Techniques", "CRED shop", "Starting stats", "Camp training", "Body & head", "Career length", "Realism rules", "Dashboard",
			"Social feed", "Gear & tattoos", "Arenas & events", "My fighters"
		};
		ToolTip val4 = new ToolTip();
		val4.InitialDelay = 350;
		val4.ReshowDelay = 80;
		ToolTip hints = val4;
		string[] help = new string[14]
		{
			"Training actions and individual ratings", "Preview and import a roster moveset", "Edit individual techniques", "Change training program prices", "Set attributes for new careers", "Review learned techniques by camp", "Customise your fighter in Career", "Change the shared retirement schedule", "Optional age and retirement rules", "Career record and next fight",
			"Offline fans, opponents and predictions", "Shorts, sleeves and body artwork", "Apply, launch or restore career venues", "Select a saved career"
		};
		Action<int> action2 = delegate(int i)
		{
			RailButton[] array5 = nav;
			int num3 = i;
			RailButton railButton5 = new RailButton(names[i], icons[i]);
			((Control)railButton5).AccessibleName = names[i];
			RailButton railButton6 = (array5[num3] = railButton5);
			((Control)railButton6).Click += delegate
			{
				tabs.SelectedIndex = i;
			};
			add((Control)(object)railButton6, 32);
			hints.SetToolTip((Control)(object)railButton6, help[i]);
		};
		action("CAREER HUB");
		int[] array = new int[4] { 9, 13, 10, 8 };
		foreach (int obj in array)
		{
			action2(obj);
		}
		action("FIGHTER STUDIO");
		int[] array2 = new int[6] { 0, 1, 2, 5, 11, 6 };
		foreach (int obj2 in array2)
		{
			action2(obj2);
		}
		action("GAME SETTINGS");
		int[] array3 = new int[4] { 12, 7, 3, 4 };
		foreach (int obj3 in array3)
		{
			action2(obj3);
		}
		Action layoutRail = delegate
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			((Control)rail).SuspendLayout();
			try
			{
				int height = ((Control)rail).ClientSize.Height;
				int num2 = Math.Max(23, Math.Min(48, (height - 226) / 18));
				foreach (Control item in (ArrangedElementCollection)rail.Controls)
				{
					Control val18 = item;
					if (val18 is RailButton)
					{
						rail.RowStyles[rail.GetRow(val18)].Height = num2;
					}
				}
			}
			finally
			{
				((Control)rail).ResumeLayout(true);
			}
		};
		Action<Control, int> action3 = add;
		Panel val5 = new Panel();
		((Control)val5).BackColor = Ink.Black;
		action3((Control)(object)val5, 0);
		action("SYSTEM");
		((Control)rail).SizeChanged += delegate
		{
			layoutRail();
		};
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)hints).Dispose();
		};
		RailButton railButton = new RailButton("Overlay    Ctrl ⇧ U", "\ue7f4");
		((Control)railButton).Click += delegate
		{
			Toggle09();
		};
		add((Control)(object)railButton, 36);
		Install09(railButton);
		RailButton railButton2 = new RailButton("Reload saves", "\ue72c");
		((Control)railButton2).Click += delegate
		{
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(((Control)rootBox).Text);
				}
			});
		};
		add((Control)(object)railButton2, 34);
		RailButton railButton3 = new RailButton("Restore backup", "\ue777");
		((Control)railButton3).Click += Restore;
		add((Control)(object)railButton3, 34);
		RailButton folder = new RailButton("Recomp folder", "\ue8b7");
		((Control)folder).Click += Browse;
		add((Control)(object)folder, 34);
		Action<Control, int> action4 = add;
		Label val6 = new Label();
		((Control)val6).Text = "COMPANION    V1.0.5";
		((Control)val6).Dock = (DockStyle)5;
		val6.TextAlign = (ContentAlignment)16;
		((Control)val6).Padding = new Padding(18, 0, 0, 0);
		((Control)val6).Font = new Font("Segoe UI", 8f, (FontStyle)1);
		((Control)val6).ForeColor = Ink.Dim;
		action4((Control)(object)(edition = val6), 34);
		TableLayoutPanel val7 = new TableLayoutPanel();
		((Control)val7).Dock = (DockStyle)5;
		val7.RowCount = 3;
		val7.ColumnCount = 1;
		((Control)val7).Margin = Padding.Empty;
		TableLayoutPanel val8 = val7;
		val8.RowStyles.Add(new RowStyle((SizeType)1, 138f));
		val8.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val8.RowStyles.Add(new RowStyle((SizeType)1, 36f));
		val2.Controls.Add((Control)(object)val8, 1, 0);
		val8.Controls.Add((Control)(object)banner, 0, 0);
		fighters.SelectedIndexChanged += delegate
		{
			if (!loading)
			{
				Guard(LoadFighter);
			}
		};
		Button val9 = Btn("Switch fighter     ▾", delegate
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Expected O, but got Unknown
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Expected O, but got Unknown
			ContextMenuStrip val14 = new ContextMenuStrip();
			((ToolStrip)val14).BackColor = Ink.Card;
			((ToolStrip)val14).ForeColor = Ink.Light;
			((ToolStripDropDownMenu)val14).ShowImageMargin = true;
			((ToolStrip)val14).ImageScalingSize = new Size(36, 36);
			((ToolStrip)val14).Renderer = (ToolStripRenderer)new ToolStripProfessionalRenderer((ProfessionalColorTable)(object)new PopupColors());
			ContextMenuStrip menu = val14;
			foreach (Fighter item2 in fighters.Items)
			{
				Fighter f = item2;
				Bitmap face = Portrait.For(f);
				ToolStripItem val15 = ((ToolStrip)menu).Items.Add(f.ToString(), (Image)(object)face, (EventHandler)delegate
				{
					fighters.SelectedItem = f;
				});
				if (face != null)
				{
					((Component)(object)val15).Disposed += delegate
					{
						((Image)face).Dispose();
					};
				}
			}
			((ToolStrip)menu).Items.Add("All fighters and roster careers…", (Image)null, (EventHandler)delegate
			{
				tabs.SelectedIndex = 13;
			});
			if (fighter != null && fighter.PhotoFile != null)
			{
				((ToolStrip)menu).Items.Add((ToolStripItem)new ToolStripSeparator());
				Fighter selected = fighter;
				((ToolStrip)menu).Items.Add("Choose photo for " + selected.Name + "…", (Image)null, (EventHandler)delegate
				{
					Guard(delegate
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0006: Expected O, but got Unknown
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						//IL_0030: Invalid comparison between Unknown and I4
						OpenFileDialog val16 = new OpenFileDialog();
						((FileDialog)val16).Title = "Choose a Companion profile photo";
						((FileDialog)val16).Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
						OpenFileDialog val17 = val16;
						try
						{
							if ((int)((CommonDialog)val17).ShowDialog((IWin32Window)(object)this) == 1 && Portrait.SelectFace((Form)(object)this, ((FileDialog)val17).FileName, selected.PhotoFile))
							{
								banner.Current = null;
								RefreshHome();
								((Control)status).Text = "Profile photo saved in Companion settings.";
							}
						}
						finally
						{
							((IDisposable)val17)?.Dispose();
						}
					});
				});
				if (File.Exists(selected.PhotoFile))
				{
					((ToolStrip)menu).Items.Add("Reset profile photo", (Image)null, (EventHandler)delegate
					{
						Guard(delegate
						{
							File.Move(selected.PhotoFile, selected.PhotoFile + "." + DateTime.UtcNow.Ticks + ".bak");
							banner.Current = null;
							RefreshHome();
						});
					});
				}
			}
			((ToolStripDropDown)menu).Closed += (ToolStripDropDownClosedEventHandler)delegate
			{
				((Control)this).BeginInvoke((Delegate)(Action)delegate
				{
					((Component)(object)menu).Dispose();
				});
			};
			((ToolStripDropDown)menu).Show((Control)(object)banner, ((Control)banner).Controls[0].Left, 128);
		});
		((Control)val9).Dock = (DockStyle)0;
		((Control)val9).SetBounds(27, 92, 143, 31);
		((Control)val9).BackColor = Ink.Line;
		((Control)banner).Controls.Add((Control)(object)val9);
		Button val10 = Btn("▶   Launch game", delegate
		{
			Guard(LaunchArena);
		});
		((Control)val10).Tag = 151;
		((Control)val10).Dock = (DockStyle)0;
		((Control)val10).SetBounds(178, 92, 136, 31);
		((Control)val10).BackColor = Ink.Red;
		((Control)val10).ForeColor = Color.White;
		((Control)banner).Controls.Add((Control)(object)val10);
		Button val11 = Btn("Companion options", delegate
		{
			Guard(delegate
			{
				LaunchPanel(null, null);
			});
		});
		((Control)val11).Tag = 295;
		((Control)val11).Dock = (DockStyle)0;
		((Control)val11).SetBounds(322, 92, 148, 31);
		((Control)banner).Controls.Add((Control)(object)val11);
		hints.SetToolTip((Control)(object)val10, "Use the applied promotion to choose the correct game automatically");
		((Control)tabs).Dock = (DockStyle)5;
		val8.Controls.Add((Control)(object)tabs, 0, 1);
		BuildStats();
		BuildRoster();
		BuildTechniques();
		BuildShop();
		BuildBackground();
		BuildCamps();
		BuildAppearance();
		BuildLength();
		BuildRealism();
		BuildHome();
		BuildSocial();
		BuildGear();
		BuildPromotion();
		BuildLibrary();
		Action route = delegate
		{
			for (int num = 0; num < nav.Length; num++)
			{
				nav[num].Active = tabs.SelectedIndex == num;
				((Control)nav[num]).Invalidate();
			}
			layoutRail();
		};
		tabs.SelectedIndex = 9;
		route();
		tabs.SelectedIndexChanged += delegate
		{
			route();
		};
		((Form)this).KeyPreview = true;
		((Control)this).KeyDown += (KeyEventHandler)delegate(object sender, KeyEventArgs e)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (e.Control && !e.Shift && !e.Alt && (int)e.KeyCode >= 49 && (int)e.KeyCode <= 52)
			{
				tabs.SelectedIndex = (new int[4] { 9, 13, 10, 8 })[(int)e.KeyCode - 49];
				e.SuppressKeyPress = true;
			}
		};
		for (int m = 0; m < 4; m++)
		{
			RailButton railButton4 = nav[(new int[4] { 9, 13, 10, 8 })[m]];
			hints.SetToolTip((Control)(object)railButton4, ((Control)railButton4).Text + "   Ctrl + " + (m + 1));
		}
		hints.SetToolTip((Control)(object)railButton2, "Rescan created fighters and roster careers");
		hints.SetToolTip((Control)(object)railButton3, "Review backups and restore an earlier edit");
		((Control)status).Dock = (DockStyle)5;
		((Control)status).BackColor = Ink.Black;
		((Control)status).Margin = Padding.Empty;
		status.AutoEllipsis = true;
		((Control)status).Padding = new Padding(23, 0, 8, 0);
		status.TextAlign = (ContentAlignment)16;
		((Control)status).Font = new Font("Segoe UI", 9f);
		((Control)status).ForeColor = Ink.Dim;
		((Control)status).Text = "Choose your game folder to begin.";
		val8.Controls.Add((Control)(object)status, 0, 2);
		ToolTip tip = new ToolTip();
		((Control)status).MouseEnter += delegate
		{
			tip.SetToolTip((Control)(object)status, ((Control)status).Text);
		};
		((Control)folder).MouseEnter += delegate
		{
			tip.SetToolTip((Control)(object)folder, ((Control)rootBox).Text);
		};
		Timer val12 = new Timer();
		val12.Interval = 200;
		Timer timer = val12;
		timer.Tick += delegate
		{
			if (banner.Current != fighter || banner.Pending != dirty)
			{
				banner.Current = fighter;
				banner.Pending = dirty;
				((Control)banner).Invalidate();
			}
		};
		timer.Start();
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)timer).Dispose();
			((Component)(object)tip).Dispose();
		};
		NumericUpDown[] array4 = (NumericUpDown[])(object)new NumericUpDown[2] { cap, actions };
		foreach (NumericUpDown val13 in array4)
		{
			((Control)val13).BackColor = Ink.Line;
			((Control)val13).ForeColor = Color.White;
			((UpDownBase)val13).BorderStyle = (BorderStyle)1;
			((Control)val13).Font = new Font("Segoe UI", 11f, (FontStyle)1);
			((UpDownBase)val13).TextAlign = (HorizontalAlignment)2;
		}
	}

	private void SyncRatings()
	{
		syncing = true;
		try
		{
			for (int i = 0; i < 22; i++)
			{
				((Control)values[i]).Enabled = stats.Rows.Count == 22;
				((Control)values[i]).Text = (((Control)values[i]).Enabled ? Convert.ToString(stats.Rows[i].Cells[1].Value) : "");
				((Control)values[i]).Parent.Invalidate();
			}
		}
		finally
		{
			syncing = false;
		}
		banner.Current = fighter;
		((Control)banner).Invalidate();
	}

	private Control Rating(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		TextBox val = new TextBox();
		((TextBoxBase)val).BorderStyle = (BorderStyle)0;
		((Control)val).BackColor = Ink.Line;
		((Control)val).ForeColor = Color.White;
		val.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)val).MaxLength = 3;
		((Control)val).Font = new Font("Segoe UI", (float)((id < 4) ? 16 : 11), (FontStyle)1);
		((Control)val).AccessibleName = Labels[id];
		((Control)val).TabIndex = id;
		TextBox box = val;
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).Margin = (Padding)((id < 4) ? new Padding(0, 0, (id != 3) ? 10 : 0, 10) : Padding.Empty);
		((Control)smoothPanel).BackColor = Ink.Card;
		SmoothPanel host = smoothPanel;
		values[id] = box;
		((Control)host).Controls.Add((Control)(object)box);
		((Control)host).Resize += delegate
		{
			int width2 = ((Control)host).Width;
			int height2 = ((Control)host).Height;
			((Control)box).SetBounds((id < 4) ? (width2 - 79) : ((id % 2 == 0) ? 13 : (width2 - 65)), Math.Max(0, (height2 - ((TextBoxBase)box).PreferredHeight) / 2), (id < 4) ? 64 : 51, ((TextBoxBase)box).PreferredHeight);
		};
		((Control)host).Paint += (PaintEventHandler)delegate(object s, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int width = ((Control)host).Width;
			int height = ((Control)host).Height;
			int result;
			bool flag = int.TryParse(((Control)box).Text, out result) && result >= 0 && result <= 255;
			int num = ((id < 4) ? 15 : ((id % 2 == 0) ? 79 : 10));
			int num2 = ((id < 4) ? (width - 95) : ((id % 2 == 0) ? (width - 10) : (width - 79)));
			int y = ((id < 4) ? (height / 2 + 10) : (height / 2 - 3));
			if (id < 4)
			{
				Studio.Fade(graphics, ((Control)host).ClientRectangle, Color.FromArgb(40, 45, 56), Ink.Card, 25f);
				Ink.Fill(graphics, Studio.Hot, 0, 0, 30, 3);
			}
			if (id < 4)
			{
				Ink.Type(graphics, Labels[id].ToUpperInvariant(), "Segoe UI", 12f, Ink.Light, new Rectangle(15, height / 2 - 20, width - 100, 22), (FontStyle)1, (TextFormatFlags)0);
			}
			int num3 = Math.Max(0, num2 - num);
			int num4 = (flag ? (num3 * result / 255) : 0);
			Ink.Fill(graphics, Color.FromArgb(59, 64, 74), num, y, num3, 6);
			Ink.Fill(graphics, (id < 4) ? Ink.Gold : ((id % 2 == 0) ? Studio.Hot : Color.FromArgb(135, 174, 238)), (id >= 4 && id % 2 == 0) ? (num2 - num4) : num, y, num4, 6);
			for (int i = 1; i < 10; i++)
			{
				Ink.Fill(graphics, Ink.Card, num + i * num3 / 10, y, 2, 6);
			}
			Ink.Fill(graphics, (!flag) ? Ink.Red : (((Control)box).Focused ? Ink.Gold : Ink.Line), ((Control)box).Left, ((Control)box).Bottom, ((Control)box).Width, 2);
		};
		((Control)box).Enter += delegate
		{
			((TextBoxBase)box).SelectAll();
			((Control)host).Invalidate();
		};
		((Control)box).Leave += delegate
		{
			((Control)host).Invalidate();
		};
		((Control)box).KeyDown += (KeyEventHandler)delegate(object s, KeyEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			if ((int)e.KeyCode == 13)
			{
				((Control)this).SelectNextControl((Control)(object)box, true, true, true, true);
				e.SuppressKeyPress = true;
			}
		};
		((Control)box).TextChanged += delegate
		{
			((Control)host).Invalidate();
			if (!syncing && !loading && stats.Rows.Count == 22)
			{
				stats.Rows[id].Cells[1].Value = ((Control)box).Text;
				fighterDirty = true;
			}
		};
		return (Control)(object)host;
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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		if (roster == null)
		{
			return;
		}
		KeyEventHandler val = null;
		Form val2 = new Form();
		((Control)val2).Text = "UFC Undisputed 3   /   Roster";
		val2.ClientSize = new Size(515, 520);
		val2.StartPosition = (FormStartPosition)4;
		((Control)val2).BackColor = Ink.Page;
		((Control)val2).ForeColor = Ink.Light;
		((Control)val2).Font = ((Control)this).Font;
		val2.Icon = ((Form)this).Icon;
		val2.MinimizeBox = false;
		val2.MaximizeBox = false;
		val2.FormBorderStyle = (FormBorderStyle)3;
		Form window = val2;
		try
		{
			TextBox val3 = new TextBox();
			((Control)val3).Left = 20;
			((Control)val3).Top = 51;
			((Control)val3).Width = 475;
			((Control)val3).BackColor = Ink.Line;
			((Control)val3).ForeColor = Ink.Light;
			((TextBoxBase)val3).BorderStyle = (BorderStyle)1;
			((Control)val3).Font = new Font("Segoe UI", 13f);
			TextBox query = val3;
			ListBox val4 = new ListBox();
			((Control)val4).Left = 20;
			((Control)val4).Top = 94;
			((Control)val4).Width = 475;
			((Control)val4).Height = 360;
			((Control)val4).BackColor = Ink.Card;
			((Control)val4).ForeColor = Ink.Light;
			val4.BorderStyle = (BorderStyle)0;
			val4.DrawMode = (DrawMode)1;
			val4.ItemHeight = 51;
			ListBox list = val4;
			Dictionary<int, Bitmap> thumbs = new Dictionary<int, Bitmap>();
			((Component)(object)window).Disposed += delegate
			{
				foreach (Bitmap value2 in thumbs.Values)
				{
					if (value2 != null)
					{
						((Image)value2).Dispose();
					}
				}
			};
			list.DrawItem += (DrawItemEventHandler)delegate(object s, DrawItemEventArgs e)
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_009c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Expected O, but got Unknown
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
								Graphics val8 = Graphics.FromImage((Image)(object)value);
								try
								{
									val8.InterpolationMode = (InterpolationMode)7;
									val8.DrawImage((Image)(object)val7, new Rectangle(0, 0, 90, 90));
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
						e.Graphics.DrawImage((Image)(object)value, new Rectangle(5, top + 3, 45, 45));
					}
					Ink.Type(e.Graphics, donor.Name, "Segoe UI", 15f, Color.White, new Rectangle(57, top, e.Bounds.Width - 213, list.ItemHeight), (FontStyle)1, (TextFormatFlags)0);
					Ink.Type(e.Graphics, "#" + donor.Id.ToString("D3") + "     /     " + donor.Levels.Count + " moves", "Segoe UI", 13f, Ink.Light, new Rectangle(e.Bounds.Width - 152, top, 150, list.ItemHeight), (FontStyle)0, (TextFormatFlags)0);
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
			((Control)accept).Dock = (DockStyle)0;
			((Control)accept).BackColor = Red;
			((Control)accept).SetBounds(335, 467, 160, 36);
			Label val5 = new Label();
			((Control)val5).Left = 20;
			((Control)val5).Top = 475;
			((Control)val5).Width = 300;
			((Control)val5).ForeColor = Ink.Dim;
			Label count = val5;
			Action filter = delegate
			{
				list.BeginUpdate();
				list.Items.Clear();
				foreach (Donor item in from Donor x in (IEnumerable)donors.Items
					where Matches(x.Name, ((Control)query).Text)
					select x)
				{
					list.Items.Add((object)item);
				}
				if (list.Items.Count > 0)
				{
					((ListControl)list).SelectedIndex = 0;
				}
				list.EndUpdate();
				((Control)accept).Enabled = list.Items.Count > 0;
				((Control)count).Text = ((list.Items.Count == 0) ? "No matching fighters" : (list.Items.Count + " matches"));
			};
			((Control)query).TextChanged += delegate
			{
				filter();
			};
			((Control)query).KeyDown += (KeyEventHandler)delegate(object s, KeyEventArgs e)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I4
				if ((int)e.KeyCode == 40)
				{
					((Control)list).Focus();
					e.SuppressKeyPress = true;
				}
			};
			window.AcceptButton = (IButtonControl)(object)accept;
			window.KeyPreview = true;
			Form obj = window;
			if (val == null)
			{
				val = (KeyEventHandler)delegate(object s, KeyEventArgs e)
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Invalid comparison between Unknown and I4
					if ((int)e.KeyCode == 27)
					{
						window.Close();
					}
				};
			}
			((Control)obj).KeyDown += val;
			((Control)list).DoubleClick += delegate
			{
				accept.PerformClick();
			};
			Control.ControlCollection controls = ((Control)window).Controls;
			Control[] array = (Control[])(object)new Control[5]
			{
				(Control)query,
				(Control)list,
				(Control)accept,
				(Control)count,
				default(Control)
			};
			Label val6 = new Label();
			((Control)val6).Left = 20;
			((Control)val6).Top = 19;
			((Control)val6).Width = 470;
			((Control)val6).Text = "Search by name or initials, such as GSP";
			((Control)val6).ForeColor = Ink.Light;
			array[4] = (Control)(object)val6;
			controls.AddRange(array);
			filter();
			window.ShowDialog((IWin32Window)(object)this);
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
			Ink.Type(graphics, result.ToString(), "Segoe UI", 14f, Ink.Light, new Rectangle(cellBounds.Left + 12, cellBounds.Top, 20, cellBounds.Height), (FontStyle)1, (TextFormatFlags)0);
			for (int i = 0; i < 3; i++)
			{
				Ink.Fill(graphics, (i < result) ? ((result == 3) ? Ink.Gold : Ink.Light) : Ink.Line, cellBounds.Left + 31 + i * 12, cellBounds.Top + cellBounds.Height / 2 - 3, 10, 6);
			}
			if (flag)
			{
				Ink.Type(graphics, "▾", "Segoe UI", 15f, Ink.Dim, new Rectangle(cellBounds.Right - 22, cellBounds.Top, 20, cellBounds.Height), (FontStyle)0, (TextFormatFlags)0);
			}
			((HandledEventArgs)(object)e).Handled = true;
		}
	}

	private void DrawCamps(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = ((Control)campBoard).Width;
		int height = ((Control)campBoard).Height;
		if (campGrid.Rows.Count < 6)
		{
			Ink.Type(graphics, "Select a career fighter to view camps.", "Segoe UI", 16f, Ink.Dim, new Rectangle(0, 0, width, height), (FontStyle)0, (TextFormatFlags)0);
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
			Ink.Type(graphics, Convert.ToString(cells[4].Value).ToUpperInvariant(), "Segoe UI", 12f, color, new Rectangle(num3 + 41, num4 + 5, num - 51, 27), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, Convert.ToString(cells[0].Value), "Arial Narrow", (num < 290) ? 20 : 23, Color.White, new Rectangle(num3 + 15, num4 + num2 / 3 - 12, num - 24, 36), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, num5 + " learned     /     " + num6 + " at level 3", "Segoe UI", 14f, Ink.Light, new Rectangle(num3 + 16, num4 + num2 - 74, num - 32, 23), (FontStyle)0, (TextFormatFlags)0);
			Ink.Fill(graphics, Ink.Line, num3 + 16, num4 + num2 - 45, num - 32, 5);
			if (num5 > 0)
			{
				Ink.Fill(graphics, color, num3 + 16, num4 + num2 - 45, (num - 32) * num6 / num5, 5);
			}
			Ink.Type(graphics, num5 - num6 + " available to upgrade", "Segoe UI", 13f, Ink.Dim, new Rectangle(num3 + 16, num4 + num2 - 35, num - 32, 26), (FontStyle)0, (TextFormatFlags)0);
		}
		string text = string.Join("      /      ", from r in ((IEnumerable)campGrid.Rows).Cast<DataGridViewRow>().Skip(6)
			select string.Concat(r.Cells[0].Value, "  ", r.Cells[1].Value));
		Ink.Type(graphics, text, "Segoe UI", 14f, Ink.Dim, new Rectangle(0, height - 38, width, 38), (FontStyle)0, (TextFormatFlags)0);
	}

	private Control Board()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = new TableLayoutPanel();
		val.ColumnCount = 1;
		val.RowCount = 3;
		((Control)val).Dock = (DockStyle)5;
		((Control)val).Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.RowStyles.Add(new RowStyle((SizeType)1, 82f));
		val2.RowStyles.Add(new RowStyle((SizeType)1, 32f));
		val2.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.ColumnCount = 4;
		val3.RowCount = 1;
		((Control)val3).Dock = (DockStyle)5;
		((Control)val3).Margin = Padding.Empty;
		TableLayoutPanel val4 = val3;
		for (int i = 0; i < 4; i++)
		{
			val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 25f));
			val4.Controls.Add(Rating(i), i, 0);
		}
		val2.Controls.Add((Control)(object)val4, 0, 0);
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).Margin = Padding.Empty;
		((Control)smoothPanel).BackColor = Ink.Black;
		SmoothPanel header = smoothPanel;
		((Control)header).Paint += (PaintEventHandler)delegate(object s, PaintEventArgs e)
		{
			int width = ((Control)header).Width;
			Ink.Type(e.Graphics, "OFFENSE", "Segoe UI", 12f, Color.FromArgb(255, 87, 99), new Rectangle(14, 0, 120, 32), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(e.Graphics, "SKILL", "Segoe UI", 12f, Ink.Dim, new Rectangle(0, 0, width, 32), (FontStyle)1, (TextFormatFlags)1);
			Ink.Type(e.Graphics, "DEFENSE", "Segoe UI", 12f, Color.FromArgb(193, 207, 223), new Rectangle(width - 134, 0, 120, 32), (FontStyle)1, (TextFormatFlags)2);
		};
		val2.Controls.Add((Control)(object)header, 0, 1);
		string[] array = new string[9] { "Standing strikes", "Standing kicks", "Ground strikes", "Clinch strikes", "Clinch grappling", "Takedowns", "Ground grappling · Top", "Ground grappling · Bottom", "Submissions" };
		TableLayoutPanel val5 = new TableLayoutPanel();
		val5.ColumnCount = 3;
		val5.RowCount = 9;
		((Control)val5).Dock = (DockStyle)5;
		((Control)val5).Margin = Padding.Empty;
		((Control)val5).BackColor = Ink.Page;
		TableLayoutPanel val6 = val5;
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)1, 210f));
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		for (int j = 0; j < 9; j++)
		{
			val6.RowStyles.Add(new RowStyle((SizeType)2, 11.111111f));
			Control val7 = Rating(4 + j * 2);
			Control val8 = Rating(5 + j * 2);
			Padding margin = (val8.Margin = new Padding(0, 0, 0, 1));
			val7.Margin = margin;
			val6.Controls.Add(val7, 0, j);
			TableLayoutControlCollection controls = val6.Controls;
			Label val10 = new Label();
			((Control)val10).Text = array[j];
			((Control)val10).Dock = (DockStyle)5;
			val10.TextAlign = (ContentAlignment)32;
			((Control)val10).Font = new Font("Segoe UI", 10f, (FontStyle)0);
			((Control)val10).Margin = val7.Margin;
			((Control)val10).BackColor = Ink.Card;
			controls.Add((Control)(object)val10, 1, j);
			val6.Controls.Add(val8, 2, j);
		}
		val2.Controls.Add((Control)(object)val6, 0, 2);
		return (Control)(object)val2;
	}

	private string Pick100()
	{
		if (booking == null || social == null)
		{
			return "";
		}
		Prediction prediction = Prediction.For(social.posts, anchor08, booking.name);
		if (prediction != null)
		{
			return prediction.Label;
		}
		return "";
	}

	private void BuildHome()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected O, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected O, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Expected O, but got Unknown
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Expected O, but got Unknown
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Expected O, but got Unknown
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Expected O, but got Unknown
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Expected O, but got Unknown
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Expected O, but got Unknown
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Expected O, but got Unknown
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Expected O, but got Unknown
		TabPage val = new TabPage("Dashboard");
		((Control)val).BackColor = Ink.Page;
		((Control)val).Padding = new Padding(19, 0, 19, 0);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		val3.ColumnCount = 2;
		val3.RowCount = 4;
		TableLayoutPanel val4 = val3;
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 43f));
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 57f));
		int[] array = new int[4] { 45, 96, 0, 54 };
		foreach (int num in array)
		{
			val4.RowStyles.Add(new RowStyle((SizeType)((num != 0) ? 1 : 2), (float)((num == 0) ? 100 : num)));
		}
		((Control)val2).Controls.Add((Control)(object)val4);
		Label val5 = new Label();
		((Control)val5).Text = "CAREER DASHBOARD";
		((Control)val5).ForeColor = Ink.Light;
		((Control)val5).Font = new Font("Impact", 17f);
		((Control)val5).Dock = (DockStyle)5;
		val5.TextAlign = (ContentAlignment)16;
		Label val6 = val5;
		val4.Controls.Add((Control)(object)val6, 0, 0);
		Panel val7 = new Panel();
		((Control)val7).Dock = (DockStyle)5;
		Panel val8 = val7;
		Label val9 = new Label();
		((Control)val9).Dock = (DockStyle)5;
		((Control)val9).ForeColor = Mint07;
		val9.TextAlign = (ContentAlignment)64;
		((Control)val9).Font = new Font("Segoe UI", 9f, (FontStyle)1);
		tracking07 = val9;
		CheckBox val10 = new CheckBox();
		((Control)val10).Text = "Auto track";
		((Control)val10).Width = 104;
		((Control)val10).Dock = (DockStyle)4;
		val10.Checked = true;
		((Control)val10).Padding = new Padding(10, 0, 0, 0);
		((Control)val10).ForeColor = Ink.Light;
		((Control)val10).Font = new Font("Segoe UI", 9f);
		auto07 = val10;
		((Control)val8).Controls.Add((Control)(object)tracking07);
		((Control)val8).Controls.Add((Control)(object)auto07);
		val4.Controls.Add((Control)(object)val8, 1, 0);
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).Margin = new Padding(3, 0, 3, 9);
		metrics07 = smoothPanel;
		((Control)metrics07).Paint += new PaintEventHandler(DrawMetrics07);
		val4.Controls.Add((Control)(object)metrics07, 0, 1);
		val4.SetColumnSpan((Control)(object)metrics07, 2);
		SmoothPanel smoothPanel2 = new SmoothPanel();
		((Control)smoothPanel2).Dock = (DockStyle)5;
		((Control)smoothPanel2).BackColor = Ink.Card;
		((Control)smoothPanel2).Margin = new Padding(3, 0, 7, 0);
		bio07 = smoothPanel2;
		((Control)bio07).Paint += new PaintEventHandler(DrawBio07);
		val4.Controls.Add((Control)(object)bio07, 0, 2);
		TableLayoutPanel val11 = new TableLayoutPanel();
		((Control)val11).Dock = (DockStyle)5;
		val11.RowCount = 4;
		val11.ColumnCount = 1;
		((Control)val11).Margin = new Padding(3, 0, 3, 0);
		((Control)val11).BackColor = Ink.Card;
		TableLayoutPanel results = val11;
		results.RowStyles.Add(new RowStyle((SizeType)1, 35f));
		results.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		RowStyle chartHeight = new RowStyle((SizeType)1, 108f);
		results.RowStyles.Add(chartHeight);
		results.RowStyles.Add(new RowStyle((SizeType)1, 50f));
		((Control)results).Resize += delegate
		{
			float num6 = ((((Control)results).Height >= 405) ? 174 : ((((Control)results).Height >= 340) ? 119 : ((((Control)results).Height >= 240) ? 80 : 0)));
			if (chartHeight.Height != num6)
			{
				chartHeight.Height = num6;
			}
		};
		TableLayoutControlCollection controls = results.Controls;
		Label val12 = new Label();
		((Control)val12).Text = "FIGHT HISTORY      /      Right-click a win to edit";
		((Control)val12).Font = new Font("Segoe UI", 9f, (FontStyle)1);
		((Control)val12).Padding = new Padding(10, 0, 0, 0);
		((Control)val12).Dock = (DockStyle)5;
		val12.TextAlign = (ContentAlignment)16;
		((Control)val12).ForeColor = Ink.Light;
		controls.Add((Control)(object)(historyTitle100 = val12), 0, 0);
		history07.CellMouseClick += (DataGridViewCellMouseEventHandler)delegate(object sender, DataGridViewCellMouseEventArgs e)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected O, but got Unknown
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Expected O, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Expected O, but got Unknown
			if ((int)((MouseEventArgs)e).Button == 2097152 && e.RowIndex >= 0 && season07 != null && ruleFile != null)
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
						((ToolStripItem)val19).Click += delegate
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
								((Control)status).Text = "Win method updated in the editor only. Game save unchanged.";
							});
						};
						((ToolStrip)menu).Items.Add((ToolStripItem)(object)val19);
					}
					((ToolStripDropDown)menu).Closed += (ToolStripDropDownClosedEventHandler)delegate
					{
						((Control)this).BeginInvoke((Delegate)(Action)delegate
						{
							((Component)(object)menu).Dispose();
						});
					};
					((ToolStripDropDown)menu).Show(Cursor.Position);
				}
			}
		};
		history07.ReadOnly = true;
		history07.RowTemplate.Height = 42;
		history07.ColumnHeadersHeight = 29;
		((Control)history07).Font = new Font("Segoe UI", 10f);
		((Control)history07).Margin = Padding.Empty;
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
		((Control)val13).Dock = (DockStyle)5;
		((Control)val13).Margin = Padding.Empty;
		Panel val14 = val13;
		((Control)val14).Controls.Add((Control)(object)history07);
		SmoothPanel smoothPanel3 = new SmoothPanel();
		((Control)smoothPanel3).Dock = (DockStyle)5;
		((Control)smoothPanel3).BackColor = Ink.Page;
		debut100 = smoothPanel3;
		((Control)val14).Controls.Add((Control)(object)debut100);
		((Control)debut100).BringToFront();
		((Control)debut100).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected O, but got Unknown
			Graphics graphics = e.Graphics;
			int width = ((Control)debut100).Width;
			int height = ((Control)debut100).Height;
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
				TextRenderer.DrawText((IDeviceContext)(object)graphics, storyText, val18, new Rectangle(19, num2, width - 36, height - num2 - 4), Ink.Dim, (TextFormatFlags)268470288);
			}
			finally
			{
				((IDisposable)val18)?.Dispose();
			}
		};
		results.Controls.Add((Control)(object)val14, 0, 1);
		Label val15 = new Label();
		((Control)val15).Dock = (DockStyle)5;
		((Control)val15).ForeColor = Ink.Gold;
		((Control)val15).BackColor = Ink.Black;
		((Control)val15).Padding = new Padding(10, 0, 8, 0);
		val15.TextAlign = (ContentAlignment)16;
		((Control)val15).Font = new Font("Segoe UI", 9f);
		((Control)val15).Margin = Padding.Empty;
		note07 = val15;
		results.Controls.Add((Control)(object)note07, 0, 3);
		SmoothPanel smoothPanel4 = new SmoothPanel();
		((Control)smoothPanel4).Dock = (DockStyle)5;
		((Control)smoothPanel4).Margin = Padding.Empty;
		((Control)smoothPanel4).BackColor = Ink.Card;
		breakdown07 = smoothPanel4;
		((Control)breakdown07).Paint += new PaintEventHandler(DrawWins07);
		results.Controls.Add((Control)(object)breakdown07, 0, 2);
		val4.Controls.Add((Control)(object)results, 1, 2);
		story07 = Btn("Edit backstory", delegate
		{
			Guard(EditStory07);
		});
		review07 = Btn("Review realism", delegate
		{
			tabs.SelectedIndex = 8;
		});
		Button obj = story07;
		Padding margin = (((Control)review07).Margin = new Padding(3, 9, 4, 6));
		((Control)obj).Margin = margin;
		((Control)review07).BackColor = Ink.Red;
		val4.Controls.Add(Pair10(view10 = Btn("Fight card", delegate
		{
			ShowCard10(!card10);
		}), story07), 0, 3);
		val4.Controls.Add(Pair10(press10 = Btn("Press room", delegate
		{
			Guard(Press10);
		}), review07), 1, 3);
		((Form)this).Shown += delegate
		{
			Animate10();
		};
		history07.CellClick += (DataGridViewCellEventHandler)delegate(object o, DataGridViewCellEventArgs e)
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
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			if (guest10 != null)
			{
				((Image)guest10).Dispose();
			}
			((Component)(object)motion10).Dispose();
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
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)timer).Dispose();
			if (face07 != null)
			{
				((Image)face07).Dispose();
			}
		};
	}

	private void Track07(string text, bool ok)
	{
		((Control)tracking07).Text = text;
		((Control)tracking07).ForeColor = (ok ? Mint07 : Ink.Gold);
	}

	private void Tick07()
	{
		if (!((Control)this).Enabled || loading || !((Control)this).Visible || ((Control)this).IsDisposed)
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
		bool flag = dirty || ((Control)save65).Enabled || stats.IsCurrentCellInEditMode || tech.IsCurrentCellInEditMode || background.IsCurrentCellInEditMode;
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
				((Control)status).Text = (flag2 ? "Fight history changed. Review the latest result in Dashboard. No edits applied." : "Career save refreshed. No edits applied.");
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
		((Control)banner).Invalidate();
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
			((Image)face07).Dispose();
		}
		face07 = ((fighter == null) ? null : Portrait.For(fighter, large: true));
		dan07 = fighter != null && fighter.Name.Equals("Dan Leblanc", StringComparison.OrdinalIgnoreCase);
		limit07 = CareerLength.Count(paramSource);
		age07 = (int)startAge.Value;
		storyText = Default07();
		((Control)note07).Text = ((fighter != null && fighter.Pending) ? "Finish career setup in-game, save, then choose Reload saves." : "Select a career to track saved fights.");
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
				((Control)banner).Invalidate();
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
				((Control)note07).Text = ((!switches[0].Checked) ? "Realism off    /    No automatic changes to your fighter." : ((season.changed ? "REVIEW    /    " : "REALISM    /    ") + season.effects.Trim().Replace("\n", "    •    ")));
			}
			catch (InvalidDataException ex5)
			{
				((Control)note07).Text = ex5.Message;
			}
		}
		if (booking != null && season07 != null && !switches[0].Checked)
		{
			((Control)note07).Text = "Up next    /    " + booking.name + "      •      Realism off";
		}
		((Control)story07).Enabled = storyFile != null;
		((Control)review07).Enabled = fighter != null && fighter.Career;
		((Control)review07).Text = ((season07 != null && season07.changed) ? "Review pending effects" : "Review realism");
		Track07((season07 == null) ? "No career data" : (auto07.Checked ? "●   Watching save" : "Tracking off"), season07 != null && auto07.Checked);
		((Control)metrics07).Invalidate();
		((Control)bio07).Invalidate();
		((Control)breakdown07).Invalidate();
		RefreshSocial();
		row10 = ((booking != null) ? (-1) : 0);
		((Control)view10).Enabled = booking != null || history07.Rows.Count > 0;
		((Control)press10).Enabled = season07 != null;
		bool flag = fighter != null && season07 != null && season07.n == 0;
		((Control)history07).Visible = !flag;
		((Control)debut100).Visible = flag;
		((Control)historyTitle100).Text = ((fighter != null && season07 != null && season07.n == 0) ? "BEFORE THE DEBUT     /     FIGHTER PROFILE" : "FIGHT HISTORY      /      Right-click a win to edit");
		((Control)debut100).Invalidate();
		ShowCard10(((Control)view10).Enabled);
	}

	private void DrawWins07(object sender, PaintEventArgs e)
	{
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected O, but got Unknown
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected O, but got Unknown
		int width = ((Control)breakdown07).Width;
		int height = ((Control)breakdown07).Height;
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
			Ink.Type(graphics, "CAMP REPORT     /     STRONGEST ATTRIBUTES", "Segoe UI", 11f, Ink.Gold, new Rectangle(18, 4, width - 28, 23), (FontStyle)1, (TextFormatFlags)0);
			int num3 = Math.Min(4, (height - 26) / 26);
			int num4 = 0;
			{
				foreach (int item in (from v in Enumerable.Range(0, 22)
					orderby season07.ratings[v] descending
					select v).Take(num3))
				{
					int num5 = 26 + num4++ * ((height - 26) / num3);
					int num6 = season07.ratings[item];
					Ink.Type(graphics, Labels[item], "Segoe UI", 13f, Ink.Light, new Rectangle(18, num5, width / 2 - 14, 24), (FontStyle)1, (TextFormatFlags)0);
					Ink.Fill(graphics, Ink.Line, width / 2, num5 + 10, width / 2 - 66, 5);
					Ink.Fill(graphics, Mint07, width / 2, num5 + 10, (int)((float)(width / 2 - 66) * Math.Min(1f, (float)num6 / 100f) * phase10), 5);
					Ink.Type(graphics, num6.ToString(), "Segoe UI", 14f, Ink.Light, new Rectangle(width - 50, num5, 48, 24), (FontStyle)1, (TextFormatFlags)0);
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
		Pen val = new Pen(Ink.Line, (float)num11);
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
				float num13 = 360f * (float)array[j] / (float)Math.Max(1, season07.w);
				Pen val2 = new Pen(array3[j], (float)num11);
				try
				{
					graphics.DrawArc(val2, (float)num9, (float)num10, (float)num8, (float)num8, num12, ((num13 == 360f) ? 360f : (num13 - 2f)) * phase10);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				num12 += num13;
			}
		}
		int num14 = ((season07.w != 0) ? ((int)Math.Round(100.0 * (double)(array[0] + array[1]) / (double)season07.w)) : 0);
		Ink.Type(graphics, (season07.w == 0) ? "—" : (num14 + "%"), "Impact", (num8 >= 80) ? 23 : 15, Ink.Light, new Rectangle(num9, num10 - ((num8 >= 80) ? 8 : 0), num8, num8), (FontStyle)0, (TextFormatFlags)1);
		if (num8 >= 80)
		{
			Ink.Type(graphics, "FINISH", "Segoe UI", 10f, Ink.Dim, new Rectangle(num9, height / 2 + 8, num8, 20), (FontStyle)1, (TextFormatFlags)1);
		}
		int num15 = num8 + 50;
		int num16 = (width - num15 - 8) / num7;
		Ink.Type(graphics, "WINS BY METHOD", "Segoe UI", 11f, Ink.Dim, new Rectangle(num15, height / 2 - ((height > 95) ? 48 : 36), width - num15, 18), (FontStyle)1, (TextFormatFlags)0);
		for (int k = 0; k < num7; k++)
		{
			int x = num15 + k * num16;
			Ink.Type(graphics, array[k].ToString(), "Impact", (height > 95) ? 28 : 20, array3[k], new Rectangle(x, height / 2 - 14, num16, 31), (FontStyle)0, (TextFormatFlags)0);
			Ink.Type(graphics, (num16 < 95 && k == 0) ? "KO / TKO" : array2[k], "Segoe UI", (num16 < 92) ? 11 : 13, Ink.Light, new Rectangle(x, height / 2 + 15, num16, 20), (FontStyle)0, (TextFormatFlags)0);
		}
	}

	private void DrawMetrics07(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = ((Control)metrics07).Width;
		int height = ((Control)metrics07).Height;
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
				Ink.Type(graphics, array3[i], "Segoe MDL2 Assets", 27f, Color.FromArgb(73, 81, 99), new Rectangle(num + num2 - 46, 31, 42, 38), (FontStyle)0, (TextFormatFlags)0);
			}
			Ink.Fill(graphics, i switch
			{
				1 => Mint07, 
				0 => Studio.Hot, 
				_ => Ink.Line, 
			}, num, 0, 34, 3);
			Ink.Type(graphics, array[i], "Segoe UI", 11f, Ink.Dim, new Rectangle(num + 12, 7, num2 - 17, 21), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, array2[i], "Segoe UI", 30f, (i == 1) ? Mint07 : ((i == 2 && season != null && season.ko > 0) ? Ink.Gold : Ink.Light), new Rectangle(num + 12, 26, num2 - 41, 49), (FontStyle)1, (TextFormatFlags)0);
			if (i == 4 && season != null && limit07 > 0)
			{
				Ink.Fill(graphics, Ink.Line, num, height - 4, num2, 4);
				Ink.Fill(graphics, Ink.Red, num, height - 4, (int)(phase10 * (float)Math.Min(num2, num2 * (season.year + 1) * 4 / limit07)), 4);
			}
		}
	}

	private void DrawBio07(object sender, PaintEventArgs e)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		Graphics graphics = e.Graphics;
		int width = ((Control)bio07).Width;
		int height = ((Control)bio07).Height;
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
			int num3 = ((((Image)face07).Width == 128) ? Math.Min(num, width / 2) : Math.Min((int)((double)num * 1.65), width * 11 / 10));
			graphics.InterpolationMode = (InterpolationMode)7;
			graphics.DrawImage((Image)(object)face07, new Rectangle(width * 73 / 100 - num3 / 2, 2, num3, num3));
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
		Ink.Type(graphics, dan07 ? "MIDDLEWEIGHT" : ((fighter == null) ? "NO FIGHTER" : (fighter.Career ? "CAREER" : "CREATED FIGHTER")), "Segoe UI", 12f, Ink.Gold, new Rectangle(x, num4 + 13, width / 2, 20), (FontStyle)1, (TextFormatFlags)0);
		Ink.Type(graphics, dan07 ? "Sydney, Australia" : ((fighter != null && fighter.Record != null) ? "Roster career" : "Undisputed 3"), "Segoe UI", 13f, Ink.Light, new Rectangle(x, num4 + 33, width / 2, 21), (FontStyle)0, (TextFormatFlags)0);
		if (booking != null && num > 211)
		{
			Ink.Fill(graphics, Ink.Black, 0, num - 39, width, 39);
			Ink.Type(graphics, "UP NEXT", "Segoe UI", 11f, Studio.Hot, new Rectangle(x, num - 38, 74, 36), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, booking.name, "Segoe UI", 15f, Ink.Light, new Rectangle(94, num - 38, width - 106, 36), (FontStyle)1, (TextFormatFlags)0);
		}
		graphics.Restore(val);
		Ink.Fill(graphics, Studio.Hot, 15, num + 17, 15, 2);
		Ink.Type(graphics, (fighter != null && fighter.Record != null && storyText == Default07()) ? "FIGHTER BIO" : "BACKSTORY", "Segoe UI", 12f, Ink.Light, new Rectangle(38, num + 8, width - 50, 20), (FontStyle)1, (TextFormatFlags)0);
		Font val3 = new Font("Segoe UI", (width > 395) ? 10.5f : 9.5f);
		try
		{
			TextRenderer.DrawText((IDeviceContext)(object)graphics, storyText, val3, new Rectangle(15, num + 33, width - 30, Math.Max(1, height - num - 38)), Ink.Light, (TextFormatFlags)268470288);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	private void EditStory07()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Invalid comparison between Unknown and I4
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		ShowCard10(show: false);
		Form val = new Form();
		((Control)val).Text = fighter.Name + "  /  Backstory";
		val.Size = new Size(560, 350);
		val.StartPosition = (FormStartPosition)4;
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		val.FormBorderStyle = (FormBorderStyle)3;
		Form dlg = val;
		try
		{
			TextBox val2 = new TextBox();
			((TextBoxBase)val2).Multiline = true;
			val2.ScrollBars = (ScrollBars)2;
			((Control)val2).BackColor = Ink.Card;
			((Control)val2).ForeColor = Ink.Light;
			((TextBoxBase)val2).MaxLength = 1200;
			((Control)val2).Text = storyText;
			((TextBoxBase)val2).BorderStyle = (BorderStyle)1;
			TextBox field = val2;
			((Control)field).SetBounds(18, 48, 502, 190);
			Label val3 = new Label();
			((Control)val3).Text = "Personal story stored separately from the game save.";
			((Control)val3).AutoSize = true;
			((Control)val3).Location = new Point(18, 16);
			((Control)val3).ForeColor = Ink.Dim;
			Label hint = val3;
			Button ok = Btn("Save story", delegate
			{
				dlg.DialogResult = (DialogResult)1;
			});
			((Control)ok).Dock = (DockStyle)0;
			((Control)ok).BackColor = Ink.Red;
			((Control)ok).SetBounds(380, 254, 140, 36);
			Button reset = Btn("Use original", delegate
			{
				((Control)field).Text = Default07();
			});
			((Control)reset).Dock = (DockStyle)0;
			((Control)reset).SetBounds(18, 254, 140, 36);
			((Control)dlg).Controls.AddRange((Control[])(object)new Control[4]
			{
				(Control)hint,
				(Control)field,
				(Control)ok,
				(Control)reset
			});
			if (fighter.Record != null)
			{
				string athlete = fighter.Name;
				Button online = Btn("Look up bio", null);
				((Control)online).Dock = (DockStyle)0;
				((Control)online).SetBounds(168, 254, 128, 36);
				LinkLabel val4 = new LinkLabel();
				((Control)val4).Text = "Source";
				val4.LinkColor = Ink.Gold;
				((Control)val4).AutoSize = true;
				((Control)val4).Left = 447;
				((Control)val4).Top = 16;
				LinkLabel val5 = val4;
				val5.LinkClicked += (LinkLabelLinkClickedEventHandler)delegate
				{
					Guard(delegate
					{
						Process.Start(Bio100.Source(athlete));
					});
				};
				((Control)online).Click += async delegate
				{
					if ((int)MessageBox.Show((IWin32Window)(object)dlg, "Look up " + athlete + " on English Wikipedia? Only the name is sent. Check the result before saving.", "Biography lookup", (MessageBoxButtons)4) != 6)
					{
						return;
					}
					Button obj = online;
					Button obj2 = ok;
					Button obj3 = reset;
					bool flag2 = (((Control)field).Enabled = false);
					bool flag4 = (((Control)obj3).Enabled = flag2);
					bool enabled = (((Control)obj2).Enabled = flag4);
					((Control)obj).Enabled = enabled;
					((Control)online).Text = "Searching…";
					try
					{
						int num = default(int);
						_ = num;
						_ = 0;
						try
						{
							string bio = await Task.Run(() => Bio100.Read(athlete));
							if (!((Control)dlg).IsDisposed)
							{
								((Control)field).Text = bio;
								((Control)hint).Text = "Check identity and attribution before saving.";
							}
						}
						catch (Exception ex)
						{
							if (!((Control)dlg).IsDisposed)
							{
								MessageBox.Show((IWin32Window)(object)dlg, ex.Message, "Biography unavailable");
							}
						}
					}
					finally
					{
						if (!((Control)dlg).IsDisposed)
						{
							Button obj4 = online;
							Button obj5 = ok;
							Button obj6 = reset;
							bool flag7 = (((Control)field).Enabled = true);
							bool flag9 = (((Control)obj6).Enabled = flag7);
							bool enabled2 = (((Control)obj5).Enabled = flag9);
							((Control)obj4).Enabled = enabled2;
							((Control)online).Text = "Look up bio";
						}
					}
				};
				((Control)dlg).Controls.AddRange((Control[])(object)new Control[2]
				{
					(Control)online,
					(Control)val5
				});
			}
			if ((int)dlg.ShowDialog((IWin32Window)(object)this) == 1)
			{
				string text = ((Control)field).Text.Trim();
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
				((Control)debut100).Invalidate();
				((Control)bio07).Invalidate();
				((Control)status).Text = "Backstory saved for " + fighter.Name + ".";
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		TableLayoutPanel val = new TableLayoutPanel();
		((Control)val).Dock = (DockStyle)5;
		val.ColumnCount = 2;
		val.RowCount = 1;
		((Control)val).Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		Padding margin = (((Control)b).Margin = new Padding(3, 8, 5, 5));
		((Control)a).Margin = margin;
		val2.Controls.Add((Control)(object)a, 0, 0);
		val2.Controls.Add((Control)(object)b, 1, 0);
		return (Control)(object)val2;
	}

	private void Animate10()
	{
		if (card10 && ((Control)this).Visible && tabs.SelectedIndex == 9 && SystemInformation.IsMenuAnimationEnabled && !Environment.GetCommandLineArgs().Contains("--preview"))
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
		double num = Math.Min(1.0, (double)(Stopwatch.GetTimestamp() - start10) / ((double)Stopwatch.Frequency * 0.38));
		phase10 = (float)(1.0 - Math.Pow(1.0 - num, 3.0));
		if (num >= 1.0 || tabs.SelectedIndex != 9)
		{
			motion10.Stop();
			phase10 = 1f;
		}
		((Control)bio07).Invalidate();
		((Control)breakdown07).Invalidate();
		((Control)metrics07).Invalidate();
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
		card10 = show && ((Control)view10).Enabled;
		((Control)view10).Text = (card10 ? "Fighter profile" : "Fight card");
		if (guest10 != null)
		{
			((Image)guest10).Dispose();
			guest10 = null;
		}
		if (!card10)
		{
			motion10.Stop();
			phase10 = 1f;
			((Control)metrics07).Invalidate();
			((Control)breakdown07).Invalidate();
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
		((Control)bio07).Invalidate();
	}

	private void Poster10(Graphics g, int w, int h)
	{
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Expected O, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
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
		int num4 = (int)((double)((1f - phase10) * (float)w) * 0.05);
		Ink.Slant(g, Color.FromArgb(135, Ink.Black), num3 + 24, 12, num2, 55);
		for (int i = 0; i < 2; i++)
		{
			Bitmap val = ((i == 0) ? face07 : guest10);
			int num5 = i * num3;
			GraphicsState val2 = g.Save();
			g.SetClip(new Rectangle(num5, 32, num3, num2 - 32));
			int num6 = ((val == null || ((Image)val).Width == 128) ? Math.Min(num3 + 14, num2 - 32) : Math.Min(num3 * 3 / 2, num2 + 18));
			int y = ((val != null && ((Image)val).Width == 128) ? (num2 - num6) : Math.Max(31, num2 - num6));
			if (val != null)
			{
				g.InterpolationMode = (InterpolationMode)7;
				Ink.Photo(g, (Image)(object)val, num5 + (num3 - num6) / 2 + ((i == 0) ? (-num4) : num4), y, num6, 0.91f);
			}
			else
			{
				Studio.Display(g, ((i == 0) ? fighter.Name : (opponent10 + "?")).Substring(0, 1).ToUpperInvariant(), new Rectangle(num5 + num3 / 3, num2 / 3, num3 / 2, 55), Ink.Dim);
			}
			g.Restore(val2);
		}
		Studio.Fade(g, new Rectangle(0, num2 / 2, w, num2 - num2 / 2), Color.Transparent, Ink.Black, 90f);
		Ink.Fill(g, Ink.Black, 0, 0, w, 33);
		Ink.Fill(g, Studio.Hot, 0, 0, (int)((float)w * phase10), 3);
		Ink.Type(g, flag ? "UP NEXT     /     CONFIRMED MATCHUP" : ("FIGHT NIGHT     /     BOUT " + (history07.Rows.Count - row10).ToString("00")), "Segoe UI", 11f, Ink.Light, new Rectangle(13, 4, w - 22, 28), (FontStyle)1, (TextFormatFlags)0);
		Studio.Display(g, "VS", new Rectangle(num3 - 17, num2 - 43, 38, 29), Ink.Gold);
		Ink.Fill(g, Ink.Black, 0, num2, w, num);
		TextFormatFlags align = (TextFormatFlags)32769;
		for (int j = 0; j < 2; j++)
		{
			Ink.Type(g, ((j == 0) ? fighter.Name : opponent10).ToUpperInvariant(), "Impact", (w < 400) ? 16 : 19, Color.White, new Rectangle(j * num3 + 3, num2, num3 - 6, 29), (FontStyle)0, align);
		}
		Ink.Fill(g, Ink.Line, 15, num2 + 32, w - 30, 1);
		string text = (flag ? "MATCH BOOKED" : (Cell10(0) + "    /    " + Cell10(2) + "    /    R" + Cell10(3) + "    " + Cell10(4)));
		Ink.Type(g, text, "Segoe UI", 14f, (Cell10(0) == "LOSS") ? Studio.Hot : Ink.Gold, new Rectangle(6, num2 + 35, w - 12, 28), (FontStyle)1, align);
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		foreach (DataGridViewRow item in (IEnumerable)history07.Rows)
		{
			DataGridViewRow val3 = item;
			if (((DataGridViewBand)val3).Index >= row10 && !(Convert.ToString(val3.Cells[1].Value) != opponent10))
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
		Ink.Type(g, text4, "Segoe UI", 12f, Ink.Dim, new Rectangle(4, h - 25, w - 8, 21), (FontStyle)0, align);
	}

	private void Press10()
	{
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected O, but got Unknown
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Invalid comparison between Unknown and I4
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
		((Control)val).Text = "Press room   /   Simulated interview";
		val.Icon = ((Form)this).Icon;
		val.StartPosition = (FormStartPosition)4;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.ClientSize = new Size(614, 318);
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		Form dlg = val;
		try
		{
			Control.ControlCollection controls = ((Control)dlg).Controls;
			Label val2 = new Label();
			((Control)val2).Text = "PRESS ROOM     /     " + fighter.Name.ToUpperInvariant();
			((Control)val2).Left = 20;
			((Control)val2).Top = 16;
			((Control)val2).Width = 580;
			((Control)val2).ForeColor = Ink.Gold;
			controls.Add((Control)(object)val2);
			Control.ControlCollection controls2 = ((Control)dlg).Controls;
			Label val3 = new Label();
			((Control)val3).Text = text3;
			((Control)val3).Left = 20;
			((Control)val3).Top = 44;
			((Control)val3).Width = 576;
			((Control)val3).Height = 53;
			((Control)val3).Font = new Font("Segoe UI", 13f, (FontStyle)1);
			controls2.Add((Control)(object)val3);
			for (int i = 0; i < 3; i++)
			{
				string line = array[i];
				Button val4 = Btn(line, delegate
				{
					((Control)dlg).Tag = line;
					dlg.DialogResult = (DialogResult)1;
				});
				((Control)val4).Dock = (DockStyle)0;
				((Control)val4).SetBounds(18, 102 + i * 54, 578, 45);
				((Control)dlg).Controls.Add((Control)(object)val4);
			}
			Control.ControlCollection controls3 = ((Control)dlg).Controls;
			Label val5 = new Label();
			((Control)val5).Text = "Choose a draft to edit in Social feed. Nothing is posted automatically.";
			((Control)val5).Left = 20;
			((Control)val5).Top = 274;
			((Control)val5).Width = 580;
			((Control)val5).Height = 40;
			((Control)val5).ForeColor = Ink.Dim;
			controls3.Add((Control)(object)val5);
			if ((int)dlg.ShowDialog((IWin32Window)(object)this) == 1)
			{
				tabs.SelectedIndex = 10;
				Draft08((string)((Control)dlg).Tag);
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

	private void BuildSocial()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected O, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Expected O, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Expected O, but got Unknown
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Expected O, but got Unknown
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Expected O, but got Unknown
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected O, but got Unknown
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Expected O, but got Unknown
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Expected O, but got Unknown
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Expected O, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Expected O, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected O, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			if (opponentPhoto != null)
			{
				((Image)opponentPhoto).Dispose();
			}
		};
		TabPage val = new TabPage("Social feed");
		((Control)val).BackColor = Ink.Page;
		((Control)val).Padding = new Padding(19, 0, 19, 7);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		((Control)val3).Dock = (DockStyle)5;
		val3.ColumnCount = 2;
		val3.RowCount = 2;
		TableLayoutPanel val4 = val3;
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 63f));
		val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 37f));
		val4.RowStyles.Add(new RowStyle((SizeType)1, 48f));
		val4.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		((Control)val2).Controls.Add((Control)(object)val4);
		Panel val5 = new Panel();
		((Control)val5).Dock = (DockStyle)5;
		Panel val6 = val5;
		val4.Controls.Add((Control)(object)val6, 0, 0);
		val4.SetColumnSpan((Control)(object)val6, 2);
		Control.ControlCollection controls = ((Control)val6).Controls;
		Label val7 = new Label();
		((Control)val7).Text = "SOCIAL FEED";
		((Control)val7).ForeColor = Ink.Light;
		((Control)val7).Font = new Font("Impact", 17f);
		((Control)val7).Dock = (DockStyle)3;
		((Control)val7).Width = 180;
		val7.TextAlign = (ContentAlignment)16;
		controls.Add((Control)(object)val7);
		Control.ControlCollection controls2 = ((Control)val6).Controls;
		Label val8 = new Label();
		((Control)val8).Text = "●   SIMULATED FEED";
		((Control)val8).ForeColor = Mint07;
		((Control)val8).Font = new Font("Segoe UI", 9f, (FontStyle)1);
		((Control)val8).Dock = (DockStyle)4;
		((Control)val8).Width = 285;
		val8.TextAlign = (ContentAlignment)64;
		controls2.Add((Control)(object)val8);
		ConversationTools(val6);
		signing = Btn("UFC signing", delegate
		{
			Guard(Signing);
		});
		((Control)signing).Dock = (DockStyle)0;
		((Control)signing).SetBounds(375, 5, 150, 32);
		((Control)signing).BackColor = Ink.Red;
		((Control)val6).Controls.Add((Control)(object)signing);
		((Control)signing).BringToFront();
		FlowLayoutPanel val9 = new FlowLayoutPanel();
		((Control)val9).Dock = (DockStyle)5;
		val9.FlowDirection = (FlowDirection)1;
		val9.WrapContents = false;
		((ScrollableControl)val9).AutoScroll = true;
		((Control)val9).Margin = new Padding(3, 0, 6, 0);
		((Control)val9).BackColor = Ink.Page;
		feed08 = val9;
		val4.Controls.Add((Control)(object)feed08, 0, 1);
		((Control)feed08).SizeChanged += delegate
		{
			ResizeCards08();
		};
		((ScrollableControl)feed08).Scroll += (ScrollEventHandler)delegate
		{
			((Control)feed08).Invalidate();
		};
		((Control)feed08).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected O, but got Unknown
			foreach (Control item in (ArrangedElementCollection)((Control)feed08).Controls)
			{
				Control val22 = item;
				if (val22.Tag is Buzz { replyingTo: not null } buzz && val22.Bottom >= 0 && val22.Top <= ((Control)feed08).Height)
				{
					Pen val23 = new Pen(buzz.rival ? Ink.Gold : Mint07, 2f);
					try
					{
						e.Graphics.DrawLines(val23, new Point[3]
						{
							new Point(val22.Left - 20, val22.Top - 2),
							new Point(val22.Left - 20, val22.Top + 28),
							new Point(val22.Left - 2, val22.Top + 28)
						});
					}
					finally
					{
						((IDisposable)val23)?.Dispose();
					}
				}
			}
		};
		TableLayoutPanel val10 = new TableLayoutPanel();
		((Control)val10).Dock = (DockStyle)5;
		((Control)val10).Margin = new Padding(6, 0, 3, 0);
		val10.ColumnCount = 1;
		val10.RowCount = 3;
		TableLayoutPanel val11 = val10;
		val11.RowStyles.Add(new RowStyle((SizeType)1, 109f));
		val11.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val11.RowStyles.Add(new RowStyle((SizeType)1, 91f));
		val4.Controls.Add((Control)(object)val11, 1, 1);
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Dock = (DockStyle)5;
		((Control)smoothPanel).Margin = new Padding(0, 0, 0, 9);
		((Control)smoothPanel).BackColor = Ink.Card;
		profileCard08 = smoothPanel;
		((Control)profileCard08).Paint += (PaintEventHandler)delegate(object o, PaintEventArgs e)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			int width = ((Control)profileCard08).Width;
			Graphics graphics = e.Graphics;
			LinearGradientBrush val21 = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, width), 100), Color.FromArgb(55, 30, 41), Ink.Card, 0f);
			try
			{
				graphics.FillRectangle((Brush)(object)val21, 0, 0, width, 100);
			}
			finally
			{
				((IDisposable)val21)?.Dispose();
			}
			Studio.Backdrop(graphics, new Rectangle(0, 0, width, 100));
			Studio.Fade(graphics, new Rectangle(0, 0, width, 100), Ink.Black, Color.FromArgb(140, Ink.Black), 0f);
			Ink.Fill(graphics, Ink.Red, 0, 0, 4, 100);
			Ink.Type(graphics, "FOLLOWERS", "Segoe UI", 11f, Ink.Dim, new Rectangle(16, 7, width - 25, 19), (FontStyle)1, (TextFormatFlags)0);
			Ink.Type(graphics, followers08.ToString("N0"), "Arial Narrow", 34f, Color.White, new Rectangle(15, 25, width - 28, 43), (FontStyle)1, (TextFormatFlags)0);
			if (booking != null)
			{
				Ink.Type(graphics, "NEXT OPPONENT", "Segoe UI", 10f, Ink.Gold, new Rectangle(width / 2, 7, width / 2 - 10, 20), (FontStyle)1, (TextFormatFlags)0);
				Ink.Type(graphics, booking.name, "Segoe UI", 14f, Color.White, new Rectangle(width / 2, 28, width / 2 - 7, 29), (FontStyle)1, (TextFormatFlags)0);
			}
			Ink.Type(graphics, ((social != null) ? social.posts.Count : 0) + " posts     /     " + ((social != null) ? social.hearts.Count : 0) + " liked", "Segoe UI", 12f, Ink.Dim, new Rectangle(16, 68, width - 25, 23), (FontStyle)0, (TextFormatFlags)0);
		};
		val11.Controls.Add((Control)(object)profileCard08, 0, 0);
		TableLayoutPanel val12 = new TableLayoutPanel();
		((Control)val12).Dock = (DockStyle)5;
		((Control)val12).Margin = Padding.Empty;
		((Control)val12).BackColor = Ink.Card;
		((Control)val12).Padding = new Padding(10, 5, 10, 7);
		val12.ColumnCount = 1;
		val12.RowCount = 4;
		TableLayoutPanel val13 = val12;
		int[] array = new int[4] { 31, 0, 24, 40 };
		foreach (int num in array)
		{
			val13.RowStyles.Add(new RowStyle((SizeType)((num != 0) ? 1 : 2), (float)((num == 0) ? 100 : num)));
		}
		Label val14 = new Label();
		((Control)val14).Dock = (DockStyle)5;
		val14.TextAlign = (ContentAlignment)16;
		((Control)val14).Font = new Font("Segoe UI", 10f, (FontStyle)1);
		((Control)val14).ForeColor = Ink.Light;
		handle08 = val14;
		val13.Controls.Add((Control)(object)handle08, 0, 0);
		TextBox val15 = new TextBox();
		((TextBoxBase)val15).Multiline = true;
		((TextBoxBase)val15).MaxLength = 280;
		((Control)val15).Dock = (DockStyle)5;
		((Control)val15).BackColor = Ink.Black;
		((Control)val15).ForeColor = Ink.Light;
		((TextBoxBase)val15).BorderStyle = (BorderStyle)1;
		val15.ScrollBars = (ScrollBars)2;
		((Control)val15).Font = new Font("Segoe UI", 10f);
		((Control)val15).AccessibleName = "Write a simulated post";
		composer = val15;
		val13.Controls.Add((Control)(object)composer, 0, 1);
		Label val16 = new Label();
		((Control)val16).Dock = (DockStyle)5;
		((Control)val16).ForeColor = Ink.Dim;
		val16.TextAlign = (ContentAlignment)64;
		((Control)val16).Font = new Font("Segoe UI", 8.5f);
		counter = val16;
		val13.Controls.Add((Control)(object)counter, 0, 2);
		post08 = Btn("Post to feed", delegate
		{
			Guard(Post08);
		});
		((Control)post08).BackColor = Ink.Red;
		((Control)post08).Margin = new Padding(3, 2, 3, 2);
		val13.Controls.Add((Control)(object)post08, 0, 3);
		val11.Controls.Add((Control)(object)val13, 0, 1);
		((Control)composer).TextChanged += delegate
		{
			Count08();
		};
		((Control)composer).KeyDown += (KeyEventHandler)delegate(object o, KeyEventArgs e)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			if (e.Control && (int)e.KeyCode == 13)
			{
				e.SuppressKeyPress = true;
				Guard(Post08);
			}
		};
		TableLayoutPanel val17 = new TableLayoutPanel();
		((Control)val17).Dock = (DockStyle)5;
		val17.ColumnCount = 3;
		val17.RowCount = 2;
		((Control)val17).Margin = Padding.Empty;
		TableLayoutPanel val18 = val17;
		for (int k = 0; k < 3; k++)
		{
			val18.ColumnStyles.Add(new ColumnStyle((SizeType)2, 33.333332f));
		}
		val18.RowStyles.Add(new RowStyle((SizeType)1, 40f));
		val18.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		Label val19 = new Label();
		((Control)val19).Dock = (DockStyle)5;
		((Control)val19).ForeColor = Ink.Gold;
		val19.TextAlign = (ContentAlignment)16;
		((Control)val19).Font = new Font("Segoe UI", 9f);
		info08 = val19;
		val18.Controls.Add((Control)(object)info08, 0, 0);
		val18.SetColumnSpan((Control)(object)info08, 3);
		for (int l = 0; l < 3; l++)
		{
			int i = l;
			Button val20 = Btn((new string[3] { "Thank fans", "Camp", "Callout" })[l], delegate
			{
				if (social != null)
				{
					Draft08((new string[3] { "Thank you to everyone who backed me. I heard you all night!", "Back in the gym. What do you want to see from camp?", "Who’s next? Give me the toughest name in the division." })[i]);
				}
			});
			((Control)val20).Margin = new Padding((i != 0) ? 3 : 0, 2, (i != 2) ? 3 : 0, 6);
			val18.Controls.Add((Control)(object)val20, l, 1);
		}
		val11.Controls.Add((Control)(object)val18, 0, 2);
		tabs.SelectedIndexChanged += delegate
		{
			if (tabs.SelectedIndex == 10)
			{
				RefreshSocial();
				ResizeCards08();
			}
		};
	}

	private void Count08()
	{
		object obj;
		if (booking != null)
		{
			Buzz buzz = new Buzz();
			buzz.mine = true;
			buzz.opponent = booking.name;
			buzz.body = ((Control)composer).Text;
			obj = Prediction.Read(buzz);
		}
		else
		{
			obj = null;
		}
		Prediction prediction = (Prediction)obj;
		((Control)counter).Text = ((prediction == null) ? "Ctrl + Enter" : ("Prediction   /   " + prediction.Label)) + "      " + ((TextBoxBase)composer).TextLength + " / 280";
		((Control)counter).ForeColor = ((prediction != null || ((TextBoxBase)composer).TextLength >= 270) ? Ink.Gold : Ink.Dim);
	}

	private void Draft08(string t, Buzz source = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (((Control)composer).Text.Trim().Length <= 0 || (int)MessageBox.Show((IWin32Window)(object)this, "Replace the current draft?", "Social feed", (MessageBoxButtons)4) == 6)
		{
			answering = source;
			((Control)composer).Text = t;
			((Control)composer).Focus();
			((TextBoxBase)composer).SelectionStart = ((TextBoxBase)composer).TextLength;
		}
	}

	private void Post08()
	{
		if (social == null)
		{
			return;
		}
		string body = ((Control)composer).Text.Trim();
		if (body == "")
		{
			((Control)info08).Text = "Write a post or pick a prompt below.";
			((Control)composer).Focus();
			return;
		}
		Buzz post = Buzz.NewPost(body, anchor08, followers08, social.posts.Any((Buzz x) => string.Equals(x.body, body, StringComparison.OrdinalIgnoreCase)));
		Capture09(post, answering);
		social.posts.Add(post);
		try
		{
			social.Save();
		}
		catch
		{
			social.posts.Remove(post);
			throw;
		}
		answering = null;
		((TextBoxBase)composer).Clear();
		RefreshSocial();
		int num = timeline.FirstOrDefault((Buzz x) => x.id == post.id)?.count ?? 0;
		((Control)info08).Text = ((post.gain >= 0) ? "+" : "") + post.gain + " followers    /    " + num + ((num == 1) ? " reply" : " replies");
		((Control)status).Text = "Posted to the simulated feed.";
		Enhance(post.id);
	}

	private void Capture09(Buzz post, Buzz source)
	{
		if (source != null && post.body.StartsWith(source.user + " ", StringComparison.OrdinalIgnoreCase))
		{
			post.parent = source.body;
			if (source.rival)
			{
				post.target = source.user;
			}
		}
		if (booking != null)
		{
			post.opponent = booking.name;
			if (post.body.StartsWith(booking.handle + " ", StringComparison.OrdinalIgnoreCase))
			{
				post.target = booking.handle;
			}
		}
	}

	private string SigningFile()
	{
		return Path.ChangeExtension(storyFile, "ufc-signing.txt");
	}

	private void Signing()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if (storyFile == null || season07 == null || social == null)
		{
			return;
		}
		string text = SigningFile();
		bool flag = File.Exists(text);
		if ((int)MessageBox.Show((IWin32Window)(object)this, (flag ? "Remove the simulated signing and its follow-up posts for " : "Record a UFC signing now for ") + fighter.Name + "? This only affects the fictional feed.", "UFC signing", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		if (flag)
		{
			File.Move(text, text + "." + DateTime.UtcNow.Ticks + ".bak");
		}
		else
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			using FileStream stream = new FileStream(text, FileMode.CreateNew, FileAccess.Write);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.WriteLine(anchor08);
			streamWriter.WriteLine(social.posts.Count);
		}
		RefreshSocial();
		((Control)status).Text = (flag ? "Signing removed from the simulated feed." : "Dana White announced your signing in the simulated feed.");
	}

	internal static Buzz DanaPost(string player, BoutFact f, int since)
	{
		string text = null;
		string text2 = "DANA WHITE";
		if (since == 0)
		{
			text2 = "UFC SIGNING";
			text = player + " just signed with the UFC. " + ((f != null && f.outcome == 1) ? ("I watched the " + f.Last + " fight twice. The second time I had the matchmakers in the room. ") : "") + "Welcome to the show. Who wants the first fight?";
		}
		else if (f != null && since == 1)
		{
			text = player + " " + ((f.outcome == 2) ? "I know you wanted that one back as soon as it was over. Call me Monday. Let’s talk about what comes next." : ((f.outcome == 3) ? ("A draw against " + f.Last + "? I’m curious how many people want to see those two run it back.") : ((f.how == "KO" || f.how == "TKO" || f.how == "Submission") ? ("You got the " + f.how + " against " + f.Last + " in round " + f.round + ". My phone’s been going off ever since.") : ("You got past " + f.Last + ". Now I want to see you against somebody who can push that pace."))));
		}
		else if (f != null && f.streak == 3 && since < 0)
		{
			text2 = "ON THE RADAR";
			text = "Three straight for " + player + ". I had the " + f.Last + " fight on in the office and half the room stopped working. Who else has been watching this kid?";
		}
		else if (f != null && since > 1 && f.streak == 5)
		{
			text = player + " five in a row. I’ve heard enough about who you want next. Give me a date.";
		}
		if (text != null)
		{
			Buzz buzz = new Buzz();
			buzz.id = "dana-" + ((f == null) ? "start" : f.key) + "-" + text2;
			buzz.user = "@DanaWhite";
			buzz.tag = text2;
			buzz.body = text;
			buzz.likes = 750 + Buzz.Seed(text) % 4200;
			return buzz;
		}
		return null;
	}

	private void RefreshSocial()
	{
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ea: Expected O, but got Unknown
		if (feed08 == null)
		{
			return;
		}
		int num = ((booking == null) ? (-1) : booking.id);
		if (num != photoId)
		{
			photoId = num;
			if (opponentPhoto != null)
			{
				((Image)opponentPhoto).Dispose();
			}
			opponentPhoto = ((photoId < 0) ? null : Art.Read(root, photoId));
		}
		string text = ((storyFile == null) ? "" : Path.ChangeExtension(storyFile, "feed.txt"));
		if (current08 != text)
		{
			answering = null;
			if (current08 != "")
			{
				drafts[current08] = ((Control)composer).Text;
			}
			current08 = text;
			((Control)composer).Text = (drafts.ContainsKey(text) ? drafts[text] : "");
		}
		((Control)signing).Enabled = false;
		((Control)signing).Text = "UFC signing";
		room = null;
		timeline.Clear();
		social = null;
		followers08 = 0;
		anchor08 = "start";
		player08 = ((fighter == null) ? "" : ("@" + Regex.Replace(fighter.Name, "[^\\p{L}\\p{N}]", "")));
		((Control)handle08).Text = ((player08 == "") ? "Select a fighter" : ("Post as " + player08));
		((Control)info08).Text = "Quick drafts   /   Edit before posting";
		try
		{
			if (text != "")
			{
				social = new SocialStore(text);
			}
			if (social != null)
			{
				room = new FanRoom(player08);
				List<Buzz> list = new List<Buzz>();
				int num2 = ((season07 != null) ? season07.n : 0);
				for (int num3 = num2 - 1; num3 >= 0; num3--)
				{
					int num4 = 119868 + 28 * num3;
					byte[] caf = fighter.Caf;
					string key = Binary.Hex(Binary.Slice(caf, num4, 28));
					list.Add(Buzz.Fight(key, dan07 ? "The Dragon" : fighter.Name, Convert.ToString(history07.Rows[num2 - 1 - num3].Cells[1].Value), caf[num4 + 8], season07.methods[num3], caf[num4 + 5], num3, Finish093.Time(caf, num4)));
				}
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				for (int i = 0; i < num2; i++)
				{
					int num10 = 119868 + 28 * i;
					int num11 = num2 - i - 1;
					byte[] caf2 = fighter.Caf;
					int num12 = caf2[num10 + 8];
					string text2 = Finish093.Name(season07.methods[i]);
					if (num12 == 1)
					{
						num5++;
						num8++;
						switch (text2)
						{
						case "KO":
						case "TKO":
						case "Submission":
							num9++;
							break;
						}
					}
					else
					{
						num8 = 0;
						if (num12 == 2)
						{
							num6++;
						}
						else
						{
							num7++;
						}
					}
					BoutFact boutFact = new BoutFact();
					boutFact.key = list[num11].id;
					boutFact.name = Convert.ToString(history07.Rows[num11].Cells[1].Value);
					boutFact.how = text2;
					boutFact.time = Finish093.Time(caf2, num10);
					boutFact.outcome = num12;
					boutFact.round = caf2[num10 + 5];
					boutFact.wins = num5;
					boutFact.losses = num6;
					boutFact.draws = num7;
					boutFact.streak = num8;
					boutFact.finishes = num9;
					BoutFact boutFact2 = boutFact;
					room.history[boutFact2.key] = boutFact2;
				}
				if (num2 > 0)
				{
					anchor08 = list[0].id;
				}
				((Control)signing).Enabled = season07 != null;
				int num13 = -1;
				int result = 0;
				if (((Control)signing).Enabled && File.Exists(SigningFile()))
				{
					((Control)signing).Text = "Undo signing";
					string[] marker = File.ReadAllLines(SigningFile());
					if (marker.Length == 2 && int.TryParse(marker[1], out result))
					{
						int num14 = list.FindIndex((Buzz x) => x.id == marker[0]);
						num13 = ((!(marker[0] == "start")) ? ((num14 < 0) ? (-1) : (num2 - num14)) : 0);
					}
				}
				followers08 = Math.Max(25, 125 + list.Sum((Buzz x) => x.gain) + social.posts.Sum((Buzz x) => x.gain));
				Prediction prediction = ((booking == null) ? null : Prediction.For(social.posts, anchor08, booking.name));
				if (prediction != null)
				{
					prediction.post.call = prediction.Label + "    /    " + booking.name;
				}
				List<Buzz> list2 = social.posts.AsEnumerable().Reverse().ToList();
				Dictionary<string, Buzz[]> threads = room.threads;
				foreach (Buzz post in social.posts)
				{
					Buzz[] array = room.Read(post);
					post.count = array.Length;
					threads[post.id] = array;
				}
				Action<Buzz> action = delegate(Buzz p)
				{
					timeline.Add(p);
					timeline.AddRange(threads[p.id]);
				};
				if (booking != null)
				{
					Buzz buzz = booking.Message(player08, ((IEnumerable)history07.Rows).Cast<DataGridViewRow>().Any((DataGridViewRow r) => Convert.ToString(r.Cells[1].Value) == booking.name), season07.wins);
					for (int j = 0; j < list.Count; j++)
					{
						if (Convert.ToString(history07.Rows[j].Cells[1].Value) != booking.name)
						{
							continue;
						}
						string text3 = ((j + 1 < list.Count) ? list[j + 1].id : ((num2 < 60) ? "start" : null));
						Prediction prediction2 = ((text3 == null) ? null : Prediction.For(social.posts, text3, booking.name));
						if (prediction2 != null)
						{
							int num15 = num2 - 1 - j;
							int num16 = 119868 + 28 * num15;
							Buzz buzz2 = prediction2.Resolve(player08, fighter.Caf[num16 + 8], season07.methods[num15], fighter.Caf[num16 + 5])[0];
							if (buzz2.tag != "UNCONFIRMED")
							{
								string text4 = ((buzz2.tag == "TURNED AROUND") ? "Still got that screenshot from the night I knocked you out. Calling the round again?" : ((buzz2.tag == "CALLED IT") ? "You called it last time. I’ve watched the replay more than you have. Let’s go again." : "Remember this prediction from our last fight? You making another one?"));
								Buzz buzz3 = new Buzz();
								buzz3.id = booking.key + "rematch";
								buzz3.rival = true;
								buzz3.quote = prediction2.post;
								buzz3.user = booking.handle;
								buzz3.tag = "REMATCH";
								buzz3.body = player08 + " " + text4;
								buzz3.likes = 145 + Buzz.Seed(booking.key) % 140;
								buzz = buzz3;
							}
						}
						break;
					}
					if (buzz != null)
					{
						foreach (Buzz item in list2.Where((Buzz x) => x.anchor == anchor08 && x.opponent == booking.name).ToList())
						{
							action(item);
							list2.Remove(item);
						}
						timeline.Add(buzz);
					}
				}
				foreach (Buzz fight in list)
				{
					int num17 = num2 - list.IndexOf(fight);
					Buzz buzz4 = DanaPost(player08, room.history[fight.id], (num13 < 0 || num17 < num13) ? (-1) : (num17 - num13));
					List<Buzz> list3 = list2.Where((Buzz x) => x.anchor == fight.id).ToList();
					foreach (Buzz item2 in list3)
					{
						if (num17 == num13 && buzz4 != null && social.posts.IndexOf(item2) < result)
						{
							timeline.Add(buzz4);
							buzz4 = null;
						}
						action(item2);
						list2.Remove(item2);
					}
					if (buzz4 != null)
					{
						timeline.Add(buzz4);
					}
					int num18 = list.IndexOf(fight);
					int num19 = Buzz.Seed(fight.id);
					string text5 = ((num18 + 1 < list.Count) ? list[num18 + 1].id : ((num2 < 60) ? "start" : null));
					Prediction prediction3 = ((text5 == null) ? null : Prediction.For(social.posts, text5, Convert.ToString(history07.Rows[num18].Cells[1].Value)));
					if (prediction3 != null)
					{
						int num20 = num2 - num18 - 1;
						int num21 = 119868 + 28 * num20;
						prediction3.post.call = prediction3.Label + "    /    " + prediction3.opponent;
						Buzz[] array2 = prediction3.Resolve(player08, fighter.Caf[num21 + 8], season07.methods[num20], fighter.Caf[num21 + 5]);
						timeline.AddRange(array2);
						followers08 = Math.Max(25, followers08 + array2[0].gain);
					}
					timeline.Add(fight);
					BoutFact currentFact = room.history[fight.id];
					BoutFact boutFact3 = (from x in list.Skip(num18 + 1)
						select room.history[x.id]).FirstOrDefault((BoutFact x) => x.name == currentFact.name);
					if (boutFact3 != null && !currentFact.name.StartsWith("Opponent "))
					{
						string text6 = ((currentFact.outcome == 3) ? "A draw this time. Are we doing this again?" : ((boutFact3.outcome != currentFact.outcome) ? ((boutFact3.outcome == 3) ? "We finally got a winner." : "They’ve both got a win over the other now. I want another one.") : ((currentFact.outcome == 1) ? ("Same winner twice. Who’s left for " + player08 + "?") : "That’s twice now. Time for a different matchup.")));
						timeline.Add(new Buzz
						{
							id = fight.id + "series",
							user = "@TheScorecard",
							tag = "REMATCH",
							body = player08 + " and " + currentFact.name + " went from " + boutFact3.how + " last time to " + currentFact.how + " tonight. " + text6,
							likes = 30 + num19 % 131
						});
					}
					string text7 = Buzz.Fans[(Array.IndexOf(Buzz.Fans, fight.user) + 5) % Buzz.Fans.Length];
					string text8 = Convert.ToString(history07.Rows[num18].Cells[1].Value);
					if (prediction3 == null)
					{
						string body;
						if (num18 == 0 && booking != null && season07.wins >= 2)
						{
							body = season07.wins + " straight. " + booking.name + " gets the next shot at ending that run. Who’s picking the upset?";
						}
						else if (num18 == 0 && season07.wins >= 2)
						{
							body = season07.wins + " wins in a row for " + player08 + ". Another step up or a rematch? I want to see the toughest matchup they can get.";
						}
						else if (Convert.ToString(history07.Rows[num18].Cells[0].Value) == "LOSS")
						{
							body = "Credit to " + text8 + ", but I’d watch those two run it back. Anyone else?";
						}
						else
						{
							BoutFact boutFact4 = room.history[fight.id];
							body = ((num18 % 3 == 0) ? ("At " + boutFact4.time + " the whole section was standing up. What did your corner say after the " + text8 + " fight?") : ((num18 % 3 == 1) ? ("I’ve watched " + player08 + " against " + text8 + " twice. Anyone got the view from the other side of the cage?") : ("That " + text8 + " result put " + player08 + " at " + boutFact4.Record + ". Who else remembers this card?")));
						}
						timeline.Add(new Buzz
						{
							id = fight.id + "talk",
							user = text7,
							body = body,
							tag = "FAN TALK",
							likes = 4 + num19 % 29
						});
						if (num18 == 0)
						{
							string[] array3 = new string[3]
							{
								"What’s the first meal after a fight, " + player08 + "? I’m guessing a burger.",
								"If we could pick your next walkout song, what would be on the shortlist, " + player08 + "?",
								"What’s a day off like for " + player08 + "? Please tell me it doesn’t start with a 5 a.m. run."
							};
							timeline.Add(new Buzz
							{
								id = fight.id + "life",
								user = Buzz.Fans[(Array.IndexOf(Buzz.Fans, text7) + 4) % Buzz.Fans.Length],
								body = array3[num19 % 3],
								tag = "OFF THE CLOCK",
								likes = 5 + num19 % 15
							});
						}
					}
				}
				foreach (Buzz item3 in list2)
				{
					if (num13 == 0 && social.posts.IndexOf(item3) < result)
					{
						timeline.Add(DanaPost(player08, null, 0));
						num13 = -1;
					}
					action(item3);
				}
				if (num13 == 0)
				{
					timeline.Add(DanaPost(player08, null, 0));
				}
				if (num2 == 0)
				{
					timeline.Add(new Buzz
					{
						id = "intro",
						user = "@CornerSeat",
						body = "Just followed " + player08 + ". What should we know about you before your first fight?",
						tag = "WELCOME",
						likes = 8
					});
				}
			}
		}
		catch (Exception)
		{
			social = null;
			timeline.Clear();
			((Control)info08).Text = "Feed unavailable. Check saved posts.";
		}
		Button obj = post08;
		bool enabled = (((Control)composer).Enabled = social != null);
		((Control)obj).Enabled = enabled;
		Count08();
		((Control)profileCard08).Invalidate();
		((Control)feed08).SuspendLayout();
		try
		{
			while (((ArrangedElementCollection)((Control)feed08).Controls).Count > 0)
			{
				((Component)(object)((Control)feed08).Controls[0]).Dispose();
			}
			((ScrollableControl)feed08).AutoScrollPosition = Point.Empty;
			if (social == null)
			{
				Control.ControlCollection controls = ((Control)feed08).Controls;
				Label val = new Label();
				((Control)val).AutoSize = true;
				((Control)val).Text = ((text == "") ? "Select a created fighter to open their feed." : "Could not read this fighter’s feed.");
				((Control)val).ForeColor = Ink.Dim;
				controls.Add((Control)(object)val);
			}
			else
			{
				foreach (Buzz item4 in timeline.Take(120))
				{
					AddCard08(item4);
				}
			}
			ResizeCards08();
		}
		finally
		{
			((Control)feed08).ResumeLayout(true);
			NotifyOverlay();
		}
	}

	private void ResizeCards08()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		int num = Math.Max(300, ((Control)feed08).Width - SystemInformation.VerticalScrollBarWidth - 3);
		foreach (Control item in (ArrangedElementCollection)((Control)feed08).Controls)
		{
			Control val = item;
			if (val.Tag is Buzz buzz)
			{
				int num2 = ((buzz.replyingTo != null) ? 42 : 0);
				int num3 = num - num2;
				int height = TextRenderer.MeasureText(buzz.body, val.Font, new Size(Math.Max(50, num3 - 84), 2000), (TextFormatFlags)268445712).Height;
				val.Size = new Size(num3, Math.Max(100, 79 + height) + (buzz.HasContext ? 21 : 0));
			}
		}
	}

	private void AddCard08(Buzz item)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		bool reply = item.replyingTo != null;
		SmoothPanel smoothPanel = new SmoothPanel();
		((Control)smoothPanel).Tag = item;
		((Control)smoothPanel).Margin = new Padding(reply ? 42 : 0, 0, 0, (item.mine && item.count > 0) ? 2 : 9);
		((Control)smoothPanel).BackColor = (item.mine ? Color.FromArgb(48, 33, 41) : (reply ? Color.FromArgb(31, 35, 45) : Ink.Card));
		((Control)smoothPanel).Font = ((Control)this).Font;
		((Control)smoothPanel).AccessibleName = (item.mine ? player08 : item.user) + " " + item.ReplyCaption(player08) + " " + item.body;
		SmoothPanel card = smoothPanel;
		((Control)card).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Expected O, but got Unknown
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Expected O, but got Unknown
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Expected O, but got Unknown
			Graphics graphics = e.Graphics;
			int width = ((Control)card).Width;
			int height = ((Control)card).Height;
			graphics.SmoothingMode = (SmoothingMode)4;
			string text = (item.mine ? player08 : item.user);
			if (item.rival || text == "@DanaWhite")
			{
				Ink.Fill(graphics, Ink.Gold, 0, 0, 3, height);
			}
			if (item.mine)
			{
				Ink.Fill(graphics, Ink.Red, 0, 0, 3, height);
			}
			if (reply)
			{
				Ink.Fill(graphics, item.rival ? Ink.Gold : Mint07, 0, 0, 3, height);
			}
			if (item.HasContext)
			{
				Ink.Type(graphics, item.Context(player08), "Segoe UI", 12f, (item.rival || item.call != "") ? Ink.Gold : Mint07, new Rectangle(65, 31, width - 80, 20), (FontStyle)1, (TextFormatFlags)0);
			}
			SolidBrush val = new SolidBrush(item.mine ? Ink.Red : accents[Buzz.Seed(text) % accents.Length]);
			try
			{
				graphics.FillEllipse((Brush)(object)val, 13, 13, 39, 39);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (item.mine && face07 != null)
			{
				GraphicsPath val2 = new GraphicsPath();
				try
				{
					val2.AddEllipse(13, 13, 39, 39);
					GraphicsState val3 = graphics.Save();
					graphics.SetClip(val2);
					graphics.InterpolationMode = (InterpolationMode)7;
					graphics.DrawImage((Image)(object)face07, (((Image)face07).Width == 128) ? new Rectangle(13, 13, 39, 39) : new Rectangle(-12, 13, 96, 96));
					graphics.Restore(val3);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else if (text == "@DanaWhite")
			{
				Ink.Type(graphics, "DW", "Impact", 17f, Color.White, new Rectangle(13, 13, 39, 39), (FontStyle)0, (TextFormatFlags)1);
			}
			else if (item.rival && opponentPhoto != null && booking != null && item.user == booking.handle)
			{
				GraphicsPath val4 = new GraphicsPath();
				try
				{
					val4.AddEllipse(13, 13, 39, 39);
					GraphicsState val5 = graphics.Save();
					graphics.SetClip(val4);
					graphics.InterpolationMode = (InterpolationMode)7;
					graphics.DrawImage((Image)(object)opponentPhoto, new Rectangle(-20, 7, 105, 105));
					graphics.Restore(val5);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			else if (item.rival)
			{
				Ink.Type(graphics, "VS", "Impact", 18f, Ink.Light, new Rectangle(13, 13, 39, 39), (FontStyle)0, (TextFormatFlags)1);
			}
			else if (Array.IndexOf(Buzz.Fans, text) >= 0 && Studio.Fans != null)
			{
				Studio.Fan(graphics, (new int[12]
				{
					0, 2, 1, 3, 5, 4, 7, 9, 8, 10,
					11, 6
				})[Array.IndexOf(Buzz.Fans, text)], new Rectangle(13, 13, 39, 39));
			}
			else
			{
				Ink.Type(graphics, (text.Length > 1) ? text.Substring(1, 1).ToUpperInvariant() : "F", "Segoe UI", 19f, Color.White, new Rectangle(13, 13, 39, 39), (FontStyle)1, (TextFormatFlags)1);
			}
			Ink.Type(graphics, text, "Segoe UI", 14f, item.mine ? Ink.Gold : Ink.Light, new Rectangle(64, 9, width - 199, 23), (FontStyle)1, (TextFormatFlags)0);
			int num = 76 + TextRenderer.MeasureText(text, ((Control)card).Font).Width;
			if (!item.mine && width - num > 220)
			{
				Ink.Type(graphics, FanRoom.Role(text), "Segoe UI", 11f, Ink.Dim, new Rectangle(num, 10, width - num - 138, 22), (FontStyle)0, (TextFormatFlags)0);
			}
			Ink.Type(graphics, (reply && item.rival) ? "OPPONENT REPLY" : item.tag, "Segoe UI", 11f, item.rival ? Ink.Gold : (reply ? Mint07 : Ink.Dim), new Rectangle(width - 134, 10, 119, 22), (FontStyle)1, (TextFormatFlags)2);
			TextRenderer.DrawText((IDeviceContext)(object)graphics, item.body, ((Control)card).Font, new Rectangle(65, item.HasContext ? 57 : 36, width - 84, height - (item.HasContext ? 90 : 69)), Ink.Light, (TextFormatFlags)268445712);
			bool flag2 = social != null && social.hearts.Contains(item.id);
			Ink.Type(graphics, (flag2 ? "♥  " : "♡  ") + (item.likes + (flag2 ? 1 : 0)), "Segoe UI Symbol", 14f, flag2 ? Color.Salmon : Ink.Dim, new Rectangle(65, height - 30, 90, 23), (FontStyle)0, (TextFormatFlags)0);
			if (!item.mine && (item.quote == null || item.gain == 0))
			{
				Ink.Type(graphics, "Conversation  ›", "Segoe UI", 12f, Ink.Dim, new Rectangle(width - 133, height - 30, 116, 23), (FontStyle)1, (TextFormatFlags)2);
			}
			if (item.quote != null && item.gain != 0)
			{
				Ink.Type(graphics, ((item.gain > 0) ? "+" : "") + item.gain + " followers", "Segoe UI", 12f, (item.gain < 0) ? Color.Salmon : Mint07, new Rectangle(width - 143, height - 30, 128, 23), (FontStyle)1, (TextFormatFlags)2);
			}
			Ink.Type(graphics, (!item.mine) ? "↩   Reply" : ((item.count == 1) ? "1 reply" : (item.count + " replies")), "Segoe UI", 13f, Ink.Dim, new Rectangle(158, height - 30, 110, 23), (FontStyle)1, (TextFormatFlags)0);
			if (item.mine)
			{
				Ink.Type(graphics, ((item.gain >= 0) ? "+" : "") + item.gain + " followers", "Segoe UI", 12f, (item.gain < 0) ? Color.Salmon : Mint07, new Rectangle(width - 143, height - 30, 128, 23), (FontStyle)1, (TextFormatFlags)2);
			}
		};
		((Control)card).MouseMove += (MouseEventHandler)delegate(object sender, MouseEventArgs e)
		{
			((Control)card).Cursor = ((e.Y >= ((Control)card).Height - 34 && e.X >= 62 && (e.X < (item.mine ? 152 : 245) || (!item.mine && e.X >= ((Control)card).Width - 134))) ? Cursors.Hand : Cursors.Default);
		};
		((Control)card).MouseClick += (MouseEventHandler)delegate(object sender, MouseEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)e.Button == 1048576 && e.Y >= ((Control)card).Height - 34 && social != null)
			{
				if (!item.mine && e.X >= ((Control)card).Width - 134 && (item.quote == null || item.gain == 0))
				{
					OpenConversation(item);
				}
				else if (e.X >= 62 && e.X < 152)
				{
					Guard(delegate
					{
						bool flag = social.hearts.Add(item.id);
						if (!flag)
						{
							social.hearts.Remove(item.id);
						}
						try
						{
							social.Save();
						}
						catch
						{
							if (flag)
							{
								social.hearts.Remove(item.id);
							}
							else
							{
								social.hearts.Add(item.id);
							}
							throw;
						}
						((Control)card).Invalidate();
						((Control)profileCard08).Invalidate();
					});
				}
				else if (e.X >= 155 && e.X < 245 && !item.mine)
				{
					Draft08(item.user + " ", item);
				}
			}
		};
		((Control)feed08).Controls.Add((Control)(object)card);
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr h, int id);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr h, out Bounds09 r);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr h, ref Point pt);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr h);

	private void Install09(RailButton hud)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		hudButton = hud;
		Timer val = new Timer();
		val.Interval = 80;
		Timer pad = val;
		pad.Tick += delegate
		{
			PollPad10();
		};
		pad.Start();
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)pad).Dispose();
			((Component)(object)fade10).Dispose();
			((Component)(object)notice10).Dispose();
		};
		Timer val2 = new Timer();
		val2.Interval = 500;
		Timer tick = val2;
		((Form)this).Shown += delegate
		{
			if (!Environment.GetCommandLineArgs().Contains("--preview"))
			{
				registered09 = RegisterHotKey(((Control)this).Handle, 17713, 16390u, 85u);
				if (!registered09)
				{
					registered09 = RegisterHotKey(((Control)this).Handle, 17713, 16390u, 121u);
					((Control)hud).Text = (registered09 ? "Overlay  Ctrl ⇧ F10" : "Overlay");
				}
				if (!registered09)
				{
					registered09 = RegisterHotKey(((Control)this).Handle, 17713, 16389u, 120u);
					if (registered09)
					{
						((Control)hud).Text = "Overlay  Shift Alt F9";
					}
				}
				if (!registered09)
				{
					((Control)hud).Text = "Overlay   /   Click";
				}
				tick.Start();
			}
		};
		tick.Tick += delegate
		{
			if (hudOn09)
			{
				Position09();
			}
		};
		((Form)this).FormClosed += (FormClosedEventHandler)delegate
		{
			((Component)(object)tick).Dispose();
			if (registered09)
			{
				UnregisterHotKey(((Control)this).Handle, 17713);
			}
			if (overlay09 != null)
			{
				((Component)(object)overlay09).Dispose();
			}
		};
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && m.WParam.ToInt32() == 17713)
		{
			if (((Control)this).Enabled)
			{
				Toggle09();
			}
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	private void Toggle09()
	{
		if (overlay09 == null || ((Control)overlay09).IsDisposed)
		{
			BuildOverlay09();
		}
		hudOn09 = !hudOn09;
		hudButton.Active = hudOn09;
		((Control)hudButton).Invalidate();
		if (!hudOn09)
		{
			fade10.Stop();
			bool containsFocus = ((Control)overlay09).ContainsFocus;
			((Control)overlay09).Hide();
			if (containsFocus && game09 != IntPtr.Zero)
			{
				SetForegroundWindow(game09);
			}
			return;
		}
		NotifyOverlay();
		game09 = FindGame09();
		Position09();
		if (!((Control)overlay09).Visible && ((Control)this).ContainsFocus)
		{
			((Control)overlay09).Show();
		}
		FadeIn10();
		if (!registered09)
		{
			((Control)status).Text = "Hotkey unavailable. Use Overlay in the sidebar or the close button.";
		}
	}

	private IntPtr FindGame09()
	{
		Process[] processesByName = Process.GetProcessesByName(Binary.Reborn(root) ? "xenia_canary" : "ufc3");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero && string.Equals(Path.GetDirectoryName(process.MainModule.FileName), Binary.Reborn(root) ? Path.Combine(root, "Xenia Canary") : root, StringComparison.OrdinalIgnoreCase))
					{
						return process.MainWindowHandle;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		return IntPtr.Zero;
	}

	private void Position09()
	{
		if (overlay09 == null || !hudOn09)
		{
			return;
		}
		IntPtr foregroundWindow = GetForegroundWindow();
		Point pt = Point.Empty;
		if (game09 == IntPtr.Zero || !GetClientRect(game09, out var r))
		{
			game09 = FindGame09();
		}
		bool flag = game09 != IntPtr.Zero;
		if ((foregroundWindow != game09 && foregroundWindow != ((Control)this).Handle && foregroundWindow != ((Control)overlay09).Handle) || (flag && IsIconic(game09) && foregroundWindow != ((Control)this).Handle))
		{
			((Control)overlay09).Hide();
			return;
		}
		Rectangle rectangle = Screen.FromControl((Control)(object)this).WorkingArea;
		if (flag && !IsIconic(game09) && GetClientRect(game09, out r) && ClientToScreen(game09, ref pt) && r.right > 380 && r.bottom > 450)
		{
			rectangle = new Rectangle(pt.X, pt.Y, r.right, r.bottom);
		}
		((Form)overlay09).Location = new Point(rectangle.Right - ((Control)overlay09).Width - 16, rectangle.Top + Math.Min(60, Math.Max(8, (rectangle.Height - ((Control)overlay09).Height) / 3)));
		if (!((Control)overlay09).Visible)
		{
			((Control)overlay09).Show();
			FadeIn10();
		}
	}

	private Buzz Current09()
	{
		if (page09 < 0 || page09 >= timeline.Count)
		{
			return null;
		}
		return timeline[page09];
	}

	private void NotifyOverlay()
	{
		if (overlay09 != null && !((Control)overlay09).IsDisposed)
		{
			if (selected09 != current08)
			{
				page09 = 0;
				notice10.Stop();
				selected09 = current08;
				((TextBoxBase)overlay09.box).Clear();
				reply09 = null;
				((Control)overlay09.result).Text = "Simulated feed  /  Ctrl + Enter";
			}
			Buzz buzz = timeline.FirstOrDefault();
			if (((buzz == null) ? "" : buzz.id) != top09)
			{
				top09 = ((buzz == null) ? "" : buzz.id);
				page09 = 0;
			}
			if (page09 >= timeline.Count)
			{
				page09 = 0;
			}
			Buzz buzz2 = Current09();
			((Control)overlay09.prev).Enabled = page09 > 0;
			((Control)overlay09.next).Enabled = page09 + 1 < timeline.Count;
			((Control)overlay09.respond).Enabled = buzz2 != null && !buzz2.mine;
			TextBox box = overlay09.box;
			bool enabled = (((Control)overlay09.send).Enabled = social != null);
			((Control)box).Enabled = enabled;
			((Control)overlay09).Invalidate();
		}
	}

	private void Send09()
	{
		Overlay09 overlay = overlay09;
		if (social == null || overlay == null)
		{
			return;
		}
		try
		{
			string body = ((Control)overlay.box).Text.Trim();
			Buzz buzz = Buzz.NewPost(body, anchor08, followers08, social.posts.Any((Buzz x) => string.Equals(x.body, body, StringComparison.OrdinalIgnoreCase)));
			Capture09(buzz, reply09);
			social.posts.Add(buzz);
			try
			{
				social.Save();
			}
			catch
			{
				social.posts.Remove(buzz);
				throw;
			}
			reply09 = null;
			((TextBoxBase)overlay.box).Clear();
			RefreshSocial();
			Enhance(buzz.id);
			page09 = ((timeline.Count > 1 && timeline[0].mine && timeline[1].tag != "FIGHT NIGHT") ? 1 : 0);
			NotifyOverlay();
			((Control)overlay.result).Text = "Posted locally    /    " + followers08.ToString("N0") + " followers";
		}
		catch (Exception)
		{
			((Control)overlay.result).Text = "Couldn’t post. Check your text or reopen the feed.";
		}
	}

	private void FadeIn10()
	{
		if (!SystemInformation.IsMenuAnimationEnabled || !((Control)overlay09).Visible)
		{
			((Form)overlay09).Opacity = 0.98;
			return;
		}
		((Form)overlay09).Opacity = 0.1;
		fadeClock10.Restart();
		fade10.Start();
	}

	private void Compact10(bool mini)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Overlay09 overlay = overlay09;
		compact10 = mini;
		((Control)overlay).SuspendLayout();
		foreach (Control item in (ArrangedElementCollection)((Control)overlay).Controls)
		{
			Control val = item;
			if (val.Top >= 150)
			{
				val.Visible = !mini;
			}
		}
		((Form)overlay).ClientSize = new Size(360, mini ? 143 : 420);
		((Control)compactButton10).Text = (mini ? "Feed" : "Mini");
		((Control)overlay).ResumeLayout();
		Position09();
		((Control)overlay).Invalidate();
	}

	private string Last10()
	{
		if (history07.Rows.Count == 0)
		{
			return "Awaiting first matchup";
		}
		DataGridViewCellCollection cells = history07.Rows[0].Cells;
		return string.Concat(cells[0].Value, "    /    ", cells[1].Value, "    /    ", cells[2].Value, "   R", cells[3].Value);
	}

	private void Flash10()
	{
		if (hudOn09 && overlay09 != null)
		{
			notice10.Stop();
			notice10.Start();
			((Control)overlay09).Invalidate();
		}
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	private static extern uint ReadPad10(uint index, out PadState10 state);

	private void PollPad10()
	{
		if (!pad10 || !((Control)this).Enabled || !((Control)this).Visible)
		{
			return;
		}
		try
		{
			if (ReadPad10(0u, out var state) != 0)
			{
				prior10 = 0;
				return;
			}
			int keys = state.keys;
			int num = keys & ~prior10;
			prior10 = keys;
			if (num == 0 || (keys & 0x20) == 0)
			{
				return;
			}
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != ((Control)this).Handle && (overlay09 == null || foregroundWindow != ((Control)overlay09).Handle) && foregroundWindow != FindGame09())
			{
				return;
			}
			if (((uint)num & 0x10u) != 0)
			{
				Toggle09();
			}
			else
			{
				if (!hudOn09)
				{
					return;
				}
				if (((uint)num & 0x1000u) != 0)
				{
					Compact10(!compact10);
				}
				else if (!compact10)
				{
					if (((uint)num & 8u) != 0 && page09 + 1 < timeline.Count)
					{
						page09++;
					}
					if (((uint)num & 4u) != 0 && page09 > 0)
					{
						page09--;
					}
					NotifyOverlay();
				}
			}
		}
		catch (DllNotFoundException)
		{
			pad10 = false;
			((Control)status).Text = "XInput unavailable. Use the keyboard overlay shortcut.";
		}
	}

	private void BuildOverlay09()
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected O, but got Unknown
		Overlay09 h = (overlay09 = new Overlay09());
		compact10 = false;
		fade10.Tick += delegate
		{
			double num2 = Math.Min(1.0, (double)fadeClock10.ElapsedMilliseconds / 190.0);
			((Form)h).Opacity = 0.98 * (1.0 - Math.Pow(1.0 - num2, 3.0));
			if (num2 >= 1.0)
			{
				fade10.Stop();
			}
		};
		notice10.Tick += delegate
		{
			notice10.Stop();
			((Control)h).Invalidate();
		};
		Func<string, int, int, int, Action, Button> func = delegate(string label, int x, int y, int w, Action click)
		{
			Button val5 = Btn(label, delegate
			{
				click();
			});
			((Control)val5).Dock = (DockStyle)0;
			((Control)val5).SetBounds(x, y, w, 30);
			((Control)h).Controls.Add((Control)(object)val5);
			return val5;
		};
		func("×", 312, 10, 34, Toggle09);
		compactButton10 = func("Mini", 243, 10, 64, delegate
		{
			Compact10(!compact10);
		});
		h.prev = func("‹", 14, 268, 42, delegate
		{
			if (page09 > 0)
			{
				page09--;
			}
			NotifyOverlay();
		});
		h.next = func("›", 62, 268, 42, delegate
		{
			if (page09 + 1 < timeline.Count)
			{
				page09++;
			}
			NotifyOverlay();
		});
		h.respond = func("Reply", 112, 268, 101, delegate
		{
			Buzz buzz2 = Current09();
			if (buzz2 != null && !buzz2.mine)
			{
				if (((Control)h.box).Text.Trim().Length > 0)
				{
					((Control)h.result).Text = "Finish or clear your draft before replying.";
				}
				else
				{
					reply09 = buzz2;
					((Control)h.box).Text = buzz2.user + " ";
					((Control)h.box).Focus();
					((TextBoxBase)h.box).SelectionStart = ((TextBoxBase)h.box).TextLength;
				}
			}
		});
		func("Open app", 221, 268, 125, delegate
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			Toggle09();
			if ((int)((Form)this).WindowState == 1)
			{
				((Form)this).WindowState = (FormWindowState)0;
			}
			((Form)this).Activate();
			tabs.SelectedIndex = 10;
		});
		Overlay09 obj = h;
		TextBox val = new TextBox();
		((TextBoxBase)val).Multiline = true;
		val.ScrollBars = (ScrollBars)2;
		((Control)val).BackColor = Ink.Card;
		((Control)val).ForeColor = Ink.Light;
		((TextBoxBase)val).MaxLength = 280;
		((Control)val).Font = new Font("Segoe UI", 10f);
		((TextBoxBase)val).BorderStyle = (BorderStyle)1;
		((Control)val).AccessibleName = "Simulated post";
		obj.box = val;
		((Control)h.box).SetBounds(14, 308, 332, 61);
		((Control)h).Controls.Add((Control)(object)h.box);
		h.send = func("Post", 258, 379, 88, Send09);
		((Control)h.send).BackColor = Ink.Red;
		Overlay09 obj2 = h;
		Label val2 = new Label();
		((Control)val2).Text = "Simulated feed  /  Ctrl + Enter";
		((Control)val2).ForeColor = Ink.Dim;
		((Control)val2).Font = new Font("Segoe UI", 8.5f);
		val2.TextAlign = (ContentAlignment)16;
		obj2.result = val2;
		((Control)h.result).SetBounds(14, 374, 238, 39);
		((Control)h).Controls.Add((Control)(object)h.result);
		((Control)h).KeyDown += (KeyEventHandler)delegate(object o, KeyEventArgs e)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Invalid comparison between Unknown and I4
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Invalid comparison between Unknown and I4
			if (e.Control && (int)e.KeyCode == 77)
			{
				e.SuppressKeyPress = true;
				Compact10(!compact10);
			}
			else if ((int)e.KeyCode == 27)
			{
				e.SuppressKeyPress = true;
				Toggle09();
			}
			else if (!compact10 && e.Control && (int)e.KeyCode == 13)
			{
				e.SuppressKeyPress = true;
				Send09();
			}
		};
		((Form)h).FormClosing += (FormClosingEventHandler)delegate(object o, FormClosingEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)e.CloseReason == 3)
			{
				((CancelEventArgs)(object)e).Cancel = true;
				if (hudOn09)
				{
					Toggle09();
				}
			}
		};
		((Control)h).Paint += (PaintEventHandler)delegate(object sender, PaintEventArgs e)
		{
			//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Expected O, but got Unknown
			Graphics graphics = e.Graphics;
			Studio.Backdrop(graphics, new Rectangle(0, 0, 360, 106));
			Studio.Fade(graphics, new Rectangle(0, 0, 360, 106), Ink.Black, Color.FromArgb(85, Ink.Black), 0f);
			Ink.Fill(graphics, Studio.Hot, 0, 0, 360, 3);
			Ink.Type(graphics, "CAREER COMPANION    /    " + ((game09 == IntPtr.Zero) ? "PREVIEW" : "IN GAME"), "Segoe UI", 11f, Ink.Light, new Rectangle(15, 9, 225, 23), (FontStyle)1, (TextFormatFlags)0);
			int num = 15;
			if (face07 != null)
			{
				GraphicsState val3 = graphics.Save();
				graphics.SetClip(new Rectangle(10, 29, 53, 41));
				graphics.InterpolationMode = (InterpolationMode)7;
				graphics.DrawImage((Image)(object)face07, (((Image)face07).Width == 128) ? new Rectangle(13, 28, 45, 45) : new Rectangle(-15, 27, 102, 102));
				graphics.Restore(val3);
				num = 67;
			}
			Studio.Display(graphics, (fighter == null) ? "SELECT FIGHTER" : fighter.Name.ToUpperInvariant(), new Rectangle(num, 40, 342 - num, 26), Color.White);
			Ink.Type(graphics, (season07 == null) ? "No saved fights" : (season07.w + "–" + season07.l + "–" + season07.draw + "     /     Season " + (season07.year + 1) + "     /     " + followers08.ToString("N0") + " followers"), "Segoe UI", 13f, Ink.Light, new Rectangle(15, 72, 330, 23), (FontStyle)1, (TextFormatFlags)0);
			string text = Pick100();
			if (!notice10.Enabled && text != "")
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, booking.name, "Segoe UI", 14f, Ink.Light, new Rectangle(13, 107, 192, 34), (FontStyle)1, (TextFormatFlags)0);
				Ink.Type(graphics, text, "Segoe UI", 13f, Ink.Gold, new Rectangle(202, 107, 145, 34), (FontStyle)1, (TextFormatFlags)2);
			}
			else
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, (notice10.Enabled || booking == null) ? Last10() : ("NEXT    /    " + booking.name), "Segoe UI", 14f, Ink.Gold, new Rectangle(15, 107, 330, 34), (FontStyle)1, (TextFormatFlags)0);
			}
			if (notice10.Enabled)
			{
				Ink.Fill(graphics, Ink.Gold, 0, 106, 4, 37);
			}
			if (!compact10)
			{
				Buzz buzz = Current09();
				if (buzz != null)
				{
					Ink.Type(graphics, buzz.mine ? player08 : buzz.user, "Segoe UI", 14f, buzz.rival ? Ink.Gold : Mint07, new Rectangle(15, 150, 234, 24), (FontStyle)1, (TextFormatFlags)0);
					Ink.Type(graphics, page09 + 1 + " / " + timeline.Count, "Segoe UI", 12f, Ink.Dim, new Rectangle(250, 150, 92, 24), (FontStyle)1, (TextFormatFlags)2);
					bool hasContext = buzz.HasContext;
					if (hasContext)
					{
						Ink.Type(graphics, (buzz.replyingTo == null) ? buzz.Context(player08) : (buzz.ReplyCaption(player08) + "   ·   " + Regex.Replace(buzz.replyingTo.body, "^@\\w+\\s+", "").Replace("\n", " ").Replace("\r", " ")), "Segoe UI", 12f, Ink.Dim, new Rectangle(15, 174, 330, 20), (FontStyle)1, (TextFormatFlags)0);
					}
					Font val4 = new Font("Segoe UI", 10f);
					try
					{
						TextRenderer.DrawText((IDeviceContext)(object)graphics, buzz.body, val4, new Rectangle(15, hasContext ? 198 : 179, 330, hasContext ? 64 : 82), Ink.Light, (TextFormatFlags)268470288);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
			}
		};
	}

	private void ConversationTools(Panel title)
	{
		mode094 = Btn("Replies  /  Built-in", delegate
		{
			SelectVoice();
		});
		((Control)mode094).Dock = (DockStyle)0;
		((Control)mode094).SetBounds(180, 5, 185, 32);
		((Control)title).Controls.Add((Control)(object)mode094);
		((Control)mode094).BringToFront();
	}

	private async void SelectVoice()
	{
		if (busy094)
		{
			return;
		}
		if (model094 != "")
		{
			model094 = "";
			((Control)mode094).Text = "Replies  /  Built-in";
			((Control)status).Text = "Using built-in replies.";
		}
		else
		{
			if ((int)MessageBox.Show((IWin32Window)(object)this, "Use a locally installed Ollama model for new replies this session? The local service receives your current post, recent exchanges with that account and relevant fight facts. No model will be downloaded.", "Local replies", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
			{
				return;
			}
			((Control)mode094).Enabled = false;
			try
			{
				int num = default(int);
				_ = num;
				_ = 0;
				try
				{
					string[] models = await Task.Run(() => LocalVoice.Installed());
					if (((Control)this).IsDisposed)
					{
						return;
					}
					if (models.Length == 0)
					{
						throw new IOException();
					}
					ContextMenuStrip menu = new ContextMenuStrip();
					string[] array = models;
					foreach (string text in array)
					{
						string model = text;
						((ToolStrip)menu).Items.Add(model, (Image)null, (EventHandler)delegate
						{
							model094 = model;
							((Control)mode094).Text = "Replies  /  Local AI";
							((Control)status).Text = "Using " + model + " for new posts. Click again to switch off.";
						});
					}
					((ToolStripDropDown)menu).Closed += (ToolStripDropDownClosedEventHandler)delegate
					{
						((Control)this).BeginInvoke((Delegate)(Action)delegate
						{
							((Component)(object)menu).Dispose();
						});
					};
					((ToolStripDropDown)menu).Show((Control)(object)mode094, 0, ((Control)mode094).Height);
				}
				catch (Exception)
				{
					if (!((Control)this).IsDisposed)
					{
						((Control)status).Text = "No local Ollama model available. Built-in replies are active.";
					}
				}
			}
			finally
			{
				if (!((Control)this).IsDisposed)
				{
					((Control)mode094).Enabled = true;
				}
			}
		}
	}

	private async void Enhance(string id)
	{
		if (model094 == "" || busy094 || social == null || room == null)
		{
			return;
		}
		Buzz post = social.posts.FirstOrDefault((Buzz x) => x.id == id);
		if (post == null || Prediction.Read(post) != null)
		{
			return;
		}
		Buzz[] replies = room.threads[id];
		Buzz answer = replies.FirstOrDefault();
		string address = Regex.Match(post.body, "^@\\w+").Value;
		if (address.Equals("@DanaWhite", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string user = ((answer != null) ? answer.user : ((post.target != "") ? post.target : ((FanRoom.Index(address) >= 0) ? address : Buzz.Fans[Buzz.Seed(id) % Buzz.Fans.Length])));
		string path = current08;
		string model = model094;
		BoutFact fact = room.Lookup(post);
		List<Buzz> thread;
		string history = (room.talks.TryGetValue(user, out thread) ? string.Join("\n", from x in thread.Where((Buzz x) => x.replyingTo.id != id).Reverse().Take(3)
				.Reverse()
			select "Fighter: " + x.replyingTo.body + "\nYou: " + x.body) : "");
		string prompt = "You are " + user + ". " + FanRoom.Voice(user) + "\nFighter: " + player08 + "\nLast saved fight: " + ((fact == null) ? "unknown" : fact.Fact) + "\nNext opponent: " + ((post.opponent == "") ? "unknown" : post.opponent) + "\nRecent thread:\n" + history + "\nYour post being answered: " + post.parent + "\nFighter just wrote: " + post.body;
		busy094 = true;
		((Control)mode094).Text = "Writing a reply…";
		((Control)mode094).Enabled = false;
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				string text = await Task.Run(() => LocalVoice.Generate(model, prompt));
				if (((Control)this).IsDisposed || current08 != path || social == null)
				{
					return;
				}
				Buzz live = social.posts.FirstOrDefault((Buzz x) => x.id == id);
				if (live != null && !(live.savedLine != "") && !timeline.Any((Buzz x) => x.body == text))
				{
					live.savedLine = text;
					live.savedUser = user;
					try
					{
						social.Save();
					}
					catch
					{
						live.savedLine = "";
						live.savedUser = "";
						throw;
					}
					RefreshSocial();
					((Control)status).Text = "Local reply from " + user + " saved.";
				}
			}
			catch (Exception)
			{
				if (!((Control)this).IsDisposed)
				{
					((Control)status).Text = "Local model unavailable or reply rejected. Built-in conversation retained.";
				}
			}
		}
		finally
		{
			busy094 = false;
			if (!((Control)this).IsDisposed)
			{
				((Control)mode094).Enabled = true;
				((Control)mode094).Text = "Replies  /  Local AI";
			}
		}
	}

	private void OpenConversation(Buzz item)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Invalid comparison between Unknown and I4
		if (room == null)
		{
			return;
		}
		Form val = new Form();
		((Control)val).Text = "Conversation with " + item.user;
		val.StartPosition = (FormStartPosition)4;
		val.ClientSize = new Size(585, 515);
		((Control)val).BackColor = Ink.Page;
		((Control)val).ForeColor = Ink.Light;
		((Control)val).Font = ((Control)this).Font;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		val.Icon = ((Form)this).Icon;
		Form dlg = val;
		try
		{
			Studio.Dark(dlg);
			Label val2 = new Label();
			((Control)val2).Text = item.user + "    /    " + FanRoom.Role(item.user);
			((Control)val2).Dock = (DockStyle)1;
			((Control)val2).Height = 58;
			((Control)val2).ForeColor = Ink.Gold;
			((Control)val2).Padding = new Padding(18, 0, 0, 0);
			val2.TextAlign = (ContentAlignment)16;
			((Control)val2).Font = new Font("Segoe UI", 13f, (FontStyle)1);
			Label val3 = val2;
			RichTextBox val4 = new RichTextBox();
			((Control)val4).Dock = (DockStyle)5;
			((TextBoxBase)val4).BorderStyle = (BorderStyle)0;
			((Control)val4).BackColor = Ink.Card;
			((Control)val4).ForeColor = Ink.Light;
			((TextBoxBase)val4).ReadOnly = true;
			val4.DetectUrls = false;
			((Control)val4).Font = new Font("Segoe UI", 11f);
			val4.ScrollBars = (RichTextBoxScrollBars)2;
			RichTextBox history = val4;
			Action<string, string, bool> action = delegate(string name, string body, bool mine)
			{
				history.SelectionColor = (mine ? Ink.Gold : Mint07);
				((TextBoxBase)history).AppendText(name + "\n");
				history.SelectionColor = Ink.Light;
				((TextBoxBase)history).AppendText(body + "\n\n");
			};
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Buzz item2 in from z in timeline.AsEnumerable().Reverse()
				where z.user == item.user
				select z)
			{
				Buzz buzz = item2.replyingTo ?? item2.quote;
				if (buzz != null && buzz.parent != "" && hashSet.Add(buzz.parent))
				{
					action(item.user, buzz.parent, arg3: false);
				}
				if (buzz != null && hashSet.Add(buzz.id))
				{
					action(player08, buzz.body, arg3: true);
				}
				if (hashSet.Add(item2.body))
				{
					action(item2.user, item2.body, arg3: false);
				}
			}
			Panel val5 = new Panel();
			((Control)val5).Dock = (DockStyle)5;
			((Control)val5).Padding = new Padding(18);
			((Control)val5).BackColor = Ink.Card;
			Panel val6 = val5;
			((Control)val6).Controls.Add((Control)(object)history);
			Button val7 = Btn("Reply to " + item.user, delegate
			{
				dlg.DialogResult = (DialogResult)1;
			});
			((Control)val7).Dock = (DockStyle)2;
			((Control)val7).Height = 45;
			((Control)val7).BackColor = Ink.Red;
			((Control)dlg).Controls.Add((Control)(object)val6);
			((Control)dlg).Controls.Add((Control)(object)val3);
			((Control)dlg).Controls.Add((Control)(object)val7);
			dlg.Shown += delegate
			{
				((TextBoxBase)history).SelectionStart = ((TextBoxBase)history).TextLength;
				((TextBoxBase)history).ScrollToCaret();
			};
			if ((int)dlg.ShowDialog((IWin32Window)(object)this) == 1)
			{
				Draft08(item.user + " ", item);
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
