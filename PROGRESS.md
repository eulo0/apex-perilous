# PROGRESS

Claude Code appends one entry per task from TASKS.md (format in CLAUDE.md).

## D1.1 — Repo — DONE
- What changed: ran `git lfs install` (hooks set up). The `.gitignore`/`.gitattributes` from project creation were already in place, and so was the remote `origin` (github.com/eulo0/apex-perilous, with the initial check-in pushed). Committed the planning docs (CLAUDE/TASKS/REVIEW/PROGRESS.md), `Assets/Art/` (palette, CREDITS.md, Kenney placeholder pack) and the Hub's self-deleted `Assets/Editor/HubForceResolve.cs`.
- How to test: `git ls-files | grep -i library` gives nothing; `git lfs ls-files` lists every PNG.
- Notes: the Kenney PNGs have no `.meta` files yet. Unity will create them on next open, and they'll be committed with D1.2/D1.3. `ProjectSettings/Packages/com.unity.ai.assistant/` is committed for now and goes away with the package in D1.2.
