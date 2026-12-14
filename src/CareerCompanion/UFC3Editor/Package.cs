using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class Package
{
	internal static string Target(string root)
	{
		return Path.Combine(root, "CareerCompanion\\Career Companion.exe");
	}

	internal static string Digest(string file)
	{
		using FileStream inputStream = File.OpenRead(file);
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(inputStream));
	}

	private static string Key(string root)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(Path.GetFullPath(root).ToUpperInvariant()))).Replace("-", "").Substring(0, 16);
	}

	private static void Link(string file, string app, bool remove)
	{
		if (remove && !File.Exists(file))
		{
			return;
		}
		dynamic val = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", throwOnError: true));
		dynamic val2 = val.CreateShortcut(file);
		try
		{
			if (File.Exists(file) && !string.Equals((string)val2.TargetPath, app, StringComparison.OrdinalIgnoreCase))
			{
				if (!remove)
				{
					throw new IOException("Shortcut already belongs to another program.");
				}
			}
			else if (remove)
			{
				File.Delete(file);
			}
			else
			{
				val2.TargetPath = app;
				val2.WorkingDirectory = Path.GetDirectoryName(app);
				val2.Save();
			}
		}
		finally
		{
			Marshal.FinalReleaseComObject(val2);
			Marshal.FinalReleaseComObject(val);
		}
	}

	internal static void Register(string root, bool shortcut, bool remove)
	{
		string text = Target(root);
		string text2 = Key(root);
		string text3 = text2.Substring(10);
		string text4 = "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\U3CC-" + text2;
		string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "UFC Undisputed 3 Career Companion " + text3 + ".lnk");
		if (remove)
		{
			Link(file, text, remove: true);
			Link(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Undisputed Career Companion " + text3 + ".lnk"), text, remove: true);
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(text4))
			{
				if (registryKey == null || !string.Equals(registryKey.GetValue("InstallLocation") as string, Path.GetDirectoryName(text), StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			Registry.CurrentUser.DeleteSubKey(text4, throwOnMissingSubKey: false);
		}
		else
		{
			using (RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey(text4))
			{
				registryKey2.SetValue("DisplayName", "UFC Undisputed 3 Career Companion");
				registryKey2.SetValue("DisplayVersion", UFC3Editor.AppInfo.FullVersion);
				registryKey2.SetValue("DisplayIcon", text);
				registryKey2.SetValue("InstallLocation", Path.GetDirectoryName(text));
				registryKey2.SetValue("UninstallString", "\"" + text + "\" --uninstall");
			}
			Link(file, text, !shortcut);
		}
	}

	/// <summary>After an update: the installed edition's entry in Windows' app list shows the new version.</summary>
	internal static void NoteVersion(string root)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\U3CC-" + Key(root), writable: true);
			if (registryKey != null && string.Equals(registryKey.GetValue("InstallLocation") as string, Path.GetDirectoryName(Target(root)), StringComparison.OrdinalIgnoreCase))
			{
				registryKey.SetValue("DisplayVersion", UFC3Editor.AppInfo.FullVersion);
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
		{
		}
	}

	internal static void Remove(string root, bool real)
	{
		string text = Target(root);
		string text2 = text + ".sha256";
		string directoryName = Path.GetDirectoryName(text);
		string[] array = new string[3] { directoryName, text, text2 };
		foreach (string path in array)
		{
			if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
			{
				throw new IOException("Linked install paths cannot be removed.");
			}
		}
		if (Digest(text) != File.ReadAllText(text2))
		{
			throw new IOException("Installed program changed. No files removed.");
		}
		using (File.Open(text, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
		{
		}
		File.Delete(text);
		File.Delete(text2);
		if (real)
		{
			Register(root, shortcut: false, remove: true);
		}
		if (Directory.GetFileSystemEntries(directoryName).Length == 0)
		{
			Directory.Delete(directoryName);
		}
	}

	internal static int Uninstall(string root)
	{
		if (root == null)
		{
			string text = Path.Combine(Path.GetTempPath(), "U3CC-" + Guid.NewGuid().ToString("N") + ".exe");
			File.Copy(Application.ExecutablePath, text);
			Process.Start(text, "--remove-for \"" + Path.GetDirectoryName(Path.GetDirectoryName(Application.ExecutablePath)) + "\"");
			return 0;
		}
		if (Digest(Application.ExecutablePath) != Digest(Target(root)))
		{
			throw new IOException("Uninstaller version mismatch.");
		}
		if ((int)MessageBox.Show("Remove Career Companion from " + root + "?\n\nExit Companion and the tray helper first. To restore game edits, cancel and use Promotions or Restore backup first. Saves, backups and game edits remain.", "Uninstall Career Companion", (MessageBoxButtons)1, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 1)
		{
			Remove(root, real: true);
			MessageBox.Show("Companion removed. Personal data preserved.");
		}
		return 0;
	}
}
