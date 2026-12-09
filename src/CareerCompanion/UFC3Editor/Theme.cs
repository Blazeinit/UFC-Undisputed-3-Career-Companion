using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace UFC3Editor;

/// <summary>
/// The broadcast look: embedded Barlow Condensed faces and the helpers that draw with them.
/// Every helper falls back to system fonts if the embedded fonts can't be loaded.
/// </summary>
internal static class Theme
{
	private static readonly List<PrivateFontCollection> collections = new List<PrivateFontCollection>();

	private static readonly List<IntPtr> memory = new List<IntPtr>();

	/// <summary>Barlow Condensed ExtraBold Italic: names and big numbers.</summary>
	internal static readonly Face Display = Load("BarlowCondensed-ExtraBoldItalic.ttf", "Impact", FontStyle.Regular, FontStyle.Bold | FontStyle.Italic);

	/// <summary>Barlow Condensed Bold: headings, buttons and navigation.</summary>
	internal static readonly Face Heading = Load("BarlowCondensed-Bold.ttf", "Segoe UI", FontStyle.Bold, FontStyle.Bold);

	/// <summary>Barlow Condensed SemiBold: small caps labels.</summary>
	internal static readonly Face Label = Load("BarlowCondensed-SemiBold.ttf", "Segoe UI", FontStyle.Bold, FontStyle.Regular);

	internal static string SymbolFace = "Segoe UI Symbol";

	internal sealed class Face
	{
		internal FontFamily Family;

		internal FontStyle Style;

		internal bool Embedded;

		/// <summary>Size is in pixels.</summary>
		internal Font Font(float size)
		{
			return new Font(Family, size, Style, GraphicsUnit.Pixel);
		}
	}

	[DllImport("gdi32.dll")]
	private static extern IntPtr AddFontMemResourceEx(IntPtr font, uint length, IntPtr reserved, ref uint count);

