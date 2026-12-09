using System.IO;

namespace UFC3Editor;

internal class SaveWatch
{
	private string candidate;

	private string accepted;

	public Fighter Poll(Fighter old, bool paused)
	{
		if (paused || old == null || !old.Career)
		{
			candidate = null;
			return null;
		}
		string text = Stamp(old);
		if (text == accepted)
		{
			return null;
		}
		if (candidate != text)
		{
			candidate = text;
			return null;
		}
		Fighter fighter = old.Reopen();
		if (Stamp(old) != text)
		{
			candidate = null;
			return null;
		}
		Binary.Require(fighter.Name == old.Name && fighter.Career && fighter.Slot == old.Slot && Binary.U32(fighter.Caf, 179188) == Binary.U32(old.Caf, 179188), "Fighter changed. Reload saves.");
		if (Binary.Same(old.Caf, fighter.Caf) && Binary.Same(old.List, fighter.List))
		{
			accepted = text;
			return null;
		}
		return fighter;
	}

	private static string Stamp(Fighter f)
	{
		FileInfo fileInfo = new FileInfo(f.PathName);
		FileInfo fileInfo2 = new FileInfo(f.ListPath);
		return f.PathName + "|" + fileInfo.Length + "|" + fileInfo.LastWriteTimeUtc.Ticks + "|" + fileInfo2.Length + "|" + fileInfo2.LastWriteTimeUtc.Ticks;
	}
}
