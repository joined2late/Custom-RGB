# Custom-RGB session rules

## Start or Resume

1. Read [.harness/STATE.md](.harness/STATE.md), then the latest outline linked there. Check `git status -sb`, recent commits and outstanding diffs. Reconcile drift before editing. Read only relevant roadmap and hardware sections. Never load full transcripts by default.
2. One desktop chat is one session. Look up the current chat in the local private index under `.harness/private/`. Reuse its number when returning to a chat, including after compaction. For a new chat take the next unused integer across the tracked sessions and local index. Reserve it in both before substantive work. A fork gets a new number. Do not renumber earlier sessions.
3. Set the actual desktop chat title with set_thread_title. Use exactly **Session N: What was done** with a short past-tense description. Start with the work already completed (for example, “Session 2: Reviewed the v0.1 handoff”) and revise the title and outline heading as work progresses. If unavailable, record the intended title and disclose the limitation.
4. On Resume, check whether the previous chat has messages after its transcript cutoff. Complete that export using its private thread ID when possible. Report any gaps. Resume the agreed next task subject to the latest user instructions.

## Work

- Target Windows. Keep the default controls simple and optional features idle until used. Preserve existing user changes. Never treat simulated support as verified hardware access.
- Maintain the current outline as decisions and tests happen. Record failures and recovery. Keep project records free of chat IDs, account information, private machine identifiers and raw conversation.
- Follow [the harness guide](.harness/README.md) on **Checkpoint**, **Handoff**, **Hand over**, before a requested session change and at milestone boundaries. Checkpoint stays in the same session. Handoff prepares a new chat. These are ordinary prompts, not background hooks.
- If context usage is available and approaches 75% used, suggest a checkpoint at a natural break. Never invent usage. If unavailable, use milestone boundaries and advise checking /status.
- Keep the export local. Never stage private files, even on request to commit all project changes. Only publish project changes with user authorisation.
