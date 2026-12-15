# UFC Undisputed 3 Career Companion

**A career mode expansion for UFC Undisputed 3 on PC: the Recomp and Undisputed Reborn 1.1.**

**[⬇ Download the latest version](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/releases/latest)** · [Picture guide](#picture-guide) · [Help](#help)

A standalone Career Mode expansion designed to give UFC Undisputed 3 a deeper, more personal, and modern career experience—while keeping everything that made the original game great.
What started as a simple stat editor has evolved into a full career companion featuring progression tracking, realism mechanics, and dynamic world-building.

![Career home](docs/images/career-home.jpg)

## ✨ What it does

- **Fighter studio:** edit attributes, skills and training actions. Copy moves from any roster fighter, and now their **stance and movement** too.
- **Your look:** UFC shorts, tattoos and gear from the roster, kept through the game's Customize screen and shown in career fights.
- **Longer, more realistic careers:** go past the original retirement age, with optional ageing, damage and retirement pressure.
- **Career dashboard:** record, streaks, fight history, rivals and a retirement clock, updated as you play.
- **Social feed:** fan reactions, trash talk and predictions that remember your career.
- **Fix fighter cards (Reborn):** career news and matchup pictures that show the wrong fighter are redrawn from the game's own fighter models.
- **Safe:** every change makes a backup first, and **Restore backup** puts it back.
- **One-click updates:** **Check for updates** in the sidebar installs new versions.

## 🚀 Get started

1. **Download** the zip from [Releases](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/releases/latest) and unzip it anywhere. Keep the two files together.
2. **Open** `UFC Undisputed 3 Career Companion.exe`. Windows may say it doesn't know the program. Choose **More info**, then **Run anyway**.
3. **Find your games.** The first time, the Companion asks where your games are. It usually finds them by itself; otherwise click **Find…** and pick the folder. You can use one game or both.

Needs Windows 10 or 11. Nothing to install: the .NET Framework it uses is part of Windows.

## 🎮 Supported games

| Game | Folder to pick |
|---|---|
| UFC Undisputed 3 **Recomp** (1.2.2 to 1.3.1) | The folder with `ufc3.exe` |
| **Undisputed Reborn 1.1** (Xenia) | The `Undisputed Reborn 1.1` folder |
| Undisputed Reborn 1.1 through **UFC3MONS** | Found together with Reborn |

Switch between them any time with **Switch game** in the sidebar. Each game keeps its own saves and backups.

## Picture guide

### 1. Find your games
The first start asks for the Recomp and for Undisputed Reborn. Change them later in **Switch game › Find your games**.

![Find your games](docs/images/find-your-games.jpg)

### 2. Pick your fighter
**My fighters** lists the created fighters in your saves. Open one to see his dashboard.

![Fighter library](docs/images/fighter-library.jpg)

### 3. Copy moves, stance and movement
On **Copy moves**, search for a roster fighter.
- **Preview merge** adds his moves to yours; **Preview replacement** takes his whole move list. Check them on **Techniques**, then **Save fighter**.
- **Copy stance & movement** gives your fighter his stance and footwork. **Default stance** puts the created-fighter one back.
- **Reset moves** gives back the moves your fighter had before the Companion first changed them.

![Copy moves](docs/images/copy-moves.jpg)

### 4. Camp training
Moves you copy are learned at level 3, the maximum. A camp only trains moves below level 3, so for a camp where every move is maxed, the game says to *learn a new move first*. To keep training there, use **Lower one per camp** on **Techniques**.

![Camp training](docs/images/camp-training.jpg)

### 5. Gear, shorts and tattoos
Pick any roster fighter's shorts and press **Apply to Career**. On Reborn this changes the shared design for that cut of shorts, so every fighter wearing the same cut gets it.

![Gear](docs/images/gear.jpg)

### 6. Fix fighter cards (Reborn)
Many of Reborn's career pictures still show the 2012 fighter of that slot, or a grey silhouette. **Switch game › Fix fighter cards** makes new ones from the game's own models in about a minute. **Put originals back** undoes it.

![Fighter cards](docs/images/fighter-cards.jpg)

## 🛡 Safety

- **Close the game** before saving changes. The Companion tells you when it needs that.
- **Backups:** every change is backed up first. **Restore backup** in the sidebar lists them by fighter and date.
- **Online play:** shorts, cards and some other changes edit the game's own files. Restore them before playing online.

## Help

**The game says "learn a new move" at a camp.** Every move from that camp is at level 3. See [Camp training](#4-camp-training).

**A Reborn career fight goes black after the introductions.** This happened to us at the 12th fight of a career, and **Career Update v1.3** for Undisputed Reborn 1.1 fixed it. **We didn't make this update:** it's **Kadenruu's Career Update**, and all credit goes to Kadenruu and the people whose patches it includes. It isn't part of the Companion, so get it from the Reborn community.
- Close the game, then back up your game's `DAT` folder, `Xenia Canary\patches` folder and saves.
- Follow its readme: copy its `DAT` folder into the inner `UFC Undisputed Reborn 1.1` folder, and replace your patches with its patches.
- It replaces some career files, so set **Career length** or **Starting stats** again if you had changed them.
- Its patches work in Xenia, not UFC3MONS. Put your backup back before playing online.

**My game isn't found.** Use **Switch game › Find your games** and pick the folder from the table above.

**Changes don't show in the game.** Close the game, save in the Companion, then start the game and load your career again.

**Something went wrong.** Use **Restore backup**. Then [open an issue](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/issues) with a screenshot.

## 🚧 Roadmap (In Development)

- Isolated Visual Mods: Individual skin and tattoo replacements that won't overwrite other fighters.
- Roster Careers: Expanded support for playing Career Mode with existing roster fighters.
- New Organizations: Compete in Strikeforce and Bellator with authentic presentation and arenas.
- Deeper Rivalries: Expanded social interactions, fighter rivalries, and promotional events.
- Streamlined Setup: Standalone installer and direct launcher integration.

## 🛠 For developers

The source is on the [companion-1.1 branch](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/tree/companion-1.1), in `src/CareerCompanion`, a Windows Forms app for .NET Framework 4.8. See [BUILDING.md](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/blob/companion-1.1/BUILDING.md) to build it and [TESTING.md](https://github.com/Blazeinit/UFC-Undisputed-3-Career-Companion/blob/companion-1.1/TESTING.md) for the test checklist.
