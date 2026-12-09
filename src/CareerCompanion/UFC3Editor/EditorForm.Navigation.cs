using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UFC3Editor;

/// <summary>Page list, quick jump (Ctrl+K), back and forward, and keyboard paging.</summary>
public partial class EditorForm
{
	/// <summary>Page names, indexed like the tab pages.</summary>
	private static readonly string[] PageNames = new string[14]
	{
		"Attributes", "Copy moves", "Techniques", "CRED shop", "Starting stats", "Camp training", "Body & head", "Career length", "Realism rules", "Dashboard",
		"Social feed", "Gear & tattoos", "Arenas & events", "My fighters"
	};

	private static readonly string[] PageIcons = new string[14]
	{
		"", "", "", "", "", "", "", "", "", "",
		"", "", "", ""
	};

	private static readonly string[] PageHelp = new string[14]
	{
		"Training actions and individual ratings", "Preview and import a roster moveset", "Edit individual techniques", "Change training program prices", "Set attributes for new careers", "Review learned techniques by camp", "Customise your fighter in Career", "Change the shared retirement schedule", "Optional age and retirement rules", "Career record and next fight",
		"Offline fans, opponents and predictions", "Shorts, sleeves and body artwork", "Apply, launch or restore career venues", "Select a saved career"
	};

	/// <summary>Sidebar sections and the pages in each, in sidebar order.</summary>
	private static readonly KeyValuePair<string, int[]>[] PageSections = new KeyValuePair<string, int[]>[3]
	{
		new KeyValuePair<string, int[]>("Career hub", new int[4] { 9, 13, 10, 8 }),
		new KeyValuePair<string, int[]>("Fighter studio", new int[6] { 0, 1, 2, 5, 11, 6 }),
		new KeyValuePair<string, int[]>("Game settings", new int[4] { 12, 7, 3, 4 })
	};

	private static readonly int[] PageOrder = PageSections.SelectMany((KeyValuePair<string, int[]> s) => s.Value).ToArray();

	private readonly List<int> pageHistory = new List<int>();

	private int pageHistoryAt = -1;

	private bool pageHistoryMoving;

	private static string SectionOf(int page)
	{
		foreach (KeyValuePair<string, int[]> section in PageSections)
		{
			if (Array.IndexOf(section.Value, page) >= 0)
			{
				return section.Key;
			}
		}
		return "";
	}

	/// <summary>Records a page visit so Back and Forward can return to it.</summary>
	private void RememberPage(int page)
	{
		if (pageHistoryMoving || page < 0)
		{
			return;
		}
		if (pageHistoryAt >= 0 && pageHistoryAt < pageHistory.Count && pageHistory[pageHistoryAt] == page)
		{
			return;
		}
		pageHistory.RemoveRange(pageHistoryAt + 1, pageHistory.Count - pageHistoryAt - 1);
		pageHistory.Add(page);
		if (pageHistory.Count > 50)
		{
			pageHistory.RemoveAt(0);
		}
		pageHistoryAt = pageHistory.Count - 1;
	}

	private void StepHistory(int step)
	{
		int next = pageHistoryAt + step;
		if (next < 0 || next >= pageHistory.Count)
		{
			return;
		}
		pageHistoryAt = next;
		pageHistoryMoving = true;
		try
		{
			tabs.SelectedIndex = pageHistory[next];
		}
		finally
		{
			pageHistoryMoving = false;
		}
	}

	private void StepPage(int step)
	{
		int at = Array.IndexOf(PageOrder, tabs.SelectedIndex);
		at = (at < 0) ? 0 : ((at + step + PageOrder.Length) % PageOrder.Length);
		tabs.SelectedIndex = PageOrder[at];
	}

	/// <summary>Keyboard navigation. Returns true if the key was used.</summary>
	private bool NavigationKey(Keys keys)
	{
		switch (keys)
		{
		case Keys.K | Keys.Control:
			QuickJump();
			return true;
		case Keys.Left | Keys.Alt:
		case Keys.BrowserBack:
			StepHistory(-1);
			return true;
		case Keys.Right | Keys.Alt:
		case Keys.BrowserForward:
			StepHistory(1);
			return true;
		case Keys.Tab | Keys.Control:
		case Keys.Next | Keys.Control:
			StepPage(1);
			return true;
		case Keys.Tab | Keys.Control | Keys.Shift:
		case Keys.Prior | Keys.Control:
			StepPage(-1);
			return true;
		default:
			return false;
		}
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (NavigationKey(keyData))
		{
			return true;
		}
		return base.ProcessCmdKey(ref msg, keyData);
	}

