using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace UFC3Editor;

/// <summary>
/// Optional fix for a distorted career magazine cover on Reborn: puts the player's own original CAR_magazine.pac in
/// place of Reborn's. Both files are checked by hash, and Restore backup undoes it.
/// </summary>
internal static class Magazine
{
	internal const string Asset = @"DAT\menu\mad\CAR_magazine.pac";
	const string Custom = "1BCA0E718F82C1DAA2A9444F6188DB997D46035D36972E895FAD38DD5F69F992";
	const string Stock = "AB69CAA495C9EE914CA7D1C09F716A17AC18DC54525F48BBB1C46FD9FAE5C4DC";
	internal static string Apply(string root, string source, bool checkGame = true)
	{
		Binary.Require(Binary.Reborn(root), "Select Reborn first.");
		string target = Binary.Target(root, Asset);
		byte[] before = File.ReadAllBytes(target), after = File.ReadAllBytes(source);
		Binary.Require(Binary.Hex(before) == Custom && Binary.Hex(after) == Stock,
			"Expected Reborn 1.1 artwork and an original game magazine. If already replaced, use Restore backup.");
		return Transactions.Apply(root, new Dictionary<string, byte[]> {{target,before}},
			new Dictionary<string, byte[]> {{target,after}}, checkGame, "Magazine artwork");
	}
}

public partial class EditorForm
{
	private void MagazineOptions()
	{
		Transactions.GameClosed();
		using var pick = new OpenFileDialog { Title = "Select the original CAR_magazine.pac from Recomp assets", Filter = "Original magazine|CAR_magazine.pac" };
		string library = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UNDISPUTED 3 Recomps");
		if (Directory.Exists(library))
			foreach (string game in Directory.GetDirectories(library))
			{
				string candidate = Path.Combine(game, "assets", Magazine.Asset);
				if (!File.Exists(candidate)) continue;
				pick.InitialDirectory = Path.GetDirectoryName(candidate);
				pick.FileName = Path.GetFileName(candidate);
				break;
			}
		if (pick.ShowDialog(this) != DialogResult.OK) return;
		if (MessageBox.Show(this, "Try original career magazine artwork in both offline Reborn editions? This replaces the custom magazine only. It may help layout glitches. Missing fighter portraits need separate portrait settings. Use Restore backup before online play.", "Magazine compatibility test", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
		string backup = Magazine.Apply(root, pick.FileName);
		status.Text = "Original magazine installed. Restart offline. Backup: " + Path.GetFileName(backup);
	}
}
