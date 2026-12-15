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
"UFC Undisputed 3 Career Companion.exe" --self-test <game-folder> <output-folder> [CAFPRM.DAT] [full]
```

`full` adds the career round trip: the game's 390 MB shared archive is copied
into the test folder, career ink and shorts are written, removed and restored
from backups the way the buttons do it, and the copies are deleted afterwards
(about 30 seconds, 2 GB free space while it runs). Set `U3CC_TEST_TIMING=1` to
see when each check finished.

The original integration test. It reads a real game folder and save, and
expects the Dan Leblanc career it was written against. It picks the save the
same way the career list does (so the Recomp's `ufc3-save-backup` copies are
skipped) and only writes inside the output folder; the game folder is never
changed.

* It works whatever the fighter's training: it raises a learned move to
  level 3, or lowers one to 1 if every learned move is already at 3.
* The Options menu rebuild checks need the known Dream Battle menu pack. If
  the installed `mods\DAT\menu\Structure.mpc` is a different one, put a copy
  of the known pack in the output folder as `fixture-menu.mpc`; without it
  those checks are reported as `SKIPPED`.
* `TEST-RESULTS.txt` is always written. If a check fails, it keeps the checks
  that passed and ends with a `STOPPED:` line naming the failure, and the
  details go to `error.txt` beside the EXE.

Windows can't start an EXE from a very long folder path ("The filename or
extension is too long"). If that happens, copy the `bin/Release/net48` folder
somewhere shorter first.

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
| Product name and version | `AppInfo.cs` (every shipped change gets a new version: 1.0.7 → 1.0.8) |

## Games and the switcher

`GameEdition.cs` knows every game the Companion opens. A game is named by its
root folder; saves, backups and settings live under that root and never mix.

| Kind | Root | Game files | Saves |
| --- | --- | --- | --- |
| Recomp | folder with `ufc3.exe` | `mods`, then `assets` | `userdata` |
| Reborn 1.1 (Xenia) | `Undisputed Reborn 1.1` | `UFC Undisputed Reborn 1.1\DAT` | `Xenia Canary\content` |
| Reborn 1.1 (UFC3MONS) | `UFC Undisputed Reborn 1.1` itself | `DAT` | `.ufc3mons-*\user\Reborn-static-*` |

* Switch game lists what `GameEdition.Detect` finds: the open game, the
  default Recomp, UFC3MONS's `sources.ini` and the Recomps library folder.
* Reborn edits its live game files, so before the first shared-skin edit the
  original is kept in `UFC3-Editor-Settings\originals` (checked by hash).
  Shorts go to the shared cut by default, since Career shows only that; tattoos
  are opt-in. The files are also used online, so restore them before that.
* Live ratings and the body unlock attach to Xenia only in an offline session
  with the game loaded, and to UFC3MONS's `data\ufc3-original-v48.exe`
  (not yet tried there). They need Career > My Fighter.
* Career length writes the shared schedule, after checking the saves of both
  Reborn editions that use it. Manual snapshots hold `Packages`, not the whole
  profile path, because Windows paths get too long otherwise (`App.config`
  turns on long paths).
* Fix fighter cards (`FighterCards.cs`) redraws the career news and matchup
  pictures in `eventinterface.mpc` that still show the 2012 fighter of a slot.
  `FighterModel.cs` reads the fighter models (Yuke's YOBJ, big-endian) and
  draws them; `Pixels.cs` has the DXT conversions. Each fighter has three views
  and any of them can be wrong, so check all three when changing the list. The
  originals go in `UFC3-Editor-Settings\originals\fighter cards`, beside
  `fixed.txt` with the hashes of the written files. A few models use a texture
  compression ("MCT2") that isn't decoded; those cards come from another slot
  or the original game.
* Not on Reborn: Arenas & events, roster careers
  (its career index is version 8). UFC3MONS's ISO source isn't supported:
  its game files stay inside the ISO.
* Tests: `--edition-test <Undisputed Reborn 1.1> <output>` tries each write and
  restore on copies in both layouts; `--preview-games <game> <output>` switches
  through every game and saves pictures.
## Updates

`Updater.cs` reads the newest release from GitHub (`releases/latest`) and the
Check for updates button installs it. A release works with it when:

* the tag is `v` plus the `AppInfo.Version` in the EXE, like `v1.1.0` (shown as 1.1: `AppInfo.Display`; the EXE keeps the full number, which older updaters check);
* it has one `.zip` holding `UFC Undisputed 3 Career Companion.exe` and its
  `.config`, and it is marked as the latest release.

The zip must come from this project's release page and match the SHA-256 GitHub
lists, and the EXE must be this program at that version; otherwise nothing
changes. The running EXE is renamed to `.old` and removed at the next start. The
program looks at most once a day (Companion options turns this off), and sends
only its name and version. `--update-test <release JSON> <download prefix>`
runs an update without the window; `--preview-update <game> <output>` draws it.
## Game folder

`RootMemory.cs` remembers the last game folder in
`%LOCALAPPDATA%\UFC3 Career Companion\game-folder.txt` and the games the
player found in `games.txt` beside it. The first start on a PC (no
`games.txt`) shows **Find your games** (`EditorForm.Setup.cs`): one row for the
Recomp, one for Reborn, filled in from what `GameEdition.Detect` finds. Finding
Reborn or UFC3MONS stores both. After that the Companion opens the last game
without asking: `U3CC_SETUP_ROOT`, the remembered folder, the game folder the
EXE sits in, then the default Recomp folder. Switch game › Find your games
opens the window again. `--preview-setup <game> <out.png>` draws it.

## Stance, movement and starting moves

Every fighter has a 276-byte profile: roster fighters in `plpm` of
`static_x.mpc`, a created fighter at byte 179296 of CAFPRM.DAT and again in
its CAFLIST.DAT slot (224 + slot × 8864). Bytes 128–175 are twelve stance sets
and 176–179 the movement set; a created fighter has 0x17D6BE4E in the first of
each group of three and no movement set. `FighterStyle.cs` copies them;
both copies must change together.

The game has no fixed starting move list (three of the 24 depend on the style
chosen at creation), so Reset moves (`StartingMoves.cs`) takes the four move
tables (experience at 296, levels at 1368, camps at 1880, equipped levels at
178660) from the oldest "Moves" backup of that fighter.

Camps only train moves below level 3. With every move of a camp at level 3 the
game shows "You must learn a new move at this camp…", which players read as
"my moves aren't learned". Lower one per camp and Update in-game message are
the answers; there is no other per-move record to fix.

## Tattoos

`TattooInk.cs` copies ink between skin textures; `EditorForm.Tattoo.cs` is the
studio (Gear → Copy tattoos…).

* Roster skins (`DAT\chara\###\###.pac`) and created-fighter saves
  (`CAFTEX.DAT`) lay the body out differently. `TattooTemplate.cs` holds a
  32 × 32 map of each layout; a skin is matched against both, and ink is moved
  part to part using the measured boxes in `TattooInk`. 13 legacy roster skins
  match neither and only support box copies.
