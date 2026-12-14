using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UFC3Editor;

/// <summary>
/// A square view of a 2048 × 2048 skin texture. In box mode the user drags a rectangle (Area); in part
/// mode it shows labelled body-part outlines that toggle on click.
/// </summary>
internal class InkCanvas : Control
{
	internal Bitmap Skin;

	internal Action Changed;

	/// <summary>Body-part outlines in texture pixels; null entries are not shown.</summary>
	internal Rectangle[] Guides;

	internal bool[] GuideOn;

	internal string[] GuideNames;

	/// <summary>Called with the index of the outline the user clicked (part mode only).</summary>
	internal Action<int> GuideClicked;

	/// <summary>True to drag a box; false to click body parts.</summary>
	internal bool Drawing = true;

	/// <summary>Text shown when there is no image yet.</summary>
	internal string Placeholder = "";

	private Point anchor;

	internal Rectangle Area { get; set; }

	private Rectangle Canvas
	{
		get
		{
			int num = Math.Min(this.Width, this.Height);
			return new Rectangle((this.Width - num) / 2, (this.Height - num) / 2, num, num);
		}
	}

	internal InkCanvas()
	{
		this.DoubleBuffered = true;
		this.ResizeRedraw = true;
		this.Cursor = Cursors.Cross;
		this.BackColor = Ink.Black;
	}

	private Point ToSkin(Point p)
	{
		Rectangle canvas = Canvas;
		return new Point(Math.Min(2048, Math.Max(0, (p.X - canvas.Left) * 2048 / Math.Max(1, canvas.Width))), Math.Min(2048, Math.Max(0, (p.Y - canvas.Top) * 2048 / Math.Max(1, canvas.Height))));
	}

	private Rectangle ToView(Rectangle r)
	{
		Rectangle canvas = Canvas;
		return new Rectangle(canvas.Left + r.Left * canvas.Width / 2048, canvas.Top + r.Top * canvas.Height / 2048, Math.Max(1, r.Width * canvas.Width / 2048), Math.Max(1, r.Height * canvas.Height / 2048));
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if ((int)e.Button != 1048576 || !Canvas.Contains(e.Location) || Skin == null)
		{
			return;
		}
		if (!Drawing)
		{
			Point pt = ToSkin(e.Location);
			if (Guides == null)
			{
				return;
			}
			for (int i = 0; i < Guides.Length; i++)
			{
				if (Guides[i].Contains(pt))
				{
					GuideClicked?.Invoke(i);
					return;
				}
			}
			return;
		}
		this.Capture = true;
		anchor = ToSkin(e.Location);
		Area = Rectangle.Empty;
		Changed?.Invoke();
		this.Invalidate();
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (!Drawing)
		{
			Point pt = ToSkin(e.Location);
			bool flag = Guides != null && Array.Exists(Guides, (Rectangle g) => g.Contains(pt));
			this.Cursor = (flag ? Cursors.Hand : Cursors.Default);
			return;
		}
		this.Cursor = Cursors.Cross;
		if (this.Capture && (int)e.Button == 1048576)
		{
			Point point = ToSkin(e.Location);
			Area = new Rectangle(Math.Min(point.X, anchor.X), Math.Min(point.Y, anchor.Y), Math.Abs(point.X - anchor.X), Math.Abs(point.Y - anchor.Y));
			Changed?.Invoke();
			this.Invalidate();
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		this.Capture = false;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Rectangle canvas = Canvas;
		Graphics graphics = e.Graphics;
		if (Skin == null)
		{
			if (!string.IsNullOrEmpty(Placeholder))
			{
				TextRenderer.DrawText(graphics, Placeholder, this.Font, canvas, Ink.Dim, TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
			}
			return;
		}
		graphics.InterpolationMode = (InterpolationMode)7;
		graphics.DrawImage(Skin, canvas);
		if (!Drawing && Guides != null)
		{
			using Font font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
			for (int i = 0; i < Guides.Length; i++)
			{
				if (Guides[i].Width <= 0)
				{
					continue;
				}
				bool flag = GuideOn != null && i < GuideOn.Length && GuideOn[i];
				Rectangle rect = ToView(Guides[i]);
				using (Pen pen = new Pen(flag ? Ink.Gold : Color.FromArgb(140, Ink.Dim), flag ? 2f : 1f))
				{
					if (!flag)
					{
						pen.DashStyle = (DashStyle)1;
					}
					graphics.DrawRectangle(pen, rect);
				}
				if (GuideNames != null && i < GuideNames.Length && rect.Width > 40)
				{
					string text = GuideNames[i];
					Size size = TextRenderer.MeasureText(text, font);
					Rectangle rectangle = new Rectangle(rect.Left + 3, rect.Top + 3, Math.Min(rect.Width - 6, size.Width + 6), size.Height + 2);
					using (SolidBrush brush = new SolidBrush(Color.FromArgb(flag ? 210 : 150, 12, 12, 14)))
					{
						graphics.FillRectangle(brush, rectangle);
					}
					TextRenderer.DrawText(graphics, text, font, rectangle, flag ? Ink.Gold : Ink.Light, TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
				}
			}
		}
		if (!Drawing || Area.Width <= 0 || Area.Height <= 0)
		{
			return;
		}
		using Pen pen2 = new Pen(Ink.Gold, 2f);
		graphics.DrawRectangle(pen2, ToView(Area));
	}
}
