using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UFC3Editor;

internal class Action09 : Button
{
	private bool hover;

	private bool down;

	public Action09()
	{
		this.DoubleBuffered = true;
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		hover = true;
		((Control)this).Invalidate();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		hover = (down = false);
		((Control)this).Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		down = true;
		((Control)this).Invalidate();
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		down = false;
		((Control)this).Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Invalid comparison between Unknown and I4
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = (SmoothingMode)4;
		graphics.Clear((((Control)this).Parent == null) ? Ink.Page : ((Control)this).Parent.BackColor);
		Color color = ((!((Control)this).Enabled) ? Ink.Card : (down ? ControlPaint.Dark(((Control)this).BackColor, 0.15f) : (hover ? ControlPaint.Light(((Control)this).BackColor, 0.2f) : ((Control)this).BackColor)));
		Studio.Plate(graphics, new Rectangle(0, 0, ((Control)this).Width - 1, ((Control)this).Height - 1), color, 3);
		if (((Control)this).Enabled)
		{
			Ink.Fill(graphics, Color.FromArgb(hover ? 85 : 30, Color.White), 3, 0, Math.Max(0, ((Control)this).Width - 7), 1);
			if (((Control)this).BackColor == Ink.Red)
			{
				Ink.Fill(graphics, Studio.Hot, 0, 3, 3, Math.Max(0, ((Control)this).Height - 7));
			}
		}
		Padding padding = ((Control)this).Padding;
		int x = 4 + padding.Left;
		int y = (down ? 1 : 0);
		int num = ((Control)this).Width - 8;
		Padding padding2 = ((Control)this).Padding;
		Rectangle rectangle = new Rectangle(x, y, num - padding2.Horizontal, ((Control)this).Height);
		TextRenderer.DrawText((IDeviceContext)(object)graphics, ((Control)this).Text, ((Control)this).Font, rectangle, ((Control)this).Enabled ? ((Control)this).ForeColor : Ink.Dim, (TextFormatFlags)(0x8824 | (((int)((ButtonBase)this).TextAlign != 16) ? 1 : 0)));
		if (((Control)this).Focused && this.ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, new Rectangle(3, 3, ((Control)this).Width - 7, ((Control)this).Height - 7), Ink.Light, color);
		}
	}
}
