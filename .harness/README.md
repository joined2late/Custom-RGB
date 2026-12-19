# Session harness

Start at [current state](STATE.md). The [session outlines](sessions/) hold engineering history. The ignored private directory holds full conversation text on this machine. A clone receives the outlines only.

| Prompt | Result |
| --- | --- |
| Checkpoint | Update the outline, state and local transcript, verify them, then stay in this chat. |
| Handoff | Checkpoint, finalise the title and give a short resume prompt including unfinished work. |
| Resume | In a fresh chat in this repository, follow AGENTS.md, finish the previous transcript if accessible and pick up the next task. |

## Checkpoint procedure

1. Recheck Git status, changes, test output and open decisions. Refresh `sessions/N.md` with the [template](TEMPLATE.md). Keep the same file across checkpoints and append significant corrections. Update [STATE.md](STATE.md) with current milestone, latest outline link, blockers and the smallest next test. Keep the history in outlines. Do not overwrite a newer session's state when closing an older one.
2. Rename the chat to match its outline. Map session numbers to desktop thread IDs in `private/index.json`. Check the thread preview and project before exporting.
3. Use the desktop read_thread tool with turns included, outputs off, turnLimit 10, itemLimit 100 and maxOutputCharsPerItem 20000. Follow every turn and item cursor. Order turns oldest first and items in original order. Deduplicate by ID. Check for truncated content. Use the complete message fields, never the sidebar preview.
4. Write `private/N/transcript.md` with the exact title, cutoff, counts and **every user and visible assistant message verbatim**, including progress updates, code and final answers. Reference attachments in place with descriptive markers. This is a conversation transcript. Exclude hidden reasoning, system instructions, tool calls and command logs. Never expose credentials. Mark any necessary redactions or missing items explicitly.
5. Compare message counts, first and last messages and full text against the source. Check `git check-ignore .harness/private/index.json .harness/private/N/transcript.md` and inspect staged paths. Preserve the previous export until a complete replacement is verified. If export is unavailable or partial, keep the outline, identify the missing range and retry on Resume. Never reconstruct quotations from memory.
6. State exactly what was captured, tests run, remaining gaps and next action. A reply still being generated cannot appear in its own export. On the next Resume, refresh the prior transcript through its final reply. No automatic job runs when a window closes.

## Context

Use `/status` in the desktop composer for context usage. If it shows remaining capacity, 25% remaining means 75% used. At roughly 75% used or before a large new task, checkpoint. At 85% used or the end of a milestone, consider Handoff. These are project preferences. Use `/compact` to stay in the same chat. Compaction is not an archive. [Desktop commands](https://learn.chatgpt.com/docs/app/slash-commands)
