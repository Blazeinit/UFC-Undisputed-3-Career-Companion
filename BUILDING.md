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
| `fonts/BarlowCondensed-*.ttf` | Barlow Condensed, the broadcast-style display face (SIL Open Font License, see `fonts/OFL.txt`) |

The code loads each by its bare file name, so keep the names as they are.

## Tests

Two test modes run from the command line and need no window:

```
"UFC Undisputed 3 Career Companion.exe" --unit-test [output-folder]
```

Runs the self-contained unit tests (Recomp log parsing, `ufc3.toml`
reading and writing, career length rules, fighter profiles). They need no game
files. Results go to `unit-tests.txt` and the exit code is the number of
failures. They also run under Mono on Linux.

```
"UFC Undisputed 3 Career Companion.exe" --self-test <game-folder> <output-folder> [CAFPRM.DAT]
```

The original integration test. It reads a real game folder and save, and
expects the Dan Leblanc career it was written against.

## Code map

Everything is in `src/CareerCompanion/UFC3Editor`.

| Area | Files |
| --- | --- |
| Main window | `EditorForm.cs` (fields, start-up) and one `EditorForm.<Feature>.cs` per page: `Dashboard`, `Social`, `Fighter`, `Appearance`, `Arena`, `CareerSettings`, `Backups`, `Live`, `Overlay`, `Launch`, `GameFolder`, `Library`, `Shell`, `Controls`, `Conversation` |
| Recomp | `GameProcess.cs` (finding the game process and guest memory), `RecompConfig.cs` (`ufc3.toml`, feature detection), `Appearance.cs` (live memory edits) |
| Save files | `Fighter.cs`, `Binary.cs` (checksums), `CareerRecord.cs`, `CareerLength.cs`, `Season.cs`, `Transactions.cs` (atomic writes, backups, restore) |
| Career world | `League.cs`, `Matchup.cs`, `FightResult.cs`, `Prediction.cs`, `Buzz.cs`, `FanRoom.cs`, `Dialogue.cs`, `SocialStore.cs`, `FighterProfile.cs`, `Biography.cs` |
| Moves and gear | `MoveCatalog.cs`, `Move.cs`, `Roster.cs`, `Donor.cs`, `Camps.cs`, `Shop.cs`, `Shorts.cs`, `TattooInk.cs` |
| Packaging | `Package.cs` (installer, uninstaller), `Integration.cs` (background watcher, hotkeys), `Standalone.cs` |
| Look and navigation | `Theme.cs` (fonts, text and strap drawing), `Ink.cs` and `Studio.cs` (palette and artwork), `Banner.cs` (fighter header), `RailButton.cs`, `ActionButton.cs`, `EditorForm.Navigation.cs` (page list, Ctrl+K, back and forward) |
| Product name and version | `AppInfo.cs` |

## Design rule: fighters always show their in-game portraits

Every place the UI shows a fighter (banner, fight card, tale of the tape,
rivals, fight history, My fighters) must use the game's own portrait art,
never a generic silhouette. Silhouettes are only a fallback when the art
can't be read. The sources already exist in `Portrait.cs` and `Art.cs`:

| Fighter | Source | Size |
| --- | --- | --- |
| Your created fighter | The game's rendered portrait in the save's `CAFTML.DAT` (`Portrait.Read`), or a photo the user picked (`PhotoFile`) | 512×512 (large) or 128×128 |
| Booked opponent | `Art.Read(root, booking.id)`: `DAT\menu\Textures\facepack\fc###.dds`, or the event-screen image in `eventinterface.mpc` | square |
| Past opponents and rivals | `DonorPhoto(donor)`, the same roster art found by name | square |
| Roster careers | `Art.Read(GameFolder, FaceId)` | square |

All of these are square, so portrait frames are square headshots. They
should fade at the edges so art with or without a background both look right.

## Previewing the UI on Linux

Mono's GDI+ can't draw fonts embedded in the EXE, so on Linux the Companion
uses an installed copy of Barlow Condensed instead. Copy
`src/CareerCompanion/Resources/fonts/*.ttf` to `~/.fonts` and run `fc-cache`
before taking screenshots. Windows uses the embedded copy and needs nothing
installed.

## Staying compatible with Recomp updates

The Companion no longer pins itself to one Recomp build:

* It recognises the game by path (`ufc3.exe` in the game folder, or the
  Recomp's `CareerCompanion\Native` copy), not by file hash.
* It finds the game's guest memory from the Recomp log when it can, in both
  the old and the new log wording, and otherwise scans for it. The Xbox 360
  addresses it reads stay the same from build to build.
* It checks whether a Recomp supports a setting by looking for the setting's
  name inside `ufc3.exe`, instead of comparing version numbers.

If a Recomp update does break something, the likely places to look are the
`GuestAddress` constants in `GameProcess.cs` and `ParseBaseLine` in the same
file. The Dream Battle arena patches (`Resources/*.delta`) are still built
against one arena build and need regenerating when that changes.

## Source history

The source was recovered from the 1.0.5 portable EXE, after the original
project went missing, and lightly repaired so it compiles again. The first
commit on this branch is that faithful baseline; later commits restructure it.
