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

	private static DataGridView Grid()
	{
		DataGridView val = new DataGridView();
		val.Dock = (DockStyle)5;
		val.AllowUserToAddRows = false;
		val.AllowUserToDeleteRows = false;
		val.AllowUserToResizeRows = false;
		val.RowHeadersVisible = false;
		val.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		val.BackgroundColor = Ink.Card;
		val.BorderStyle = 0;
		val.SelectionMode = 0;
		val.MultiSelect = false;
		val.RowTemplate.Height = 35;
		val.ColumnHeadersHeight = 38;
		val.EnableHeadersVisualStyles = false;
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		val2.BackColor = Ink.Black;
		val2.ForeColor = Ink.Dim;
		val2.SelectionBackColor = Ink.Black;
		val2.SelectionForeColor = Ink.Light;
		val.ColumnHeadersDefaultCellStyle = val2;
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		val3.BackColor = Color.FromArgb(31, 31, 37);
		val.AlternatingRowsDefaultCellStyle = val3;
		DataGridView val4 = val;
		val4.CellBorderStyle = (DataGridViewCellBorderStyle)8;
		val4.GridColor = Ink.Page;
		val4.DefaultCellStyle.BackColor = Ink.Card;
		val4.DefaultCellStyle.ForeColor = Ink.Light;
		val4.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
		val4.DefaultCellStyle.SelectionBackColor = Color.FromArgb(96, 14, 18);
		val4.DefaultCellStyle.SelectionForeColor = Navy;
		val4.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
		val4.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		val4.ColumnHeadersDefaultCellStyle.ForeColor = Ink.Dim;
		val4.ColumnHeadersBorderStyle = (DataGridViewHeaderBorderStyle)4;
		val4.ColumnAdded += delegate (object sender, DataGridViewColumnEventArgs e)
		{
			e.Column.SortMode = 0;
		};
		return val4;
	}

	private Button Btn(string label, EventHandler click)
	{
		ActionButton action = new ActionButton();
		action.Text = label;
		action.Dock = (DockStyle)5;
		action.Height = 34;
		action.FlatStyle = 0;
		action.BackColor = ((label == "Save fighter") ? Red : Ink.Line);
		action.Margin = new Padding(4);
		ActionButton action2 = action;
		action2.FlatAppearance.BorderSize = 0;
		action2.Cursor = Cursors.Hand;
		action2.Font = new Font("Segoe UI", 9f, (FontStyle)1);
		action2.ForeColor = Navy;
		action2.Click += click;
		return action2;
	}

	private TableLayoutPanel Tab(string title, string description)
	{
		TabPage val = new TabPage(title);
		val.BackColor = Paper;
		val.Padding = new Padding(23, 0, 23, 0);
		TabPage val2 = val;
		tabs.TabPages.Add(val2);
		TableLayoutPanel val3 = new TableLayoutPanel();
		val3.Dock = (DockStyle)5;
		val3.ColumnCount = 1;
		val3.RowCount = 3;
		TableLayoutPanel val4 = val3;
		val4.RowStyles.Add(new RowStyle((SizeType)1, 98f));
		val4.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		val4.RowStyles.Add(new RowStyle((SizeType)1, 62f));
		val2.Controls.Add(val4);
		SmoothPanel heading = new SmoothPanel();
		heading.Dock = (DockStyle)5;
		heading.Margin = Padding.Empty;
		heading.Paint += delegate (object sender, PaintEventArgs e)
		{
			// Breadcrumb, then the page title in broadcast capitals.
			Graphics graphics = e.Graphics;
			int page = tabs.TabPages.IndexOf(val2);
			string section = ((page >= 0 && page < PageNames.Length) ? SectionOf(page) : "");
			Theme.Eyebrow(graphics, (section.Length > 0) ? (section + "    /    " + PageNames[page]) : "Career Companion", 0, 12, heading.Width, Ink.Dim);
			Studio.Display(graphics, title.ToUpperInvariant(), new Rectangle(0, 32, Math.Min(heading.Width - 10, 900), 30), Color.White);
			Ink.Fill(graphics, Ink.Line, 0, heading.Height - 4, heading.Width, 1);
			Ink.Fill(graphics, Ink.Red, 0, heading.Height - 5, 60, 3);
		};
		Control.ControlCollection controls = heading.Controls;
		Label val6 = new Label();
		val6.Text = description;
		val6.ForeColor = Ink.Dim;
		val6.Font = new Font("Segoe UI", 9f);
		val6.Dock = (DockStyle)2;
		val6.Height = 32;
		controls.Add(val6);
		val4.Controls.Add(heading, 0, 0);
		return val4;
	}

	private void Track(DataGridView g)
	{
		g.CellValueChanged += delegate
		{
			if (!loading)
			{
				if (g == background)
				{
					bgDirty = true;
				}
				else
				{
					fighterDirty = true;
				}
			}
		};
		g.DataError += delegate (object s, DataGridViewDataErrorEventArgs e)
		{
			e.ThrowException = false;
			status.Text = "Enter a whole number in the supported range.";
		};
	}

	private void PaintScale(object sender, DataGridViewCellPaintingEventArgs e)
	{
		if (e.ColumnIndex == 2 && e.RowIndex >= 0)
		{
			int.TryParse(Convert.ToString(stats.Rows[e.RowIndex].Cells[1].Value), out var result);
			e.PaintBackground(e.ClipBounds, false);
			Rectangle cellBounds = e.CellBounds;
			cellBounds.Inflate(-15, 0);
			cellBounds.Y += cellBounds.Height / 2 - 3;
			cellBounds.Height = 6;
			e.Graphics.FillRectangle(Brushes.Gainsboro, cellBounds);
			cellBounds.Width = cellBounds.Width * Math.Max(0, Math.Min(255, result)) / 255;
			SolidBrush val = new SolidBrush(Red);
			try
			{
				e.Graphics.FillRectangle(val, cellBounds);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			(e).Handled = true;
		}
	}
}
