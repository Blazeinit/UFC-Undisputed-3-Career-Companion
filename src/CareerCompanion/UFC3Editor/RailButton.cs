using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UFC3Editor;

internal class RailButton : Button
{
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
		((Control)this).Invalidate();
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
			((Component)(object)glow10).Dispose();
		}
		base.Dispose(disposing);
	}

	public RailButton(string label, string icon)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Timer val = new Timer();
		val.Interval = 16;
		glow10 = val;
		((Control)this).Text = label;
		Symbol = icon;
		Timer obj = glow10;
		EventHandler eventHandler = delegate
		{
			level10 = Math.Max(0f, Math.Min(1f, level10 + (over10 ? 0.16f : (-0.16f))));
			if (level10 == 0f || level10 == 1f)
			{
				glow10.Stop();
			}
			((Control)this).Invalidate();
		};
		obj.Tick += eventHandler;
		((ButtonBase)this).FlatStyle = (FlatStyle)0;
		((ButtonBase)this).FlatAppearance.BorderSize = 0;
		((Control)this).Dock = (DockStyle)5;
		((Control)this).Margin = Padding.Empty;
		((Control)this).Cursor = Cursors.Hand;
		this.DoubleBuffered = true;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		bool flag = ((Control)this).ClientRectangle.Contains(((Control)this).PointToClient(Cursor.Position));
		graphics.Clear(Ink.Black);
		graphics.SmoothingMode = (SmoothingMode)4;
		int num = 8;
		bool active = Active;
		if (active || flag || level10 > 0f)
		{
			Color color = (active ? Ink.Red : Color.FromArgb(18 + (int)(22f * level10), 23 + (int)(22f * level10), 31 + (int)(22f * level10)));
			Studio.Plate(graphics, new Rectangle(num, 1, ((Control)this).Width - num - 9, Math.Max(2, ((Control)this).Height - 2)), color, 5);
			if (active)
			{
				Ink.Fill(graphics, Color.White, 8, 4, 3, ((Control)this).Height - 8);
				for (int i = 0; i < 3; i++)
				{
					Ink.Slant(graphics, Color.FromArgb(54, 90, 0, 12), ((Control)this).Width - 40 + i * 9, 5, ((Control)this).Height - 2, 9);
				}
			}
		}
		int num2 = 20;
		Ink.Type(graphics, Symbol, "Segoe MDL2 Assets", 16f, active ? Color.White : Ink.Dim, new Rectangle(num2, 0, 21, ((Control)this).Height), (FontStyle)0, (TextFormatFlags)0);
		Ink.Type(graphics, ((Control)this).Text, "Segoe UI", 14f, (Active || flag) ? Color.White : Color.FromArgb(210, 215, 225), new Rectangle(num2 + 28 + (int)(level10 * 2f), 0, ((Control)this).Width - num2 - 40, ((Control)this).Height), (FontStyle)(Active ? 1 : 0), (TextFormatFlags)0);
		if (((Control)this).Focused && this.ShowFocusCues)
		{
			ControlPaint.DrawFocusRectangle(graphics, ((Control)this).ClientRectangle, Ink.Light, Ink.Black);
		}
	}
}
