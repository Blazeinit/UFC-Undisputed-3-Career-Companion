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

	/// <summary>The saves the career list reads: each account's UFC2012_CAF_??? folders and CAROLIST.DAT.
	/// The Recomp's ufc3-save-backup copies sit outside these folders and are never listed.</summary>
	internal static IEnumerable<string> SaveFiles(string game)
	{
		string path = Binary.Saves(game);
		if (!Directory.Exists(path))
		{
			yield break;
		}
		foreach (string account in (from x in Directory.GetDirectories(path)
			select Path.Combine(x, "5451087D\\00000001")).Concat(new string[1] { path }).Where(Directory.Exists))
		{
			try
			{
				string[] directories = Directory.GetDirectories(account, "UFC2012_CAF_???");
				foreach (string dir in directories)
				{
					string f = Path.Combine(dir, "CAFPRM.DAT");
					if (File.Exists(f))
					{
						yield return f;
					}
				}
			}
			finally
			{
			}
			string index = Path.Combine(account, "UFC2012_SYSTEM_DATA", "CAROLIST.DAT");
			if (File.Exists(index))
			{
				yield return index;
			}
		}
	}

	private string SaveFilesStamp()
	{
		return string.Join("|", from x in SaveFiles(root)
			orderby x
			select x + "#" + ((Path.GetFileName(x) == "CAROLIST.DAT" || scanWarning.Length > 0) ? File.GetLastWriteTimeUtc(x).Ticks : File.GetCreationTimeUtc(x).Ticks));
	}

	private void ScanCareers(List<string> rejected)
	{
		careers.Clear();
		foreach (string item in from x in SaveFiles(root)
			where Path.GetFileName(x) == "CAROLIST.DAT"
			select x)
		{
			try
			{
				byte[] array4 = File.ReadAllBytes(item);
				if (CareerRecord.RebornIndex(array4))
				{
					// Reborn has its own, larger roster-career index; created fighters are unaffected.
					continue;
				}
				careers.AddRange(CareerRecord.Read(item, array4).ToArray());
			}
			catch (Exception ex)
			{
				rejected.Add(ex.Message);
			}
		}
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		CareerRecord[] array = careers.ToArray();
		foreach (CareerRecord careerRecord in array)
		{
			try
			{
				if (!dictionary.TryGetValue(careerRecord.FileData, out var value))
				{
					value = (dictionary[careerRecord.FileData] = File.ReadAllBytes(careerRecord.FileData));
				}
				Fighter f = careerRecord.Project(value, root);
				int[] array3 = ((roster == null) ? new int[0] : (from x in roster.NamesById
					where string.Equals(x.Value, f.Name, StringComparison.OrdinalIgnoreCase)
					select x.Key).ToArray());
				if (array3.Length > 0)
				{
					f.FaceId = (array3.Contains(careerRecord.Id) ? careerRecord.Id : array3[0]);
				}
				fighters.Items.Add(f);
			}
			catch (Exception ex2)
			{
				rejected.Add(careerRecord.Name + " / " + ex2.Message);
				careers.Remove(careerRecord);
			}
		}
		scanWarning = string.Join("   /   ", rejected);
		snapshot = SaveFilesStamp();
		pendingScan = "";
		DrawLibrary();
		scanTimer.Start();
	}

	private void BuildLibrary()
	{
		TableLayoutPanel val = Tab("Fighter library", "Select a career to open its dashboard, move list, social feed and ratings.\nSearch by fighter name or slot. New saves appear after two checks, four seconds apart.");
		Panel val2 = new Panel();
		val2.Dock = (DockStyle)5;
		Panel val3 = val2;
		TextBox val4 = new TextBox();
		val4.Dock = (DockStyle)1;
		val4.BackColor = Ink.Line;
		val4.ForeColor = Ink.Light;
		val4.BorderStyle = (BorderStyle)1;
		val4.Font = new Font("Segoe UI", 12f);
		val4.AccessibleName = "Search by fighter name or slot";
		libraryFilter = val4;
		libraryFilter.TextChanged += delegate
		{
			DrawLibrary();
		};
		FlowLayoutPanel val5 = new FlowLayoutPanel();
		val5.Dock = (DockStyle)5;
		val5.AutoScroll = true;
		val5.WrapContents = false;
		val5.FlowDirection = (FlowDirection)1;
		val5.Padding = new Padding(0, 10, 0, 0);
		library = val5;
		val3.Controls.Add(library);
		val3.Controls.Add(libraryFilter);
		val.Controls.Add(val3, 0, 1);
		Label val6 = new Label();
		val6.Dock = (DockStyle)5;
		val6.TextAlign = (ContentAlignment)16;
		val6.ForeColor = Ink.Dim;
		val6.AutoEllipsis = true;
		Label foot = val6;
		val.Controls.Add(foot, 0, 2);
		library.SizeChanged += delegate
		{
			foreach (Control item in (ArrangedElementCollection)library.Controls)
			{
				Control val7 = item;
				val7.Width = Math.Max(200, library.ClientSize.Width - 30);
			}
		};
		library.Layout += delegate
		{
			foot.Text = ((scanWarning.Length > 0) ? scanWarning : (fighters.Items.Count - careers.Count + " created    /    " + careers.Count + ((careers.Count == 1) ? " roster career" : " roster careers") + "      •      Search by name or slot above"));
		};
		scanTimer.Tick += delegate
		{
			if (loading || string.IsNullOrEmpty(root) || !this.Enabled || Application.OpenForms.Cast<Form>().Any((Form w) => w.Modal))
			{
				return;
			}
			try
			{
				string text = SaveFilesStamp();
				if (text == snapshot)
				{
					pendingScan = "";
				}
				else if (HasRealEdits())
				{
					status.Text = "Saves changed. Finish edits before reloading.";
				}
				else if (text != pendingScan)
				{
					pendingScan = text;
				}
				else
				{
					LoadRoot(root);
				}
			}
			catch (Exception ex)
			{
				status.Text = "Save scan paused until next check. " + ex.Message;
			}
		};
		this.Disposed += delegate
		{
			(scanTimer).Dispose();
		};
	}

	private void DrawLibrary()
	{
		if (library == null)
		{
			return;
		}
		library.SuspendLayout();
		try
		{
			while (library.Controls.Count > 0)
			{
				(library.Controls[0]).Dispose();
			}
			Action<string, string, string, Image, Action> action = delegate(string name, string kind, string detail, Image photo, Action open)
			{
				if ((name + " " + detail).IndexOf(libraryFilter.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (photo != null)
					{
						photo.Dispose();
					}
				}
				else
				{
					SmoothPanel smoothPanel = new SmoothPanel();
					smoothPanel.Height = 99;
					smoothPanel.Width = Math.Max(200, library.ClientSize.Width - 30);
					smoothPanel.BackColor = Ink.Black;
					smoothPanel.Margin = new Padding(0, 0, 0, 9);
					smoothPanel.Cursor = Cursors.Hand;
					smoothPanel.AccessibleName = name;
					SmoothPanel row = smoothPanel;
					(row).Disposed += delegate
					{
						if (photo != null)
						{
							photo.Dispose();
						}
					};
					row.MouseEnter += delegate
					{
						row.BackColor = Ink.Line;
					};
					row.MouseLeave += delegate
					{
						row.BackColor = Ink.Black;
					};
					row.Paint += delegate (object sender, PaintEventArgs e)
					{
						Graphics graphics = e.Graphics;
						int width = row.Width;
						Color c = ((kind == "ROSTER CAREER") ? Ink.Gold : Ink.Red);
						Ink.Fill(graphics, c, 0, 0, 4, 99);
						if (photo != null)
						{
							graphics.DrawImage(photo, new Rectangle(13, 6, 87, 87));
						}
						else
						{
							Studio.Display(graphics, name.Substring(0, 1).ToUpperInvariant(), new Rectangle(43, 24, 46, 46), Ink.Dim);
						}
						Ink.Type(graphics, kind, "Segoe UI", 12f, Ink.Gold, new Rectangle(115, 8, width - 305, 20), (FontStyle)1, 0);
						Studio.Display(graphics, name.ToUpperInvariant(), new Rectangle(114, 30, width - 305, 32), Ink.Light);
						Ink.Type(graphics, detail, "Segoe UI", 13f, Ink.Dim, new Rectangle(115, 66, width - 305, 24), 0, 0);
						Ink.Type(graphics, (kind == "ROSTER CAREER") ? "View ratings   ›" : "Open fighter   ›", "Segoe UI", 15f, Ink.Light, new Rectangle(width - 157, 33, 155, 34), (FontStyle)1, 0);
					};
					row.Click += delegate
					{
						Guard(open);
					};
					library.Controls.Add(row);
				}
			};
			foreach (Fighter item in fighters.Items)
			{
				Fighter f = item;
				action(f.Name, (f.Record != null) ? "ROSTER CAREER" : (f.Pending ? "SETUP PENDING" : (f.Career ? "CREATED CAREER" : "CREATED FIGHTER")), f.ProfileLabel + "    /    " + AccountName(f.PathName), Portrait.For(f), delegate
				{
					fighters.SelectedItem = f;
					if (fighter == f)
					{
						tabs.SelectedIndex = 9;
					}
				});
			}
			if (library.Controls.Count == 0)
			{
				Control.ControlCollection controls = library.Controls;
				Label val = new Label();
				val.Text = ((libraryFilter.Text.Length > 0) ? "No matching fighters." : "No created fighters in " + GameEdition.Name(root) + " yet. Create one in its Career mode and save once, or use Switch game.");
				val.ForeColor = Ink.Light;
				val.Width = 520;
				val.Height = 60;
				controls.Add(val);
			}
		}
		finally
		{
			library.ResumeLayout(true);
		}
	}

	private static string AccountName(string p)
	{
		DirectoryInfo parent = Directory.GetParent(p);
		if (parent.Parent.Parent.Parent != null)
		{
			return parent.Parent.Parent.Parent.Name;
		}
		return "Local";
	}
}