* Ink is found as darkening against the local skin tone, ignoring warm marks
  (nipples, navel), full-width rows on legs and torso (clothing, seams), skin
  next to the background (outlines) and specks smaller than 24 pixels.
* Only the DXT colour blocks that change are re-encoded, on all four mips;
  alpha blocks and untouched blocks stay byte-identical.
* Ink is added on top of the skin, so the studio warns when a part already has
  ink. "Start from clean skin" uses the skin from before the first tattoo or
  skin change (the oldest such Companion backup that still matches the current
  skin outside the tattoo areas), so new ink replaces earlier studio ink; with
  no parts ticked it removes it all.
* Live in game: the Recomp opens a created fighter's save package
  (`UFC2012_CAF_###`) each time it loads the fighter (Select Fighter, fight
  intro), so a skin written while the game runs shows up after backing out of
  the fighter screen and going back in. "Live in game" in the studio makes one
  backup, then writes every preview with an atomic replace (retried if the game
  has the file open at that moment). Re-enter the fighter screen after each
  change. Other saves also write `CAFTEX.DAT` (the shorts design lives in it),
  so the studio refuses to write over a skin that changed outside it.
* `--preview-tattoo <game> <out.png> [roster id] [parts]` renders the studio
  to a PNG without saving (parts: digits, `s` to swap sides, or
  `box:x,y,w,h:x,y,w,h`).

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
file. The Dream Battle arena patches (`Resources/*.delta`) are built against
Recomp 1.3.0's `ufc3.exe`, `rexgpu-xenosrd.dll`, `rexruntimerd.dll` and
`TracyClientrd.dll`. The arena game (`CareerCompanion\Native`) is a separate
copy, so it doesn't have to match the main game: `EditorForm.ArenaBase` takes
each base file from the game folder if it still matches, otherwise from the
Recomp updater's `update-backups\<date>-to-v<version>` folders (newest first),
otherwise from `CareerCompanion\Base` (copies placed by hand). Recomp 1.3.1
only replaced `ufc3.exe`, and its updater kept the 1.3.0 copy, so arenas build
on 1.3.1 with no new patches. Launching checks only the arena copy's files.

