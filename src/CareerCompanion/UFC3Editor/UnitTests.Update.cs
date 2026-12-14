using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace UFC3Editor;

/// <summary>Updater tests against fake releases on disk (nothing goes online).</summary>
internal static partial class UnitTests
{
	private static bool Refused(Action action)
	{
		try
		{
			action();
			return false;
		}
		catch (InvalidDataException)
		{
			return true;
		}
	}

	private static string ReleaseJson(string tag, string url, string digest, long size)
	{
		return "{\"tag_name\":\"" + tag + "\",\"body\":\"### New\\n- **Bold** [link](https://example.com)\",\"assets\":[{\"name\":\"notes.txt\"},{\"name\":\"Companion.zip\",\"browser_download_url\":\"" + url + "\",\"digest\":\"" + digest + "\",\"size\":" + size + "}]}";
	}

	private static void Updates(string temp)
	{
		string hash = new string('a', 64);
		string good = Updater.Downloads + "v9.0.0/Companion.zip";
		Updater.Release release = Updater.Parse(ReleaseJson("v9.0.0", good, "sha256:" + hash, 1000));
		Check(release.Label == "9.0.0" && release.Url == good && release.Hash == hash.ToUpperInvariant() && release.Version > Updater.Current, "Update: a release is read");
		Check(new Version("1.0.10") > new Version("1.0.9") && !(Updater.Parse(ReleaseJson("v1.0.6", good, "sha256:" + hash, 1000)).Version > Updater.Current), "Update: versions compare as numbers, and older ones aren't offered");
		Check(Refused(() => Updater.Parse(ReleaseJson("v9.0.0", "https://github.com/someone/else/releases/download/v9/Companion.zip", "sha256:" + hash, 1000))) && Refused(() => Updater.Parse(ReleaseJson("v9.0.0", Updater.Downloads + "../../../evil/x.zip", "sha256:" + hash, 1000))), "Update: downloads from anywhere else are refused");
		Check(Refused(() => Updater.Parse(ReleaseJson("v9.0.0", good, "", 1000))) && Refused(() => Updater.Parse(ReleaseJson("Mod", good, "sha256:" + hash, 1000))) && Refused(() => Updater.Parse("{\"tag_name\":\"v9.0.0\",\"assets\":[]}")), "Update: no checksum, no version or no file means no update");
		Check(EditorForm.PlainNotes("### New\n- **Bold** [link](https://example.com)") == "New\r\n•  Bold link", "Update: release notes show as plain text");

		// A release of this very program, so the EXE inside is genuine.
		string folder = Path.Combine(temp, "release");
		string inner = Path.Combine(folder, "inner");
		Directory.CreateDirectory(inner);
		File.Copy(Application.ExecutablePath, Path.Combine(inner, Updater.ExeName));
		File.WriteAllText(Path.Combine(inner, Updater.ExeName + ".config"), "<configuration/>");
		string zip = Path.Combine(folder, "Companion.zip");
		ZipFile.CreateFromDirectory(inner, zip);
		string prefix = new Uri(folder + "\\").AbsoluteUri;
		string digest = "sha256:" + Package.Digest(zip).Replace("-", "").ToLowerInvariant();
		long length = new FileInfo(zip).Length;
		string api = Path.Combine(folder, "latest.json");
		File.WriteAllText(api, ReleaseJson("v" + AppInfo.Version, prefix + "Companion.zip", digest, length));
		Check(Updater.Check(new Uri(api).AbsoluteUri, prefix) == null, "Update: the version you have isn't offered again");
		Updater.Release same = Updater.Parse(File.ReadAllText(api), prefix);
		int last = 0;
		string fetched = Updater.Fetch(same, delegate(int p)
		{
			last = p;
			return true;
		});
		Check(last == 100 && Package.Digest(Path.Combine(fetched, Updater.ExeName)) == Package.Digest(Application.ExecutablePath), "Update: a release is downloaded, checked and unpacked");
		Check(Updater.Fetch(same, (int p) => false) == null, "Update: a download can be cancelled");
		Check(Refused(() => Updater.Fetch(Updater.Parse(ReleaseJson("v" + AppInfo.Version, prefix + "Companion.zip", "sha256:" + hash, length), prefix), null)), "Update: a file that doesn't match its checksum is refused");
		Check(Refused(() => Updater.Fetch(Updater.Parse(ReleaseJson("v9.0.0", prefix + "Companion.zip", digest, length), prefix), null)), "Update: an EXE of another version than the release says is refused");

		// Replacing the EXE, as portable and as installed copy.
		string home = Path.Combine(temp, "home");
		Directory.CreateDirectory(home);
		string exe = Path.Combine(home, "Career Companion.exe");
		File.WriteAllText(exe, "old version");
		File.WriteAllText(exe + ".sha256", Package.Digest(exe));
		Updater.Install(fetched, exe);
		Check(Package.Digest(exe) == Package.Digest(Application.ExecutablePath) && File.ReadAllText(exe + ".sha256") == Package.Digest(exe) && File.ReadAllText(exe + ".old") == "old version" && !File.Exists(exe + ".new"), "Update: the EXE is replaced under its own name and the uninstaller's checksum follows");
		Updater.CleanUp(exe);
		Check(!File.Exists(exe + ".old") && File.Exists(exe), "Update: the replaced EXE is cleaned up at the next start");
		File.WriteAllText(exe, "old version");
		File.Delete(exe + ".config");
		Directory.CreateDirectory(exe + ".config");
		bool failed = false;
		try
		{
			Updater.Install(fetched, exe);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			failed = true;
		}
		Check(failed && File.ReadAllText(exe) == "old version" && File.ReadAllText(exe + ".sha256") == Package.Digest(exe) && !File.Exists(exe + ".old") && !File.Exists(exe + ".new"), "Update: when installing fails, the old version is put back");
		Updater.Discard(fetched);
		Check(!Directory.Exists(fetched), "Update: temporary files are removed");
	}
}
