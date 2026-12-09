using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace UFC3Editor;

public partial class EditorForm
{

	private static void DrawBrand(Graphics g, float x, float y, float width)
	{
		GraphicsState val = g.Save();
		g.TranslateTransform(x, y);
		g.ScaleTransform(width / 200f, width / 200f);
		g.SmoothingMode = (SmoothingMode)4;
		Matrix val2 = new Matrix(1f, 0f, -0.22f, 1f, 17f, 0f);
		try
		{
			g.MultiplyTransform(val2);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		LinearGradientBrush val3 = new LinearGradientBrush(new Rectangle(0, 0, 140, 49), Color.White, Color.FromArgb(204, 207, 215), 90f);
		try
		{
			LinearGradientBrush val4 = new LinearGradientBrush(new Rectangle(0, 8, 1, 92), Color.FromArgb(255, 46, 54), Color.FromArgb(161, 0, 15), 90f);
			try
			{
				Action<Brush, int[]> action = delegate(Brush brush, int[] coords)
				{
					g.FillPolygon(brush, (from i in Enumerable.Range(0, coords.Length / 2)
						select new Point(coords[2 * i], coords[2 * i + 1])).ToArray());
				};
				action(val3, new int[20]
				{
					0, 3, 15, 3, 15, 37, 29, 37, 29, 3,
					44, 3, 44, 39, 36, 48, 6, 48, 0, 41
				});
				action(val3, new int[20]
				{
					49, 3, 90, 3, 90, 14, 64, 14, 64, 22,
					86, 22, 86, 32, 64, 32, 64, 48, 49, 48
				});
				action(val3, new int[20]
				{
					101, 3, 137, 3, 137, 14, 108, 14, 108, 37,
					137, 37, 137, 48, 100, 48, 93, 41, 93, 11
				});
				action(val4, new int[32]
				{
					142, 12, 187, 12, 187, 33, 176, 40, 187, 46,
					187, 61, 178, 70, 140, 70, 140, 58, 171, 58,
					171, 47, 151, 47, 151, 37, 171, 27, 171, 24,
					142, 24
				});
				Action<string, float, float, float, float, Brush> action2 = delegate(string word, float left, float top, float w, float h, Brush brush)
				{
					FontFamily val5 = new FontFamily("Impact");
					try
					{
						GraphicsPath val6 = new GraphicsPath();
						try
						{
							val6.AddString(word, val5, 0, 48f, Point.Empty, StringFormat.GenericTypographic);
							RectangleF bounds = val6.GetBounds();
							Matrix val7 = new Matrix(w / bounds.Width, 0f, 0f, h / bounds.Height, left - bounds.Left * w / bounds.Width, top - bounds.Top * h / bounds.Height);
							try
							{
								val6.Transform(val7);
							}
							finally
							{
								((IDisposable)val7)?.Dispose();
							}
							g.FillPath(brush, val6);
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				};
				action2("UNDISPUTED", 1f, 52f, 134f, 18f, val4);
				action(val4, new int[8] { 0, 75, 187, 75, 187, 79, 0, 79 });
				action2("CAREER", 1f, 83f, 68f, 18f, Brushes.White);
				action2("COMPANION", 74f, 83f, 113f, 18f, Brushes.White);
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
		g.Restore(val);
	}

	private void Shell()
	{
		this.ForeColor = Ink.Light;
		this.BackColor = Paper;
		rootBox.Text = "";
		TableLayoutPanel val = new TableLayoutPanel();
		val.Dock = (DockStyle)5;
		val.ColumnCount = 2;
		val.RowCount = 1;
		val.Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)1, 212f));
		val2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		this.Controls.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.BackColor = Ink.Black;
		val3.ColumnCount = 1;
		val3.Margin = Padding.Empty;
		TableLayoutPanel rail = val3;
		val2.Controls.Add(rail, 0, 0);
		Action<Control, int> add = delegate(Control c, int h)
		{
			rail.RowStyles.Add(new RowStyle((SizeType)((h != 0) ? 1 : 2), (h == 0) ? 100 : h));
			rail.Controls.Add(c, 0, rail.RowStyles.Count - 1);
		};
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = Padding.Empty;
		SmoothPanel smoothPanel2 = smoothPanel;
		smoothPanel2.Paint += delegate (object s, PaintEventArgs e)
		{
			DrawBrand(e.Graphics, 26f, 4f, 154f);
			Ink.Fill(e.Graphics, Ink.Line, 16, 87, 180, 1);
		};
		add(smoothPanel2, 90);
		Action<string> action = delegate(string t)
		{
			SmoothPanel smoothPanel3 = new SmoothPanel();
			smoothPanel3.Dock = (DockStyle)5;
			smoothPanel3.Margin = Padding.Empty;
			SmoothPanel smoothPanel4 = smoothPanel3;
			smoothPanel4.Paint += delegate (object sender, PaintEventArgs e)
			{
				Graphics graphics = e.Graphics;
				Ink.Fill(graphics, Studio.Hot, 15, 11, 10, 2);
				Ink.Type(graphics, t, "Segoe UI", 11f, Ink.Dim, new Rectangle(31, 0, 150, 24), (FontStyle)1, 0);
				Ink.Fill(graphics, Ink.Line, 152, 12, 44, 1);
			};
			add(smoothPanel4, 24);
		};
		string[] icons = new string[14]
		{
			"\ue9d9", "\ue8c8", "\ue8fd", "\ue7bf", "\ue710", "\ue7c1", "\ue77b", "\ue787", "\ue9d2", "\ue80f",
			"\ue8f2", "\ue790", "\ue7c1", "\ue716"
		};
		string[] names = new string[14]
		{
			"Attributes", "Copy moves", "Techniques", "CRED shop", "Starting stats", "Camp training", "Body & head", "Career length", "Realism rules", "Dashboard",
			"Social feed", "Gear & tattoos", "Arenas & events", "My fighters"
		};
		ToolTip val4 = new ToolTip();
		val4.InitialDelay = 350;
		val4.ReshowDelay = 80;
		ToolTip hints = val4;
		string[] help = new string[14]
		{
			"Training actions and individual ratings", "Preview and import a roster moveset", "Edit individual techniques", "Change training program prices", "Set attributes for new careers", "Review learned techniques by camp", "Customise your fighter in Career", "Change the shared retirement schedule", "Optional age and retirement rules", "Career record and next fight",
			"Offline fans, opponents and predictions", "Shorts, sleeves and body artwork", "Apply, launch or restore career venues", "Select a saved career"
		};
		Action<int> action2 = delegate(int i)
		{
			RailButton[] array5 = nav;
			int num3 = i;
			RailButton railButton5 = new RailButton(names[i], icons[i]);
			railButton5.AccessibleName = names[i];
			RailButton railButton6 = (array5[num3] = railButton5);
			railButton6.Click += delegate
			{
				tabs.SelectedIndex = i;
			};
			add(railButton6, 32);
			hints.SetToolTip(railButton6, help[i]);
		};
		action("CAREER HUB");
		int[] array = new int[4] { 9, 13, 10, 8 };
		foreach (int obj in array)
		{
			action2(obj);
		}
		action("FIGHTER STUDIO");
		int[] array2 = new int[6] { 0, 1, 2, 5, 11, 6 };
		foreach (int obj2 in array2)
		{
			action2(obj2);
		}
		action("GAME SETTINGS");
		int[] array3 = new int[4] { 12, 7, 3, 4 };
		foreach (int obj3 in array3)
		{
			action2(obj3);
		}
		Action layoutRail = delegate
		{
			rail.SuspendLayout();
			try
			{
				int height = rail.ClientSize.Height;
				int num2 = Math.Max(23, Math.Min(48, (height - 226) / 18));
				foreach (Control item in (ArrangedElementCollection)rail.Controls)
				{
					Control val18 = item;
					if (val18 is RailButton)
					{
						rail.RowStyles[rail.GetRow(val18)].Height = num2;
					}
				}
			}
			finally
			{
				rail.ResumeLayout(true);
			}
		};
		Action<Control, int> action3 = add;
		Panel val5 = new Panel();
		val5.BackColor = Ink.Black;
		action3(val5, 0);
		action("SYSTEM");
		rail.SizeChanged += delegate
		{
			layoutRail();
		};
		this.FormClosed += delegate
		{
			(hints).Dispose();
		};
		RailButton railButton = new RailButton("Overlay    Ctrl ⇧ U", "\ue7f4");
		railButton.Click += delegate
		{
			ToggleOverlay();
		};
		add(railButton, 36);
		InstallOverlay(railButton);
		RailButton railButton2 = new RailButton("Reload saves", "\ue72c");
		railButton2.Click += delegate
		{
			Guard(delegate
			{
				if (Discard())
				{
					LoadRoot(rootBox.Text);
				}
			});
		};
		add(railButton2, 34);
		RailButton railButton3 = new RailButton("Restore backup", "\ue777");
		railButton3.Click += Restore;
		add(railButton3, 34);
		RailButton folder = new RailButton("Recomp folder", "\ue8b7");
		folder.Click += Browse;
		add(folder, 34);
		Action<Control, int> action4 = add;
		Label val6 = new Label();
		val6.Text = "COMPANION    V" + AppInfo.Version;
		val6.Dock = (DockStyle)5;
		val6.TextAlign = (ContentAlignment)16;
		val6.Padding = new Padding(18, 0, 0, 0);
		val6.Font = new Font("Segoe UI", 8f, (FontStyle)1);
		val6.ForeColor = Ink.Dim;
		action4((edition = val6), 34);
		TableLayoutPanel val7 = new TableLayoutPanel();
		val7.Dock = (DockStyle)5;
		val7.RowCount = 3;
		val7.ColumnCount = 1;
		val7.Margin = Padding.Empty;
		TableLayoutPanel val8 = val7;
		val8.RowStyles.Add(new RowStyle((SizeType)1, 138f));
		val8.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val8.RowStyles.Add(new RowStyle((SizeType)1, 36f));
		val2.Controls.Add(val8, 1, 0);
		val8.Controls.Add(banner, 0, 0);
		fighters.SelectedIndexChanged += delegate
		{
			if (!loading)
			{
				Guard(LoadFighter);
			}
		};
		Button val9 = Btn("Switch fighter     ▾", delegate
		{
			ContextMenuStrip val14 = new ContextMenuStrip();
			val14.BackColor = Ink.Card;
			val14.ForeColor = Ink.Light;
			val14.ShowImageMargin = true;
			val14.ImageScalingSize = new Size(36, 36);
			val14.Renderer = new ToolStripProfessionalRenderer(new PopupColors());
			ContextMenuStrip menu = val14;
			foreach (Fighter item2 in fighters.Items)
			{
				Fighter f = item2;
				Bitmap face = Portrait.For(f);
				ToolStripItem val15 = menu.Items.Add(f.ToString(), face, delegate
				{
					fighters.SelectedItem = f;
				});
				if (face != null)
				{
					(val15).Disposed += delegate
					{
						face.Dispose();
					};
				}
			}
			menu.Items.Add("All fighters and roster careers…", null, delegate
			{
				tabs.SelectedIndex = 13;
			});
			if (fighter != null && fighter.PhotoFile != null)
			{
				menu.Items.Add(new ToolStripSeparator());
				Fighter selected = fighter;
				menu.Items.Add("Choose photo for " + selected.Name + "…", null, delegate
				{
					Guard(delegate
					{
						OpenFileDialog val16 = new OpenFileDialog();
						val16.Title = "Choose a Companion profile photo";
						val16.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
						OpenFileDialog val17 = val16;
						try
						{
							if ((int)val17.ShowDialog(this) == 1 && Portrait.SelectFace(this, val17.FileName, selected.PhotoFile))
							{
								banner.Current = null;
								RefreshHome();
								status.Text = "Profile photo saved in Companion settings.";
							}
						}
						finally
						{
							((IDisposable)val17)?.Dispose();
						}
					});
				});
				if (File.Exists(selected.PhotoFile))
				{
					menu.Items.Add("Reset profile photo", null, delegate
					{
						Guard(delegate
						{
							File.Move(selected.PhotoFile, selected.PhotoFile + "." + DateTime.UtcNow.Ticks + ".bak");
							banner.Current = null;
							RefreshHome();
						});
					});
				}
			}
			menu.Closed += delegate
			{
				this.BeginInvoke((Action)delegate
				{
					(menu).Dispose();
				});
			};
			menu.Show(banner, banner.Controls[0].Left, 128);
		});
		val9.Dock = 0;
		val9.SetBounds(27, 92, 143, 31);
		val9.BackColor = Ink.Line;
		banner.Controls.Add(val9);
		Button val10 = Btn("▶   Launch game", delegate
		{
			Guard(LaunchArena);
		});
		val10.Tag = 151;
		val10.Dock = 0;
		val10.SetBounds(178, 92, 136, 31);
		val10.BackColor = Ink.Red;
		val10.ForeColor = Color.White;
		banner.Controls.Add(val10);
		Button val11 = Btn("Companion options", delegate
		{
			Guard(delegate
			{
				LaunchPanel(null, null);
			});
		});
		val11.Tag = 295;
		val11.Dock = 0;
		val11.SetBounds(322, 92, 148, 31);
		banner.Controls.Add(val11);
		hints.SetToolTip(val10, "Use the applied promotion to choose the correct game automatically");
		tabs.Dock = (DockStyle)5;
		val8.Controls.Add(tabs, 0, 1);
		BuildStats();
		BuildRoster();
		BuildTechniques();
		BuildShop();
		BuildBackground();
		BuildCamps();
		BuildAppearance();
		BuildLength();
		BuildRealism();
		BuildHome();
		BuildSocial();
		BuildGear();
		BuildPromotion();
		BuildLibrary();
		Action route = delegate
		{
			for (int num = 0; num < nav.Length; num++)
			{
				nav[num].Active = tabs.SelectedIndex == num;
				nav[num].Invalidate();
			}
			layoutRail();
		};
		tabs.SelectedIndex = 9;
		route();
		tabs.SelectedIndexChanged += delegate
		{
			route();
		};
		this.KeyPreview = true;
		this.KeyDown += delegate (object sender, KeyEventArgs e)
		{
			if (e.Control && !e.Shift && !e.Alt && (int)e.KeyCode >= 49 && (int)e.KeyCode <= 52)
			{
				tabs.SelectedIndex = (new int[4] { 9, 13, 10, 8 })[(int)e.KeyCode - 49];
				e.SuppressKeyPress = true;
			}
		};
		for (int m = 0; m < 4; m++)
		{
			RailButton railButton4 = nav[(new int[4] { 9, 13, 10, 8 })[m]];
			hints.SetToolTip(railButton4, railButton4.Text + "   Ctrl + " + (m + 1));
		}
		hints.SetToolTip(railButton2, "Rescan created fighters and roster careers");
		hints.SetToolTip(railButton3, "Review backups and restore an earlier edit");
		status.Dock = (DockStyle)5;
		status.BackColor = Ink.Black;
		status.Margin = Padding.Empty;
		status.AutoEllipsis = true;
		status.Padding = new Padding(23, 0, 8, 0);
		status.TextAlign = (ContentAlignment)16;
		status.Font = new Font("Segoe UI", 9f);
		status.ForeColor = Ink.Dim;
		status.Text = "Choose your game folder to begin.";
		val8.Controls.Add(status, 0, 2);
		ToolTip tip = new ToolTip();
		status.MouseEnter += delegate
		{
			tip.SetToolTip(status, status.Text);
		};
		folder.MouseEnter += delegate
		{
			tip.SetToolTip(folder, rootBox.Text);
		};
		Timer val12 = new Timer();
		val12.Interval = 200;
		Timer timer = val12;
		timer.Tick += delegate
		{
			if (banner.Current != fighter || banner.Pending != dirty)
			{
				banner.Current = fighter;
				banner.Pending = dirty;
				banner.Invalidate();
			}
		};
		timer.Start();
		this.FormClosed += delegate
		{
			(timer).Dispose();
			(tip).Dispose();
		};
		NumericUpDown[] array4 = new NumericUpDown[2] { cap, actions };
		foreach (NumericUpDown val13 in array4)
		{
			val13.BackColor = Ink.Line;
			val13.ForeColor = Color.White;
			val13.BorderStyle = (BorderStyle)1;
			val13.Font = new Font("Segoe UI", 11f, (FontStyle)1);
			val13.TextAlign = (HorizontalAlignment)2;
		}
	}

	private Control Board()
	{
		TableLayoutPanel val = new TableLayoutPanel();
		val.ColumnCount = 1;
		val.RowCount = 3;
		val.Dock = (DockStyle)5;
		val.Margin = Padding.Empty;
		TableLayoutPanel val2 = val;
		val2.RowStyles.Add(new RowStyle((SizeType)1, 82f));
		val2.RowStyles.Add(new RowStyle((SizeType)1, 32f));
		val2.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.ColumnCount = 4;
		val3.RowCount = 1;
		val3.Dock = (DockStyle)5;
		val3.Margin = Padding.Empty;
		TableLayoutPanel val4 = val3;
		for (int i = 0; i < 4; i++)
		{
			val4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 25f));
			val4.Controls.Add(Rating(i), i, 0);
		}
		val2.Controls.Add(val4, 0, 0);
		SmoothPanel smoothPanel = new SmoothPanel();
		smoothPanel.Dock = (DockStyle)5;
		smoothPanel.Margin = Padding.Empty;
		smoothPanel.BackColor = Ink.Black;
		SmoothPanel header = smoothPanel;
		header.Paint += delegate (object s, PaintEventArgs e)
		{
			int width = header.Width;
			Ink.Type(e.Graphics, "OFFENSE", "Segoe UI", 12f, Color.FromArgb(255, 87, 99), new Rectangle(14, 0, 120, 32), (FontStyle)1, 0);
			Ink.Type(e.Graphics, "SKILL", "Segoe UI", 12f, Ink.Dim, new Rectangle(0, 0, width, 32), (FontStyle)1, (TextFormatFlags)1);
			Ink.Type(e.Graphics, "DEFENSE", "Segoe UI", 12f, Color.FromArgb(193, 207, 223), new Rectangle(width - 134, 0, 120, 32), (FontStyle)1, (TextFormatFlags)2);
		};
		val2.Controls.Add(header, 0, 1);
		string[] array = new string[9] { "Standing strikes", "Standing kicks", "Ground strikes", "Clinch strikes", "Clinch grappling", "Takedowns", "Ground grappling · Top", "Ground grappling · Bottom", "Submissions" };
		TableLayoutPanel val5 = new TableLayoutPanel();
		val5.ColumnCount = 3;
		val5.RowCount = 9;
		val5.Dock = (DockStyle)5;
		val5.Margin = Padding.Empty;
		val5.BackColor = Ink.Page;
		TableLayoutPanel val6 = val5;
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)1, 210f));
		val6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		for (int j = 0; j < 9; j++)
		{
			val6.RowStyles.Add(new RowStyle((SizeType)2, 11.111111f));
			Control val7 = Rating(4 + j * 2);
			Control val8 = Rating(5 + j * 2);
			Padding margin = (val8.Margin = new Padding(0, 0, 0, 1));
			val7.Margin = margin;
			val6.Controls.Add(val7, 0, j);
			TableLayoutControlCollection controls = val6.Controls;
			Label val10 = new Label();
			val10.Text = array[j];
			val10.Dock = (DockStyle)5;
			val10.TextAlign = (ContentAlignment)32;
			val10.Font = new Font("Segoe UI", 10f, (FontStyle)0);
			val10.Margin = val7.Margin;
			val10.BackColor = Ink.Card;
			controls.Add(val10, 1, j);
			val6.Controls.Add(val8, 2, j);
		}
		val2.Controls.Add(val6, 0, 2);
		return val2;
	}

	private string PredictionLine()
	{
		if (booking == null || social == null)
		{
			return "";
		}
		Prediction prediction = Prediction.For(social.posts, anchorDate, booking.name);
		if (prediction != null)
		{
			return prediction.Label;
		}
		return "";
	}
}
