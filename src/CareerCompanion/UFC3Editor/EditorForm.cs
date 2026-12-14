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

	private const int HotkeyId = 17713;

	private readonly List<CareerRecord> careers;

	private readonly Timer scanTimer;

	private string snapshot;

	private string pendingScan;

	private string scanWarning;

	private FlowLayoutPanel library;

	private TextBox libraryFilter;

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

	private Button liveRatingsButton;

	private Button unlockBodyButton;

	private Button relockBodyButton;

	private Button originalOptionsButton;

	private Label edition;

	private CheckBox[] switches;

	private NumericUpDown startAge;

	private Label realismRecord;

	private Label realismSummary;

	private Label realismPreview;

	private Button applyRealismButton;

	private Button saveRealismButton;

	private bool readingRealism;

	private string ruleFile;

	private string storedRealism;

	private HashSet<string> appliedRealism;

	private RailButton[] nav;

	private TextBox[] values;

	private bool syncing;

	private Button pickDonor;

	private SmoothPanel campBoard;

	private SaveWatch saveWatch;

	private SmoothPanel bioPanel;

	private SmoothPanel metricsPanel;

	private SmoothPanel breakdownPanel;

	private Label tracking;

	private Label trackingNote;

	private DataGridView fightHistory;

	private Button storyButton;

	private Button reviewRealismButton;

	private CheckBox autoTrack;

	private Bitmap facePhoto;

	private Season careerSeason;

	private string storyText;

	private string storyFile;

	private string watchText;

	private int careerFights;

	private int startingAge;

	private FighterProfile profile = new FighterProfile();

	private static readonly Color Mint = Color.FromArgb(103, 222, 177);

	private SmoothPanel debutPanel;

	private Label historyTitle;

	private Button viewCardButton;

	private Button pressButton;

	private bool showingCard;

	private int cardRow;

	private Bitmap cardOpponentPhoto;

	private string cardOpponent;

	private Timer cardMotion;

	private float cardPhase;

	private long cardStart;

	private Bitmap opponentPhoto;

	private int photoId;

	private Matchup booking;

	private Buzz answering;

	private SocialStore social;

	private List<Buzz> timeline;

	private Dictionary<string, string> drafts;

	private TextBox composer;

	private Label counter;

	private Label handleLabel;

	private Label feedInfo;

	private Button postButton;

	private FlowLayoutPanel feed;

	private SmoothPanel profileCard;

	private string anchorDate;

	private string playerName;

	private string socialFile;

	private int followerCount;

	private static Color[] accents = new Color[5]
	{
		Color.FromArgb(61, 105, 149),
		Color.FromArgb(127, 63, 104),
		Color.FromArgb(68, 114, 99),
		Color.FromArgb(128, 88, 54),
		Color.FromArgb(95, 78, 152)
	};

	private Button signing;

	private bool hotkeysRegistered;

	private bool overlayOn;

	private RailButton hudButton;

	private OverlayWindow overlayForm;

	private IntPtr gameWindow;

	private int overlayPage;

	private string overlayFile;

	private string overlayTopPost;

	private Buzz overlayReplyTo;

	private bool overlayCompact;

	private bool gamepadOn;

	private Button compactButton;

	private readonly Timer overlayFade;

	private readonly Timer overlayNotice;

	private readonly Stopwatch overlayFadeClock;

	private int gamepadPrior;

	private FanRoom room;

	private string replyModel;

	private Button replyModeButton;

	private bool replyBusy;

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
		appliedRealism = new HashSet<string>();
		nav = new RailButton[14];
		values = new TextBox[22];
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		campBoard = smoothPanel;
		saveWatch = new SaveWatch();
		fightHistory = Grid();
		storyText = "";
		storyFile = "";
		watchText = "";
		cardOpponent = "";
		Timer val5 = new Timer();
		val5.Interval = 16;
		cardMotion = val5;
		cardPhase = 1f;
		photoId = -1;
		timeline = new List<Buzz>();
		drafts = new Dictionary<string, string>();
		anchorDate = "";
		playerName = "";
		socialFile = "";
		overlayFile = "";
		overlayTopPost = "";
		Timer val6 = new Timer();
		val6.Interval = 16;
		overlayFade = val6;
		Timer val7 = new Timer();
		val7.Interval = 8000;
		overlayNotice = val7;
		overlayFadeClock = new Stopwatch();
		replyModel = "";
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
		this.Text = AppInfo.Name + " v" + AppInfo.Display;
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

	/// <summary>
	/// Asks before throwing away edits, but only real ones: the edit flags are also raised by controls
	/// refreshing themselves, so this builds what Save would write and asks only if it differs from the files.
	/// </summary>
	private bool Discard()
	{
		bool flag = PendingFighterEdits();
		bool flag2 = PendingBackgroundEdits();
		if (!flag)
		{
			fighterDirty = false;
		}
		if (!flag2)
		{
			bgDirty = false;
		}
		if (flag || flag2 || saveRealismButton.Enabled)
		{
			string text = string.Join(", ", new string[3]
			{
				flag ? ("changes to " + ((fighter == null) ? "the fighter" : fighter.Name)) : null,
				flag2 ? "new-career ratings" : null,
				saveRealismButton.Enabled ? "realism rules" : null
			}.Where((string x) => x != null));
			return (int)MessageBox.Show(this, "You have unsaved " + text + ". Discard them?", "Unsaved edits", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6;
		}
		return true;
	}

	/// <summary>True when there are edits that saving would actually write; never commits a cell being typed in.</summary>
	private bool HasRealEdits()
	{
		return PendingFighterEdits(endEdit: false) || PendingBackgroundEdits(endEdit: false) || saveRealismButton.Enabled;
	}

	/// <summary>True when saving the fighter now would change a file (invalid entries count as pending).</summary>
	private bool PendingFighterEdits(bool endEdit = true)
	{
		if (!fighterDirty || fighter == null || stats.Rows.Count != 22)
		{
			return false;
		}
		if (!endEdit && (stats.IsCurrentCellInEditMode || tech.IsCurrentCellInEditMode))
		{
			return true;
		}
		try
		{
			if (endEdit)
			{
				stats.EndEdit();
				tech.EndEdit();
			}
			int[] array = (from DataGridViewRow r in stats.Rows
				select Cell(r, 1, 255)).ToArray();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (DataGridViewRow item in tech.Rows)
			{
				dictionary[(int)item.Cells[0].Value] = Cell(item, 3, 3);
			}
			Dictionary<string, byte[]> dictionary2 = fighter.Edit(array, (int)actions.Value, dictionary, moves, importing);
			if (pendingCamps != null)
			{
				camps.Apply(dictionary2[fighter.PathName], pendingCamps);
			}
			Dictionary<string, byte[]> dictionary3 = fighter.Expected();
			return fighter.Output(dictionary2).Any((KeyValuePair<string, byte[]> kv) => !dictionary3.TryGetValue(kv.Key, out var value) || !Binary.Same(value, kv.Value));
		}
		catch (Exception)
		{
			return true;
		}
	}

	/// <summary>True when saving the new-career ratings (and caps) now would change a file.</summary>
	private bool PendingBackgroundEdits(bool endEdit = true)
	{
		if (!bgDirty || bgSource == null || background.Rows.Count != 22)
		{
			return false;
		}
		if (!endEdit && background.IsCurrentCellInEditMode)
		{
			return true;
		}
		try
		{
			if (endEdit)
			{
				background.EndEdit();
			}
			byte[] array = (byte[])bgSource.Clone();
			for (int i = 0; i < 22; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					Binary.Put32(array, 16 + (i * 9 + j) * 4, Cell(background.Rows[i], j + 1, 255));
				}
			}
			if (!Binary.Same(array, bgSource))
			{
				return true;
			}
			if (!useCap.Checked || paramSource == null)
			{
				return false;
			}
			byte[] array2 = (byte[])paramSource.Clone();
			for (int k = 40; k <= 148; k += 4)
			{
				Binary.Put32(array2, k, (int)cap.Value);
			}
			for (int l = 2340; l <= 2368; l += 4)
			{
				Binary.Put32(array2, l, (int)cap.Value);
			}
			return !Binary.Same(array2, paramSource);
		}
		catch (Exception)
		{
			return true;
		}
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
		Button obj = liveRatingsButton;
		Button obj2 = unlockBodyButton;
		Button obj3 = relockBodyButton;
		bool flag3 = (originalOptionsButton.Enabled = flag);
		bool flag5 = (obj3.Enabled = flag3 || Binary.Reborn(root));
		bool enabled = (obj2.Enabled = flag5);
		obj.Enabled = enabled;
		// The original-Options test works around a Recomp 1.2.2 menu issue; newer builds don't need it.
		originalOptionsButton.Visible = flag && !RecompConfig.Supports(root, RecompConfig.CareerFightsKey);
		// Promotions and 3D arenas patch the native Recomp only.
		if (nav[12] != null)
		{
			nav[12].Enabled = flag;
			TableLayoutPanel rail = (TableLayoutPanel)nav[12].Parent;
			rail.RowStyles[rail.GetRow(nav[12])].Height = (flag ? rail.RowStyles[rail.GetRow(nav[7])].Height : 0f);
		}
		if (!flag && tabs.SelectedIndex == 12)
		{
			tabs.SelectedIndex = 9;
		}
		photoId = -2;
	}
}
