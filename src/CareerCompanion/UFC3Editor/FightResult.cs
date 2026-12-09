namespace UFC3Editor;

internal static class FightResult
{
	internal static string Name(int m)
	{
		switch (m)
		{
		case 1:
			return "KO";
		case 2:
			return "TKO";
		case 5:
		case 6:
			return "Submission";
		case 7:
		case 8:
		case 9:
		case 10:
			return "Decision";
		default:
			if (m != 4)
			{
				return "Other";
			}
			return "DQ";
		}
	}

	internal static string Word(int m)
	{
		string text = Name(m);
		switch (text)
		{
		default:
			return text;
		case "Decision":
		case "Submission":
			return text.ToLowerInvariant();
		case "Other":
			return "unknown";
		}
	}

	internal static int Preference(int value)
	{
		return value switch
		{
			1 => 7, 
			7 => 1, 
			_ => value, 
		};
	}

	internal static string Time(byte[] c, int p)
	{
		if (c[p + 20] <= 10 && c[p + 21] <= 59)
		{
			return c[p + 20] + ":" + c[p + 21].ToString("D2");
		}
		return "—";
	}
}
