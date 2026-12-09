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

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = (SmoothingMode)4;
		graphics.Clear((this.Parent == null) ? Ink.Page : this.Parent.BackColor);
		Color color = ((!this.Enabled) ? Ink.Card : (down ? ControlPaint.Dark(this.BackColor, 0.15f) : (hover ? ControlPaint.Light(this.BackColor, 0.2f) : this.BackColor)));
		Studio.Plate(graphics, new Rectangle(0, 0, this.Width - 1, this.Height - 1), color, 3);
		if (this.Enabled)
		{
			Ink.Fill(graphics, Color.FromArgb(hover ? 85 : 30, Color.White), 3, 0, Math.Max(0, this.Width - 7), 1);
			if (this.BackColor == Ink.Red)
			{
				Ink.Fill(graphics, Studio.Hot, 0, 3, 3, Math.Max(0, this.Height - 7));
			}
		}
		Padding padding = this.Padding;
		int x = 4 + padding.Left;
		int y = (down ? 1 : 0);
		int num = this.Width - 8;
		Padding padding2 = this.Padding;
		Rectangle rectangle = new Rectangle(x, y, num - padding2.Horizontal, this.Height);
		TextRenderer.DrawText(graphics, this.Text, this.Font, rectangle, this.Enabled ? this.ForeColor : Ink.Dim, (TextFormatFlags)(0x8824 | (((int)this.TextAlign != 16) ? 1 : 0)));
		if (this.Focused && this.ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, new Rectangle(3, 3, this.Width - 7, this.Height - 7), Ink.Light, color);
		}
	}
}
