using System.Collections.Generic;

namespace UFC3Editor;

public class Donor
{
	public string Name;

	public int Id;

	public int Table;

	public Dictionary<int, int> Levels = new Dictionary<int, int>();

	public override string ToString()
	{
		return Name + "  (#" + Id + ")";
	}
}
