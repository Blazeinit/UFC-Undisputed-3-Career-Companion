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

	internal void BackupPicker(string testRoot = null, string preview = null)
	{
		Binary.Require(root != null, "Load a game folder first.");
		string parent = Path.Combine(testRoot ?? root, "UFC3-Editor-Backups");
		List<Backups.Entry> list = new List<Backups.Entry>();
		int num = 0;
		if (Directory.Exists(parent))
		{
			string[] directories = Directory.GetDirectories(parent);
			foreach (string folder in directories)
			{
				try
				{
					Backups.Entry entry = Backups.Describe(folder);
					if (entry != null)
					{
						list.Add(entry);
					}
					else
					{
						num++;
					}
				}
				catch
				{
					num++;
				}
			}
		}
		Form val = new Form();
		val.Text = "UFC Undisputed 3   /   Backups";
		val.Icon = this.Icon;
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.ClientSize = new Size(950, 510);
		val.StartPosition = (FormStartPosition)4;
		val.FormBorderStyle = (FormBorderStyle)3;
		val.MaximizeBox = false;
		val.MinimizeBox = false;
		val.Font = this.Font;
		Form dlg = val;
		try
		{
			DataGridView grid = Grid();
			grid.Dock = 0;
			grid.SetBounds(20, 56, 910, 335);
			grid.ReadOnly = true;
			grid.SelectionMode = (DataGridViewSelectionMode)1;
			grid.Columns.Add("When", "Saved");
			grid.Columns.Add("Fighter", "Fighter / scope");
			grid.Columns.Add("Action", "Backup reason");
			grid.Columns.Add("Type", "Recovery");
			grid.Columns[0].FillWeight = 95f;
			grid.Columns[1].FillWeight = 125f;
			grid.Columns[2].FillWeight = 160f;
			grid.Columns[3].FillWeight = 60f;
			Label val2 = new Label();
			val2.Left = 20;
			val2.Top = 401;
			val2.Width = 910;
			val2.Height = 42;
			val2.ForeColor = Ink.Dim;
			Label info = val2;
			Label val3 = new Label();
			val3.Left = 20;
			val3.Top = 16;
			val3.Width = 910;
			val3.Height = 32;
			val3.Text = "BACKUPS     /     " + list.Count + " available" + ((num > 0) ? ("     /     " + num + " incomplete or unreadable") : "");
			val3.Font = new Font("Segoe UI", 12f, (FontStyle)1);
			Label val4 = val3;
			string chosen = null;
			Func<Backups.Entry> selected = () => (grid.CurrentRow != null) ? (grid.CurrentRow.Tag as Backups.Entry) : null;
			Button use = Btn("Restore selected", delegate
			{
				Backups.Entry entry4 = selected();
				if (entry4 != null && (int)MessageBox.Show(dlg, entry4.Who + "\n" + entry4.Action + "\n" + entry4.Time.ToString("dd MMM yyyy HH:mm:ss") + "\n\nRestore this backup? The editor will check for newer progress first.", "Restore backup", (MessageBoxButtons)4, (MessageBoxIcon)32, (MessageBoxDefaultButton)256) == 6)
				{
					chosen = Path.Combine(entry4.Folder, "backup.txt");
					dlg.Close();
				}
			});
			use.BackColor = Ink.Red;
			use.Dock = 0;
			use.SetBounds(747, 452, 183, 38);
			Button val5 = Btn("Browse backup.txt…", delegate
			{
				OpenFileDialog val8 = new OpenFileDialog();
				val8.InitialDirectory = parent;
				val8.Filter = "Editor manifest (backup.txt)|backup.txt";
				OpenFileDialog val9 = val8;
				try
				{
					if ((int)val9.ShowDialog(dlg) == 1)
					{
						chosen = val9.FileName;
						dlg.Close();
					}
				}
				finally
				{
					((IDisposable)val9)?.Dispose();
				}
			});
			val5.Dock = 0;
			val5.SetBounds(20, 452, 185, 38);
			Button val6 = Btn("Open folder", delegate
			{
				Guard(delegate
				{
					Backups.Entry entry3 = selected();
					Process.Start("explorer.exe", "\"" + ((entry3 == null) ? parent : entry3.Folder) + "\"");
				});
			});
			val6.Dock = 0;
			val6.SetBounds(216, 452, 140, 38);
			val6.Enabled = Directory.Exists(parent);
			Action update = delegate
			{
				Backups.Entry entry2 = selected();
				use.Enabled = entry2 != null && !entry2.Manual;
				info.Text = ((entry2 == null) ? "No completed backups found. New backups will appear here." : (Path.GetFileName(entry2.Folder) + (entry2.Manual ? "\nOpen the folder and follow RESTORE.txt. Manual recovery can replace newer shared data." : "")));
			};
			foreach (Backups.Entry item in list.OrderByDescending((Backups.Entry x) => x.Time))
			{
				int num2 = grid.Rows.Add(new object[4]
				{
					item.Time.ToString("dd MMM yy  HH:mm:ss"),
					item.Who,
					item.Action,
					item.Manual ? "Manual" : "Editor"
				});
				grid.Rows[num2].Tag = item;
			}
			grid.SelectionChanged += delegate
			{
				update();
			};
			dlg.Shown += delegate
			{
				update();
			};
			dlg.Controls.AddRange(new Control[6]
			{
				grid,
				val4,
				info,
				use,
				val5,
				val6
			});
			if (preview != null)
			{
				dlg.Shown += delegate
				{
					Bitmap val7 = new Bitmap(dlg.Width, dlg.Height);
					try
					{
						dlg.DrawToBitmap(val7, new Rectangle(0, 0, dlg.Width, dlg.Height));
						val7.Save(preview);
					}
					finally
					{
						((IDisposable)val7)?.Dispose();
					}
					dlg.Close();
				};
			}
			dlg.ShowDialog(this);
			if (chosen != null && Discard())
			{
				Transactions.Restore(root, chosen);
				LoadRoot(root);
				status.Text = "Backup restored. Previous state saved under Before Restore.";
			}
		}
		finally
		{
			if (dlg != null)
			{
				((IDisposable)dlg).Dispose();
			}
		}
	}
}
