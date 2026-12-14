using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UFC3Editor;

public partial class EditorForm
{
	/// <summary>Fixes Reborn's fighter pictures, or puts the originals back. With <paramref name="preview"/> it only saves a picture.</summary>
	internal void CardsDialog(string preview)
	{
		string game = root;
		Cursor.Current = Cursors.WaitCursor;
		bool isFixed = FighterCards.Fixed(game).Count > 0;
		string recomp = GameEdition.Detect(Library, new string[2] { RootMemory.Load(), DefaultRoot }).FirstOrDefault((string x) => GameEdition.Kind(x) == GameKind.Recomp);
		Cursor.Current = Cursors.Default;
		using Form form = new Form
		{
			Text = "Fighter cards",
			ClientSize = new Size(560, 300),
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
			Text = isFixed ? "FIGHTER CARDS ARE FIXED" : "FIX FIGHTER CARDS",
			Bounds = new Rectangle(24, 16, 520, 40)
		};
		Theme.UseDisplay(title, 21f);
		Label info = new Label
		{
			Text = isFixed ? "The career news and matchup pictures show the fighters in this game. You can put Reborn's own pictures back at any time, for example before playing online." : ("Some of Reborn's career news and matchup pictures show the 2012 fighter who used to be in that slot, or a grey silhouette. This makes new pictures from the game's own fighter models.\n\nIt takes about a minute and keeps the originals, which need about 0.5 GB." + ((recomp == null) ? " Three fighters need the Recomp on this PC and stay as they are without it." : "")),
			ForeColor = Ink.Dim,
			Bounds = new Rectangle(26, 60, 508, 112)
		};
		Label state = new Label
		{
			Text = "Close the game first. These files are also used online and by UFC3MONS.",
			ForeColor = Ink.Gold,
			Bounds = new Rectangle(26, 176, 508, 36)
		};
		ProgressBar bar = new ProgressBar
		{
			Bounds = new Rectangle(26, 218, 508, 10),
			Visible = false
		};
		Button close = Btn("Not now", null);
		Button go = Btn(isFixed ? "Put originals back" : "Fix cards", null);
		go.BackColor = Ink.Red;
		foreach (Button button in new Button[2] { close, go })
		{
			button.Dock = DockStyle.None;
		}
		close.SetBounds(214, 244, 130, 37);
		go.SetBounds(354, 244, 180, 37);
		bool cancel = false;
		bool working = false;
		close.Click += delegate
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
		go.Click += async delegate
		{
			if (working)
			{
				return;
			}
			working = true;
			cancel = false;
			go.Enabled = false;
			close.Text = "Cancel";
			close.Enabled = !isFixed;
			state.ForeColor = Ink.Light;
			bool done = false;
			try
			{
				if (isFixed)
				{
					state.Text = "Putting the originals back…";
					await Task.Run(() => FighterCards.Restore(game));
					state.Text = "Reborn's own pictures are back.";
				}
				else
				{
					state.Text = "Making the pictures…";
					bar.Value = 0;
					bar.Visible = true;
					FighterCards.Result result = await Task.Run(() => FighterCards.Fix(game, roster.NamesById, recomp, delegate(int percent)
					{
						form.BeginInvoke((Action)delegate
						{
							bar.Value = Math.Max(bar.Value, Math.Min(100, percent));
							if (percent >= 90)
							{
								state.Text = "Saving…";
								close.Enabled = false;
							}
						});
						return !cancel;
					}));
					state.Text = "Done: " + result.Cards + " fighters have new cards." + ((result.Skipped.Count == 0) ? "" : (" " + result.Skipped.Count + " stayed as they were.")) + " You can start the game.";
				}
				status.Text = state.Text;
				done = true;
			}
			catch (OperationCanceledException)
			{
				state.Text = "Cancelled. Nothing was changed.";
			}
			catch (Exception ex)
			{
				state.Text = ((ex as AggregateException)?.InnerException ?? ex).Message;
				state.ForeColor = Ink.Gold;
			}
			finally
			{
				working = false;
				bar.Visible = false;
				close.Enabled = true;
				close.Text = done ? "Close" : "Not now";
				go.Enabled = !done;
			}
		};
		form.Controls.AddRange(new Control[6] { title, info, state, bar, close, go });
		form.ActiveControl = close;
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
}