	/// <summary>Mouse back and forward buttons.</summary>
	private sealed class MouseHistory : IMessageFilter
	{
		private readonly EditorForm form;

		internal MouseHistory(EditorForm form)
		{
			this.form = form;
		}

		public bool PreFilterMessage(ref Message m)
		{
			if (m.Msg != 523 || Form.ActiveForm != form)
			{
				return false;
			}
			int button = (int)(((long)m.WParam >> 16) & 0xFFFF);
			form.StepHistory((button == 1) ? (-1) : 1);
			return true;
		}
	}

	private void InstallNavigation()
	{
		MouseHistory filter = new MouseHistory(this);
		Application.AddMessageFilter(filter);
		this.FormClosed += delegate
		{
			Application.RemoveMessageFilter(filter);
		};
		RememberPage(tabs.SelectedIndex);
		tabs.SelectedIndexChanged += delegate
		{
			RememberPage(tabs.SelectedIndex);
		};
	}

	private sealed class JumpItem
	{
		internal string Name;

		internal string Detail;

		internal string Keys;

		internal Action Go;
	}

	private List<JumpItem> JumpItems()
	{
		List<JumpItem> list = new List<JumpItem>();
		foreach (int page in PageOrder)
		{
			int target = page;
			list.Add(new JumpItem
			{
				Name = PageNames[page],
				Detail = SectionOf(page) + "  ·  " + PageHelp[page],
				Go = delegate
				{
					tabs.SelectedIndex = target;
				}
			});
		}
		for (int i = 0; i < 4; i++)
		{
			list[i].Keys = "Ctrl+" + (i + 1);
		}
		list.Add(new JumpItem
		{
			Name = "Launch game",
			Detail = "Start the Recomp with the applied promotion",
			Go = delegate
			{
				Guard(LaunchArena);
			}
		});
		list.Add(new JumpItem
		{
			Name = "Companion overlay",
			Detail = "Show or hide the in-game overlay",
			Keys = "Ctrl+Shift+U",
			Go = ToggleOverlay
		});
		list.Add(new JumpItem
		{
			Name = "Reload saves",
			Detail = "Rescan created fighters and roster careers",
			Go = delegate
			{
				Guard(delegate
				{
					if (Discard())
					{
						LoadRoot(rootBox.Text);
					}
				});
			}
		});
		list.Add(new JumpItem
		{
			Name = "Restore backup",
			Detail = "Review backups and restore an earlier edit",
			Go = delegate
			{
				Restore(this, EventArgs.Empty);
			}
		});
		list.Add(new JumpItem
		{
			Name = "Change Recomp folder",
			Detail = "Choose the game folder the Companion edits",
			Go = delegate
			{
				Browse(this, EventArgs.Empty);
			}
		});
		if (fighter != null && storyFile != null)
		{
			list.Add(new JumpItem
			{
				Name = "Edit profile",
				Detail = "Nickname, hometown, division and backstory",
				Go = delegate
				{
					tabs.SelectedIndex = 9;
					Guard(EditBackstory);
				}
			});
		}
		foreach (Fighter item in fighters.Items)
		{
			Fighter f = item;
			list.Add(new JumpItem
			{
				Name = f.Name,
				Detail = "Switch fighter  ·  " + f.ProfileLabel,
				Go = delegate
				{
					fighters.SelectedItem = f;
					tabs.SelectedIndex = 9;
				}
			});
		}
		return list;
	}

