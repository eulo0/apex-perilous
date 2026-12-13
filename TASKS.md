# TASKS — 7-day plan (ship date: Saturday, Dec 19, 2026)

## Definition of done
A new player, in one 15-minute session in a web browser on itch.io, can:
1. Fly with Flight Assist on and off
2. Dock at a station and use its menu (repair, refuel, market)
3. Buy cargo cheap at one station and sell it for profit at another
4. Get attacked by pirates and win or die
5. Jump to at least one other star system
6. Spend credits on an upgrade
7. Close the tab and come back to their save

## Cut order (if behind schedule, drop from the top)
1. Ship buying (keep weapon/hull upgrades only)
2. Save/load
3. Third star system (ship with 2)
4. Enemy variety (one pirate type)
5. Extra commodities (keep 2)

**Never cut:** flight feel, docking, one profitable trade route, one fight, one jump, a web build that loads on itch.io.

## Daily rules
- Before each task: read `REVIEW.md`. Do any open items marked `[ ]` there first, then tick them `[x]`.
- After each task: compile with zero errors, commit (`D1.3: Flight assist`), push, append to `PROGRESS.md`.
- End of each day: write `TEST.md` for the human tester: what changed, exact steps to try, what should happen, and what to judge ("does turning feel too slow?").
- End of each day: make a Web build and upload it to the private itch.io draft (Day 1 sets this up).
- If a day's tasks overrun, finish them before starting the next day. Don't skip ahead.

---

## Day 1 — Sun Dec 13: Setup, web build, flight
- [ ] **D1.1 Repo**: `.git`, Unity `.gitignore` and `.gitattributes` (LFS for png/psd/wav/ogg/mp3/ttf/otf) already exist from project creation. Run `git lfs install`, check `git status` is sane, make the first commit, add the GitHub remote (ask the human for the URL), push. Done when Library/ isn't committed and PNGs are LFS pointers.
- [ ] **D1.2 Packages + settings**: remove unneeded packages: `com.unity.ai.assistant`, `com.unity.ai.inference`, `com.unity.visualscripting`, `com.unity.collab-proxy`, `com.unity.learn.iet-framework` (also delete `Assets/Welcome/`, which depends on it). Keep `com.unity.inputsystem` (Active Input Handling = Input System Package). Add Cinemachine. Done when it compiles with zero errors.
- [ ] **D1.3 Folders + scene**: folder layout from CLAUDE.md. Rename `Assets/Scenes/SampleScene.unity` to `Game.unity` (single-scene architecture; UI panels for station and menus). Replace the template's `Assets/Settings/InputSystem_Actions.inputactions` with our own `Controls.inputactions` in D1.7. Done when Game opens with a camera and a Global Light 2D.
- [ ] **D1.4 Web build smoke test**: switch platform to Web. Player settings: Compression = Brotli with Decompression Fallback ON (itch.io needs it), Memory default. Build an empty scene with a "Click to start" overlay. The human uploads it to itch.io as a private draft HTML game. Done when it loads in a browser. **Don't continue until this works.**
- [ ] **D1.5 Pixel camera**: Pixel Perfect Camera, PPU 32, reference 480×270, Upscale Render Texture ON. URP Volume with Bloom. Done when a rotating test sprite stays pixel-snapped in the web build.
- [ ] **D1.6 ShipData + ship prefab**: `ShipData` ScriptableObject (mass, mainThrust, reverseThrust, strafeThrust, maxTurnRate, angularAccel, maxSpeed, boostMultiplier, boostDuration, boostCooldown). Prefab with placeholder sprite from `Assets/Art/Placeholder`, Rigidbody2D (gravity 0, drag 0), collider.
- [ ] **D1.7 Controls**: `Controls.inputactions`. Keyboard + mouse first: W/S thrust, A/D strafe, mouse aim to turn (ship rotates toward cursor, capped by maxTurnRate), Shift boost, Z flight assist, LMB fire, F dock/interact, M map/jump, Esc pause. Gamepad bindings optional.
- [ ] **D1.8 Newtonian thrusters**: forces in FixedUpdate from ShipData. FA off: drift forever, spin until countered.
- [ ] **D1.9 Flight Assist**: when ON, counter-thrust kills drift and spin with no input, caps speed at maxSpeed, using the same thrust limits. Toggle mid-flight works.
- [ ] **D1.10 Boost + camera**: boost with cooldown. Cinemachine follow with look-ahead, no jitter at speed.
- [ ] **D1.11 Test field**: 2–3 layer parallax starfield, ~40 pushable asteroids. Debug HUD: speed, FA state, boost cooldown.
- [ ] **D1.12 Juice**: thruster particles per direction, Point Light 2D engine glow, collision screen shake, thruster audio with pitch from thrust (starts after first click).

