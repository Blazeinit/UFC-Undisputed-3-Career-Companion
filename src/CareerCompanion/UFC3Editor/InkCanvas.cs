using System;
using System.Drawing;
using System.Windows.Forms;

namespace UFC3Editor;

internal class InkCanvas : Control
{
	internal Bitmap Skin;

	internal Action Changed;

	private Point anchor;

	internal Rectangle Area { get; set; }

	private Rectangle Canvas
	{
		get
		{
			int num = Math.Min(((Control)this).Width, ((Control)this).Height);
			return new Rectangle((((Control)this).Width - num) / 2, (((Control)this).Height - num) / 2, num, num);
		}
	}

	internal InkCanvas()
	{
		this.DoubleBuffered = true;
		this.ResizeRedraw = true;
		((Control)this).Cursor = Cursors.Cross;
		((Control)this).BackColor = Ink.Black;
	}

	private Point ToSkin(Point p)
	{
		Rectangle canvas = Canvas;
		return new Point(Math.Min(2048, Math.Max(0, (p.X - canvas.Left) * 2048 / canvas.Width)), Math.Min(2048, Math.Max(0, (p.Y - canvas.Top) * 2048 / canvas.Height)));
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		base.OnMouseDown(e);
		if ((int)e.Button == 1048576 && Canvas.Contains(e.Location))
		{
			((Control)this).Capture = true;
			anchor = ToSkin(e.Location);
			Area = Rectangle.Empty;
			Changed();
			((Control)this).Invalidate();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		base.OnMouseMove(e);
		if (((Control)this).Capture && (int)e.Button == 1048576)
		{
			Point point = ToSkin(e.Location);
			Area = new Rectangle(Math.Min(point.X, anchor.X), Math.Min(point.Y, anchor.Y), Math.Abs(point.X - anchor.X), Math.Abs(point.Y - anchor.Y));
			Changed();
			((Control)this).Invalidate();
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		((Control)this).Capture = false;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		Rectangle canvas = Canvas;
		if (Skin == null)
		{
			return;
		}
		e.Graphics.DrawImage((Image)(object)Skin, canvas);
		if (Area.Width <= 0 || Area.Height <= 0)
		{
			return;
		}
		Pen val = new Pen(Ink.Gold, 2f);
		try
		{
			e.Graphics.DrawRectangle(val, canvas.Left + Area.Left * canvas.Width / 2048, canvas.Top + Area.Top * canvas.Height / 2048, Math.Max(1, Area.Width * canvas.Width / 2048), Math.Max(1, Area.Height * canvas.Height / 2048));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
