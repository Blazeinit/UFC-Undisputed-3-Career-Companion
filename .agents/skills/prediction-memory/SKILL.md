---
name: prediction-memory
description: Parse MMA predictions, bind them to a specific fight and test later callbacks and receipts in Career Companion.
---
# Prediction memory

Start at Prediction.Read, Prediction.For, Prediction.Resolve and the fight anchor in RefreshSocial. The player might write "next fight sub rnd 1" or "I'll KO him in the first". Exclude questions, conditional language, past results and statements predicting the opponent wins. Avoid interpreting a score or a time as a round.

Resolve only the latest valid call for the previous fight anchor and the actual opponent. A changed opponent or a rematch must not inherit a different booking's call. Preserve source text when quoting. Keep KO and TKO separate. Missing facts should leave a call ungraded.

An observed Reborn fight record changed at byte 16 from 01 to 09 after booking. Reproduce the transition on a synthetic 28-byte row. Check legacy anchors as well as new ones, including the first bout and repeated opponents. Reopen twice and confirm the same verdict without duplicate follower awards.
