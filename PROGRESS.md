# PROGRESS

Claude Code appends one entry per task from TASKS.md (format in CLAUDE.md).

## D1.1 — Repo — DONE
- What changed: ran `git lfs install` (hooks set up). The `.gitignore`/`.gitattributes` from project creation were already in place, and so was the remote `origin` (github.com/eulo0/apex-perilous, with the initial check-in pushed). Committed the planning docs (CLAUDE/TASKS/REVIEW/PROGRESS.md), `Assets/Art/` (palette, CREDITS.md, Kenney placeholder pack) and the Hub's self-deleted `Assets/Editor/HubForceResolve.cs`.
- How to test: `git ls-files | grep -i library` gives nothing; `git lfs ls-files` lists every PNG.
- Notes: the Kenney PNGs have no `.meta` files yet. Unity will create them on next open, and they'll be committed with D1.2/D1.3. `ProjectSettings/Packages/com.unity.ai.assistant/` is committed for now and goes away with the package in D1.2.

## D1.2 — Packages + settings — DONE
- What changed: removed `com.unity.learn.iet-framework`, `com.unity.ai.assistant`, `com.unity.ai.inference`, `com.unity.visualscripting` and `com.unity.collab-proxy` through the Package Manager (manifest + lock). Deleted `Assets/Welcome/` plus the leftover `ProjectSettings/Packages/` folders of the removed packages, and cleared the stale `SENTIS_ANALYTICS_ENABLED` Standalone define. Added `com.unity.cinemachine` 6.6.0 (the built-in version for this editor). Active Input Handling was already `1` (Input System Package only). Committed the `.meta` files Unity generated for the Kenney placeholder art. `.gitignore` now ignores `/AgentScripts/` (Claude's scratch editor scripts).
- How to test: open the project; the Console shows 0 errors; Window > Package Manager lists Cinemachine and none of the removed packages.
- Notes: the remaining 2D template packages (animation, aseprite, psdimporter, spriteshape, tilemap, timeline, test-framework) are still installed. Unused modules can be trimmed before the size pass in D7.2.

## D1.3 — Folders + scene — DONE
- What changed: created the CLAUDE.md folder layout (Art/Sprites|VFX|UI, Audio, Prefabs, ScriptableObjects/{Ships,Weapons,Upgrades,Commodities,Systems}, Scripts/{Core,Ship,Combat,World,Economy,UI,Editor}), with `.gitkeep` files so empty folders survive a clone. Renamed `Assets/Scenes/SampleScene.unity` to `Game.unity` with AssetDatabase.MoveAsset (same GUID). Build Settings now list only `Game`.
- How to test: open `Assets/Scenes/Game.unity`; the Hierarchy shows Main Camera and Global Light 2D.
- Notes: `Assets/Settings/InputSystem_Actions.inputactions` stays until D1.7 replaces it with `Controls.inputactions`.

## D1.4 — Web build smoke test — DONE
- What changed: `Assets/Scripts/Core/ClickToStart.cs` (`EliteClone.Core`) builds a full-screen "CLICK TO START" overlay in code (uGUI, palette colors #2e222f / #8ff8e2 / #0eaf9b). It keeps `AudioListener.pause` on until the first click/key/touch and exposes `ClickToStart.HasStarted` and the `Started` event for later audio and title-screen code. Added it to `Game.unity`. Active platform switched to Web. Player settings: Compression = Brotli, Decompression Fallback = ON, Memory left at default, Product Name = "Apex Perilous".
- Build: `Builds/Web/` (git-ignored), result Succeeded, 0 errors, 0 warnings, 10.7 MB, about 5 minutes. Upload zip: `Builds/ApexPerilous-Web-D1.4.zip`, with forward-slash paths and `index.html` at the root.
- How to test: upload the zip to itch.io as a private draft, kind of project = HTML, check "This file will be played in the browser", viewport 960×540. Open the draft page: the Unity loader runs, then a dark screen says "Apex Perilous / CLICK TO START". Clicking hides the overlay and shows the empty (dark blue) scene.
- Notes: PowerShell 5.1 `Compress-Archive` writes backslash paths that break on itch.io, so the zip is made with Python's zipfile instead. Per TASKS.md, nothing past D1.4 starts until the draft is confirmed to load.
- Verified 2026-12-12: the human uploaded the zip to a private itch.io draft (Kind = HTML, "played in the browser" ticked) and confirmed it loads and works.
