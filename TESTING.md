# Windows test checklist

These checks need a Windows PC with the game and Recomp 1.3.1. They can't be
run in the cloud build. Back up `userdata` first.

Ticked items were checked on 2026-12-09/10 with v1.1.0 test builds against
Recomp 1.3.1: in the Companion window, in the files on disk and, for the
tattoo items, in game on Select Fighter.

## Live tools (Recomp running)

- [ ] **Live ratings**: start a career fight, open Live, and confirm the
      ratings read and change in game.
- [ ] **Body editor unlock**: My Fighter → Customize → Body. Unlock, change
      height/physique, Finished. Check the reset message appears.
- [ ] Update the Recomp (or rename `version.txt`) and repeat both checks.
      They should still work with no Companion update. (`version.txt` is only
      shown in About; nothing depends on it. Rename it back afterwards.)

## Career length

The param file is `mods\DAT\careermode\career_param.bin`. Career Settings
shows its length as "Current limit"; "(Recomp setting)" after it means the
length comes from `ufc3.toml` instead.

- [x] On a 1.3.1 Recomp, pick 96 fights. Check `ufc3.toml` now has
      `ufc3_career_fights = 96` and the param file shows 48.
- [x] Pick 52 fights (not a Recomp length). Check `ufc3.toml` goes back to
      `ufc3_career_fights = 48` and the param file holds 52.
- [x] Restore backup puts both files back.

## Profiles and polish

- [x] Dashboard → Edit profile: set a nickname, hometown and division. They
      show in the header and the social feed.
- [ ] Overlay hotkey still opens the overlay in game.
- [ ] Biography lookup works (TLS 1.2 fix): Edit backstory → look up a roster
      fighter. The fighter photo is a file you pick and needs no internet.
- [ ] "Test original Options…" is hidden on 1.3.1. The self-test's `INFO`
      line says whether this Recomp is detected as having the setting.

## Tattoos

