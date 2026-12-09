using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UFC3Editor;

internal static class Studio
{
	internal static Color Hot = Color.FromArgb(240, 34, 40);

	internal static readonly Bitmap Arena = Load("arena.png");

	internal static readonly Bitmap Fans = Load("fans.png");

	private static Bitmap Load(string name)
	{
		using Stream stream = typeof(Studio).Assembly.GetManifestResourceStream(name);
		if (stream == null)
		{
			return null;
		}
		Bitmap val = new Bitmap(stream);
		try
		{
			return new Bitmap(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr w, int attr, ref int value, int size);

	internal static void Dark(Form form)
	{
		form.HandleCreated += delegate
		{
			try
			{
				int value = 1;
				DwmSetWindowAttribute(form.Handle, 20, ref value, 4);
			}
			catch (DllNotFoundException)
			{
			}
			catch (EntryPointNotFoundException)
			{
			}
		};
	}

	internal static void Backdrop(Graphics g, Rectangle r)
	{
		if (Arena != null && r.Width > 0 && r.Height > 0)
		{
			float num = Math.Max(r.Width / (float)Arena.Width, r.Height / (float)Arena.Height);
			float num2 = r.Width / num;
			float num3 = r.Height / num;
			g.DrawImage(Arena, r, (Arena.Width - num2) / 2f, (Arena.Height - num3) * 0.46f, num2, num3, (GraphicsUnit)2);
		}
	}

	internal static void Fade(Graphics g, Rectangle r, Color a, Color b, float angle)
	{
		if (r.Width <= 0 || r.Height <= 0)
		{
			return;
		}
		LinearGradientBrush val = new LinearGradientBrush(r, a, b, angle);
		try
		{
			val.WrapMode = (WrapMode)3;
			g.FillRectangle(val, r);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void Plate(Graphics g, Rectangle r, Color color, int radius)
	{
		if (r.Width < 2 || r.Height < 2)
		{
			return;
		}
		int num = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
		GraphicsPath val = new GraphicsPath();
		try
		{
			SolidBrush val2 = new SolidBrush(color);
			try
			{
				val.AddArc(r.X, r.Y, num, num, 180f, 90f);
				val.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
				val.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
				val.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
				val.CloseFigure();
				g.FillPath(val2, val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void Display(Graphics g, string text, Rectangle r, Color c)
	{
		if (string.IsNullOrWhiteSpace(text) || r.Width < 5 || r.Height < 5)
		{
			return;
		}
		FontFamily val = (Theme.Display.Embedded ? null : new FontFamily("Impact"));
		try
		{
			GraphicsPath val2 = new GraphicsPath();
			try
			{
				Matrix val3 = new Matrix();
				try
				{
					SolidBrush val4 = new SolidBrush(c);
					try
					{
						val2.AddString(text, val ?? Theme.Display.Family, (int)(Theme.Display.Embedded ? Theme.Display.Style : FontStyle.Regular), 60f, Point.Empty, StringFormat.GenericTypographic);
						if (val != null)
						{
							val3.Shear(-0.115f, 0f);
						}
						val2.Transform(val3);
						RectangleF bounds = val2.GetBounds();
						if (!(bounds.Width <= 0f) && !(bounds.Height <= 0f))
						{
							float num = Math.Min(r.Width / bounds.Width, r.Height / bounds.Height);
							val3.Reset();
							val3.Translate(r.X, r.Y + (r.Height - bounds.Height * num) / 2f);
							val3.Scale(num, num);
							val3.Translate(0f - bounds.X, 0f - bounds.Y);
							val2.Transform(val3);
							g.SmoothingMode = (SmoothingMode)4;
							g.FillPath(val4, val2);
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			val?.Dispose();
		}
	}

	internal static void Fan(Graphics g, int index, Rectangle r)
	{
		if (Fans != null && index >= 0)
		{
			GraphicsState val = g.Save();
			GraphicsPath val2 = new GraphicsPath();
			try
			{
				val2.AddEllipse(r);
				g.SetClip(val2, (CombineMode)1);
				int num = Fans.Width / 4;
				int num2 = Fans.Height / 3;
				g.InterpolationMode = (InterpolationMode)7;
				g.DrawImage(Fans, r, new Rectangle(index % 4 * num + 2, index / 4 * num2 + 2, num - 4, num2 - 4), (GraphicsUnit)2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			g.Restore(val);
		}
	}
}
