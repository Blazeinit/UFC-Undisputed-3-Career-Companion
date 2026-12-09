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

	private struct Bounds09
	{
		public int x;

		public int y;

		public int right;

		public int bottom;
	}

	private class Overlay09 : Form
	{
		internal TextBox box;

		internal Button send;

		internal Button prev;

		internal Button next;

		internal Button respond;

		internal Label result;

		protected override bool ShowWithoutActivation => true;

		internal Overlay09()
		{
			this.AutoScaleMode = 0;
			this.FormBorderStyle = 0;
			this.ShowInTaskbar = false;
			this.TopMost = true;
			this.StartPosition = 0;
			this.BackColor = Ink.Black;
			this.ClientSize = new Size(360, 420);
			this.DoubleBuffered = true;
			this.KeyPreview = true;
			this.Text = "Career Companion overlay";
			this.Opacity = 0.98;
		}
	}

	private struct PadState10
	{
		public uint packet;

		public ushort keys;

		public byte lt;

		public byte rt;

		public short lx;

		public short ly;

		public short rx;

		public short ry;
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr h, int id);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr h, out Bounds09 r);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr h, ref Point pt);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr h);

	private void Install09(RailButton hud)
	{
		hudButton = hud;
		Timer val = new Timer();
		val.Interval = 80;
		Timer pad = val;
		pad.Tick += delegate
		{
			PollPad10();
		};
		pad.Start();
		this.FormClosed += delegate
		{
			(pad).Dispose();
			(fade10).Dispose();
			(notice10).Dispose();
		};
		Timer val2 = new Timer();
		val2.Interval = 500;
		Timer tick = val2;
		this.Shown += delegate
		{
			if (!Environment.GetCommandLineArgs().Contains("--preview"))
			{
				registered09 = RegisterHotKey(this.Handle, 17713, 16390u, 85u);
				if (!registered09)
				{
					registered09 = RegisterHotKey(this.Handle, 17713, 16390u, 121u);
					hud.Text = (registered09 ? "Overlay  Ctrl ⇧ F10" : "Overlay");
				}
				if (!registered09)
				{
					registered09 = RegisterHotKey(this.Handle, 17713, 16389u, 120u);
					if (registered09)
					{
						hud.Text = "Overlay  Shift Alt F9";
					}
				}
				if (!registered09)
				{
					hud.Text = "Overlay   /   Click";
				}
				tick.Start();
			}
		};
		tick.Tick += delegate
		{
			if (hudOn09)
			{
				Position09();
			}
		};
		this.FormClosed += delegate
		{
			(tick).Dispose();
			if (registered09)
			{
				UnregisterHotKey(this.Handle, 17713);
			}
			if (overlay09 != null)
			{
				(overlay09).Dispose();
			}
		};
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && m.WParam.ToInt32() == 17713)
		{
			if (this.Enabled)
			{
				Toggle09();
			}
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	private void Toggle09()
	{
		if (overlay09 == null || overlay09.IsDisposed)
		{
			BuildOverlay09();
		}
		hudOn09 = !hudOn09;
		hudButton.Active = hudOn09;
		hudButton.Invalidate();
		if (!hudOn09)
		{
			fade10.Stop();
			bool containsFocus = overlay09.ContainsFocus;
			overlay09.Hide();
			if (containsFocus && game09 != IntPtr.Zero)
			{
				SetForegroundWindow(game09);
			}
			return;
		}
		NotifyOverlay();
		game09 = FindGame09();
		Position09();
		if (!overlay09.Visible && this.ContainsFocus)
		{
			overlay09.Show();
		}
		FadeIn10();
		if (!registered09)
		{
			status.Text = "Hotkey unavailable. Use Overlay in the sidebar or the close button.";
		}
	}

	private IntPtr FindGame09()
	{
		Process[] processesByName = Process.GetProcessesByName(Binary.Reborn(root) ? "xenia_canary" : "ufc3");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero && string.Equals(Path.GetDirectoryName(process.MainModule.FileName), Binary.Reborn(root) ? Path.Combine(root, "Xenia Canary") : root, StringComparison.OrdinalIgnoreCase))
					{
						return process.MainWindowHandle;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		return IntPtr.Zero;
	}

	private void Position09()
	{
		if (overlay09 == null || !hudOn09)
		{
			return;
		}
		IntPtr foregroundWindow = GetForegroundWindow();
		Point pt = Point.Empty;
		if (game09 == IntPtr.Zero || !GetClientRect(game09, out var r))
		{
			game09 = FindGame09();
		}
		bool flag = game09 != IntPtr.Zero;
		if ((foregroundWindow != game09 && foregroundWindow != this.Handle && foregroundWindow != overlay09.Handle) || (flag && IsIconic(game09) && foregroundWindow != this.Handle))
		{
			overlay09.Hide();
			return;
		}
		Rectangle rectangle = Screen.FromControl(this).WorkingArea;
		if (flag && !IsIconic(game09) && GetClientRect(game09, out r) && ClientToScreen(game09, ref pt) && r.right > 380 && r.bottom > 450)
		{
			rectangle = new Rectangle(pt.X, pt.Y, r.right, r.bottom);
		}
		overlay09.Location = new Point(rectangle.Right - overlay09.Width - 16, rectangle.Top + Math.Min(60, Math.Max(8, (rectangle.Height - overlay09.Height) / 3)));
		if (!overlay09.Visible)
		{
			overlay09.Show();
			FadeIn10();
		}
	}

	private Buzz Current09()
	{
		if (page09 < 0 || page09 >= timeline.Count)
		{
			return null;
		}
		return timeline[page09];
	}

	private void NotifyOverlay()
	{
		if (overlay09 != null && !overlay09.IsDisposed)
		{
			if (selected09 != current08)
			{
				page09 = 0;
				notice10.Stop();
				selected09 = current08;
				overlay09.box.Clear();
				reply09 = null;
				overlay09.result.Text = "Simulated feed  /  Ctrl + Enter";
			}
			Buzz buzz = timeline.FirstOrDefault();
			if (((buzz == null) ? "" : buzz.id) != top09)
			{
				top09 = ((buzz == null) ? "" : buzz.id);
				page09 = 0;
			}
			if (page09 >= timeline.Count)
			{
				page09 = 0;
			}
			Buzz buzz2 = Current09();
			overlay09.prev.Enabled = page09 > 0;
			overlay09.next.Enabled = page09 + 1 < timeline.Count;
			overlay09.respond.Enabled = buzz2 != null && !buzz2.mine;
			TextBox box = overlay09.box;
			bool enabled = (overlay09.send.Enabled = social != null);
			box.Enabled = enabled;
			overlay09.Invalidate();
		}
	}

	private void Send09()
	{
		Overlay09 overlay = overlay09;
		if (social == null || overlay == null)
		{
			return;
		}
		try
		{
			string body = overlay.box.Text.Trim();
			Buzz buzz = Buzz.NewPost(body, anchor08, followers08, social.posts.Any((Buzz x) => string.Equals(x.body, body, StringComparison.OrdinalIgnoreCase)));
			Capture09(buzz, reply09);
			social.posts.Add(buzz);
			try
			{
				social.Save();
			}
			catch
			{
				social.posts.Remove(buzz);
				throw;
			}
			reply09 = null;
			overlay.box.Clear();
			RefreshSocial();
			Enhance(buzz.id);
			page09 = ((timeline.Count > 1 && timeline[0].mine && timeline[1].tag != "FIGHT NIGHT") ? 1 : 0);
			NotifyOverlay();
			overlay.result.Text = "Posted locally    /    " + followers08.ToString("N0") + " followers";
		}
		catch (Exception)
		{
			overlay.result.Text = "Couldn’t post. Check your text or reopen the feed.";
		}
	}

	private void FadeIn10()
	{
		if (!SystemInformation.IsMenuAnimationEnabled || !overlay09.Visible)
		{
			overlay09.Opacity = 0.98;
			return;
		}
		overlay09.Opacity = 0.1;
		fadeClock10.Restart();
		fade10.Start();
	}

	private void Compact10(bool mini)
	{
		Overlay09 overlay = overlay09;
		compact10 = mini;
		overlay.SuspendLayout();
		foreach (Control item in (ArrangedElementCollection)overlay.Controls)
		{
			Control val = item;
			if (val.Top >= 150)
			{
				val.Visible = !mini;
			}
		}
		overlay.ClientSize = new Size(360, mini ? 143 : 420);
		compactButton10.Text = (mini ? "Feed" : "Mini");
		overlay.ResumeLayout();
		Position09();
		overlay.Invalidate();
	}

	private string Last10()
	{
		if (history07.Rows.Count == 0)
		{
			return "Awaiting first matchup";
		}
		DataGridViewCellCollection cells = history07.Rows[0].Cells;
		return string.Concat(cells[0].Value, "    /    ", cells[1].Value, "    /    ", cells[2].Value, "   R", cells[3].Value);
	}

	private void Flash10()
	{
		if (hudOn09 && overlay09 != null)
		{
			notice10.Stop();
			notice10.Start();
			overlay09.Invalidate();
		}
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	private static extern uint ReadPad10(uint index, out PadState10 state);

	private void PollPad10()
	{
		if (!pad10 || !this.Enabled || !this.Visible)
		{
			return;
		}
		try
		{
			if (ReadPad10(0u, out var state) != 0)
			{
				prior10 = 0;
				return;
			}
			int keys = state.keys;
			int num = keys & ~prior10;
			prior10 = keys;
			if (num == 0 || (keys & 0x20) == 0)
			{
				return;
			}
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != this.Handle && (overlay09 == null || foregroundWindow != overlay09.Handle) && foregroundWindow != FindGame09())
			{
				return;
			}
			if (((uint)num & 0x10u) != 0)
			{
				Toggle09();
			}
			else
			{
				if (!hudOn09)
				{
					return;
				}
				if (((uint)num & 0x1000u) != 0)
				{
					Compact10(!compact10);
				}
				else if (!compact10)
				{
					if (((uint)num & 8u) != 0 && page09 + 1 < timeline.Count)
					{
						page09++;
					}
					if (((uint)num & 4u) != 0 && page09 > 0)
					{
						page09--;
					}
					NotifyOverlay();
				}
			}
		}
		catch (DllNotFoundException)
		{
			pad10 = false;
			status.Text = "XInput unavailable. Use the keyboard overlay shortcut.";
		}
	}

	private void BuildOverlay09()
	{
		Overlay09 h = (overlay09 = new Overlay09());
		compact10 = false;
		fade10.Tick += delegate
		{
			double num2 = Math.Min(1.0, fadeClock10.ElapsedMilliseconds / 190.0);
			h.Opacity = 0.98 * (1.0 - Math.Pow(1.0 - num2, 3.0));
			if (num2 >= 1.0)
			{
				fade10.Stop();
			}
		};
		notice10.Tick += delegate
		{
			notice10.Stop();
			h.Invalidate();
		};
		Func<string, int, int, int, Action, Button> func = delegate(string label, int x, int y, int w, Action click)
		{
			Button val5 = Btn(label, delegate
			{
				click();
			});
			val5.Dock = 0;
			val5.SetBounds(x, y, w, 30);
			h.Controls.Add(val5);
			return val5;
		};
		func("×", 312, 10, 34, Toggle09);
		compactButton10 = func("Mini", 243, 10, 64, delegate
		{
			Compact10(!compact10);
		});
		h.prev = func("‹", 14, 268, 42, delegate
		{
			if (page09 > 0)
			{
				page09--;
			}
			NotifyOverlay();
		});
		h.next = func("›", 62, 268, 42, delegate
		{
			if (page09 + 1 < timeline.Count)
			{
				page09++;
			}
			NotifyOverlay();
		});
		h.respond = func("Reply", 112, 268, 101, delegate
		{
			Buzz buzz2 = Current09();
			if (buzz2 != null && !buzz2.mine)
			{
				if (h.box.Text.Trim().Length > 0)
				{
					h.result.Text = "Finish or clear your draft before replying.";
				}
				else
				{
					reply09 = buzz2;
					h.box.Text = buzz2.user + " ";
					h.box.Focus();
					h.box.SelectionStart = h.box.TextLength;
				}
			}
		});
		func("Open app", 221, 268, 125, delegate
		{
			Toggle09();
			if ((int)this.WindowState == 1)
			{
				this.WindowState = 0;
			}
			this.Activate();
			tabs.SelectedIndex = 10;
		});
		Overlay09 obj = h;
		TextBox val = new TextBox();
		val.Multiline = true;
		val.ScrollBars = (ScrollBars)2;
		val.BackColor = Ink.Card;
		val.ForeColor = Ink.Light;
		val.MaxLength = 280;
		val.Font = new Font("Segoe UI", 10f);
		val.BorderStyle = (BorderStyle)1;
		val.AccessibleName = "Simulated post";
		obj.box = val;
		h.box.SetBounds(14, 308, 332, 61);
		h.Controls.Add(h.box);
		h.send = func("Post", 258, 379, 88, Send09);
		h.send.BackColor = Ink.Red;
		Overlay09 obj2 = h;
		Label val2 = new Label();
		val2.Text = "Simulated feed  /  Ctrl + Enter";
		val2.ForeColor = Ink.Dim;
		val2.Font = new Font("Segoe UI", 8.5f);
		val2.TextAlign = (ContentAlignment)16;
		obj2.result = val2;
		h.result.SetBounds(14, 374, 238, 39);
		h.Controls.Add(h.result);
		h.KeyDown += delegate (object o, KeyEventArgs e)
		{
			if (e.Control && (int)e.KeyCode == 77)
			{
				e.SuppressKeyPress = true;
				Compact10(!compact10);
			}
			else if ((int)e.KeyCode == 27)
			{
				e.SuppressKeyPress = true;
				Toggle09();
			}
			else if (!compact10 && e.Control && (int)e.KeyCode == 13)
			{
				e.SuppressKeyPress = true;
				Send09();
			}
		};
		h.FormClosing += delegate (object o, FormClosingEventArgs e)
		{
			if ((int)e.CloseReason == 3)
			{
				(e).Cancel = true;
				if (hudOn09)
				{
					Toggle09();
				}
			}
		};
		h.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Studio.Backdrop(graphics, new Rectangle(0, 0, 360, 106));
			Studio.Fade(graphics, new Rectangle(0, 0, 360, 106), Ink.Black, Color.FromArgb(85, Ink.Black), 0f);
			Ink.Fill(graphics, Studio.Hot, 0, 0, 360, 3);
			Ink.Type(graphics, "CAREER COMPANION    /    " + ((game09 == IntPtr.Zero) ? "PREVIEW" : "IN GAME"), "Segoe UI", 11f, Ink.Light, new Rectangle(15, 9, 225, 23), (FontStyle)1, 0);
			int num = 15;
			if (face07 != null)
			{
				GraphicsState val3 = graphics.Save();
				graphics.SetClip(new Rectangle(10, 29, 53, 41));
				graphics.InterpolationMode = (InterpolationMode)7;
				graphics.DrawImage(face07, (face07.Width == 128) ? new Rectangle(13, 28, 45, 45) : new Rectangle(-15, 27, 102, 102));
				graphics.Restore(val3);
				num = 67;
			}
			Studio.Display(graphics, (fighter == null) ? "SELECT FIGHTER" : fighter.Name.ToUpperInvariant(), new Rectangle(num, 40, 342 - num, 26), Color.White);
			Ink.Type(graphics, (season07 == null) ? "No saved fights" : (season07.w + "–" + season07.l + "–" + season07.draw + "     /     Season " + (season07.year + 1) + "     /     " + followers08.ToString("N0") + " followers"), "Segoe UI", 13f, Ink.Light, new Rectangle(15, 72, 330, 23), (FontStyle)1, 0);
			string text = Pick100();
			if (!notice10.Enabled && text != "")
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, booking.name, "Segoe UI", 14f, Ink.Light, new Rectangle(13, 107, 192, 34), (FontStyle)1, 0);
				Ink.Type(graphics, text, "Segoe UI", 13f, Ink.Gold, new Rectangle(202, 107, 145, 34), (FontStyle)1, (TextFormatFlags)2);
			}
			else
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, (notice10.Enabled || booking == null) ? Last10() : ("NEXT    /    " + booking.name), "Segoe UI", 14f, Ink.Gold, new Rectangle(15, 107, 330, 34), (FontStyle)1, 0);
			}
			if (notice10.Enabled)
			{
				Ink.Fill(graphics, Ink.Gold, 0, 106, 4, 37);
			}
			if (!compact10)
			{
				Buzz buzz = Current09();
				if (buzz != null)
				{
					Ink.Type(graphics, buzz.mine ? player08 : buzz.user, "Segoe UI", 14f, buzz.rival ? Ink.Gold : Mint07, new Rectangle(15, 150, 234, 24), (FontStyle)1, 0);
					Ink.Type(graphics, page09 + 1 + " / " + timeline.Count, "Segoe UI", 12f, Ink.Dim, new Rectangle(250, 150, 92, 24), (FontStyle)1, (TextFormatFlags)2);
					bool hasContext = buzz.HasContext;
					if (hasContext)
					{
						Ink.Type(graphics, (buzz.replyingTo == null) ? buzz.Context(player08) : (buzz.ReplyCaption(player08) + "   ·   " + Regex.Replace(buzz.replyingTo.body, "^@\\w+\\s+", "").Replace("\n", " ").Replace("\r", " ")), "Segoe UI", 12f, Ink.Dim, new Rectangle(15, 174, 330, 20), (FontStyle)1, 0);
					}
					Font val4 = new Font("Segoe UI", 10f);
					try
					{
						TextRenderer.DrawText(graphics, buzz.body, val4, new Rectangle(15, hasContext ? 198 : 179, 330, hasContext ? 64 : 82), Ink.Light, (TextFormatFlags)268470288);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
			}
		};
	}
}
