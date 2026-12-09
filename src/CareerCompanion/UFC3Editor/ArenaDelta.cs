using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

public static class ArenaDelta
{
	[DllImport("msdelta.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	private static extern bool ApplyDeltaW(long flags, string a, string patch, string dest);

	private static void Apply(string a, string p, string b)
	{
		if (!ApplyDeltaW(0L, a, p, b))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Patch failed for " + Path.GetFileName(p) + " (Windows " + Marshal.GetLastWin32Error() + ")");
		}
	}

	public static void Build(string input, string patches, string output)
	{
		if (Path.GetExtension(input) != ".exe")
		{
			Apply(input, Path.Combine(patches, Path.GetFileName(input) + ".delta"), output);
			return;
		}
		using BinaryReader binaryReader = new BinaryReader(File.OpenRead(input));
		using BinaryWriter binaryWriter = new BinaryWriter(new FileStream(output, FileMode.CreateNew));
		for (int i = 0; i < 7; i++)
		{
			string text = output + ".src";
			string text2 = output + ".dst";
			File.WriteAllBytes(text, binaryReader.ReadBytes(16777216));
			Apply(text, Path.Combine(patches, i + ".delta"), text2);
			binaryWriter.Write(File.ReadAllBytes(text2));
			File.Delete(text);
			File.Delete(text2);
		}
	}
}
