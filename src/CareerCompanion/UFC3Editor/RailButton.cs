using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UFC3Editor;

internal class RailButton : Button
{
	/// <summary>Shown in gold: something is waiting here.</summary>
	internal bool Notice;

	public bool Active;

	public string Symbol;

	private readonly Timer glow10;

	private float level10;

	private bool over10;

	private void Hover10(bool on)
	{
		over10 = on;
		if (SystemInformation.IsMenuAnimationEnabled)
		{
			glow10.Start();
			return;
		}
		level10 = (on ? 1 : 0);
		this.Invalidate();
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		Hover10(on: true);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		Hover10(on: false);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			(glow10).Dispose();
		}
		base.Dispose(disposing);
	}

	public RailButton(string label, string icon)
	{
		Timer val = new Timer();
		val.Interval = 16;
		glow10 = val;
		this.Text = label;
		Symbol = icon;
		Timer obj = glow10;
		EventHandler eventHandler = delegate
		{
			level10 = Math.Max(0f, Math.Min(1f, level10 + (over10 ? 0.16f : (-0.16f))));
			if (level10 == 0f || level10 == 1f)
			{
				glow10.Stop();
			}
			this.Invalidate();
		};
		obj.Tick += eventHandler;
		this.FlatStyle = 0;
		this.FlatAppearance.BorderSize = 0;
		this.Dock = (DockStyle)5;
		this.Margin = Padding.Empty;
		this.Cursor = Cursors.Hand;
		this.DoubleBuffered = true;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		bool hot = this.ClientRectangle.Contains(this.PointToClient(Cursor.Position));
		graphics.Clear(Ink.Black);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		int top = 2;
		int height = Math.Max(2, this.Height - 4);
		if (Active)
		{
			// Selected page: a red strap with a white edge, like a broadcast name bar.
			Theme.FillStrap(graphics, Ink.Red, new RectangleF(-12f, top, this.Width - 4, height), 12f);
			Ink.Fill(graphics, Color.White, 0, top, 4, height);
		}
		else if (hot || level10 > 0f)
		{
			int shade = 20 + (int)(14f * level10);
			Ink.Fill(graphics, Color.FromArgb(shade, shade, shade + 4), 0, top, this.Width - 10, height);
			Ink.Fill(graphics, Ink.Red, 0, top, 3, height);
		}
		Color text = ((Active || hot) ? Color.White : (Notice ? Ink.Gold : Color.FromArgb(214, 214, 220)));
		Ink.Type(graphics, Symbol, "Segoe MDL2 Assets", 15f, Active ? Color.White : (Notice ? Ink.Gold : Ink.Dim), new Rectangle(18, 0, 22, this.Height), 0, 0);
		string label = this.Text;
		string hint = "";
		int gap = label.IndexOf("   ", StringComparison.Ordinal);
		if (gap > 0)
		{
			hint = label.Substring(gap).Trim().Trim('/').Trim();
			label = label.Substring(0, gap);
		}
		float size = ((this.Height >= 30) ? 17f : 15f);
		Theme.Text(graphics, label.ToUpperInvariant(), Theme.Heading, size, text, new RectangleF(48 + level10 * 2f, 0f, this.Width - 60, this.Height), StringAlignment.Near, 0.6f);
		if (hint.Length > 0)
		{
			using Font small = new Font("Segoe UI", 8f);
			TextRenderer.DrawText(graphics, hint, small, new Rectangle(0, 0, this.Width - 18, this.Height), Active ? Color.White : Color.FromArgb(120, 120, 130), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
		if (this.Focused && this.ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, this.ClientRectangle, Ink.Light, Ink.Black);
		}
	}
}
