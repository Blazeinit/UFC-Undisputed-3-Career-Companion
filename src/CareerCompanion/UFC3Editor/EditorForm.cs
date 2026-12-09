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

public partial class EditorForm : Form
{
	private class PopupColors : ProfessionalColorTable
	{
		public override Color MenuItemSelected => Ink.Red;

		public override Color MenuItemBorder => Ink.Red;

		public override Color ToolStripDropDownBackground => Ink.Card;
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

	public EditorForm()
	{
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
		tabs = new Pages();
		banner = new Banner();
		portrait = new PictureBox();
		moves = new Dictionary<int, Move>();
		donors = new ComboBox();
		preview = Grid();
		rosterInfo = new Label();
		campGrid = Grid();
		shopGrid = Grid();
		lengths = new RadioButton[CareerLength.Presets.Length];
		lengthInfo = new Label();
		lengthNote = new Label();
		edition = new Label();
		switches = new CheckBox[7];
		NumericUpDown val4 = new NumericUpDown();
		val4.Minimum = 18m;
		val4.Maximum = 45m;
		val4.Value = 23m;
		val4.Width = 64;
		startAge = val4;
		applied65 = new HashSet<string>();
		nav = new RailButton[14];
		values = new TextBox[22];
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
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
		ComboBox[] array = new ComboBox[2] { donors, fighters };
		foreach (ComboBox val8 in array)
		{
			val8.BackColor = Ink.Card;
			val8.ForeColor = Ink.Light;
			val8.FlatStyle = 0;
			val8.DrawMode = (DrawMode)1;
			val8.ItemHeight = 23;
			val8.DrawItem += delegate (object sender, DrawItemEventArgs e)
			{
				ComboBox val9 = (ComboBox)sender;
				int num = ((e.Index < 0) ? val9.SelectedIndex : e.Index);
				SolidBrush val10 = new SolidBrush(((e.State & DrawItemState.Selected) != 0) ? Ink.Line : Ink.Card);
				try
				{
					e.Graphics.FillRectangle(val10, e.Bounds);
				}
				finally
				{
					((IDisposable)val10)?.Dispose();
				}
				if (num >= 0 && num < val9.Items.Count)
				{
					TextRenderer.DrawText(e.Graphics, val9.Items[num].ToString(), val9.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Navy, (TextFormatFlags)34820);
				}
			};
		}
		Studio.Dark(this);
		this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		this.Text = "UFC Undisputed 3 Career Companion v1.0.5";
		this.MinimumSize = new Size(1100, 725);
		Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
		this.Size = new Size(Math.Min(1340, workingArea.Width - 24), Math.Min(920, workingArea.Height - 24));
		this.StartPosition = (FormStartPosition)1;
		this.Font = new Font("Segoe UI", 10f);
		this.BackColor = Paper;
		Shell();
		this.ClientSize = new Size(Math.Min(1280, Screen.PrimaryScreen.WorkingArea.Width - 20), Math.Min(876, Screen.PrimaryScreen.WorkingArea.Height - 44));
		if (val == null)
		{
			val = delegate
			{
				if (portrait.Tag != null)
				{
					((Image)portrait.Tag).Dispose();
				}
			};
		}
		this.FormClosed += val;
		if (val2 == null)
		{
			val2 = delegate (object s, FormClosingEventArgs e)
			{
				if (!Discard())
				{
					(e).Cancel = true;
				}
			};
		}
		this.FormClosing += val2;
	}

	private void Guard(Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			status.Text = "Stopped: " + ex.Message;
			MessageBox.Show(this, ex.Message, "Editor", 0, (MessageBoxIcon)48);
		}
	}

	private bool Discard()
	{
		if (dirty || save65.Enabled)
		{
			return (int)MessageBox.Show(this, "Discard unapplied edits?", "Unapplied edits", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6;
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
		bool flag3 = (test094.Enabled = flag);
		bool flag5 = (obj3.Enabled = flag3);
		bool enabled = (obj2.Enabled = flag5);
		obj.Enabled = enabled;
		photoId = -2;
	}
}
