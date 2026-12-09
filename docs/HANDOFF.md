# Handoff: where the overhaul stands

Read this first in any new session. It sums up the earlier planning sessions,
which a new session cannot see.

## The project

- **Name:** UFC Undisputed 3 Career Companion. The UI wordmark reads
  **UNDISPUTED 3 / CAREER COMPANION**.
- **What it is:** a Windows Forms (.NET 4.8) companion app for UFC Undisputed 3
  running on the Recomp (PC recompilation).
- **Source:** decompiled from the 1.0.5 EXE and rebuilt.
- **Target:** focus on the base game with **Recomp 1.3.1**. The Dream Battle mod
  comes later.

## Rules from the owner

- All work goes on the branch `claude/source-overhaul`. Leave `main` untouched.
  Don't open a pull request unless asked.
- Don't use Patreon paid content. Don't commit secrets.
- The app is used with **mouse and keyboard only**. No controller prompts or UI.
- The look should be "AAA", like a classic UFC broadcast or fight-night graphic.
  Navigation must be easy.
- **Every fighter slot shows the in-game portrait.** See BUILDING.md, "Design
  rule: fighters always show their in-game portraits".
- A redesign must keep **every** existing page, button and feature, even the
  ones that don't work yet.
- The owner doesn't mind losing saves while testing.
- **Don't change the app further until it has been tested on the owner's PC.**

## Done (all on `claude/source-overhaul`, untested on Windows)

1. **Source recovered.** The code builds with `dotnet build` and has been
   cleaned up:
   - decompiler noise removed;
   - the main window split into one file per feature;
   - version-numbered names renamed.

   These steps don't change behaviour; the IL was compared before and after.
2. **Recomp 1.3 compatibility.**
   - **Career length:** uses Recomp's own `ufc3_career_fights` setting for 48,
     96, 144 and 192 fights, and `career_param.bin` for the other lengths.
   - **Live ratings and body-editor unlock:** no longer tied to one exact
     `ufc3.exe` build.
   - **Moved folders:** the status bar warns when `ufc3.toml` moves the
     userdata, assets or mods folders.
3. **Fixes.**
   - Look up bio: TLS 1.2 fix.
   - Fighter profiles are editable (Dan Leblanc's were hard-coded).
   - Hotkey guard.
   - The 1.2.2-only "Test original Options" button is hidden on Recomp 1.3.
4. **First redesign, built into the code.**
   - Broadcast-style header and dashboard: last 5 results, streaks, career
     clock, clickable rivals.
   - Ctrl+K quick jump, back and forward, Ctrl+Tab between pages.
5. **Docs and tests.**
   - BUILDING.md, TESTING.md and the README.
   - `--unit-test` runs 41 checks with no game files.
   - `--self-test <game folder> <output folder>` checks the real saves.

## Mockups (images only, not in the code yet)

`docs/mockups/` holds the next design, "Fight Night v2": 31 screens covering
all 14 pages and 17 popups and views. `00-every-screen.jpg` shows them all on
one sheet. `CHECKLIST.md` lists every control per screen, checked against the
source, and ends with:

- the new ideas the mockups add, which the owner still has to approve;
- which data is placeholder.

The grey silhouettes in the mockups mark in-game portrait slots.

## Next steps, in order

1. On the owner's PC:
   - clone this branch;
   - build it (see BUILDING.md);
   - run `--unit-test` and `--self-test`.
2. Go through **TESTING.md** with the owner:
   - career length 96, then 52, then Restore backup;
   - Live ratings in a career fight;
   - body editor unlock;
   - overlay hotkey (Ctrl+Shift+U), Look up bio and Edit profile.
3. Fix whatever fails, then retest.
4. Build the Fight Night v2 mockups into the real app, with in-game portraits.
5. Then: roadmap features, Dream Battle and arena work.