## Day 2 — Mon Dec 14: Flight tuning, star system, docking
- [ ] **D2.1** Flight tuning from REVIEW.md / tester notes.
- [ ] **D2.2 SystemData**: ScriptableObject describing one star system (name, star sprite, planets with positions, stations with positions and IDs). Build System A by hand: 1 star, 3 planets, 2 stations, an asteroid belt.
- [ ] **D2.3 Station**: slowly rotating station sprite with a docking slot. Press F within range to request docking; it's granted if speed is low. Landing works when the ship passes through the slot slowly and aligned, then snaps into a docked state.
- [ ] **D2.4 Station menu UI**: on dock, show a panel (game paused behind it): Refuel, Repair, Market (placeholder), Upgrades (placeholder), Undock. Undock launches the ship out of the slot.
- [ ] **D2.5 Fuel + hull**: fuel drains with thrust (slowly) and is needed for jumps later. Refuel/repair cost credits. Player starts with 1,000 credits.
- [ ] **D2.6 Navigation HUD**: edge-of-screen arrows to stations and planets with names and distances. Small minimap.
- [ ] **D2.7 Distances**: tune the system so flying station to station takes ~30–60 s at boost. No supercruise; scale the system to fit.

## Day 3 — Tue Dec 15: Economy
- [ ] **D3.1 CommodityData**: 5 commodities (e.g. Food, Water, Metals, Electronics, Medicine) with base prices.
- [ ] **D3.2 Station economy**: each station has a type (Agricultural, Industrial, Mining, High-Tech) that sets supply/demand multipliers, so buy low / sell high routes exist between stations.
- [ ] **D3.3 Cargo**: ship cargo capacity from ShipData (start 8 tons). Cargo hold model.
- [ ] **D3.4 Market UI**: buy/sell with quantity, current price, what you paid, profit preview, credits, cargo used.
- [ ] **D3.5 Profit check**: at least one route in System A gives clear profit (~30%+). Log prices in PROGRESS.md.
- [ ] **D3.6 HUD**: credits and cargo on the flight HUD.

## Day 4 — Wed Dec 16: Combat
- [ ] **D4.1 Health**: Shields (regenerate after a delay) + Hull. Shield hit and hull hit VFX.
- [ ] **D4.2 Weapons**: WeaponData ScriptableObject. Pulse laser (fast, low damage) on the player. Projectiles pooled (web performance).
- [ ] **D4.3 Pirate AI**: state machine: Patrol → Pursue → Attack (strafe/circle) → Flee at low hull. Uses the same ShipThrusters as the player.
- [ ] **D4.4 Encounters**: pirates spawn when the player carries cargo, away from stations. Stations are safe zones.
- [ ] **D4.5 Targeting**: auto-target the nearest hostile, with a target panel (shield/hull bars) and a lead indicator.
- [ ] **D4.6 Death + rewards**: pirate kill = bounty credits + explosion. Player death = lose cargo, respawn docked at the last station, pay an insurance fee.
- [ ] **D4.7 Juice**: explosions, hit-stop on kills, screen shake, damage flash.

## Day 5 — Thu Dec 17: Jumps
- [ ] **D5.1 Two more systems** (B and C) as SystemData, each with 1–2 stations of different economy types so trade routes cross systems.
- [ ] **D5.2 Jump menu (M)**: simple map showing systems A–B–C, distance and fuel cost. Jumping needs enough fuel and no hostiles nearby.
- [ ] **D5.3 Jump sequence**: charge-up (2–3 s), hyperspace tunnel effect, unload current system and load the next from SystemData (same scene). Arrive near the system's star.
- [ ] **D5.4 Persistence across jumps**: credits, cargo, fuel and hull carry over.
- [ ] **D5.5 Balance**: the best trade routes cross systems; pirates are more common in System C (risk/reward).

## Day 6 — Fri Dec 18: Upgrades, save, title, art pass
- [ ] **D6.1 Upgrade shop** (station menu): 3–4 upgrades as ScriptableObjects: Cargo Rack (+8 t), Better Shields, Burst Laser, Bigger Fuel Tank. Bought upgrades show on the ship's stats.
- [ ] **D6.2 Save/load**: PlayerPrefs (browser storage on web). Save on dock and on jump; load on start. "New Game" and "Continue" on the title screen.
- [ ] **D6.3 Title screen**: game name, Continue / New Game, a short controls list. This doubles as the "click to start" that unlocks audio.
- [ ] **D6.4 Palette tool**: Editor script that remaps every pixel of the selected sprites to the nearest Resurrect 64 color (`Assets/Art/Palette/resurrect-64.hex`). Run it on all imported art.
- [ ] **D6.5 Art swap**: replace placeholders with the curated CC0 sprites in `Assets/Art/`, recolored. Fill in `Assets/Art/CREDITS.md`.
- [ ] **D6.6 Audio**: CC0 SFX for lasers, explosions, docking, UI clicks; one music loop.
- [ ] **D6.7 Stretch (cut first)**: ship buying (2 extra ships with different ShipData).

## Day 7 — Sat Dec 19: Ship it
- [ ] **D7.1** Fix everything in REVIEW.md and the tester's full-playthrough notes.
- [ ] **D7.2** Web build check: load time, frame rate, no console errors, works in Chrome and Firefox, fullscreen button.
- [ ] **D7.3** itch.io page: description, controls, screenshots, credits for assets. Make it public.
