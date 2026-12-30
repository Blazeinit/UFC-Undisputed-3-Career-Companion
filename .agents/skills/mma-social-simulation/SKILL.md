---
name: mma-social-simulation
description: Develop offline MMA audience behavior, fan personalities and contextual replies in UFC Undisputed 3 Career Companion.
---
# Simulated audience

Trace the actual reply path in FanRoom.Read and EditorForm.RefreshSocial. Buzz.Responses also serves older tests. A passing check there alone can miss the visible behavior.

- Give each recurring account a point of view. The scorekeeper cares about rounds, the overnight viewer values time and the skeptic asks who the fighter has beaten. Hide handles in a sample thread and check that the voices remain recognizable.
- Respect who was addressed before selecting from a pool. Handle the parent question and the newest message together. Keep a direct reply attached to the source. Let an account stay quiet when it has nothing fresh to say.
- Rebuild in post order using stable IDs. Sample across many saves and consecutive events. Check repetition with names and numbers stripped as well as exact duplicates.
- Keep all posts fictional and local. Both the desktop and overlay should work with local generation disabled. Exercise reload, fighter switching and a late model response.
