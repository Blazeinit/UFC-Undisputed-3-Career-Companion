namespace UFC3Editor;

public static class Shop
{
	public const string AssetPath = "DAT\\shop\\CredShop.pac";

	public static readonly string[] Codes = new string[12]
	{
		"STR_001", "STR_002", "SPD_001", "SPD_002", "CRD_001", "CRD_002", "FTW_001", "FTW_002", "SKL_001", "SKL_002",
		"SKL_003", "SKL_004"
	};

	public static int[] Prices(byte[] data)
	{
		Binary.Require(data.Length >= 80 && Binary.U32(data, 0) == 2 && Binary.Name(data, 48, 16) == "UpGrades" && Binary.U32(data, 68) == 1208, "Unsupported CRED shop archive.");
		int num = checked((int)Binary.U32(data, 72));
		Binary.Require(num >= 80 && num <= data.Length - 1208 && Binary.Name(data, num, 4) == "SHCR" && Binary.U16(data, num + 6) == 12, "Invalid upgrade table.");
		int[] array = new int[12];
		for (int i = 0; i < 12; i++)
		{
			int num2 = num + 8 + 100 * i;
			Binary.Require(Binary.Name(data, num2 + 16, 32) == Codes[i], "Unexpected upgrade entry. Shop left unchanged.");
			array[i] = num2 + 48;
		}
		return array;
	}

	public static byte[] Free(byte[] data)
	{
		byte[] array = (byte[])data.Clone();
		int[] array2 = Prices(array);
		foreach (int p in array2)
		{
			Binary.Put32(array, p, 0);
		}
		return array;
	}
}
