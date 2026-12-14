namespace UFC3Editor;

/// <summary>
/// Product name and version, in one place. Properties/AssemblyInfo.cs reads these constants, so the EXE's
/// file version always matches. Every change that ships gets a new version: raise the last number
/// (1.2.0 → 1.2.1) for fixes and small changes, the middle one for bigger features (→ 1.3.0).
/// </summary>
internal static class AppInfo
{
	internal const string Name = "UFC Undisputed 3 Career Companion";

	internal const string Version = "1.3.1";

	/// <summary>Four-part version for the EXE and the uninstall entry, e.g. 1.2.0.0.</summary>
	internal const string FullVersion = Version + ".0";

	/// <summary>Shown in the window title and on screen, e.g. "1.2.0".</summary>
	internal const string Display = Version;
}
