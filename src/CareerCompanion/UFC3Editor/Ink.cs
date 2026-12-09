using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace UFC3Editor;

internal static class Ink
{
	// Broadcast palette: near-black graphite, white type and UFC red.
	public static Color Black = Color.FromArgb(7, 7, 9);

	public static Color Page = Color.FromArgb(15, 15, 18);

	public static Color Card = Color.FromArgb(26, 26, 31);

	public static Color Line = Color.FromArgb(48, 48, 56);

	public static Color Dim = Color.FromArgb(166, 166, 176);

	public static Color Light = Color.FromArgb(242, 242, 244);

	public static Color Red = Color.FromArgb(210, 10, 10);

	public static Color Gold = Color.FromArgb(226, 184, 92);

	public static void Type(Graphics g, string text, string face, float size, Color color, Rectangle box, FontStyle style = 0, TextFormatFlags align = 0)
	{
		// Display type (Impact, big bold numbers, bold capitals) uses the embedded broadcast faces.
		Theme.Face broadcast = null;
		float scale = 1f;
		if (face == "Impact")
		{
			broadcast = Theme.Display;
			scale = 1.12f;
		}
		else if (face == "Segoe UI" && (style & FontStyle.Bold) != 0 && text != null && text == text.ToUpperInvariant())
		{
			bool letters = false;
			foreach (char c in text)
			{
				letters |= char.IsLetter(c);
			}
			if (size >= 20f)
			{
				broadcast = Theme.Display;
				scale = 1.16f;
			}
			else if (letters)
			{
				broadcast = Theme.Heading;
				scale = 1.18f;
			}
		}
		if (broadcast != null && broadcast.Embedded)
		{
			System.Drawing.StringAlignment h = (((align & TextFormatFlags.HorizontalCenter) != 0) ? System.Drawing.StringAlignment.Center : (((align & TextFormatFlags.Right) != 0) ? System.Drawing.StringAlignment.Far : System.Drawing.StringAlignment.Near));
			Theme.Text(g, text, broadcast, size * scale, color, box, h, (broadcast == Theme.Heading) ? 0.6f : 0f);
			return;
		}
		Font val = new Font(face, size, style, (GraphicsUnit)2);
		try
		{
			TextRenderer.DrawText(g, text, val, box, color, align | (TextFormatFlags)(4 | 0x10000000 | 0x20 | 0x8000 | 0x800));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void Fill(Graphics g, Color c, int x, int y, int w, int h)
	{
		SolidBrush val = new SolidBrush(c);
		try
		{
			g.FillRectangle(val, x, y, w, h);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void Slant(Graphics g, Color c, int x, int w, int h, int tilt)
	{
		SolidBrush val = new SolidBrush(c);
		try
		{
			g.FillPolygon(val, new Point[4]
			{
				new Point(x, 0),
				new Point(x + w, 0),
				new Point(x + w - tilt, h),
				new Point(x - tilt, h)
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void Photo(Graphics g, Image img, int x, int y, int size, float saturation)
	{
		if (img == null)
		{
			return;
		}
		float num = 1f - saturation;
		float num2 = num * 0.3f;
		float num3 = num * 0.59f;
		float num4 = num * 0.11f;
		ImageAttributes val = new ImageAttributes();
		try
		{
			val.SetColorMatrix(new ColorMatrix(new float[5][]
			{
				new float[5]
				{
					num2 + saturation,
					num2,
					num2,
					0f,
					0f
				},
				new float[5]
				{
					num3,
					num3 + saturation,
					num3,
					0f,
					0f
				},
				new float[5]
				{
					num4,
					num4,
					num4 + saturation,
					0f,
					0f
				},
				new float[5] { 0f, 0f, 0f, 1f, 0f },
				new float[5] { 0f, 0f, 0f, 0f, 1f }
			}));
			g.DrawImage(img, new Rectangle(x, y, size, size), 0, 0, img.Width, img.Height, (GraphicsUnit)2, val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
