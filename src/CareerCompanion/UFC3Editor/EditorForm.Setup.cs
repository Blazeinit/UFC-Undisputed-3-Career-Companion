using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace UFC3Editor;

public partial class EditorForm
{
	/// <summary>Games this PC knows about: the ones the player found, the open one and the default Recomp folder.</summary>
	private string[] KnownGames()
	{
		return RootMemory.LoadGames().Concat(new string[2] { root, DefaultRoot }).ToArray();
	}

	/// <summary>
	/// "Find your games": one row for the Recomp and one for Undisputed Reborn, filled in with what was found on this
	/// PC. Either may stay empty, but not both. Returns the chosen games, or null when the window was closed.
	/// With <paramref name="preview"/> it only saves a picture.
	/// </summary>
	internal List<string> FindGames(bool firstStart, string preview = null)
	{
		List<string> found = GameEdition.Detect(Library, KnownGames());
		string[] picked = new string[2]
		{
			found.FirstOrDefault((string x) => GameEdition.Kind(x) == GameKind.Recomp),
			found.FirstOrDefault((string x) => GameEdition.Kind(x) == GameKind.Reborn) ?? found.FirstOrDefault((string x) => GameEdition.Kind(x) == GameKind.Mons)
		};
		using Form form = new Form
		{
			Text = "Find your games",
			ClientSize = new Size(640, 420),
			FormBorderStyle = FormBorderStyle.FixedDialog,
			MaximizeBox = false,
			MinimizeBox = false,
			StartPosition = FormStartPosition.CenterScreen,
			BackColor = Ink.Page,
			ForeColor = Ink.Light,
			Font = this.Font,
			Icon = this.Icon,
			ShowInTaskbar = firstStart
		};
		Label title = new Label
		{
			Text = firstStart ? "WELCOME   /   FIND YOUR GAMES" : "FIND YOUR GAMES",
			Bounds = new Rectangle(28, 18, 590, 40)
		};
		Theme.UseDisplay(title, 21f);
		Label info = new Label
		{
			Text = "Show the Companion where your games are. You can use one or both, and switch between them any time with Switch game in the sidebar.",
			ForeColor = Ink.Dim,
			Bounds = new Rectangle(30, 62, 580, 44)
		};
		form.Controls.AddRange(new Control[2] { title, info });
		string[] names = new string[2] { "UFC UNDISPUTED 3 RECOMP", "UNDISPUTED REBORN 1.1" };
		string[] hints = new string[2] { "The folder with ufc3.exe, for example UFC3-Recomp-v1.2.2.", "The \"Undisputed Reborn 1.1\" or UFC3MONS folder. Both editions are found." };
		Label[] paths = new Label[2];
		ToolTip tips = new ToolTip();
		form.Disposed += delegate { tips.Dispose(); };
		Button start = Btn(firstStart ? "Start" : "Save", null);
		Action refresh = delegate
		{
			for (int i = 0; i < 2; i++)
			{
				paths[i].Text = (picked[i] == null) ? "Not chosen" : ShortPath(picked[i]);
				tips.SetToolTip(paths[i], picked[i] ?? "");
				paths[i].ForeColor = (picked[i] == null) ? Ink.Dim : Ink.Light;
			}
			start.Enabled = picked.Any((string x) => x != null);
		};
		for (int i = 0; i < 2; i++)
		{
			int row = i;
			int top = 122 + row * 118;
			Panel card = new Panel
			{
				BackColor = Ink.Card,
				Bounds = new Rectangle(28, top, 584, 104)
			};
			Label name = new Label
			{
				Text = names[row],
				Font = new Font(this.Font, FontStyle.Bold),
				Bounds = new Rectangle(16, 18, 330, 22)
			};
			Label hint = new Label
			{
				Text = hints[row],
				ForeColor = Ink.Dim,
				Bounds = new Rectangle(16, 52, 552, 20)
			};
			paths[row] = new Label
			{
				AutoEllipsis = true,
				Bounds = new Rectangle(16, 74, 552, 22)
			};
			Button browse = Btn("Find…", delegate
			{
				string chosen = BrowseGame(form, row == 0, picked[row]);
				if (chosen != null)
				{
					picked[row] = chosen;
					refresh();
				}
			});
			Button clear = Btn("Not used", delegate
			{
				picked[row] = null;
				refresh();
			});
			foreach (Button button in new Button[2] { browse, clear })
			{
				button.Dock = DockStyle.None;
			}
			clear.SetBounds(356, 12, 100, 34);
			browse.SetBounds(464, 12, 104, 34);
			card.Controls.AddRange(new Control[5] { name, hint, paths[row], clear, browse });
			form.Controls.Add(card);
		}
		start.Dock = DockStyle.None;
		start.BackColor = Ink.Red;
		start.SetBounds(452, 368, 160, 37);
		start.DialogResult = DialogResult.OK;
		Button cancel = Btn(firstStart ? "Quit" : "Cancel", null);
		cancel.Dock = DockStyle.None;
		cancel.SetBounds(332, 368, 110, 37);
		cancel.DialogResult = DialogResult.Cancel;
		form.Controls.AddRange(new Control[2] { cancel, start });
		form.AcceptButton = start;
		form.CancelButton = cancel;
		refresh();
		if (preview != null)
		{
			form.Show();
			Application.DoEvents();
			using Bitmap bitmap = new Bitmap(form.Width, form.Height);
			form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
			bitmap.Save(preview);
			return null;
		}
		if (form.ShowDialog(firstStart ? null : this) != DialogResult.OK)
		{
			return null;
		}
		List<string> games = picked.Where((string x) => x != null).ToList();
		RootMemory.SaveGames(games);
		return games;
	}

	/// <summary>A folder picker that keeps asking until the folder holds the right game, or the player gives up.</summary>
	private static string BrowseGame(IWin32Window owner, bool recomp, string start)
	{
		using FolderBrowserDialog dialog = new FolderBrowserDialog
		{
			Description = recomp ? "Choose the Recomp folder: the one with ufc3.exe." : "Choose the \"Undisputed Reborn 1.1\" folder, or the UFC3MONS folder.",
			SelectedPath = start ?? (Directory.Exists(Library) ? Library : "")
		};
		while (dialog.ShowDialog(owner) == DialogResult.OK)
		{
			string game = GameEdition.Resolve(dialog.SelectedPath);
			GameKind kind = GameEdition.Kind(game);
			if (recomp ? (kind == GameKind.Recomp) : (kind == GameKind.Reborn || kind == GameKind.Mons))
			{
				// For Reborn, prefer the Xenia folder; UFC3MONS is stored beside it.
				string outer = (kind == GameKind.Mons) ? Path.GetDirectoryName(game) : null;
				return (outer != null && GameEdition.Kind(outer) == GameKind.Reborn) ? outer : game;
			}
			string other = (kind == GameKind.None) ? "There's no game the Companion knows in that folder." : ("That's " + GameEdition.Name(game) + ".");
			if (MessageBox.Show(owner, other + "\n\n" + dialog.Description, "Find your games", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information) != DialogResult.Retry)
			{
				break;
			}
			dialog.SelectedPath = dialog.SelectedPath;
		}
		return null;
	}

	/// <summary>A long folder shown by its drive and last two folders, which tell games apart.</summary>
	internal static string ShortPath(string path)
	{
		string[] parts = path.TrimEnd('\\').Split('\\');
		return (parts.Length <= 4) ? path : (parts[0] + "\\…\\" + parts[parts.Length - 2] + "\\" + parts[parts.Length - 1]);
	}
}
