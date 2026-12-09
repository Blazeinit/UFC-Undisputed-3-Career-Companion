# Undisputed 3 Career Companion: every screen and control

Taken from the app's source code, including features that don't work yet or are
experimental. Each line names the mockup screen that shows it.

## Shown on every screen
- Wordmark: UNDISPUTED 3 / CAREER COMPANION
- Top tabs: Career hub, Fighter studio, Game settings, with the pages of the open tab below
- Find a page, action or fighter (Ctrl+K)
- Launch game (Recomp 1.3.1 · base game)
- Watching save / Tracking off / No career data, plus the Auto track switch
- Fighter banner: in-game portrait, nickname, name, weight class, career and slot, record, Switch fighter ▾, Companion options
- Status bar: status text, Overlay (Ctrl+⇧+U), Reload saves, Restore backup, Recomp folder, version
- Shortcuts: Ctrl+1–4 for the Career hub pages, Ctrl+Tab and Ctrl+PgUp/PgDn for next and previous page, Alt+←/→ or the mouse side buttons for back and forward

## Career hub
| # | Screen | Controls |
|---|---|---|
| 01 | Dashboard | Up-next card, tale of the tape, fight history (right-click a win → Use game result / KO / TKO / Submission / Decision / DQ), realism note, Last 5, Win streak, KO loss streak, Career clock, Wins by method, Rivals (click a rival), Fight card, Edit profile, Press room, Review realism (becomes "Review pending effects" when effects are due) |
| 02 | My fighters | Search by fighter name or slot; a card per save marked CREATED CAREER / ROSTER CAREER / SETUP PENDING / CREATED FIGHTER; Open fighter › / View ratings › |
| 03 | Social feed | Simulated feed, UFC signing / Undo signing, Write a simulated post (280 characters, Ctrl+Enter), prompts Thank fans / Camp / Callout, Quick drafts, Prediction, Post to feed, Replies: Built-in / Local AI, Reply to a post |
| 04 | Realism rules | Enable realism for this fighter, Count TKO losses too, 2+ KO losses (−2 speed and cardio per loss), 3+ KO losses (1 training action), 4 losses warn / 5 losses advise retirement, Age 35+ (−1 speed and footwork per year), Every 3 straight wins (+1 training action), Starting age (simulated), Save rules, Apply effects |

## Fighter studio
| # | Screen | Controls |
|---|---|---|
| 05 | Attributes | 22 ratings 0–255 with scale bars, Training actions / 100, Set ratings to 255, Save fighter, Live ratings |
| 06 | Copy moves | Search roster, preview grid (Compatible technique, Roster level), Preview merge, Preview replacement, "Review moves in Techniques" |
| 07 | Techniques | Columns ID, Technique, Current level, Target level, Learned at; Max learned moves, Repair camp records, Lower one per camp, Save fighter |
| 08 | Camp training | Columns Training camp, Learned, Level 3, Can upgrade, Status; Repair camp records, Save fighter, Update in-game message |
| 09 | Gear & tattoos | Roster shorts search and gallery, Save shorts offline, Hem position (Fit long shorts 76% / 100%), Show fighter file, Gloves on / Bare knuckle / Wraps, Replace skin…, Copy tattoos… (both experimental) |
| 10 | Body & head | 4-step guide, Unlock body editor, Relock menu, Test original Options… |

## Game settings
| # | Screen | Controls |
|---|---|---|
| 11 | Arenas & events | Promotion choice WFA / Strikeforce / WEC, Apply promotion, Restore WFA, Install 3D arenas, Remove patch, Launch game, More venues, Arena library, Verify files, Fight card |
| 12 | Career length | 12 presets: 48 (original), 52, 56, 60, 64, 72, 80, 88, 96, 120, 144, 192 fights; final season and simulated age preview; Apply career length |
| 13 | CRED shop | 12 upgrades (Strength, Speed, Cardio and Footwork ×2, Skills ×4), Current CRED cost → After applying, Free training programs |
| 14 | Starting stats | 9 backgrounds (Boxing, Karate, Muay Thai, Kickboxing, Wrestling, Judo, Sambo, Jiu-Jitsu, MMA), starting ratings, Also set stat caps, Max selected style, Max all 9 styles, Apply new-career settings |

## Popups, windows and dashboard views
| # | Screen | Controls |
|---|---|---|
| 15 | Fight card view | Your portrait vs the opponent's in-game portrait, head-to-head, Fighter profile (back) |
| 16 | Edit profile | Nickname, Hometown, Division, story text, Look up bio, Source, Use original, Save story |
| 17 | Press room | Simulated interview questions, drafts ("Choose a draft to edit in Social feed") |
| 18 | Rival head-to-head | Opens the fight card for the latest fight with that rival, plus the head-to-head record |
| 19 | Switch fighter ▾ | Every fighter with an in-game portrait, All fighters and roster careers…, Choose photo for …, Reset profile photo |
| 20 | Find (Ctrl+K) | Results for pages, actions and fighters, ↑/↓ and Enter |
| 21 | Companion options / game check | Launch profile, Arena library, checks for Game, Mod pack, Promotion, 3D arena patch, Strikeforce and WEC, "What do these checks mean?", "Show this checklist before launching the game", Save options / Launch game, Cancel |
| 22 | Live ratings | 22 ratings read from the running game, Read live, Set all to 255, Undo last apply, Apply live |
| 23 | Overlay (in game) | Mini / Feed modes, record, next fight, followers, Simulated post (Ctrl+Enter), Post, Reply, Open app; states Select fighter / In game / Fight night |
| 24 | Restore backup | Columns When, Fighter, Action, Type; Restore selected, Browse backup.txt…, Open folder |
| 25 | Search roster | Search by name or initials (e.g. GSP), roster list with in-game portraits, Preview moves |
| 26 | Replace skin (experimental) | Sleeve ink / Body ink / Full texture, Preview on fighter, Save to fighter |
| 27 | Tattoo transfer (experimental) | Preview tattoo, Save with backup, Clear selection |
| 28 | Arena library | Use current mods, venue list, Done |
| 29 | More venues | Exhibition venues Affliction, PRIDE FC, PRIDE Bushido, Pancrase 1995; Launch regular game |
| 30 | Recomp folder / first run | Choose your game folder to begin |
| 31 | About and diagnostics | Edition, Recomp version and state, folder, SHA-256, launch profile, presentation, venue request, arena build, hotkeys, backup folder |

## Ideas added in the mockups (not in the app yet)
These are suggestions. Nothing from the real app was removed to make room for them.
- My fighters: filter tabs (All, Created, Roster careers, Pending)
- Overall rating on the Attributes page (the average of the 22 ratings)
- Unsaved-changes and pending counts on action bars and tabs
- "Updated 12s ago" on the live link
- Next rival › on Rival head-to-head
- Copy details button in About
- First run: step indicator and Continue flow
- Overlay: restyled mini bar, plus "Fight week" / "Fight night" tags
- Search roster: "Showing 10 of 14"
- Fight card tale of the tape: opponent KO wins and last 5 (needs checking against the save data)

## Placeholder data
- Fighter names, records, history, posts and CRED values are samples.
- Camp names and ratings are samples. The real ones come from the game files.
- Grey silhouettes mark where in-game portraits go (see BUILDING.md → "Design rule: fighters always show their in-game portraits").
