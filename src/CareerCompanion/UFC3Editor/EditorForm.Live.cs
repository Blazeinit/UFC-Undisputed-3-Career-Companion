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

	internal static string XeniaReadbackValue(string text)
	{
		MatchCollection matchCollection = Regex.Matches(text, "(?m)^readback_resolve = \"(none|full)\"[ \\t]*(?:#[^\\r\\n]*)?\\r?$");
		Binary.Require(matchCollection.Count == 1, "Unrecognized Xenia readback setting. No changes made.");
		return matchCollection[0].Groups[1].Value;
	}

	internal static void WriteXeniaReadback(string folder, string target)
	{
		Binary.Require(target == "none" || target == "full", "Unknown portrait mode.");
		string[] array = new string[2]
		{
			Path.Combine(folder, "xenia-offline.config.toml"),
			Path.Combine(folder, "config\\5451087D.config.toml")
		};
		byte[][] array2 = array.Select(File.ReadAllBytes).ToArray();
		Encoding enc = Encoding.GetEncoding(28591);
		byte[][] array3 = array2.Select(delegate(byte[] b)
		{
			string @string = enc.GetString(b);
			string text3 = XeniaReadbackValue(@string);
			return enc.GetBytes(Regex.Replace(@string, "(?m)^readback_resolve = \"" + text3 + "\"", "readback_resolve = \"" + target + "\""));
		}).ToArray();
		string text = Path.Combine(folder, "Readback backup " + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
		Directory.CreateDirectory(text);
		for (int i = 0; i < 2; i++)
		{
			File.WriteAllBytes(Path.Combine(text, Path.GetFileName(array[i])), array2[i]);
		}
		List<int> list = new List<int>();
		try
		{
			for (int j = 0; j < 2; j++)
			{
				Binary.Require(Binary.Same(array2[j], File.ReadAllBytes(array[j])), "Config changed. Try again.");
				if (!Binary.Same(array2[j], array3[j]))
				{
					string text2 = array[j] + "." + Guid.NewGuid().ToString("N") + ".tmp";
					File.WriteAllBytes(text2, array3[j]);
					File.Replace(text2, array[j], null);
					list.Add(j);
					Binary.Require(Binary.Same(array3[j], File.ReadAllBytes(array[j])), "Could not verify readback.");
				}
			}
		}
		catch
		{
			foreach (int item in list)
			{
				File.WriteAllBytes(array[item], array2[item]);
			}
			throw;
		}
	}

	private void ToggleXeniaReadback()
	{
		string text = Path.Combine(root, "Xenia Canary");
		string text2 = XeniaReadbackValue(File.ReadAllText(Path.Combine(text, "xenia-offline.config.toml")));
		string text3 = XeniaReadbackValue(File.ReadAllText(Path.Combine(text, "config\\5451087D.config.toml")));
		bool flag = text2 == "full" || text3 == "full";
		string text4 = (flag ? "Restore performance mode? This disables GPU readback. Existing saved portraits are left intact." : "Enable full GPU readback temporarily? This can severely reduce performance. Resave your appearance in Customize, close Xenia, then return here to restore performance mode.");
		if ((int)MessageBox.Show(this, "Offline   /   " + text2 + "      UFC   /   " + text3 + "\n\n" + text4 + "\n\nBoth settings files will be backed up.", "Reborn portrait settings", (MessageBoxButtons)4, (MessageBoxIcon)64, (MessageBoxDefaultButton)256) == 6)
		{
			Transactions.GameClosed();
			WriteXeniaReadback(text, flag ? "none" : "full");
			status.Text = (flag ? "Performance mode restored." : "Full readback on. Restore performance mode after saving your appearance.");
		}
	}

	private void LiveWindow()
	{
		RatingsDialog(Appearance.Live(root, fighter), null);
	}

	private void RatingsDialog(Appearance.Ratings live, string previewPath)
	{
		byte[] undo = null;
		Form val = new Form();
		val.Text = "UFC Undisputed 3    /    Live ratings";
		val.Icon = this.Icon;
		val.StartPosition = (FormStartPosition)4;
		val.ClientSize = new Size(850, 630);
		val.FormBorderStyle = (FormBorderStyle)3;
		val.MinimizeBox = false;
		val.MaximizeBox = false;
		val.BackColor = Ink.Page;
		val.ForeColor = Ink.Light;
		val.Font = this.Font;
		Form dlg = val;
		try
		{
			Label val2 = new Label();
			val2.Left = 22;
			val2.Top = 12;
			val2.Width = 805;
			val2.Height = 35;
			val2.Text = fighter.Name.ToUpperInvariant() + "    /    LIVE RATINGS";
			val2.Font = new Font("Arial Narrow", 18f, (FontStyle)1);
			Label val3 = val2;
			Label val4 = new Label();
			val4.Left = 24;
			val4.Top = 53;
			val4.Width = 805;
			val4.Height = 44;
			val4.ForeColor = Ink.Dim;
			val4.Text = "Stay on Career > My Fighter while applying. Only the 22 ratings below change.\\nReopen My Fighter to refresh the display. Save in-game to keep your changes.".Replace("\\n", Environment.NewLine);
			Label val5 = val4;
			Label val6 = new Label();
			val6.Left = 23;
			val6.Top = 588;
			val6.Width = 810;
			val6.Height = 36;
			val6.ForeColor = Ink.Gold;
			val6.Text = "Read from the running game. Offline edits are separate.";
			Label info = val6;
			dlg.Controls.AddRange(new Control[3]
			{
				val3,
				val5,
				info
			});
			NumericUpDown[] fields = new NumericUpDown[22];
			for (int i = 0; i < 22; i++)
			{
				int left = 23 + i / 11 * 410;
				int top = 99 + i % 11 * 38;
				Panel val7 = new Panel();
				val7.Left = left;
				val7.Top = top;
				val7.Width = 393;
				val7.Height = 36;
				val7.BackColor = Ink.Card;
				Panel val8 = val7;
				Control.ControlCollection controls = val8.Controls;
				Label val9 = new Label();
				val9.Left = 10;
				val9.Top = 7;
				val9.Width = 292;
				val9.Height = 25;
				val9.Text = Labels[i];
				controls.Add(val9);
				NumericUpDown val10 = new NumericUpDown();
				val10.Left = 303;
				val10.Top = 5;
				val10.Width = 78;
				val10.Minimum = 0m;
				val10.Maximum = 255m;
				val10.Value = live.Data[i];
				val10.TextAlign = (HorizontalAlignment)2;
				val10.BackColor = Ink.Line;
				val10.ForeColor = Color.White;
				val10.Font = new Font("Segoe UI", 10f, (FontStyle)1);
				val10.AccessibleName = Labels[i];
				NumericUpDown val11 = val10;
				fields[i] = val11;
				val8.Controls.Add(val11);
				dlg.Controls.Add(val8);
			}
			Action sync = delegate
			{
				for (int l = 0; l < 22; l++)
				{
					fields[l].Value = live.Data[l];
				}
			};
			Button revert = null;
			Action<byte[]> commit = delegate(byte[] target)
			{
				if (Binary.Same(live.Data, target))
				{
					info.Text = "Ratings already match.";
				}
				else
				{
					byte[] data = live.Data;
					live = Appearance.Live(root, fighter, live, target);
					undo = data;
					sync();
					revert.Enabled = true;
					info.Text = "Verified in memory. Reopen My Fighter, check the values, then save in-game.";
				}
			};
			Button val12 = Btn("Read live", delegate
			{
				Guard(delegate
				{
					live = Appearance.Live(root, fighter);
					sync();
					undo = null;
					revert.Enabled = false;
					info.Text = "Refreshed from the running game.";
				});
			});
			Button val13 = Btn("Set all to 255", delegate
			{
				NumericUpDown[] array2 = fields;
				foreach (NumericUpDown val17 in array2)
				{
					val17.Value = 255m;
				}
			});
			revert = Btn("Undo last apply", delegate
			{
				Guard(delegate
				{
					commit(undo);
				});
			});
			revert.Enabled = false;
			Button val14 = Btn("Apply live", delegate
			{
				Guard(delegate
				{
					commit(fields.Select((NumericUpDown n) => (byte)n.Value).ToArray());
				});
			});
			val14.BackColor = Red;
			int num = 23;
			Button[] array = new Button[4] { val12, val13, revert, val14 };
			foreach (Button val15 in array)
			{
				val15.Dock = 0;
				val15.SetBounds(num, 537, 189, 38);
				num += 205;
				dlg.Controls.Add(val15);
			}
			if (previewPath != null)
			{
				dlg.Shown += delegate
				{
					Bitmap val16 = new Bitmap(dlg.Width, dlg.Height);
					try
					{
						dlg.DrawToBitmap(val16, new Rectangle(0, 0, dlg.Width, dlg.Height));
						val16.Save(previewPath);
					}
					finally
					{
						((IDisposable)val16)?.Dispose();
					}
					dlg.Close();
				};
				dlg.ShowDialog(this);
			}
			else
			{
				dlg.ShowDialog(this);
				status.Text = "Live ratings are separate. After saving in-game, use Reload saves to refresh offline values.";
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