- [x] Gear → Copy tattoos… → Luiz Cane (#058): Left arm is ticked, the
      preview shows his sleeve on your fighter's left arm. Save with backup.
- [x] In game, the sleeve shows on the left arm, in place, with clean edges.
- [x] Swap sides puts it on the right arm instead; Draw a box works with
      Houston Alexander (#066, older layout). (Checked in the studio preview
      with 1.0.7; not yet saved and seen in game.)
- [ ] Restore backup removes it again. (The backup and restore path is the
      one the self-test checks on copies, including the career round trip.)
- [x] Live: with the game on Select Fighter, tick Live in game and change a
      part. Back out and go back in: the new ink shows without restarting.
      Closing the studio asks whether to keep it; No puts the original back.

- [x] Start from clean skin with nothing ticked previews the skin without any
      studio tattoos; the face, hair and shorts line are unchanged.

Tattoos and shorts written to `CAFTEX.DAT` show in Exhibition, not in career
mode (career builds its skins from shared parts). For career:

- [x] Checked in game on 2026-12-11 (Claude, keyboard mapper): with ink only
      in the shared base skin (Luiz Cane's sleeve on both arms) and a clean
      `CAFTEX.DAT`, Career → My Fighter → Customize shows the shared-skin ink
      on both arms. No skin was composed at career load (`ufc3_native_nr10_log`
      showed every compress finished before the career loaded). Customize →
      Finished re-bakes `CAFTEX.DAT` from the shared skin, which is what wiped
      studio-only ink earlier (the game wrote CAFTEX.DAT at 10:23:31).
- [ ] 1.0.7: tattoo studio with **Keep after in-game Customize** ticked (game
      closed) → Save. Then in game: a career fight and Customize → Finished
      both still show the ink. (The fight itself wasn't checked: scheduling one
      changes the career.)
- [ ] 1.0.7: Gear → pick a design → Save shorts with "Keep after Customize"
      ticked (game closed). In game, Customize → Finished keeps the design and
      a career fight shows it.
- [x] 1.0.7: restoring a shared-skin backup made a 1.4 MB backup of its own
      (was 369 MB); `--self-test … full` checks the round trip.
- [ ] Tattoo studio with nothing ticked → Career mode… removes career ink;
      Restore backup puts the previous shared archive back. The file side is
      checked by `--self-test … full` ("Career round trip: …"); before 1.0.7
      removal rebuilt from the mods copy and could not take ink off.

## Shorts

- [ ] Gear: tick Live in game with the game on Select Fighter, pick another
      design, back out and go back in: the new shorts show without restarting.

## 3D arenas on Recomp 1.3.1

- [x] Arenas & events → Install 3D arenas on Recomp 1.3.1: the progress shows
      "Using Recomp 1.3.0's ufc3.exe from 20261209-115546-to-v1.3.1" and the
      install completes (checked offline on a copy of the game folder).
- [x] Launch game with Strikeforce or WEC: the arena game starts and the
      venue loads. (Played with Strikeforce on 2026-12-10; the arena build's
      logs show full fights at 60 fps.)
- [ ] Remove arena patch, then Launch game (WFA): the game starts with the
      mod pack loaded. Before 1.0.7 this launch started the game stock
      (`mods_enabled = false` in the log) and a modded career crashed at the
      first match.

## Lag

- [x] The Companion costs almost nothing while you play: 0.2% of one core
      with the window open, 0% as the background helper; the save watch only
      checks file dates.
- [x] The in-game overlay is fully opaque once shown (1.0.7), so Windows
      doesn't blend it into every game frame.
- FPS dips to 30–45 come from the game itself while it builds new render
  surfaces (intros, replays, between rounds) at `resolution_scale = 2`;
  fights hold 60 fps.

## Dashboard

- [x] Fight history names DLC opponents (Jason Miller, Brian Stann) instead
      of "Fighter #1302". The self-test checks this.

## Unsaved-edits prompt

- [x] Browse every page, then Reload saves, Launch game and close the window:
      no "unsaved" question unless you really changed a rating, move, camp,
      new-career value or realism rule (it then names what is unsaved).

## Switch game (1.0.7)

- [x] Switch game lists Recomp 1.3.1, Reborn 1.1 (Xenia) and Reborn 1.1
      (UFC3MONS); switching through all three and back loads each one.
- [x] On copies, in both Reborn layouts: ratings, shop, tattoos, shared skin
      and Restore backup (`--edition-test`).
- [x] 1.0.7: thumbnails Xenia saved as noise show the fighter's initial
      instead, in every game.
- [ ] UFC3MONS lists Aaron Alvarez and Jason Kendall (copied from the Xenia
      saves on 2026-12-14) and loads their careers.
- [ ] Launch game starts UFC3MONS, and Xenia for Reborn.
- [ ] In game on Reborn: a rating edit and a tattoo show.

## Version 1.1

- [x] Find your games: a new PC asks for both games, remembers them, and
      UFC3MONS comes with Reborn (`--unit-test`, `--preview-setup`).
- [ ] On a PC without `%LOCALAPPDATA%\UFC3 Career Companion\games.txt`: the
      window appears, Find… rejects a wrong folder, Start opens the game.
- [x] On copies, both Reborn layouts: Cruz's stance and movement in both
      copies, Default stance, Reset moves back to the first backup
      (`--edition-test`).
- [ ] In game: Nick Madsen moves like Dominick Cruz after Copy stance &
      movement; Default stance undoes it.
- [ ] In game: after Lower one per camp, the camp offers training again.
- [ ] An update from 1.0.10 to 1.1.0 is accepted (the EXE says 1.1.0).

## Fighter cards (1.0.10)

- [x] On a copy: 282 cards and 3 faces made, right cards untouched, undo
      byte for byte (`--edition-test`, `--unit-test`).
- [ ] In the app: Switch game > Fix fighter cards, cancel halfway, finish, undo.
- [ ] In game: Alex Pereira and Anthony Smith look right facing both ways in
      matchups and career news.

## Reborn (1.0.9)

- [x] On copies, both layouts: career length snapshot, change and restore;
      career shorts; magazine artwork (`--edition-test`, with
      `U3CC_TEST_MAGAZINE` set to the original `CAR_magazine.pac`).
- [ ] In game: career length past the original limit, shorts in a career
      fight, live ratings, body unlock and its reset, the magazine cover.

## Updates (1.0.8)

- [ ] With an older version open, Check for updates shows the new one; Update
      now downloads it, restarts, and the title shows the new version.
- [ ] With the newest version, it says so.
## Game folder

- [x] Close and reopen the Companion: it opens on the same game folder
      without asking, and never asks "Discard unapplied edits?" at start-up.

## Saves

- [x] Run `--self-test <game folder> <output folder>` against the real saves
      and send `TEST-RESULTS.txt` from the output folder. It should end with
      no `STOPPED:` line.
- [x] Recomp's own `ufc3-save-backup` folders don't show up as extra careers.
      The self-test checks this ("Career list reads … and skips …"); also
      confirm My fighters lists each career once.
