using System.Windows.Forms;

namespace UFC3Editor;

internal class SmoothPanel : Panel
{
	public SmoothPanel()
	{
		this.DoubleBuffered = true;
		this.ResizeRedraw = true;
	}
}
