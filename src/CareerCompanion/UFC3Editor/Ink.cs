using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace UFC3Editor;

internal static class Ink
{
	public static Color Black = Color.FromArgb(9, 11, 15);

	public static Color Page = Color.FromArgb(15, 18, 24);

	public static Color Card = Color.FromArgb(26, 31, 40);

	public static Color Line = Color.FromArgb(47, 55, 68);

	public static Color Dim = Color.FromArgb(175, 184, 200);

	public static Color Light = Color.FromArgb(238, 240, 244);

	public static Color Red = Color.FromArgb(217, 18, 41);

	public static Color Gold = Color.FromArgb(255, 199, 104);

	public static void Type(Graphics g, string text, string face, float size, Color color, Rectangle box, FontStyle style = 0, TextFormatFlags align = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Font val = new Font(face, size, style, (GraphicsUnit)2);
		try
		{
			TextRenderer.DrawText((IDeviceContext)(object)g, text, val, box, color, align | (TextFormatFlags)(4 | 0x10000000 | 0x20 | 0x8000 | 0x800));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void Fill(Graphics g, Color c, int x, int y, int w, int h)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SolidBrush val = new SolidBrush(c);
		try
		{
			g.FillRectangle((Brush)(object)val, x, y, w, h);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void Slant(Graphics g, Color c, int x, int w, int h, int tilt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SolidBrush val = new SolidBrush(c);
		try
		{
			g.FillPolygon((Brush)(object)val, new Point[4]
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
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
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
