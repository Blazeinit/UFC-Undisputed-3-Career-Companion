using System.Drawing;
using System.Windows.Forms;

namespace UFC3Editor;

internal class Pages : TabControl
{
	public override Rectangle DisplayRectangle => new Rectangle(0, 0, this.Width, this.Height);

	public Pages()
	{
		this.SetStyle((ControlStyles)131090, true);
		this.SizeMode = (TabSizeMode)2;
		this.ItemSize = new Size(1, 1);
		this.Margin = System.Windows.Forms.Padding.Empty;
		this.TabStop = false;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.Clear(Ink.Page);
	}
}