	private static Face Load(string resource, string fallback, FontStyle fallbackStyle, FontStyle installedStyle)
	{
		try
		{
			if (Type.GetType("Mono.Runtime") != null)
			{
				// Mono's GDI+ draws private fonts as empty boxes, so it uses an installed copy if there is one.
				return new Face
				{
					Family = new FontFamily("Barlow Condensed"),
					Style = installedStyle,
					Embedded = true
				};
			}
			using Stream stream = typeof(Theme).Assembly.GetManifestResourceStream(resource);
			if (stream != null)
			{
				byte[] data = new byte[stream.Length];
				int read = 0;
				while (read < data.Length)
				{
					int n = stream.Read(data, read, data.Length - read);
					if (n == 0)
					{
						break;
					}
					read += n;
				}
				// The memory must stay allocated for as long as the fonts are in use: the life of the app.
				IntPtr block = Marshal.AllocCoTaskMem(data.Length);
				Marshal.Copy(data, 0, block, data.Length);
				memory.Add(block);
				PrivateFontCollection fonts = new PrivateFontCollection();
				fonts.AddMemoryFont(block, data.Length);
				try
				{
					// Also register it with GDI so controls that draw through TextRenderer can use it.
					uint count = 0;
					AddFontMemResourceEx(block, (uint)data.Length, IntPtr.Zero, ref count);
				}
				catch (DllNotFoundException)
				{
				}
				catch (EntryPointNotFoundException)
				{
				}
				if (fonts.Families.Length > 0)
				{
					collections.Add(fonts);
					FontFamily family = fonts.Families[0];
					FontStyle[] styles = new FontStyle[4]
					{
						FontStyle.Regular,
						FontStyle.Bold,
						FontStyle.Italic,
						FontStyle.Bold | FontStyle.Italic
					};
					foreach (FontStyle style in styles)
					{
						if (family.IsStyleAvailable(style))
						{
							return new Face
							{
								Family = family,
								Style = style,
								Embedded = true
							};
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return new Face
		{
			Family = new FontFamily(fallback),
			Style = fallbackStyle
		};
	}

	/// <summary>The display face as a control font, in points; Impact if the embedded fonts are unavailable.</summary>
	internal static Font DisplayFont(float points)
	{
		return Display.Embedded ? new Font(Display.Family, points * 1.1f, Display.Style) : new Font("Impact", points);
	}

	/// <summary>
	/// Gives a label the display face. Labels then draw through GDI+, which always sees the embedded
	/// font; plain GDI only finds it if registering the font with Windows succeeded.
	/// </summary>
	internal static void UseDisplay(System.Windows.Forms.Label label, float points)
	{
		label.Font = DisplayFont(points);
		label.UseCompatibleTextRendering = Display.Embedded;
	}

	/// <summary>True for characters Barlow draws; anything else goes to the symbol font.</summary>
	private static bool Covered(char c)
	{
		if ((c < ' ' || c > '~') && (c < ' ' || c > 'ž') && (c < '‐' || c > '›') && c != '€')
		{
			return c == '™';
		}
		return true;
	}

	/// <summary>
	/// Draws one line of text centered vertically in <paramref name="box"/>, cut with an ellipsis if it doesn't fit.
	/// <paramref name="tracking"/> adds letter spacing in pixels.
	/// </summary>
	internal static void Text(Graphics g, string text, Face face, float size, Color color, RectangleF box, StringAlignment align = StringAlignment.Near, float tracking = 0f)
	{
		if (string.IsNullOrEmpty(text) || box.Width < 2f || box.Height < 2f)
		{
			return;
		}
		TextRenderingHint hint = g.TextRenderingHint;
		g.TextRenderingHint = TextRenderingHint.AntiAlias;
		try
		{
			using Font main = face.Font(size);
			using Font symbol = new Font(SymbolFace, size * 0.8f, FontStyle.Regular, GraphicsUnit.Pixel);
			using SolidBrush brush = new SolidBrush(color);
			using StringFormat format = (StringFormat)StringFormat.GenericTypographic.Clone();
			format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoClip;
			format.LineAlignment = StringAlignment.Center;
			// GDI+ may skip a line taller than its box, so grow the box around its centre to fit.
			float line = main.GetHeight(g) + 2f;
			if (box.Height < line)
			{
				box = new RectangleF(box.X, box.Y - (line - box.Height) / 2f, box.Width, line);
			}
			List<KeyValuePair<string, Font>> runs = Runs(text, main, symbol, tracking > 0f);
			float[] widths = new float[runs.Count];
			float total = 0f;
			for (int i = 0; i < runs.Count; i++)
			{
				widths[i] = g.MeasureString(runs[i].Key, runs[i].Value, PointF.Empty, format).Width + ((tracking > 0f) ? tracking : 0f);
				total += widths[i];
			}
			if (tracking > 0f)
			{
				total -= tracking;
			}
			if (total > box.Width)
			{
				// Too wide: draw it as plain text, trimmed with an ellipsis.
				format.Trimming = StringTrimming.EllipsisCharacter;
				format.Alignment = align;
				g.DrawString(Strip(text), main, brush, box, format);
				return;
			}
			float x = box.X + ((align == StringAlignment.Center) ? ((box.Width - total) / 2f) : ((align == StringAlignment.Far) ? (box.Width - total) : 0f));
			for (int j = 0; j < runs.Count; j++)
			{
				g.DrawString(runs[j].Key, runs[j].Value, brush, new RectangleF(x, box.Y, widths[j] + 4f, box.Height), format);
				x += widths[j];
			}
		}
		finally
		{
			g.TextRenderingHint = hint;
		}
	}

	/// <summary>Width of <paramref name="text"/> as <see cref="Text"/> would draw it.</summary>
	internal static float Measure(Graphics g, string text, Face face, float size)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		using Font font = face.Font(size);
		return g.MeasureString(Strip(text), font, PointF.Empty, StringFormat.GenericTypographic).Width;
	}

	private static string Strip(string text)
	{
		StringBuilder builder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (Covered(c))
			{
				builder.Append(c);
			}
		}
		return builder.ToString().Trim();
	}

	private static List<KeyValuePair<string, Font>> Runs(string text, Font main, Font symbol, bool perLetter)
	{
		List<KeyValuePair<string, Font>> list = new List<KeyValuePair<string, Font>>();
		StringBuilder run = new StringBuilder();
		bool? covered = null;
		foreach (char c in text)
		{
			bool flag = Covered(c);
			if (run.Length > 0 && (perLetter || covered != flag))
			{
				list.Add(new KeyValuePair<string, Font>(run.ToString(), (covered == true) ? main : symbol));
				run.Clear();
			}
			run.Append(c);
			covered = flag;
		}
		if (run.Length > 0)
		{
			list.Add(new KeyValuePair<string, Font>(run.ToString(), (covered == true) ? main : symbol));
		}
		return list;
	}

	/// <summary>A parallelogram leaning right, like a broadcast name strap.</summary>
	internal static GraphicsPath Strap(RectangleF r, float lean)
	{
		GraphicsPath path = new GraphicsPath();
		path.AddPolygon(new PointF[4]
		{
			new PointF(r.Left + lean, r.Top),
			new PointF(r.Right, r.Top),
			new PointF(r.Right - lean, r.Bottom),
			new PointF(r.Left, r.Bottom)
		});
		return path;
	}

	internal static void FillStrap(Graphics g, Color color, RectangleF r, float lean)
	{
		SmoothingMode mode = g.SmoothingMode;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath path = Strap(r, lean))
		{
			using SolidBrush brush = new SolidBrush(color);
			g.FillPath(brush, path);
		}
		g.SmoothingMode = mode;
	}

	/// <summary>Small caps label with a red tick before it, as used above every section.</summary>
	internal static void Eyebrow(Graphics g, string text, int x, int y, int width, Color color)
	{
		Ink.Fill(g, Ink.Red, x, y + 7, 14, 3);
		Text(g, text.ToUpperInvariant(), Label, 13f, color, new RectangleF(x + 22, y, width - 22, 17), StringAlignment.Near, 1f);
	}
}