	/// <summary>Ctrl+K: type part of a page, action or fighter name and press Enter.</summary>
	private void QuickJump()
	{
		List<JumpItem> all = JumpItems();
		Form popup = new Form();
		popup.FormBorderStyle = FormBorderStyle.None;
		popup.ShowInTaskbar = false;
		popup.StartPosition = FormStartPosition.Manual;
		popup.BackColor = Ink.Line;
		popup.KeyPreview = true;
		popup.Padding = new Padding(1);
		Size size = new Size(Math.Min(620, this.ClientSize.Width - 80), Math.Min(470, this.ClientSize.Height - 120));
		popup.Size = size;
		popup.Location = this.PointToScreen(new Point((this.ClientSize.Width - size.Width) / 2 + 100, 90));
		TextBox query = new TextBox();
		query.Dock = DockStyle.Top;
		query.BorderStyle = BorderStyle.None;
		query.BackColor = Ink.Card;
		query.ForeColor = Ink.Light;
		query.Font = new Font("Segoe UI", 14f);
		Panel queryFrame = new Panel();
		queryFrame.Dock = DockStyle.Top;
		queryFrame.Height = 46;
		queryFrame.BackColor = Ink.Card;
		queryFrame.Padding = new Padding(16, 11, 16, 0);
		queryFrame.Controls.Add(query);
		ListBox results = new ListBox();
		results.Dock = DockStyle.Fill;
		results.BorderStyle = BorderStyle.None;
		results.BackColor = Ink.Page;
		results.ForeColor = Ink.Light;
		results.DrawMode = DrawMode.OwnerDrawFixed;
		results.ItemHeight = 46;
		results.IntegralHeight = false;
		Label hint = new Label();
		hint.Dock = DockStyle.Bottom;
		hint.Height = 26;
		hint.BackColor = Ink.Black;
		hint.ForeColor = Ink.Dim;
		hint.Font = new Font("Segoe UI", 8.5f);
		hint.Padding = new Padding(14, 0, 0, 0);
		hint.TextAlign = ContentAlignment.MiddleLeft;
		hint.Text = "↑ ↓  choose     Enter  open     Esc  close     Alt+←  back     Ctrl+Tab  next page";
		popup.Controls.Add(results);
		popup.Controls.Add(queryFrame);
		popup.Controls.Add(hint);
		Action filter = delegate
		{
			string[] words = query.Text.Trim().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			results.BeginUpdate();
			results.Items.Clear();
			// Name matches first (starts-with before contains), then matches in the description.
			foreach (JumpItem item in from item in all
				let haystack = item.Name + " " + item.Detail
				where words.All((string w) => haystack.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)
				orderby (words.Length == 0) ? 0 : (item.Name.StartsWith(words[0], StringComparison.OrdinalIgnoreCase) ? 0 : ((item.Name.IndexOf(words[0], StringComparison.OrdinalIgnoreCase) >= 0) ? 1 : 2))
				select item)
			{
				results.Items.Add(item);
			}
			if (results.Items.Count > 0)
			{
				results.SelectedIndex = 0;
			}
			results.EndUpdate();
		};
		results.DrawItem += delegate (object sender, DrawItemEventArgs e)
		{
			if (e.Index < 0)
			{
				return;
			}
			JumpItem item = (JumpItem)results.Items[e.Index];
			bool selected = (e.State & DrawItemState.Selected) != 0;
			Graphics g = e.Graphics;
			Ink.Fill(g, selected ? Color.FromArgb(44, 44, 52) : Ink.Page, e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
			if (selected)
			{
				Ink.Fill(g, Ink.Red, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
			}
			Theme.Text(g, item.Name.ToUpperInvariant(), Theme.Heading, 18f, selected ? Color.White : Ink.Light, new RectangleF(e.Bounds.X + 18, e.Bounds.Y + 3, e.Bounds.Width - 140, 22f), StringAlignment.Near, 0.6f);
			using Font small = new Font("Segoe UI", 8.5f);
			TextRenderer.DrawText(g, item.Detail, small, new Rectangle(e.Bounds.X + 18, e.Bounds.Y + 25, e.Bounds.Width - 140, 18), Ink.Dim, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
			if (item.Keys != null)
			{
				TextRenderer.DrawText(g, item.Keys, small, new Rectangle(e.Bounds.Right - 130, e.Bounds.Y, 116, e.Bounds.Height), Ink.Dim, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
			}
		};
		Action open = delegate
		{
			JumpItem item = results.SelectedItem as JumpItem;
			popup.Close();
			if (item != null)
			{
				this.BeginInvoke(item.Go);
			}
		};
		query.TextChanged += delegate
		{
			filter();
		};
		popup.KeyDown += delegate (object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				popup.Close();
			}
			else if (e.KeyCode == Keys.Return)
			{
				open();
			}
			else if (e.KeyCode == Keys.Down && results.Items.Count > 0)
			{
				results.SelectedIndex = Math.Min(results.Items.Count - 1, results.SelectedIndex + 1);
			}
			else if (e.KeyCode == Keys.Up && results.Items.Count > 0)
			{
				results.SelectedIndex = Math.Max(0, results.SelectedIndex - 1);
			}
			else
			{
				return;
			}
			e.Handled = true;
			e.SuppressKeyPress = true;
		};
		results.MouseClick += delegate
		{
			open();
		};
		popup.Deactivate += delegate
		{
			if (!popup.IsDisposed)
			{
				popup.BeginInvoke((Action)popup.Close);
			}
		};
		popup.FormClosed += delegate
		{
			this.BeginInvoke((Action)popup.Dispose);
		};
		filter();
		popup.Show(this);
		query.Focus();
	}
}
