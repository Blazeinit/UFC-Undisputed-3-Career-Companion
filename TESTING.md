# Windows test checklist

These checks need a Windows PC with the game and Recomp 1.3.1. They can't be
run in the cloud build. Back up `userdata` first.

## Live tools (Recomp running)

- [ ] **Live ratings**: start a career fight, open Live, and confirm the
      ratings read and change in game.
- [ ] **Body editor unlock**: My Fighter → Customize → Body. Unlock, change
      height/physique, Finished. Check the reset message appears.
- [ ] Update the Recomp (or rename `version.txt`) and repeat both checks.
      They should still work with no Companion update.

## Career length

- [ ] On a 1.3.1 Recomp, pick 96 fights. Check `ufc3.toml` now has
      `ufc3_career_fights = 96` and the career's param file shows 48.
- [ ] Pick 52 fights (not a Recomp length). Check `ufc3.toml` goes back to 48
      and the param file holds 52.
- [ ] Restore backup puts both files back.

## Profiles and polish

- [ ] Dashboard → Edit profile: set a nickname, hometown and division. They
      show in the header and the social feed.
- [ ] Overlay hotkey still opens the overlay in game.
- [ ] Fighter photo / biography lookup works (TLS 1.2 fix).
- [ ] "Test original Options…" is hidden on 1.3.1.

## Saves

- [ ] Run `--self-test <game folder> <output folder>` against the real saves
      and send `TEST-RESULTS.txt` from the output folder.
- [ ] Recomp's own `ufc3-save-backup` folders don't show up as extra careers.
