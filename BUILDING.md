# Building Career Companion

The source lives in `src/CareerCompanion`. It is a Windows Forms app for
.NET Framework 4.8 (x64).

## Windows

Install the [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
or Visual Studio 2022 with the ".NET desktop development" workload, then:

```
dotnet build src/CareerCompanion -c Release
```

The EXE is written to `src/CareerCompanion/bin/Release/net48/`.

## Linux / macOS

The same command works with the .NET SDK installed. The project pulls in the
.NET Framework reference assemblies from NuGet, so it compiles anywhere, but
the resulting EXE runs only on Windows.

## Resources

`src/CareerCompanion/Resources` holds files embedded in the EXE:

| File | Purpose |
| --- | --- |
| `0.delta` … `6.delta`, `*.dll.delta` | Binary patches for the Recomp arena build (applied with Windows `msdelta.dll`) |
| `venues104.txt` | Manifest of the 96 Dream Battle 1.3.0 arena files, with sizes and SHA-256 hashes |
| `arena.png`, `fans.png` | Artwork |
| `app.ico` | Application icon |

The code loads each by its bare file name, so keep the names as they are.

## Source history

The source was recovered from the 1.0.5 portable EXE, after the original
project went missing, and lightly repaired so it compiles again. The first
commit on this branch is that faithful baseline; later commits restructure it.
