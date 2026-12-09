using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace UFC3Editor;

internal sealed class Integration : NativeWindow, IDisposable
{
	internal static readonly string Root = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".."));

	private readonly System.Windows.Forms.Timer poll;

	private readonly NotifyIcon tray;

	private readonly ContextMenuStrip menu;

	private bool running;

	private bool registered;

	internal static bool Installed
	{
		get
		{
			if (string.Equals(Path.GetFullPath(Path.Combine(Root, "CareerCompanion\\Career Companion.exe")), Application.ExecutablePath, StringComparison.OrdinalIgnoreCase))
			{
				return File.Exists(Path.Combine(Root, "ufc3.exe"));
			}
			return false;
		}
	}

	private static string Id => "Local\\U3CC_" + Binary.Hex(Encoding.UTF8.GetBytes(Root.ToUpperInvariant())).Substring(0, 16);

	private static string Link => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Undisputed Career Companion " + Id.Substring(Id.Length - 6) + ".lnk");

	[DllImport("user32.dll")]
	private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint mods, uint key);

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr hwnd, int id);

	[DllImport("user32.dll")]
	private static extern bool AllowSetForegroundWindow(int pid);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hwnd);

	private static void Startup(bool on)
	{
		if (!on)
		{
			if (File.Exists(Link))
			{
				File.Delete(Link);
			}
			return;
		}
		Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell", throwOnError: true);
		object obj = Activator.CreateInstance(typeFromProgID);
		object shortcut = null;
		try
		{
			shortcut = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, obj, new object[1] { Link });
			Action<string, string> action = delegate(string k, string v)
			{
				shortcut.GetType().InvokeMember(k, BindingFlags.SetProperty, null, shortcut, new object[1] { v });
			};
			action("TargetPath", Application.ExecutablePath);
			action("Arguments", "--watch");
			action("WorkingDirectory", AppDomain.CurrentDomain.BaseDirectory);
			shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
			if (!File.Exists(Link))
			{
				throw new IOException("Windows could not create the Startup shortcut.");
			}
		}
		finally
		{
			if (shortcut != null)
			{
				Marshal.ReleaseComObject(shortcut);
			}
			Marshal.ReleaseComObject(obj);
		}
	}

	private static void Start(string arg)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Application.ExecutablePath, arg);
		processStartInfo.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
		processStartInfo.UseShellExecute = false;
		using (Process.Start(processStartInfo))
		{
		}
	}

	private static bool Signal(bool show)
	{
		try
		{
			using EventWaitHandle eventWaitHandle = EventWaitHandle.OpenExisting(Id + "_show");
			if (show)
			{
				Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Application.ExecutablePath));
				foreach (Process process in processesByName)
				{
					using (process)
					{
						try
						{
							if (process.MainModule.FileName == Application.ExecutablePath)
							{
								AllowSetForegroundWindow(process.Id);
							}
						}
						catch
						{
						}
					}
				}
				eventWaitHandle.Set();
			}
			return true;
		}
		catch (WaitHandleCannotBeOpenedException)
		{
			return false;
		}
	}

	private static void Open(bool show)
	{
		if (!Signal(show))
		{
			Start(show ? "--linked" : "--background");
		}
	}

	private static bool IsGameOpen()
	{
		bool result = false;
		Process[] processesByName = Process.GetProcessesByName("ufc3");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				try
				{
					if (string.Equals(process.MainModule.FileName, Path.Combine(Root, "ufc3.exe"), StringComparison.OrdinalIgnoreCase) || string.Equals(process.MainModule.FileName, Path.Combine(Root, "CareerCompanion", "Native", "ufc3.exe"), StringComparison.OrdinalIgnoreCase))
					{
						result = true;
					}
				}
				catch
				{
				}
			}
		}
		return result;
	}

	private void Check(object sender, EventArgs e)
	{
		bool flag = IsGameOpen();
		if (flag && !running)
		{
			Open(show: false);
		}
		running = flag;
	}

	private Integration()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		System.Windows.Forms.Timer val = new System.Windows.Forms.Timer();
		val.Interval = 3000;
		poll = val;
		tray = new NotifyIcon();
		menu = new ContextMenuStrip();
		CreateParams val2 = new CreateParams();
		val2.Caption = "Undisputed Career Companion helper";
		val2.Parent = new IntPtr(-3);
		((NativeWindow)this).CreateHandle(val2);
		registered = RegisterHotKey(((NativeWindow)this).Handle, 413, 16390u, 74u);
		tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		tray.Text = (registered ? "Career Companion   /   Ctrl+Shift+J" : "Career Companion   /   Double-click to open");
		((ToolStrip)menu).Items.Add("Open Career Companion", (Image)null, (EventHandler)delegate
		{
			Open(show: true);
		});
		ToolStripMenuItem val3 = new ToolStripMenuItem("Start with Windows");
		val3.Checked = File.Exists(Link);
		ToolStripMenuItem startup = val3;
		((ToolStripItem)startup).Click += delegate
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Startup(!File.Exists(Link));
				startup.Checked = File.Exists(Link);
			}
			catch (Exception ex2)
			{
				MessageBox.Show(ex2.Message, "Companion startup");
			}
		};
		((ToolStrip)menu).Items.Add((ToolStripItem)(object)startup);
		((ToolStrip)menu).Items.Add("Disable startup and exit helper", (Image)null, (EventHandler)delegate
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Startup(on: false);
				Application.ExitThread();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		});
		((ToolStrip)menu).Items.Add("Exit helper", (Image)null, (EventHandler)delegate
		{
			Application.ExitThread();
		});
		tray.ContextMenuStrip = menu;
		tray.DoubleClick += delegate
		{
			Open(show: true);
		};
		tray.Visible = true;
		if (!registered)
		{
			tray.ShowBalloonTip(5000, "Shortcut in use", "Ctrl+Shift+J is unavailable. Double-click this tray icon to open Companion.", (ToolTipIcon)2);
		}
		poll.Tick += Check;
		poll.Start();
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && m.WParam.ToInt32() == 413)
		{
			Open(show: true);
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	public void Dispose()
	{
		((Component)(object)poll).Dispose();
		tray.Visible = false;
		((Component)(object)tray).Dispose();
		((Component)(object)menu).Dispose();
		if (registered)
		{
			UnregisterHotKey(((NativeWindow)this).Handle, 413);
		}
		((NativeWindow)this).DestroyHandle();
	}

	internal static int Run(string[] args)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		bool createdNew;
		if (args.Length > 0 && args[0] == "--watch")
		{
			using (new Mutex(initiallyOwned: true, Id + "_watch", out createdNew))
			{
				if (!createdNew)
				{
					return 0;
				}
				using (new Integration())
				{
					Application.Run();
				}
				return 0;
			}
		}
		if (args.Length == 0)
		{
			if (Mutex.TryOpenExisting(Id + "_watch", out Mutex result))
			{
				result.Dispose();
			}
			else
			{
				DialogResult val = MessageBox.Show("Enable automatic launch with Recomp and Ctrl+Shift+J to open Companion?\\n\\nYes adds a tray helper to your Windows Startup folder. No opens Companion once. You can disable startup from the tray menu.".Replace("\\n", Environment.NewLine), "Career Companion setup", (MessageBoxButtons)3, (MessageBoxIcon)32);
				if ((int)val == 2)
				{
					return 0;
				}
				if ((int)val == 6)
				{
					Startup(on: true);
					Start("--watch");
				}
			}
		}
		bool flag = args.Length > 0 && args[0] == "--background";
		bool createdNew2;
		EventWaitHandle signal = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, Id + "_show", out createdNew2);
		try
		{
			if (!createdNew2)
			{
				if (!flag)
				{
					Signal(show: true);
				}
				return 0;
			}
			EditorForm form = new EditorForm();
			try
			{
				System.Windows.Forms.Timer val2 = new System.Windows.Forms.Timer();
				val2.Interval = 200;
				System.Windows.Forms.Timer val3 = val2;
				try
				{
					form.LoadRoot(Root);
					if (flag)
					{
						((Form)form).WindowState = (FormWindowState)1;
					}
					val3.Tick += delegate
					{
						//IL_002d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0033: Expected O, but got Unknown
						//IL_0061: Unknown result type (might be due to invalid IL or missing references)
						//IL_0067: Invalid comparison between Unknown and I4
						if (signal.WaitOne(0))
						{
							Form val4 = (Form)(object)form;
							foreach (Form item in (ReadOnlyCollectionBase)(object)Application.OpenForms)
							{
								Form val5 = item;
								if (val5.Modal && ((Control)val5).Visible)
								{
									val4 = val5;
								}
							}
							if ((int)val4.WindowState == 1)
							{
								val4.WindowState = (FormWindowState)0;
							}
							((Control)val4).Show();
							((Control)val4).BringToFront();
							val4.Activate();
							SetForegroundWindow(((Control)val4).Handle);
						}
					};
					val3.Start();
					Application.Run((Form)(object)form);
					return 0;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				if (form != null)
				{
					((IDisposable)form).Dispose();
				}
			}
		}
		finally
		{
			if (signal != null)
			{
				((IDisposable)signal).Dispose();
			}
		}
	}
}
