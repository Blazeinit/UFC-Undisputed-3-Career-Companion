using System;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UFC3Editor;

public partial class EditorForm
{
	private RailButton updateButton;

	private Updater.Release update;

	private bool updateBusy;

	private void InstallUpdateButton(RailButton button)
	{
		updateButton = button;
		button.Click += delegate
		{
			if (update != null)
			{
				UpdateDialog(update, null);
			}
			else
			{
				CheckForUpdate(quiet: false);
			}
		};
		this.Shown += delegate
		{
			// Previews and tests never go online; a normal start looks at most once a day.
			string[] args = Environment.GetCommandLineArgs();
			bool flag = args.Length < 2 || args[1] == "--linked" || args[1] == "--after-update";
			if (flag && Updater.DueToday())
			{
				CheckForUpdate(quiet: true);
			}
		};
	}

	private async void CheckForUpdate(bool quiet)
	{
		if (updateBusy)
		{
			return;
		}
		updateBusy = true;
		try
		{
			if (!quiet)
			{
				status.Text = "Checking for updates…";
			}
			Updater.Release release = await Task.Run(() => Updater.Check());
			if (this.IsDisposed)
			{
				return;
			}
			if (release != null)
			{
				OfferUpdate(release);
				if (!quiet)
				{
					UpdateDialog(release, null);
				}
			}
			else if (!quiet)
			{
				status.Text = "You have the newest version, " + AppInfo.Display + ".";
			}
		}
		catch (Exception ex)
		{
			if (!quiet && !this.IsDisposed)
			{
				status.Text = "Update check failed. " + Updater.Explain(ex);
			}
		}
		finally
		{
			updateBusy = false;
		}
	}

	private void OfferUpdate(Updater.Release release)
	{
		update = release;
		updateButton.Text = "Update to " + release.Display;
		updateButton.Notice = true;
		updateButton.Invalidate();
		status.Text = "Version " + release.Display + " is available. Choose Update to " + release.Display + " in the sidebar.";
	}

	/// <summary>GitHub's Markdown as plain text: headings, bold and links lose their marks.</summary>
	internal static string PlainNotes(string notes)
	{
		string text = Regex.Replace((notes ?? "").Replace("\r\n", "\n"), "(?m)^#+\\s*", "");
		text = Regex.Replace(text, "\\*\\*(.+?)\\*\\*", "$1");
		text = Regex.Replace(text, "\\[([^\\]]+)\\]\\([^)]+\\)", "$1");
		text = Regex.Replace(text, "(?m)^[-*] ", "•  ");
		return text.Trim().Replace("\n", "\r\n");
	}

	/// <summary>Shows what is new and runs the update. With <paramref name="preview"/> it only saves a picture.</summary>
	internal void UpdateDialog(Updater.Release release, string preview)
	{
		using Form form = new Form
		{
			Text = "Update",
			ClientSize = new Size(560, 430),
			FormBorderStyle = FormBorderStyle.FixedDialog,
			MaximizeBox = false,
			MinimizeBox = false,
			StartPosition = FormStartPosition.CenterParent,
			BackColor = Ink.Page,
			ForeColor = Ink.Light,
			Font = this.Font,
			Icon = this.Icon
		};
		Label title = new Label
		{
			Text = "VERSION " + release.Display,
			Bounds = new Rectangle(24, 16, 500, 40)
		};
		Theme.UseDisplay(title, 21f);
		Label info = new Label
		{
			Text = "You have " + AppInfo.Display + ". The program restarts itself when it's done. Saves, backups and settings stay as they are.",
			ForeColor = Ink.Dim,
			Bounds = new Rectangle(26, 58, 508, 40)
		};
		TextBox notes = new TextBox
		{
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			BackColor = Ink.Card,
			ForeColor = Ink.Light,
			BorderStyle = BorderStyle.None,
			Text = PlainNotes(release.Notes),
			Bounds = new Rectangle(26, 104, 508, 232),
			TabStop = false
		};
		ProgressBar bar = new ProgressBar
		{
			Bounds = new Rectangle(26, 348, 508, 10),
			Visible = false
		};
		Button page = Btn("Release page", delegate
		{
			Process.Start(Updater.Project + "/releases/latest");
		});
		Button later = Btn("Not now", null);
		Button now = Btn("Update now", null);
		now.BackColor = Ink.Red;
		foreach (Button button in new Button[3] { page, later, now })
		{
			button.Dock = DockStyle.None;
		}
		page.SetBounds(26, 374, 140, 37);
		later.SetBounds(224, 374, 130, 37);
		now.SetBounds(364, 374, 170, 37);
		bool cancel = false;
		bool working = false;
		later.Click += delegate
		{
			if (working)
			{
				cancel = true;
			}
			else
			{
				form.Close();
			}
		};
		form.FormClosing += delegate(object sender, FormClosingEventArgs e)
		{
			if (working)
			{
				cancel = true;
				e.Cancel = true;
			}
		};
		now.Click += async delegate
		{
			if (working || !Discard())
			{
				return;
			}
			working = true;
			now.Enabled = false;
			later.Text = "Cancel";
			bar.Visible = true;
			string folder = null;
			try
			{
				info.Text = "Downloading " + release.Display + " from GitHub…";
				folder = await Task.Run(() => Updater.Fetch(release, delegate(int percent)
				{
					form.BeginInvoke((Action)delegate
					{
						bar.Value = Math.Max(0, Math.Min(100, percent));
					});
					return !cancel;
				}));
				if (folder == null)
				{
					info.Text = "Update cancelled. Nothing was changed.";
					return;
				}
				later.Enabled = false;
				info.Text = "Installing…";
				string exe = Application.ExecutablePath;
				Updater.Install(folder, exe);
				Updater.Restart(exe);
				dirty = false;
				working = false;
				form.Close();
				this.BeginInvoke((Action)Application.Exit);
			}
			catch (Exception ex)
			{
				info.Text = Updater.Explain(ex);
				info.ForeColor = Ink.Gold;
			}
			finally
			{
				Updater.Discard(folder);
				working = false;
				if (!form.IsDisposed)
				{
					bar.Visible = false;
					now.Enabled = true;
					later.Enabled = true;
					later.Text = "Not now";
					cancel = false;
				}
			}
		};
		form.Controls.AddRange(new Control[7] { title, info, notes, bar, page, later, now });
		form.ActiveControl = now;
		if (preview != null)
		{
			form.Show();
			Application.DoEvents();
			using Bitmap bitmap = new Bitmap(form.Width, form.Height);
			form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
			bitmap.Save(preview);
			return;
		}
		form.ShowDialog(this);
	}

	/// <summary>For --preview-update: the sidebar button and dialog as they look when an update is available.</summary>
	internal void UpdatePreview(string folder)
	{
		Updater.Release release = new Updater.Release
		{
			Version = new Version(1, 0, 9),
			Notes = "### New\r\n- **Faster start-up.**\r\n- Fixed: the overlay could stay behind the game.\r\n\r\n### Good to know\r\n- Close the game before saving."
		};
		UpdateDialog(release, System.IO.Path.Combine(folder, "dialog.png"));
		OfferUpdate(release);
		Application.DoEvents();
		using Bitmap bitmap = new Bitmap(this.Width, this.Height);
		this.DrawToBitmap(bitmap, new Rectangle(0, 0, this.Width, this.Height));
		bitmap.Save(System.IO.Path.Combine(folder, "window.png"));
	}
}
