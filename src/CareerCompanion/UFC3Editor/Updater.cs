using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace UFC3Editor;

/// <summary>
/// Updates the program from its GitHub releases. A release is only installed when its zip comes from this
/// project's release page and matches the SHA-256 GitHub lists for it, and the EXE inside is this program at the
/// release's version. The running EXE is renamed, never overwritten, so a failed update leaves the old one in place.
/// </summary>
internal static class Updater
{
	internal const string Project = "https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion";

	internal const string Api = "https://api.github.com/repos/Blazeinit/UFC-Undisputed-3-Career-Companion/releases/latest";

	internal const string Downloads = Project + "/releases/download/";

	internal const string ExeName = AppInfo.Name + ".exe";

	private const long MaxSize = 209715200L;

	internal sealed class Release
	{
		internal Version Version;

		internal string Notes;

		internal string Url;

		internal string Hash;

		internal long Size;

		internal string Label => Version.ToString(3);

		/// <summary>The version as shown: 1.1 for 1.1.0, 1.0.10 as it is.</summary>
		internal string Display => (Version.Build == 0) ? Version.ToString(2) : Label;
	}

	internal static Version Current => new Version(AppInfo.Version);

	private static WebRequest Request(string url)
	{
		// GitHub only accepts TLS 1.2 or newer; older .NET defaults can leave it off.
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		WebRequest webRequest = WebRequest.Create(url);
		webRequest.Timeout = 20000;
		if (webRequest is HttpWebRequest httpWebRequest)
		{
			httpWebRequest.UserAgent = "UndisputedCareerCompanion/" + AppInfo.Version;
			httpWebRequest.ReadWriteTimeout = 30000;
		}
		return webRequest;
	}

