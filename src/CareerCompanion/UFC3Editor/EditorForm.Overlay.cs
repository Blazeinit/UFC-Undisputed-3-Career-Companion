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

	private struct NativeRect
	{
		public int x;

		public int y;

		public int right;

		public int bottom;
	}

	private class OverlayWindow : Form
	{
		internal TextBox box;

		internal Button send;

		internal Button prev;

		internal Button next;

		internal Button respond;

		internal Label result;

		protected override bool ShowWithoutActivation => true;

		internal OverlayWindow()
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
			this.Opacity = 1.0;
		}
	}

	private struct GamepadState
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

	/// <summary>Registers a global hotkey; false when it is taken or the platform has no such API.</summary>
	private static bool TryRegisterHotKey(IntPtr h, int id, uint mods, uint key)
	{
		try
		{
			return RegisterHotKey(h, id, mods, key);
		}
		catch (EntryPointNotFoundException)
		{
			return false;
		}
		catch (DllNotFoundException)
		{
			return false;
		}
	}

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr h, int id);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr h, out NativeRect r);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr h, ref Point pt);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr h);

	private void InstallOverlay(RailButton hud)
	{
		hudButton = hud;
		Timer val = new Timer();
		val.Interval = 80;
		Timer pad = val;
		pad.Tick += delegate
		{
			PollGamepad();
		};
		pad.Start();
		this.FormClosed += delegate
		{
			(pad).Dispose();
			(overlayFade).Dispose();
			(overlayNotice).Dispose();
		};
		Timer val2 = new Timer();
		val2.Interval = 500;
		Timer tick = val2;
		this.Shown += delegate
		{
			if (!Environment.GetCommandLineArgs().Contains("--preview"))
			{
				hotkeysRegistered = TryRegisterHotKey(this.Handle, 17713, 16390u, 85u);
				if (!hotkeysRegistered)
				{
					hotkeysRegistered = TryRegisterHotKey(this.Handle, 17713, 16390u, 121u);
					hud.Text = (hotkeysRegistered ? "Overlay  Ctrl ⇧ F10" : "Overlay");
				}
				if (!hotkeysRegistered)
				{
					hotkeysRegistered = TryRegisterHotKey(this.Handle, 17713, 16389u, 120u);
					if (hotkeysRegistered)
					{
						hud.Text = "Overlay  Shift Alt F9";
					}
				}
				if (!hotkeysRegistered)
				{
					hud.Text = "Overlay   /   Click";
				}
				tick.Start();
			}
		};
		tick.Tick += delegate
		{
			if (overlayOn)
			{
				PositionOverlay();
			}
		};
		this.FormClosed += delegate
		{
			(tick).Dispose();
			if (hotkeysRegistered)
			{
				UnregisterHotKey(this.Handle, 17713);
			}
			if (overlayForm != null)
			{
				(overlayForm).Dispose();
			}
		};
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && m.WParam.ToInt32() == 17713)
		{
			if (this.Enabled)
			{
				ToggleOverlay();
			}
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	private void ToggleOverlay()
	{
		if (overlayForm == null || overlayForm.IsDisposed)
		{
			BuildOverlay();
		}
		overlayOn = !overlayOn;
		hudButton.Active = overlayOn;
		hudButton.Invalidate();
		if (!overlayOn)
		{
			overlayFade.Stop();
			bool containsFocus = overlayForm.ContainsFocus;
			overlayForm.Hide();
			if (containsFocus && gameWindow != IntPtr.Zero)
			{
				SetForegroundWindow(gameWindow);
			}
			return;
		}
		NotifyOverlay();
		gameWindow = FindGameWindow();
		PositionOverlay();
		if (!overlayForm.Visible && this.ContainsFocus)
		{
			overlayForm.Show();
		}
		FadeInOverlay();
		if (!hotkeysRegistered)
		{
			status.Text = "Hotkey unavailable. Use Overlay in the sidebar or the close button.";
		}
	}

	private IntPtr FindGameWindow()
	{
		bool mons = GameEdition.IsMons(root);
		string text = mons ? GameEdition.MonsProgram(root) : (Binary.Reborn(root) ? Path.Combine(root, "Xenia Canary") : root);
		if (text == null)
		{
			return IntPtr.Zero;
		}
		// UFC3MONS starts UFC3.exe, which hosts the game in one of data\ufc3-*.exe.
		Process[] processesByName = mons ? Process.GetProcesses().Where((Process x) => x.ProcessName.StartsWith("ufc3", StringComparison.OrdinalIgnoreCase)).ToArray() : Process.GetProcessesByName(Binary.Reborn(root) ? "xenia_canary" : "ufc3");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero && (mons ? process.MainModule.FileName.StartsWith(text + "\\", StringComparison.OrdinalIgnoreCase) : string.Equals(Path.GetDirectoryName(process.MainModule.FileName), text, StringComparison.OrdinalIgnoreCase)))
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

	private void PositionOverlay()
	{
		if (overlayForm == null || !overlayOn)
		{
			return;
		}
		IntPtr foregroundWindow = GetForegroundWindow();
		Point pt = Point.Empty;
		if (gameWindow == IntPtr.Zero || !GetClientRect(gameWindow, out var r))
		{
			gameWindow = FindGameWindow();
		}
		bool flag = gameWindow != IntPtr.Zero;
		if ((foregroundWindow != gameWindow && foregroundWindow != this.Handle && foregroundWindow != overlayForm.Handle) || (flag && IsIconic(gameWindow) && foregroundWindow != this.Handle))
		{
			overlayForm.Hide();
			return;
		}
		Rectangle rectangle = Screen.FromControl(this).WorkingArea;
		if (flag && !IsIconic(gameWindow) && GetClientRect(gameWindow, out r) && ClientToScreen(gameWindow, ref pt) && r.right > 380 && r.bottom > 450)
		{
			rectangle = new Rectangle(pt.X, pt.Y, r.right, r.bottom);
		}
		overlayForm.Location = new Point(rectangle.Right - overlayForm.Width - 16, rectangle.Top + Math.Min(60, Math.Max(8, (rectangle.Height - overlayForm.Height) / 3)));
		if (!overlayForm.Visible)
		{
			overlayForm.Show();
			FadeInOverlay();
		}
	}

	private Buzz CurrentOverlayPost()
	{
		if (overlayPage < 0 || overlayPage >= timeline.Count)
		{
			return null;
		}
		return timeline[overlayPage];
	}

	private void NotifyOverlay()
	{
		if (overlayForm != null && !overlayForm.IsDisposed)
		{
			if (overlayFile != socialFile)
			{
				overlayPage = 0;
				overlayNotice.Stop();
				overlayFile = socialFile;
				overlayForm.box.Clear();
				overlayReplyTo = null;
				overlayForm.result.Text = "Simulated feed  /  Ctrl + Enter";
			}
			Buzz buzz = timeline.FirstOrDefault();
			if (((buzz == null) ? "" : buzz.id) != overlayTopPost)
			{
				overlayTopPost = ((buzz == null) ? "" : buzz.id);
				overlayPage = 0;
			}
			if (overlayPage >= timeline.Count)
			{
				overlayPage = 0;
			}
			Buzz buzz2 = CurrentOverlayPost();
			overlayForm.prev.Enabled = overlayPage > 0;
			overlayForm.next.Enabled = overlayPage + 1 < timeline.Count;
			overlayForm.respond.Enabled = buzz2 != null && !buzz2.mine;
			TextBox box = overlayForm.box;
			bool enabled = (overlayForm.send.Enabled = social != null);
			box.Enabled = enabled;
			overlayForm.Invalidate();
		}
	}

	private void SendOverlayReply()
	{
		OverlayWindow overlay = overlayForm;
		if (social == null || overlay == null)
		{
			return;
		}
		try
		{
			string body = overlay.box.Text.Trim();
			Buzz buzz = Buzz.NewPost(body, anchorDate, followerCount, social.posts.Any((Buzz x) => string.Equals(x.body, body, StringComparison.OrdinalIgnoreCase)));
			LinkReply(buzz, overlayReplyTo);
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
			overlayReplyTo = null;
			overlay.box.Clear();
			RefreshSocial();
			Enhance(buzz.id);
			overlayPage = ((timeline.Count > 1 && timeline[0].mine && timeline[1].tag != "FIGHT NIGHT") ? 1 : 0);
			NotifyOverlay();
			overlay.result.Text = "Posted locally    /    " + followerCount.ToString("N0") + " followers";
		}
		catch (Exception)
		{
			overlay.result.Text = "Couldn’t post. Check your text or reopen the feed.";
		}
	}

	private void FadeInOverlay()
	{
		if (!SystemInformation.IsMenuAnimationEnabled || !overlayForm.Visible)
		{
			overlayForm.Opacity = 1.0;
			return;
		}
		overlayForm.Opacity = 0.1;
		overlayFadeClock.Restart();
		overlayFade.Start();
	}

	private void CompactOverlay(bool mini)
	{
		OverlayWindow overlay = overlayForm;
		overlayCompact = mini;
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
		compactButton.Text = (mini ? "Feed" : "Mini");
		overlay.ResumeLayout();
		PositionOverlay();
		overlay.Invalidate();
	}

	private string LastFightLine()
	{
		if (fightHistory.Rows.Count == 0)
		{
			return "Awaiting first matchup";
		}
		DataGridViewCellCollection cells = fightHistory.Rows[0].Cells;
		return string.Concat(cells[0].Value, "    /    ", cells[1].Value, "    /    ", cells[2].Value, "   R", cells[3].Value);
	}

	private void FlashOverlay()
	{
		if (overlayOn && overlayForm != null)
		{
			overlayNotice.Stop();
			overlayNotice.Start();
			overlayForm.Invalidate();
		}
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	private static extern uint XInputGetState(uint index, out GamepadState state);

	private void PollGamepad()
	{
		if (!gamepadOn || !this.Enabled || !this.Visible)
		{
			return;
		}
		try
		{
			if (XInputGetState(0u, out var state) != 0)
			{
				gamepadPrior = 0;
				return;
			}
			int keys = state.keys;
			int num = keys & ~gamepadPrior;
			gamepadPrior = keys;
			if (num == 0 || (keys & 0x20) == 0)
			{
				return;
			}
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != this.Handle && (overlayForm == null || foregroundWindow != overlayForm.Handle) && foregroundWindow != FindGameWindow())
			{
				return;
			}
			if (((uint)num & 0x10u) != 0)
			{
				ToggleOverlay();
			}
			else
			{
				if (!overlayOn)
				{
					return;
				}
				if (((uint)num & 0x1000u) != 0)
				{
					CompactOverlay(!overlayCompact);
				}
				else if (!overlayCompact)
				{
					if (((uint)num & 8u) != 0 && overlayPage + 1 < timeline.Count)
					{
						overlayPage++;
					}
					if (((uint)num & 4u) != 0 && overlayPage > 0)
					{
						overlayPage--;
					}
					NotifyOverlay();
				}
			}
		}
		catch (DllNotFoundException)
		{
			gamepadOn = false;
			status.Text = "XInput unavailable. Use the keyboard overlay shortcut.";
		}
	}

	private void BuildOverlay()
	{
		OverlayWindow h = (overlayForm = new OverlayWindow());
		overlayCompact = false;
		// A rebuilt overlay adds new handlers; the old window's handlers do nothing once it is closed.
		// The fade ends fully opaque: a see-through (layered) window over the game would make
		// Windows blend it into every game frame for as long as the overlay is up.
		overlayFade.Tick += delegate
		{
			if (h.IsDisposed)
			{
				return;
			}
			double num2 = Math.Min(1.0, overlayFadeClock.ElapsedMilliseconds / 190.0);
			h.Opacity = ((num2 >= 1.0) ? 1.0 : Math.Max(0.1, 1.0 - Math.Pow(1.0 - num2, 3.0)));
			if (num2 >= 1.0)
			{
				overlayFade.Stop();
			}
		};
		overlayNotice.Tick += delegate
		{
			overlayNotice.Stop();
			if (!h.IsDisposed)
			{
				h.Invalidate();
			}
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
		func("×", 312, 10, 34, ToggleOverlay);
		compactButton = func("Mini", 243, 10, 64, delegate
		{
			CompactOverlay(!overlayCompact);
		});
		h.prev = func("‹", 14, 268, 42, delegate
		{
			if (overlayPage > 0)
			{
				overlayPage--;
			}
			NotifyOverlay();
		});
		h.next = func("›", 62, 268, 42, delegate
		{
			if (overlayPage + 1 < timeline.Count)
			{
				overlayPage++;
			}
			NotifyOverlay();
		});
		h.respond = func("Reply", 112, 268, 101, delegate
		{
			Buzz buzz2 = CurrentOverlayPost();
			if (buzz2 != null && !buzz2.mine)
			{
				if (h.box.Text.Trim().Length > 0)
				{
					h.result.Text = "Finish or clear your draft before replying.";
				}
				else
				{
					overlayReplyTo = buzz2;
					h.box.Text = buzz2.user + " ";
					h.box.Focus();
					h.box.SelectionStart = h.box.TextLength;
				}
			}
		});
		func("Open app", 221, 268, 125, delegate
		{
			ToggleOverlay();
			if ((int)this.WindowState == 1)
			{
				this.WindowState = 0;
			}
			this.Activate();
			tabs.SelectedIndex = 10;
		});
		OverlayWindow obj = h;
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
		h.send = func("Post", 258, 379, 88, SendOverlayReply);
		h.send.BackColor = Ink.Red;
		OverlayWindow obj2 = h;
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
				CompactOverlay(!overlayCompact);
			}
			else if ((int)e.KeyCode == 27)
			{
				e.SuppressKeyPress = true;
				ToggleOverlay();
			}
			else if (!overlayCompact && e.Control && (int)e.KeyCode == 13)
			{
				e.SuppressKeyPress = true;
				SendOverlayReply();
			}
		};
		h.FormClosing += delegate (object o, FormClosingEventArgs e)
		{
			if ((int)e.CloseReason == 3)
			{
				(e).Cancel = true;
				if (overlayOn)
				{
					ToggleOverlay();
				}
			}
		};
		h.Paint += delegate (object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Studio.Backdrop(graphics, new Rectangle(0, 0, 360, 106));
			Studio.Fade(graphics, new Rectangle(0, 0, 360, 106), Ink.Black, Color.FromArgb(85, Ink.Black), 0f);
			Ink.Fill(graphics, Studio.Hot, 0, 0, 360, 3);
			Ink.Type(graphics, "CAREER COMPANION    /    " + ((gameWindow == IntPtr.Zero) ? "PREVIEW" : "IN GAME"), "Segoe UI", 11f, Ink.Light, new Rectangle(15, 9, 225, 23), (FontStyle)1, 0);
			int num = 15;
			if (facePhoto != null)
			{
				GraphicsState val3 = graphics.Save();
				graphics.SetClip(new Rectangle(10, 29, 53, 41));
				graphics.InterpolationMode = (InterpolationMode)7;
				graphics.DrawImage(facePhoto, (facePhoto.Width == 128) ? new Rectangle(13, 28, 45, 45) : new Rectangle(-15, 27, 102, 102));
				graphics.Restore(val3);
				num = 67;
			}
			Studio.Display(graphics, (fighter == null) ? "SELECT FIGHTER" : fighter.Name.ToUpperInvariant(), new Rectangle(num, 40, 342 - num, 26), Color.White);
			Ink.Type(graphics, (careerSeason == null) ? "No saved fights" : (careerSeason.w + "–" + careerSeason.l + "–" + careerSeason.draw + "     /     Season " + (careerSeason.year + 1) + "     /     " + followerCount.ToString("N0") + " followers"), "Segoe UI", 13f, Ink.Light, new Rectangle(15, 72, 330, 23), (FontStyle)1, 0);
			string text = PredictionLine();
			if (!overlayNotice.Enabled && text != "")
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, booking.name, "Segoe UI", 14f, Ink.Light, new Rectangle(13, 107, 192, 34), (FontStyle)1, 0);
				Ink.Type(graphics, text, "Segoe UI", 13f, Ink.Gold, new Rectangle(202, 107, 145, 34), (FontStyle)1, (TextFormatFlags)2);
			}
			else
			{
				Ink.Fill(graphics, Ink.Card, 0, 106, 360, 37);
				Ink.Type(graphics, (overlayNotice.Enabled || booking == null) ? LastFightLine() : ("NEXT    /    " + booking.name), "Segoe UI", 14f, Ink.Gold, new Rectangle(15, 107, 330, 34), (FontStyle)1, 0);
			}
			if (overlayNotice.Enabled)
			{
				Ink.Fill(graphics, Ink.Gold, 0, 106, 4, 37);
			}
			if (!overlayCompact)
			{
				Buzz buzz = CurrentOverlayPost();
				if (buzz != null)
				{
					Ink.Type(graphics, buzz.mine ? playerName : buzz.user, "Segoe UI", 14f, buzz.rival ? Ink.Gold : Mint, new Rectangle(15, 150, 234, 24), (FontStyle)1, 0);
					Ink.Type(graphics, overlayPage + 1 + " / " + timeline.Count, "Segoe UI", 12f, Ink.Dim, new Rectangle(250, 150, 92, 24), (FontStyle)1, (TextFormatFlags)2);
					bool hasContext = buzz.HasContext;
					if (hasContext)
					{
						Ink.Type(graphics, (buzz.replyingTo == null) ? buzz.Context(playerName) : (buzz.ReplyCaption(playerName) + "   ·   " + Regex.Replace(buzz.replyingTo.body, "^@\\w+\\s+", "").Replace("\n", " ").Replace("\r", " ")), "Segoe UI", 12f, Ink.Dim, new Rectangle(15, 174, 330, 20), (FontStyle)1, 0);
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
