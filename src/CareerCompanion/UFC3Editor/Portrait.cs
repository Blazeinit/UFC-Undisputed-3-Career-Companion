using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace UFC3Editor;

internal static class Portrait
{
	public static Bitmap For(Fighter fighter, bool large = false)
	{
		if (File.Exists(fighter.PhotoFile))
		{
			try
			{
				Image val = Image.FromFile(fighter.PhotoFile);
				try
				{
					return new Bitmap(val);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (ArgumentException)
			{
			}
			catch (IOException)
			{
			}
			catch (OutOfMemoryException)
			{
			}
		}
		if (fighter.Record != null)
		{
			if (fighter.FaceId >= 0)
			{
				return Art.Read(fighter.GameFolder, fighter.FaceId);
			}
			return null;
		}
		return Read(fighter.PathName, large);
	}

	internal static void Import(string file, string destination)
	{
		Image val = Image.FromFile(file);
		try
		{
			int num = Math.Min(val.Width, val.Height);
			SaveCrop(val, new Rectangle((val.Width - num) / 2, (val.Height - num) / 2, num, num), destination);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool SelectFace(Form owner, string file, string destination)
	{
		Image val = Image.FromFile(file);
		try
		{
			Form val2 = new Form();
			val2.Text = "Select fighter photo";
			val2.Icon = owner.Icon;
			val2.ClientSize = new Size(820, 580);
			val2.BackColor = Ink.Page;
			val2.ForeColor = Color.White;
			val2.StartPosition = (FormStartPosition)4;
			val2.FormBorderStyle = (FormBorderStyle)3;
			val2.MaximizeBox = false;
			Form val3 = val2;
			try
			{
				double num = Math.Min(800.0 / val.Width, 480.0 / val.Height);
				int w = (int)(val.Width * num);
				int h = (int)(val.Height * num);
				PictureBox val4 = new PictureBox();
				val4.Image = val;
				val4.SizeMode = (PictureBoxSizeMode)1;
				val4.Bounds = new Rectangle((820 - w) / 2, 10, w, h);
				val4.Cursor = Cursors.Cross;
				PictureBox view = val4;
				TrackBar val5 = new TrackBar();
				val5.Minimum = 5;
				val5.Maximum = 100;
				val5.Value = 40;
				val5.Left = 300;
				val5.Top = 510;
				val5.Width = 315;
				val5.TickStyle = 0;
				TrackBar size = val5;
				ActionButton action = new ActionButton();
				action.Text = "Use photo";
				action.Left = 630;
				action.Top = 505;
				action.Width = 170;
				action.Height = 42;
				action.BackColor = Ink.Red;
				action.ForeColor = Color.White;
				action.DialogResult = (DialogResult)1;
				ActionButton action2 = action;
				Control.ControlCollection controls = val3.Controls;
				Control[] array = new Control[4]
				{
					view,
					size,
					action2,
					default(Control)
				};
				Label val6 = new Label();
				val6.Text = "Click or drag to center the face.\nAdjust the square with the slider.";
				val6.AutoSize = true;
				val6.Left = 20;
				val6.Top = 508;
				val6.Font = owner.Font;
				array[3] = val6;
				controls.AddRange(array);
				Point center = default(Point);
				ref Point reference = ref center;
				reference = new Point(w / 2, h / 2);
				Func<Rectangle> box = delegate
				{
					int num3 = Math.Max(1, Math.Min(w, h) * size.Value / 100);
					return new Rectangle(Math.Max(0, Math.Min(w - num3, center.X - num3 / 2)), Math.Max(0, Math.Min(h - num3, center.Y - num3 / 2)), num3, num3);
				};
				MouseEventHandler val7 = delegate (object o, MouseEventArgs e)
				{
					if ((int)e.Button == 1048576)
					{
						center = e.Location;
						view.Invalidate();
					}
				};
				view.MouseDown += val7;
				view.MouseMove += val7;
				size.ValueChanged += delegate
				{
					view.Invalidate();
				};
				view.Paint += delegate (object o, PaintEventArgs e)
				{
					Rectangle rectangle2 = box();
					Region val8 = new Region(view.ClientRectangle);
					try
					{
						SolidBrush val9 = new SolidBrush(Color.FromArgb(155, Color.Black));
						try
						{
							val8.Exclude(rectangle2);
							e.Graphics.FillRegion(val9, val8);
						}
						finally
						{
							((IDisposable)val9)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val8)?.Dispose();
					}
					e.Graphics.DrawRectangle(Pens.White, rectangle2);
				};
				val3.AcceptButton = action2;
				if ((int)val3.ShowDialog(owner) != 1)
				{
					return false;
				}
				Rectangle rectangle = box();
				int num2 = Math.Max(1, (int)(rectangle.Width / num));
				SaveCrop(val, new Rectangle((int)(rectangle.X / num), (int)(rectangle.Y / num), num2, num2), destination);
				return true;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SaveCrop(Image src, Rectangle area, string destination)
	{
		Bitmap val = new Bitmap(128, 128);
		try
		{
			Graphics val2 = Graphics.FromImage(val);
			try
			{
				val2.InterpolationMode = (InterpolationMode)7;
				val2.DrawImage(src, new Rectangle(0, 0, 128, 128), area, (GraphicsUnit)2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Directory.CreateDirectory(Path.GetDirectoryName(destination));
			string text = destination + ".tmp-" + Guid.NewGuid().ToString("N");
			val.Save(text, ImageFormat.Png);
			if (File.Exists(destination))
			{
				File.Replace(text, destination, null);
			}
			else
			{
				File.Move(text, destination);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static Bitmap Read(string path, bool large = false)
	{
		try
		{
			bool flag = path.IndexOf("\\Xenia Canary\\content\\", StringComparison.OrdinalIgnoreCase) >= 0;
			string text = Path.Combine(Path.GetDirectoryName(path), "CAFTML.DAT");
			if (new FileInfo(text).Length != 401472)
			{
				return null;
			}
			byte[] array = File.ReadAllBytes(text);
			if (flag && Binary.Hex(array) == "1D69EF1F7E1DE3FC59B7D3CD518958FE20F13D0FE59E5699CE6BF3A5BAA7CDB7")
			{
				return null;
			}
			int[] array2 = ((!large) ? new int[4] { 64, 139328, 8256, 270400 } : new int[4] { 139328, 8256, 270400, 64 });
			foreach (int num in array2)
			{
				int num2 = ((num == 64) ? 128 : 512);
				if (Scrambled(array, num, num2))
				{
					continue;
				}
				if (flag)
				{
					int num3 = 0;
					for (int j = num; j < num + num2 * num2 / 2; j += 8)
					{
						if (array[j] != 0 || array[j + 1] != 0)
						{
							num3++;
						}
					}
					if (num3 < num2 * num2 / 1024)
					{
						continue;
					}
				}
				Bitmap val = Decode(array, num, num2);
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return null;
	}

	/// <summary>
	/// True for a thumbnail the game saved as noise (Xenia does this without its readback setting, and the file stays
	/// broken when the fighter is copied to another game). Noise is nearly all DXT1 blocks with their two colours
	/// reversed (99% or more); a real portrait only has those along the cut-out edge (under 15%).
	/// </summary>
	internal static bool Scrambled(byte[] b, int p, int size)
	{
		int num = 0;
		int num2 = 0;
		for (int i = p; i < p + size * size / 2; i += 8)
		{
			int num3 = b[i] + 256 * b[i + 1];
			int num4 = b[i + 2] + 256 * b[i + 3];
			if (num3 != num4)
			{
				num++;
				if (num3 < num4)
				{
					num2++;
				}
			}
		}
		return num > size * size / 1024 && num2 * 10 > num * 6;
	}

	private static Color Mix(Color x, Color y, int a, int b)
	{
		return Color.FromArgb((x.R * a + y.R * b) / (a + b), (x.G * a + y.G * b) / (a + b), (x.B * a + y.B * b) / (a + b));
	}

	private static Color Rgb(int v)
	{
		return Color.FromArgb((v >> 11) * 255 / 31, ((v >> 5) & 0x3F) * 255 / 63, (v & 0x1F) * 255 / 31);
	}

	internal static Bitmap Decode(byte[] b, int p, int size)
	{
		Bitmap val = new Bitmap(size, size);
		Color[] array = new Color[4];
		bool flag = false;
		for (int i = 0; i < size; i += 4)
		{
			int num = 0;
			while (num < size)
			{
				int num2 = b[p] + 256 * b[p + 1];
				int num3 = b[p + 2] + 256 * b[p + 3];
				ref Color reference = ref array[0];
				reference = Rgb(num2);
				ref Color reference2 = ref array[1];
				reference2 = Rgb(num3);
				ref Color reference3 = ref array[2];
				reference3 = Mix(array[0], array[1], (num2 <= num3) ? 1 : 2, 1);
				ref Color reference4 = ref array[3];
				reference4 = ((num2 > num3) ? Mix(array[0], array[1], 1, 2) : Color.Transparent);
				for (int j = 0; j < 4; j++)
				{
					for (int k = 0; k < 4; k++)
					{
						Color color = array[(b[p + 4 + j] >> 2 * k) & 3];
						if (color.A != 0)
						{
							val.SetPixel(num + k, i + j, color);
							flag = true;
						}
					}
				}
				num += 4;
				p += 8;
			}
		}
		if (flag)
		{
			return val;
		}
		val.Dispose();
		return null;
	}
}
