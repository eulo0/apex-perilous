# Project: 2D Elite Dangerous–style space sim (Unity, web)

## What we're building
A top-down 2D space sim inspired by Elite Dangerous / Escape Velocity / Endless Sky,
published as a **web game on itch.io**. Ship date: **Saturday, Dec 19, 2026**.
The player flies a ship, docks at stations, trades, fights pirates, jumps between 3
hand-built star systems, and spends credits on upgrades. `TASKS.md` has the exact
definition of done, the day-by-day plan, and the cut order.

Feel priorities, in order:
1. Flight feels great (Newtonian drift with a Flight Assist toggle).
2. Juice: lights, bloom, particles, screen shake, sound feedback.
3. The complete loop works: fly → dock → trade → fight → jump → upgrade → save.

## Workflow
- Work through `TASKS.md` in order, one task at a time.
- **Before every task, read `REVIEW.md`** and do any open `[ ]` items first. The planner
  adds fixes there; tick them `[x]` when done.
- After each task: zero compile errors, then commit (`D1.9: Flight assist`) and push.
- Append to `PROGRESS.md` after each task:
  ```
  ## D1.9 — Flight assist — DONE | BLOCKED
  - What changed (files)
  - How to test it (keys)
  - Problems, warnings, decisions
  ```
- End of each day: write `TEST.md` for the human tester (what changed, steps to try,
  what should happen, what to judge), make a Web build, and say it's ready for upload.
- If blocked: mark BLOCKED with the error text; continue only with tasks that don't depend on it.
- Never edit `TASKS.md` or `REVIEW.md` except ticking checkboxes. The planner owns them.

## Web (itch.io) requirements: these apply to every task
- Target platform: **Web** (WebGL 2). Test in the web build, not just the editor.
- Compression: Brotli with **Decompression Fallback ON** (itch.io can't serve the headers).
- **Single scene** (`Game`). Star systems load from SystemData into that scene;
  station, market, map and menus are UI panels. No scene loading mid-game.
- **No threads, no System.IO file writes, no Process calls.** Saves use `PlayerPrefs`
  (browser IndexedDB) via one `SaveSystem` class; call `PlayerPrefs.Save()` after writing.
- **Keyboard + mouse are primary.** Gamepad is optional and must never be required.
- **Audio starts only after the first click** (title screen click). No audio before that.
- Pool projectiles, particles and explosions; avoid per-frame allocations (web GC hitches).
- Keep the build small: no unused packages; compress audio (Vorbis); sprite atlases.

## Tech stack
- Unity 6 (check `ProjectSettings/ProjectVersion.txt`), Universal 2D (URP) template.
- New Input System, one `Controls.inputactions` asset.
- Cinemachine for camera follow.
- 2D physics only (Rigidbody2D).
- URP 2D Lights + Bloom.
- Git + Git LFS (png, psd, wav, ogg, mp3, ttf, otf).

## Art direction
- Pixel art. Launch art = curated **CC0 packs** (Kenney etc.) recolored to the palette.
  Custom art comes after launch. Polish comes from lighting, particles and screen shake.
- One palette for everything: **Resurrect 64** by Kerrie Lake (Lospec),
  `Assets/Art/Palette/resurrect-64.hex`. No colors outside it, including UI and VFX tints.
- Use a small subset per asset type: ship hulls = grey/blue-grey ramps; engines and
  explosions = orange/yellow ramp; shields and UI = cyan/teal ramp; pirates = red ramp.
- Ship sprites ~32–64 px, facing UP (+Y) in the source PNG.
- Sprite import: Filter Mode = Point, Compression = None, Pixels Per Unit = 32 everywhere.
- Free rotation allowed: Pixel Perfect Camera, reference 480×270, Upscale Render Texture ON.
- Only CC0 / clearly free-licensed assets. Record every source + license in `Assets/Art/CREDITS.md`.

## Folder layout
```
Assets/
  Art/        (Placeholder, Sprites, Palette, VFX, UI, CREDITS.md)
  Audio/
  Prefabs/
  Scenes/     (Game)
  ScriptableObjects/  (Ships, Weapons, Upgrades, Commodities, Systems)
  Scripts/
    Core/       (GameManager, SaveSystem, Pooling)
    Ship/       (ShipThrusters, FlightAssist, Health, Cargo, Fuel)
    Combat/     (Weapons, Projectiles, PirateAI, Targeting)
    World/      (SystemLoader, Station, Docking, Planet, Jump)
    Economy/    (Market, StationEconomy, Upgrades)
    UI/
    Editor/     (PaletteRemapper and other editor tools)
```

## Code conventions
- C#, one MonoBehaviour per file, file name = class name.
- Namespaces match folders: `EliteClone.Ship`, `EliteClone.World`, etc.
- Tunable numbers live in ScriptableObjects (ShipData, WeaponData, ...), never hard-coded.
- Player and pirates share the same ship components (ShipThrusters, Health, weapons);
  only the "brain" differs (PlayerInput vs PirateAI).
- Prefer small components over one giant script.
- No paid assets or packages. Unity registry packages only.
- `Update` for input, `FixedUpdate` for physics.
