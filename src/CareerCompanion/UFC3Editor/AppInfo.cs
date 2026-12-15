namespace UFC3Editor;

/// <summary>
/// Product name and version, in one place. Properties/AssemblyInfo.cs reads these constants, so the EXE's
/// file version always matches. Every change that ships gets a new version: raise the last number
/// (1.0.7 → 1.0.8) for an update, the middle one for a big release (→ 1.1.0).
/// </summary>
internal static class AppInfo
{
	internal const string Name = "UFC Undisputed 3 Career Companion";

	internal const string Version = "1.1.0";

	/// <summary>Four-part version for the EXE and the uninstall entry, e.g. 1.0.7.0.</summary>
	internal const string FullVersion = Version + ".0";

	/// <summary>Shown on screen, e.g. "1.1". The EXE itself always says the full version: older copies check it when updating.</summary>
	internal const string Display = "1.1";
}
