using System.Drawing;
using System.Windows.Forms;

namespace UFC3Editor;

internal class Pages : TabControl
{
	public override Rectangle DisplayRectangle => new Rectangle(0, 0, ((Control)this).Width, ((Control)this).Height);

	public Pages()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		this.SetStyle((ControlStyles)131090, true);
		((TabControl)this).SizeMode = (TabSizeMode)2;
		((TabControl)this).ItemSize = new Size(1, 1);
		((Control)this).Margin = System.Windows.Forms.Padding.Empty;
		((Control)this).TabStop = false;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.Clear(Ink.Page);
	}
}
