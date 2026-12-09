using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace UFC3Editor;

internal class Banner : Panel
{
	internal Season Record;

	private Bitmap[] pics = (Bitmap[])(object)new Bitmap[3];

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
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected O, but got Unknown
			if (current == value)
			{
				return;
			}
			current = value;
			if (portrait != null)
			{
				((Image)portrait).Dispose();
			}
			portrait = ((value == null) ? null : Portrait.For(value));
			foreach (Control item in (ArrangedElementCollection)((Control)this).Controls)
			{
				Control val = item;
				val.Left = ((portrait == null) ? 27 : 145) + ((val.Tag is int) ? ((int)val.Tag) : 0);
			}
		}
	}

	public Banner()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		this.DoubleBuffered = true;
		this.ResizeRedraw = true;
		((Control)this).Dock = (DockStyle)5;
		((Control)this).Margin = Padding.Empty;
	}

	public void LoadArt(string root, int[] ids)
	{
		for (int i = 0; i < 3; i++)
		{
			if (pics[i] != null)
			{
				((Image)pics[i]).Dispose();
			}
			pics[i] = Art.Read(root, ids[i]);
		}
		((Control)this).Invalidate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && portrait != null)
		{
			((Image)portrait).Dispose();
		}
		if (disposing)
		{
			Bitmap[] array = pics;
			foreach (Bitmap val in array)
			{
				if (val != null)
				{
					((Image)val).Dispose();
				}
			}
		}
		base.Dispose(disposing);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		int width = ((Control)this).Width;
		int height = ((Control)this).Height;
		if (width >= 5 && height >= 5)
		{
			graphics.SmoothingMode = (SmoothingMode)4;
			graphics.InterpolationMode = (InterpolationMode)7;
			Studio.Backdrop(graphics, new Rectangle(width / 4, 0, width - width / 4, height));
			Studio.Fade(graphics, new Rectangle(0, 0, width * 3 / 4, height), Ink.Black, Color.FromArgb(0, Ink.Black), 0f);
			Studio.Fade(graphics, new Rectangle(0, 0, width / 2, height), Ink.Black, Color.FromArgb(0, Ink.Black), 0f);
			Studio.Fade(graphics, new Rectangle(0, height / 2, width, height - height / 2), Color.Transparent, Color.FromArgb(170, 6, 7, 10), 90f);
			Ink.Slant(graphics, Color.FromArgb(185, 202, 12, 35), width - 40, 130, height, 54);
			Ink.Slant(graphics, Color.FromArgb(230, 248, 35, 58), width - 52, 5, height, 54);
			int num = ((portrait == null) ? 27 : 145);
			if (portrait != null)
			{
				Ink.Slant(graphics, Color.FromArgb(116, 11, 28), 0, 135, height, 47);
				Ink.Slant(graphics, Ink.Red, 122, 5, height, 47);
				int num2 = height - 6;
				graphics.DrawImage((Image)(object)portrait, new Rectangle(4, 6, num2, num2));
				Studio.Fade(graphics, new Rectangle(0, height - 17, 137, 17), Color.Transparent, Color.FromArgb(185, Ink.Black), 90f);
			}
			string text = ((Current == null) ? "CAREER COMPANION" : ((Current.Record != null) ? ("ROSTER CAREER     /     SLOT " + Current.Slot.ToString("000")) : ((Current.Pending ? "SETUP PENDING" : (Current.Career ? "CAREER" : "CREATED FIGHTER")) + "     /     SLOT " + Directory.GetParent(Current.PathName).Name.Split(new char[1] { '_' })[2])));
			Ink.Fill(graphics, Studio.Hot, num, 18, 19, 3);
			Ink.Type(graphics, text, "Segoe UI", 12f, Ink.Light, new Rectangle(num + 28, 7, 260, 25), (FontStyle)1, (TextFormatFlags)0);
			Studio.Display(graphics, (Current == null) ? "SELECT FIGHTER" : Current.Name.ToUpperInvariant(), new Rectangle(num, 37, width * 2 / 3 - num - 20, 44), Color.White);
			if (Pending)
			{
				Ink.Type(graphics, "UNSAVED CHANGES", "Segoe UI", 11f, Ink.Gold, new Rectangle(num + 300, 7, width - num - 550, 25), (FontStyle)1, (TextFormatFlags)0);
			}
			if (Current != null && Current.Career && Record != null && width > 760)
			{
				int num3 = width - 224;
				Studio.Fade(graphics, new Rectangle(num3 - 35, 0, 280, height), Color.Transparent, Color.FromArgb(220, Ink.Black), 0f);
				Ink.Slant(graphics, Color.FromArgb(209, 9, 12, 18), num3 - 16, 252, height, 35);
				Ink.Slant(graphics, Studio.Hot, num3 - 22, 3, height, 35);
				Ink.Type(graphics, "RECORD     /     W  -  L  -  D", "Segoe UI", 11f, Ink.Light, new Rectangle(num3, 21, 200, 18), (FontStyle)1, (TextFormatFlags)0);
				Studio.Display(graphics, Record.w + " - " + Record.l + " - " + Record.draw, new Rectangle(num3, 46, 185, 36), Color.White);
				Ink.Type(graphics, "SEASON " + (Record.year + 1) + ((Record.wins == 0) ? "" : "     /     ") + ((Record.wins == 0) ? "" : (Record.wins + " STRAIGHT WINS")), "Segoe UI", 12f, Ink.Gold, new Rectangle(num3, 90, 220, 22), (FontStyle)1, (TextFormatFlags)0);
			}
			Ink.Fill(graphics, Color.FromArgb(68, 74, 87), 0, height - 1, width, 1);
		}
	}
}