## Career mode looks

Tattoo and shorts edits write the created fighter's `CAFTEX.DAT`. Exhibition
and Select Fighter show it; career mode does not, because the game builds
career skins at runtime from shared parts in `DAT\caf\cafdata_yz.mpc` (see the
`ufc3.exe` setting text "the game's DXT compressor (CAF and career skins)").
`CareerLook.cs` edits those shared parts, and every created fighter uses them:

* Skin: there is one shared base skin, `texture\to0\00001\<part>d.dds`. Its
  parts assemble into the created-fighter layout (`CareerLook.StockAtlas`), so
  the tattoo engine stamps ink into that atlas exactly as it does into
  `CAFTEX.DAT` (`TattooInk` works on either; a bare texture isn't signed). The
  arm, torso, leg and hand parts are rebuilt from the game's own archive in
  `assets` each time, never from the mods copy (so ink never stacks and can
  always be removed; the face and feet are never touched) and
  compressed back into their slots (`Shorts.PutPart`). The game's Customize
  screen (career included) builds the body from these parts, and Finished
  re-bakes `CAFTEX.DAT` from them, which drops ink that only `CAFTEX.DAT` had.
  So since 1.0.7 the tattoo studio's Save writes the same ink to both files in
  one transaction ("Keep after in-game Customize", on by default, game closed).
* Shorts: `texture\tt0\<cut>\trd.dds` per shorts cut (`Shorts.Style` reads the
  fighter's cut; it must be a basic cut). Since 1.0.7, Gear → Save shorts with
  "Keep after Customize" ticked (game closed) writes the design there too, in
  the same transaction as `CAFTEX.DAT`. A design that compresses past the
  slot has its alpha (gloss) flattened per block, then its lowest colour bits
  dropped, until it fits.
* Both write `mods\DAT\caf\cafdata_yz.mpc` (387 MB) with the game closed and a
  backup first.

Backups (`Transactions.WriteBackup` / `ReadBackup`): a backed-up file of 16 MB
or more under `mods` whose game original in `assets` has the same size is
stored as `N.delta`: the 64 KB chunks that differ from the original, plus the
original's path and hash. A shared-skin backup is then a few hundred KB to a
few MB instead of 369 MB. Restore rebuilds the file and refuses if the
original changed (a game update). Smaller files keep `N.bin`; old backups
with `N.bin` still restore.

## Source history

The source was recovered from the 1.0.5 portable EXE, after the original
project went missing, and lightly repaired so it compiles again. The first
commit on this branch is that faithful baseline; later commits restructure it.
