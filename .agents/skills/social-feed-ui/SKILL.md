---
name: social-feed-ui
description: Build and validate the WinForms Social feed, reply threads, conversation views and overlay in Career Companion.
---
# Social feed layout

EditorForm.Social builds the feed programmatically. EditorForm.Overlay consumes the same timeline. Apply UI filters to a view so the overlay and follower calculations still have the whole history.

Keep the author, what they replied to and the action for answering visible together. Retain the parent when filtering replies. Text measurement must use the drawing font, available width and wrapping flags. Check that clicking a label performs the action that label describes.

Test 1100 × 725 and 1366 × 768, long handles, non-ASCII names, a multiline 280-character draft, an empty filter and a busy feed. Check keyboard navigation, replying after a filter, unsent drafts across slots, scroll position and duplicate notifications. Use synthetic posts in a temporary settings folder.
