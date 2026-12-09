using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UFC3Editor;

internal static class Program
{
	[STAThread]
	private static int Main(string[] args)
	{
		try
		{
			if (args.Length >= 1 && args[0] == "--unit-test")
			{
				return UnitTests.Run((args.Length > 1) ? args[1] : AppDomain.CurrentDomain.BaseDirectory);
			}
			if (args.Length >= 3 && args[0] == "--self-test")
			{
				Tests.Run(args[1], args[2], (args.Length > 3) ? args[3] : null);
				return 0;
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			if (Integration.Installed && args.Length == 1 && args[0] == "--uninstall")
			{
				return Package.Uninstall(null);
			}
			if (args.Length == 2 && args[0] == "--remove-for")
			{
				return Package.Uninstall(args[1]);
			}
			if (Integration.Installed && (args.Length == 0 || args[0] == "--watch" || args[0] == "--linked" || args[0] == "--background"))
			{
				return Integration.Run(args);
			}
			EditorForm editorForm = new EditorForm();
			if (args.Length >= 3 && args[0] == "--preview")
			{
				if (args.Length > 3)
				{
					editorForm.Size = ((args[3] == "wide") ? new Size(1920, 1080) : ((args[3] == "medium") ? new Size(1366, 768) : new Size(1100, 725)));
				}
				editorForm.LoadRoot(args[1]);
				editorForm.Show();
				Application.DoEvents();
				if (args.Length > 4)
				{
					editorForm.BackupPicker(args[4], args[2]);
				}
				else
				{
					editorForm.RenderPreviews(args[2]);
				}
				editorForm.Close();
				return 0;
			}
			EditorForm editorForm2 = editorForm;
			try
			{
				if (editorForm.PickEdition())
				{
					Application.Run(editorForm);
				}
			}
			finally
			{
				((IDisposable)editorForm2)?.Dispose();
			}
			return 0;
		}
		catch (Exception ex)
		{
			if (args.Length > 0)
			{
				File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.txt"), ex.ToString());
				return 1;
			}
			MessageBox.Show(ex.Message, "UFC Undisputed 3 Career Companion");
			return 1;
		}
	}
}
