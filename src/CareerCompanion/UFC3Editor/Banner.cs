using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace UFC3Editor;

internal class Banner : Panel
{
	internal Season Record;

	private Bitmap[] pics = new Bitmap[3];

	private Fighter current;

	private Bitmap portrait;

	public bool Pending;

	public Fighter Current
	{
		get
		{
			return current;
		}
		set
		{
			if (current == value)
			{
				return;
			}
			current = value;
			if (portrait != null)
			{
				portrait.Dispose();
			}
			portrait = ((value == null) ? null : Portrait.For(value));
			foreach (Control item in (ArrangedElementCollection)this.Controls)
			{
				Control val = item;
				val.Left = ((portrait == null) ? 27 : 165) + ((val.Tag is int) ? ((int)val.Tag) : 0);
			}
		}
	}

	public Banner()
	{
		this.DoubleBuffered = true;
		this.ResizeRedraw = true;
		this.Dock = (DockStyle)5;
		this.Margin = Padding.Empty;
	}

	public void LoadArt(string root, int[] ids)
	{
		for (int i = 0; i < 3; i++)
		{
			if (pics[i] != null)
			{
				pics[i].Dispose();
			}
			pics[i] = Art.Read(root, ids[i]);
		}
		this.Invalidate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && portrait != null)
		{
			portrait.Dispose();
		}
		if (disposing)
		{
			Bitmap[] array = pics;
			foreach (Bitmap val in array)
			{
				if (val != null)
				{
					val.Dispose();
				}
			}
		}
		base.Dispose(disposing);
	}

	/// <summary>Nickname, division and hometown from the fighter's Companion profile.</summary>
	internal FighterProfile Profile;

	/// <summary>Booked opponent, if the save has one.</summary>
	internal string NextOpponent;

	/// <summary>Scheduled career length in fights, 0 if unknown.</summary>
	internal int CareerFights;

	internal int StartingAge;

	internal const int BannerHeight = 158;

	internal const int ButtonTop = 116;

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = this.Width;
		int height = this.Height;
		if (width < 5 || height < 5)
		{
			return;
		}
		graphics.SmoothingMode = (SmoothingMode)4;
		graphics.InterpolationMode = (InterpolationMode)7;
		graphics.Clear(Ink.Black);
		// Arena behind, fading to black on the left so the name reads cleanly.
		Studio.Backdrop(graphics, new Rectangle(width / 4, 0, width - width / 4, height));
		Studio.Fade(graphics, new Rectangle(0, 0, width * 3 / 4, height), Ink.Black, Color.FromArgb(0, Ink.Black), 0f);
		Studio.Fade(graphics, new Rectangle(0, 0, width / 2, height), Ink.Black, Color.FromArgb(0, Ink.Black), 0f);
		Studio.Fade(graphics, new Rectangle(0, height / 2, width, height - height / 2), Color.Transparent, Color.FromArgb(190, 4, 4, 6), 90f);
		int x = ((portrait == null) ? 27 : 165);
		if (portrait != null)
		{
			Theme.FillStrap(graphics, Color.FromArgb(70, 0, 0), new RectangleF(-50f, 0f, 205f, height), 46f);
			int size = height - 4;
			GraphicsState state = graphics.Save();
			using (GraphicsPath clip = Theme.Strap(new RectangleF(-50f, 0f, 200f, height), 46f))
			{
				graphics.SetClip(clip);
				graphics.DrawImage(portrait, new Rectangle(-4, 4, size, size));
				Studio.Fade(graphics, new Rectangle(0, height - 30, 160, 30), Color.Transparent, Color.FromArgb(200, Ink.Black), 90f);
			}
			graphics.Restore(state);
			Theme.FillStrap(graphics, Ink.Red, new RectangleF(150f - 46f + 0f, 0f, 52f, height), 46f);
			Theme.FillStrap(graphics, Ink.Black, new RectangleF(150f - 46f + 6f, 0f, 52f, height), 46f);
		}
		FighterProfile profile = Profile ?? new FighterProfile();
		bool career = Current != null && Current.Career && Record != null;
		bool tape = career && width > 820;
		int nameRight = (tape ? (width - 330) : (width - 40));
		// Eyebrow: division, hometown and save slot.
		List<string> facts = new List<string>();
		if (Current == null)
		{
			facts.Add("Career Companion");
		}
		else
		{
			if (profile.Division.Length > 0)
			{
				facts.Add(profile.Division);
			}
			if (profile.Hometown.Length > 0)
			{
				facts.Add(profile.Hometown);
			}
			if (Current.Record != null)
			{
				facts.Add("Roster career");
				facts.Add("Slot " + Current.Slot.ToString("000"));
			}
			else
			{
				facts.Add(Current.Pending ? "Setup pending" : (Current.Career ? "Career" : "Created fighter"));
				facts.Add("Slot " + Directory.GetParent(Current.PathName).Name.Split(new char[1] { '_' })[2]);
			}
		}
		Theme.Eyebrow(graphics, string.Join("    /    ", facts), x, 14, nameRight - x, Ink.Light);
		if (Pending)
		{
			float chip = Theme.Measure(graphics, "UNSAVED CHANGES", Theme.Heading, 13f) + 18f;
			Theme.FillStrap(graphics, Ink.Gold, new RectangleF(nameRight - chip, 12f, chip, 20f), 6f);
			Theme.Text(graphics, "UNSAVED CHANGES", Theme.Heading, 13f, Ink.Black, new RectangleF(nameRight - chip, 12f, chip, 20f), StringAlignment.Center);
		}
		// Nickname above the name, the way a ring announcer reads it.
		int nameTop = 38;
		if (Current != null && profile.Nickname.Length > 0)
		{
			Theme.Text(graphics, "\u201c" + profile.Nickname.ToUpperInvariant() + "\u201d", Theme.Display, 21f, Ink.Gold, new RectangleF(x, 36f, nameRight - x, 24f));
			nameTop = 60;
		}
		string name = ((Current == null) ? "CHOOSE YOUR FIGHTER" : Current.Name.ToUpperInvariant());
		Studio.Display(graphics, name, new Rectangle(x - 2, nameTop, nameRight - x, ButtonTop - nameTop - ((nameTop == 38) ? 6 : 8)), Color.White);
		if (tape)
		{
			DrawTape(graphics, width, height);
		}
		Ink.Fill(graphics, Ink.Red, 0, height - 2, width, 2);
	}

	/// <summary>The tale-of-the-tape block on the right: record, streak, season and next opponent.</summary>
	private void DrawTape(Graphics g, int width, int height)
	{
		int left = width - 310;
		Theme.FillStrap(g, Color.FromArgb(232, 10, 10, 12), new RectangleF(left - 30, 0f, 360f, height), 34f);
		Theme.FillStrap(g, Ink.Red, new RectangleF(left - 36, 0f, 40f, height), 34f);
		Theme.FillStrap(g, Color.FromArgb(232, 10, 10, 12), new RectangleF(left - 30, 0f, 40f, height), 34f);
		int x = left + 8;
		Theme.Text(g, "PRO RECORD", Theme.Label, 13f, Ink.Dim, new RectangleF(x, 10f, 150f, 18f), StringAlignment.Near, 1f);
		Theme.Text(g, "W  -  L  -  D", Theme.Label, 13f, Ink.Dim, new RectangleF(x + 140, 10f, 140f, 18f), StringAlignment.Far, 1f);
		Theme.Text(g, Record.w + "-" + Record.l + "-" + Record.draw, Theme.Display, 54f, Color.White, new RectangleF(x - 2, 26f, 290f, 56f));
		int y = 88;
		int cell = 96;
		string[] labels = new string[3] { "STREAK", "SEASON", "AGE" };
		string[] values = new string[3]
		{
			(Record.n == 0) ? "DEBUT" : StreakText(),
			(Record.year + 1) + ((CareerFights > 0) ? (" / " + CareerFights / 4) : ""),
			(StartingAge + Record.year).ToString()
		};
		for (int i = 0; i < 3; i++)
		{
			int cx = x + i * cell;
			Ink.Fill(g, Ink.Line, cx, y, 1, 26);
			Theme.Text(g, labels[i], Theme.Label, 12f, Ink.Dim, new RectangleF(cx + 8, y - 2, cell - 10, 14f), StringAlignment.Near, 1f);
			Color color = ((i != 0 || Record.n == 0) ? Ink.Light : ((Record.wins > 0) ? Color.FromArgb(103, 222, 177) : Studio.Hot));
			Theme.Text(g, values[i], Theme.Display, 20f, color, new RectangleF(cx + 8, y + 10, cell - 10, 20f));
		}
		if (!string.IsNullOrEmpty(NextOpponent))
		{
			Ink.Fill(g, Color.FromArgb(150, Ink.Red), x - 6, height - 34, 300, 24);
			Theme.Text(g, "UP NEXT", Theme.Heading, 14f, Color.White, new RectangleF(x + 2, height - 34, 70f, 24f), StringAlignment.Near, 1f);
			Theme.Text(g, NextOpponent.ToUpperInvariant(), Theme.Display, 17f, Color.White, new RectangleF(x + 74, height - 34, 216f, 24f));
		}
	}

	private string StreakText()
	{
		if (Record.wins > 0)
		{
			return "W" + Record.wins;
		}
		// Count the losing or drawing run from the most recent result.
		string[] recent = (Record.recent ?? "").Split(new string[1] { "    " }, StringSplitOptions.RemoveEmptyEntries);
		if (recent.Length == 0)
		{
			return "—";
		}
		string last = recent[recent.Length - 1].Substring(0, 1);
		int run = 0;
		for (int i = recent.Length - 1; i >= 0 && recent[i].StartsWith(last, StringComparison.Ordinal); i--)
		{
			run++;
		}
		return last + run;
	}
}