	/// <summary>The newest release when it is newer than this program, otherwise null.</summary>
	internal static Release Check(string api = Api, string downloads = Downloads)
	{
		using WebResponse webResponse = Request(api).GetResponse();
		using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);
		Release release = Parse(streamReader.ReadToEnd(), downloads);
		return (release.Version > Current) ? release : null;
	}

	internal static Release Parse(string json, string downloads = Downloads)
	{
		Dictionary<string, object> dictionary = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
		object value = null;
		Match match = Regex.Match((dictionary != null && dictionary.TryGetValue("tag_name", out value)) ? (value as string ?? "") : "", "^v?(\\d+\\.\\d+\\.\\d+)$");
		Binary.Require(match.Success, "The latest release has no version number this program understands.");
		dictionary.TryGetValue("assets", out var value2);
		dictionary.TryGetValue("body", out var value3);
		foreach (Dictionary<string, object> item in ((value2 as IEnumerable) ?? new object[0]).OfType<Dictionary<string, object>>())
		{
			item.TryGetValue("name", out var value4);
			item.TryGetValue("browser_download_url", out var value5);
			item.TryGetValue("digest", out var value6);
			item.TryGetValue("size", out var value7);
			string text = value5 as string ?? "";
			Match match2 = Regex.Match(value6 as string ?? "", "^sha256:([0-9a-fA-F]{64})$");
			if (!(value4 as string ?? "").EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Binary.Require(text.StartsWith(downloads, StringComparison.Ordinal) && !text.Contains(".."), "The update isn't on this program's own release page, so it was not used.");
			Binary.Require(match2.Success, "The update has no checksum, so it can't be verified.");
			long num = Convert.ToInt64(value7 ?? 0);
			Binary.Require(num > 0 && num <= MaxSize, "The update's size is not plausible.");
			return new Release
			{
				Version = new Version(match.Groups[1].Value),
				Notes = value3 as string ?? "",
				Url = text,
				Hash = match2.Groups[1].Value.ToUpperInvariant(),
				Size = num
			};
		}
		throw new InvalidDataException("The latest release has no download.");
	}

	/// <summary>
	/// Downloads and checks a release; returns the folder holding the verified EXE. <paramref name="progress"/> gets
	/// 0 to 100 and returns false to cancel (the result is then null).
	/// </summary>
	internal static string Fetch(Release release, Func<int, bool> progress)
	{
		string text = Path.Combine(Path.GetTempPath(), "u3cc-update-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		bool flag = false;
		try
		{
			string text2 = Path.Combine(text, "update.zip");
			using (WebResponse webResponse = Request(release.Url).GetResponse())
			using (Stream stream = webResponse.GetResponseStream())
			using (FileStream fileStream = new FileStream(text2, FileMode.CreateNew))
			{
				byte[] array = new byte[81920];
				int num;
				while ((num = stream.Read(array, 0, array.Length)) > 0)
				{
					fileStream.Write(array, 0, num);
					Binary.Require(fileStream.Length <= release.Size, "The download is larger than the release. Nothing was changed.");
					if (progress != null && !progress((int)(fileStream.Length * 100 / release.Size)))
					{
						return null;
					}
				}
			}
			Binary.Require(new FileInfo(text2).Length == release.Size && Package.Digest(text2).Replace("-", "") == release.Hash, "The download doesn't match the released file. Nothing was changed. Try again.");
			using (ZipArchive zipArchive = ZipFile.OpenRead(text2))
			{
				foreach (string name in new string[2] { ExeName, ExeName + ".config" })
				{
					ZipArchiveEntry zipArchiveEntry = zipArchive.Entries.SingleOrDefault((ZipArchiveEntry x) => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
					if (zipArchiveEntry != null)
					{
						Binary.Require(zipArchiveEntry.Length <= MaxSize, "The update is not plausible. Nothing was changed.");
						zipArchiveEntry.ExtractToFile(Path.Combine(text, name));
					}
				}
			}
			File.Delete(text2);
			string text3 = Path.Combine(text, ExeName);
			Binary.Require(File.Exists(text3), "The update doesn't contain the program. Nothing was changed.");
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text3);
			Binary.Require(versionInfo.ProductName == AppInfo.Name && versionInfo.ProductVersion == release.Label, "The update isn't version " + release.Label + " of this program. Nothing was changed.");
			flag = true;
			return text;
		}
		finally
		{
			if (!flag)
			{
				Discard(text);
			}
		}
	}

	internal static void Discard(string folder)
	{
		try
		{
			if (folder != null && Directory.Exists(folder))
			{
				Directory.Delete(folder, recursive: true);
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
		}
	}

	/// <summary>Where the replaced EXE waits until it is no longer running.</summary>
	private static string Old(string exe)
	{
		return exe + ".old";
	}

	/// <summary>Puts the verified EXE in place of <paramref name="exe"/> (which may be running). On failure the old one is put back.</summary>
	internal static void Install(string folder, string exe)
	{
		string text = exe + ".new";
		string text2 = Old(exe);
		if (File.Exists(text2))
		{
			try
			{
				File.Delete(text2);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				// Still running (the tray helper): step aside instead.
				text2 = exe + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".old";
			}
		}
		bool flag = false;
		try
		{
			// Copy first: if the folder can't be written, nothing has changed yet.
			File.Copy(Path.Combine(folder, ExeName), text, overwrite: true);
			File.Move(exe, text2);
			flag = true;
			File.Move(text, exe);
			string path = Path.Combine(folder, ExeName + ".config");
			if (File.Exists(path))
			{
				File.Copy(path, exe + ".config", overwrite: true);
			}
			// The installed edition keeps its EXE's checksum for the uninstaller.
			if (File.Exists(exe + ".sha256"))
			{
				File.WriteAllText(exe + ".sha256", Package.Digest(exe));
			}
		}
		catch
		{
			if (flag)
			{
				if (File.Exists(exe))
				{
					File.Delete(exe);
				}
				File.Move(text2, exe);
				if (File.Exists(exe + ".sha256"))
				{
					File.WriteAllText(exe + ".sha256", Package.Digest(exe));
				}
			}
			throw;
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	/// <summary>Starts the new EXE, which waits for this one to close first.</summary>
	internal static void Restart(string exe)
	{
		using Process current = Process.GetCurrentProcess();
		using (Process.Start(new ProcessStartInfo(exe, "--after-update " + current.Id)
		{
			WorkingDirectory = Path.GetDirectoryName(exe),
			UseShellExecute = false
		}))
		{
		}
	}

	/// <summary>Start of the new version: waits for the old one to close.</summary>
	internal static void WaitForOld(string id)
	{
		if (int.TryParse(id, out var result))
		{
			try
			{
				using Process process = Process.GetProcessById(result);
				process.WaitForExit(20000);
			}
			catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is System.ComponentModel.Win32Exception)
			{
			}
		}
	}

	/// <summary>Removes replaced EXEs that are no longer running. Never an error: the next start tries again.</summary>
	internal static void CleanUp(string exe)
	{
		try
		{
			string[] files = Directory.GetFiles(Path.GetDirectoryName(exe), Path.GetFileName(exe) + "*.old");
			foreach (string path in files)
			{
				try
				{
					File.Delete(path);
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
				}
			}
		}
		catch (Exception ex2) when (ex2 is IOException || ex2 is UnauthorizedAccessException)
		{
		}
	}

	private static string SettingsFile => Path.Combine(Path.GetDirectoryName(RootMemory.StoreFile), "updates.txt");

	/// <summary>Whether to look for updates at start (on unless turned off). Stored per user.</summary>
	internal static bool Automatic
	{
		get
		{
			return !Settings().Contains("off");
		}
		set
		{
			Store(value ? "on" : "off", Settings().FirstOrDefault((string x) => x.StartsWith("last=", StringComparison.Ordinal)) ?? "last=");
		}
	}

	private static string[] Settings()
	{
		try
		{
			return File.Exists(SettingsFile) ? File.ReadAllLines(SettingsFile) : new string[0];
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			return new string[0];
		}
	}

	private static void Store(params string[] lines)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile));
			File.WriteAllLines(SettingsFile, lines);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
		}
	}

	/// <summary>True at most once a day, and never when the automatic check is off. Marks today as checked.</summary>
	internal static bool DueToday()
	{
		string text = "last=" + DateTime.UtcNow.ToString("yyyy-MM-dd");
		if (!Automatic || Settings().Contains(text))
		{
			return false;
		}
		Store("on", text);
		return true;
	}

	/// <summary>A message for the user when a check or download fails.</summary>
	internal static string Explain(Exception ex)
	{
		if (ex is AggregateException ex2)
		{
			ex = ex2.GetBaseException();
		}
		if (ex is WebException)
		{
			return "GitHub couldn't be reached. Check your internet connection and try again.";
		}
		if (ex is UnauthorizedAccessException)
		{
			return "Windows won't let the program change its own folder. Move it to a folder like Documents, or download the update from the release page.";
		}
		return ex.Message;
	}
}
