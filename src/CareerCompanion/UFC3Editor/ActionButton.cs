using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UFC3Editor;

internal class ActionButton : Button
{
	private bool hover;

	private bool down;

	public ActionButton()
	{
		this.DoubleBuffered = true;
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		hover = true;
		this.Invalidate();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		hover = (down = false);
		this.Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		down = true;
		this.Invalidate();
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		down = false;
		this.Invalidate();
	}

	/// <summary>Short labels are drawn in broadcast capitals; long sentences keep normal text.</summary>
	private bool Broadcast => this.Text.Length <= 30 && Theme.Heading.Embedded;

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.Clear((this.Parent == null) ? Ink.Page : this.Parent.BackColor);
		bool primary = this.BackColor == Ink.Red;
		Color color = ((!this.Enabled) ? Ink.Card : (down ? ControlPaint.Dark(this.BackColor, 0.15f) : (hover ? ControlPaint.Light(this.BackColor, primary ? 0.25f : 0.35f) : this.BackColor)));
		Ink.Fill(graphics, color, 0, 0, this.Width, this.Height);
		if (this.Enabled)
		{
			// A thin red base line marks every button; hover lights it up.
			Ink.Fill(graphics, primary ? Color.FromArgb(255, 70, 70) : (hover ? Ink.Red : Color.FromArgb(80, 80, 90)), 0, this.Height - 2, this.Width, 2);
			if (primary)
			{
				Theme.FillStrap(graphics, Color.FromArgb(40, 0, 0, 0), new RectangleF(this.Width - 26, 0f, 40f, this.Height - 2), 10f);
			}
		}
		Padding padding = this.Padding;
		Rectangle rectangle = new Rectangle(8 + padding.Left, down ? 1 : 0, this.Width - 16 - padding.Horizontal, this.Height - 2);
		Color ink = (this.Enabled ? this.ForeColor : Color.FromArgb(110, 110, 118));
		if (Broadcast)
		{
			float size = Math.Max(13f, Math.Min(16f, this.Font.SizeInPoints * 1.7f));
			Theme.Text(graphics, this.Text.ToUpperInvariant(), Theme.Heading, size, ink, rectangle, ((int)this.TextAlign == 16) ? StringAlignment.Near : StringAlignment.Center, 0.6f);
		}
		else
		{
			TextRenderer.DrawText(graphics, this.Text, this.Font, rectangle, ink, (TextFormatFlags)(0x8824 | (((int)this.TextAlign != 16) ? 1 : 0)));
		}
		if (this.Focused && this.ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, new Rectangle(2, 2, this.Width - 5, this.Height - 6), Ink.Light, color);
		}
	}
}
