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

## D1.5 — Pixel camera — DONE (editor-verified; web check in today's TEST.md)
- What changed:
  - `Assets/Scripts/Editor/PixelArtImporter.cs`: AssetPostprocessor that forces every texture under `Assets/Art/` to Sprite, Point filter, uncompressed, no mipmaps, PPU 32. Reimported the Kenney pack (it was PPU 100, Bilinear, compressed).
  - Main Camera: URP Pixel Perfect Camera (Assets PPU 32, ref 480×270, Grid Snapping = Upscale Render Texture, Crop Frame = Windowbox), ortho size 4.21875, post-processing ON, MSAA/AA off, background #2e222f (palette).
  - `Assets/Settings/GameVolumeProfile.asset` + "Global Volume" in Game: Bloom (threshold 0.9, intensity 1.2, scatter 0.65, high-quality filtering off for web), Tonemapping = None so palette colors stay exact.
  - Quality settings: anti-aliasing 0 and anisotropic filtering Disabled on all levels (Web uses "High").
  - `Assets/Scripts/Core/Spinner.cs` + `PixelTest` group in Game: a spinning and a static ship_0001 for comparison (delete PixelTest once the real ship exists).
- How to test: Play, then compare the spinning ship with the static one. Its edges should stay chunky (whole pixels at 480×270), never smooth or blurry. Bright pixels glow faintly.
- Decisions: Upscale RT with Bloom was confirmed to work. Game-view captures with Volume weight 1 vs 0 differ around the sprites, so post-processing runs at 480×270 (chunky bloom that suits pixel art, and cheap on web). Windowbox gives black bars when the window isn't an integer multiple of 480×270; the 960×540 itch embed is exactly 2×. Kept URP HDR on so Light2D intensities above 1 can bloom later (engine glow).
- Reverted an unrelated Unity side effect (the build removed InputSystem_Actions from Preloaded Assets); D1.7 replaces that asset.

## D1.6 — ShipData + ship prefab — DONE
- What changed:
  - `Assets/Scripts/Ship/ShipData.cs` (`EliteClone.Ship`): ScriptableObject (Create > EliteClone > Ship Data) with displayName, sprite, mass, mainThrust, reverseThrust, strafeThrust, maxTurnRate (deg/s), angularAccel (deg/s²), maxSpeed (u/s), boostMultiplier, boostDuration, boostCooldown.
  - `Assets/Scripts/Ship/ShipBody.cs`: holds the ShipData and applies it on Awake (mass, gravity 0, drag 0, sprite). Other ship components (thrusters, FA, weapons) read `Data` and `Body` from it. `SetData()` supports ship buying later.
  - `Assets/ScriptableObjects/Ships/StarterShip.asset`: mass 1, main 12 N, reverse 6, strafe 6, turn 270°/s, angular accel 900°/s², max speed 10 u/s, boost ×2 for 1.5 s, 4 s cooldown. First-guess numbers, tuned in D1.8–D1.10 and D2.1.
  - `Assets/Prefabs/Ship.prefab`: root with Rigidbody2D (gravity 0, drag 0, Interpolate, Continuous), CircleCollider2D r=0.4, ShipBody; child "Sprite" with SpriteRenderer (Kenney ship_0012, grey hull, faces +Y).
- How to test: open the Ship prefab; the Rigidbody2D shows gravity 0 and damping 0, and ShipBody points at StarterShip.
- Decisions: the sprite sits on a child so visual effects (tilt, flash) don't touch physics. A circle collider gives smooth bumps against asteroids. Player vs pirate "brains" get added on top of this prefab later.

## D1.7 — Controls — DONE
- What changed: `Assets/Settings/Controls.inputactions`, one map "Flight" with control schemes KeyboardMouse and Gamepad:
  | Action | Keyboard/mouse | Gamepad (optional) |
  |---|---|---|
  | Thrust (axis) | W / S | left stick Y |
  | Strafe (axis) | D / A | left stick X |
  | AimPoint (Vector2) | mouse/pointer position | — |
  | AimStick (Vector2) | — | right stick |
  | Boost | Left/Right Shift | LB |
  | FlightAssist | Z | Y/North |
  | Fire | LMB | RT |
  | Interact (dock) | F | A/South |
  | Map | M | Select |
  | Pause | Esc | Start |
  Wrapper code is generated to `Assets/Scripts/Core/Controls.cs` (`EliteClone.Core.Controls`; use `new Controls()`, then `.Flight.Thrust` etc.). Deleted the template's `InputSystem_Actions.inputactions`, and there are no project-wide actions now (Controls is the only input asset).
- How to test: open Controls.inputactions in the Input Actions editor to see the bindings. Nothing reads them yet; D1.8 adds the player input brain.
- Decisions: mouse aim and stick aim are separate actions because a screen position and a direction need different handling. The "ship turns toward cursor, capped by maxTurnRate" logic comes in D1.8.

## D1.8 — Newtonian thrusters — DONE
- What changed:
  - `Assets/Scripts/Ship/ShipThrusters.cs` (on the base Ship prefab, shared by player and pirates). Brains call `SetThrottle(thrust, strafe)`, `AimAt(point)` / `SetAimDirection(dir)` / `ClearAim()`. In FixedUpdate it applies forward (mainThrust), back (reverseThrust) and strafe (strafeThrust) forces via AddForce, so mass matters and velocity is never damped. Turning drives angular velocity toward the aim heading with a stopping curve (no overshoot), capped at maxTurnRate and changed at most angularAccel per second. With no aim, spin is left alone. Hooks for later tasks: `IAssist` (Flight Assist rewrites commands, D1.9), `ThrustMultiplier` / `SpeedCapMultiplier` (boost, D1.10), `AppliedCommand` (thruster VFX/audio, D1.12).
  - `Assets/Scripts/Ship/PlayerShipInput.cs`: player brain reading `Controls`. W/S thrust, A/D strafe, the ship turns toward the mouse cursor. If a gamepad right stick is pushed, it aims instead; releasing the stick = no turn input. Input is ignored until ClickToStart has been clicked.
  - `Assets/Prefabs/PlayerShip.prefab` (variant of Ship + PlayerShipInput), placed at the origin in Game. PixelTest moved up to y=2.5.
- How to test: Play, click, W to thrust, then release: the ship keeps drifting forever. S slows it or reverses, A/D strafe. Move the mouse: the ship turns to face it (max 270°/s).
- Verified in Play mode (thrusters driven directly): 1 s of full thrust ≈ 12 u/s, unchanged 1 s after release; a 180° turn peaked at exactly 270°/s and stopped on heading; releasing the aim mid-turn kept a constant 75°/s spin.
- Decisions: mouse aim always gives a target heading, so with a mouse the ship always counters spin by turning toward the cursor. "Spin until countered" shows up after collisions only when no aim input is active (gamepad stick released). Rotation sets angular velocity directly (accel-limited) instead of using torque, so turn feel is exactly maxTurnRate/angularAccel, whatever the collider's inertia. The camera doesn't follow yet (D1.10), so the ship can fly off screen.

## D1.9 — Flight assist — DONE
- What changed: `Assets/Scripts/Ship/FlightAssist.cs` (implements `ShipThrusters.IAssist`, on the base Ship prefab, starts ON). When on, pilot input becomes a target velocity in ship axes (full W = maxSpeed forward, diagonals clamped to maxSpeed, no input = stop). Each physics step it computes the thrust needed to reach that velocity and clamps it to the ship's own main/reverse/strafe thrust (boost multiplier included), so it never exceeds normal limits. With no rotation input it targets 0 spin. `PlayerShipInput`: Z toggles FA (`Toggled` event for HUD/audio later).
- How to test: Play, click. With FA on (default), hold W: speed tops out at 10. Release: the ship brakes to a stop and sideways slide is cancelled when turning. Press Z (FA off): release W and the ship drifts forever. Press Z again mid-drift: it brakes to a stop.
- Verified in Play mode: full thrust capped at 10.00 u/s (also diagonally); released → 0.000 within 2.5 s; spin 144°/s → 0 after rotation input released; FA toggled OFF mid-flight kept 10.00 u/s drift, toggled ON → 0.000; pushed to 25 u/s with no input → braking at thruster limits (11 u/s after 2 s).
- Decisions: "arcade Elite" FA, where releasing thrust stops the ship. If the tester wants FA to only kill sideways drift and spin while keeping forward speed, that's a small change in `FlightAssist.Modify`, so it's in today's TEST.md as a question.

## D1.10 — Boost + camera — DONE
- What changed:
  - `Assets/Scripts/Ship/ShipBoost.cs` (on base Ship prefab): Ready → Boosting (boostDuration, thrust ×boostMultiplier and FA speed cap ×boostMultiplier) → Cooldown (boostCooldown) → Ready. `TryBoost()`, `Readiness` 0..1 and `TimeRemaining` for the HUD, `BoostStarted`/`BoostEnded` events for VFX/audio. `PlayerShipInput`: Shift triggers boost.
  - Camera: `CinemachineBrain` on Main Camera (update + blend in LateUpdate, to match the interpolated Rigidbody2D). New `FollowCam` (CinemachineCamera, orthographic 4.21875) follows PlayerShip with `CinemachinePositionComposer` (damping 0.25/0.25, look-ahead 0.1 s, smoothing 6) and the `CinemachinePixelPerfect` extension, so Cinemachine and the Pixel Perfect Camera don't fight over ortho size.
- How to test: Play, click, hold W, tap Shift: speed goes from 10 to 20 for 1.5 s, then FA eases back to 10. Shift again within ~4 s does nothing. The camera follows smoothly, showing a bit more space ahead of the ship when moving fast.
- Verified in Play mode: cruise 10.00 → boost peak 20.00; retry during cooldown refused; back to 10.00 after the boost; Ready again after cooldown. Camera offset at constant 10 u/s, sampled every frame for 40 frames: 14.2–14.5 px, so no jitter. During boost the ship sits at 41% of screen height (look-ahead reduced from 0.15 s to 0.1 s because 0.15 pushed it to 28%).
- Notes: boost is one shot per press (tap, not hold). A Shift press before ClickToStart is ignored.

## D1.11 — Test field — DONE
- What changed:
  - Placeholder art generated by script with palette colors only (0 off-palette pixels): `Assets/Art/Sprites/Starfield/stars_far|mid|near.png` (256×256 tiles) and `Assets/Art/Sprites/Asteroids/asteroid_small|medium|large|large_b.png` (16/24/32 px). Added to CREDITS.md as original CC0.
  - `Assets/Scripts/World/ParallaxLayer.cs`: endless Tiled-sprite layer following the camera at a factor, re-centred by whole tiles; runs after CinemachineBrain so stars never lag a frame. `Starfield` in Game has 3 layers (follow 0.95 / 0.85 / 0.65), Sprite-Unlit material so later lights don't light the stars; the near layer's white stars catch a little bloom.
  - `Assets/Scripts/World/AsteroidField.cs` + 4 prefabs in `Assets/Prefabs/Asteroids/` (Rigidbody2D, no drag, mass 0.5/1.5/4/4, circle colliders). `AsteroidField` in Game spawns 40 (seeded) in a 4–20 unit ring with slight drift and spin.
  - `Assets/Scripts/UI/DebugHud.cs`: top-left SPEED x / cap, FA ON/OFF, BOOST READY / ACTIVE / COOLDOWN with seconds left. Refreshes at 10 Hz into a reused StringBuilder.
  - `PixelArtImporter` now also sets Sprite Mesh Type = Full Rect (needed for tiled sprites), so all Art `.meta` files were re-imported. Removed the PixelTest sprites from Game.
- How to test: Play, click, fly around. Stars move at three speeds (depth), asteroids drift and spin, and ramming one shoves it (small ones fly off, large ones barely move). The HUD top-left tracks speed, FA (Z) and boost (Shift).
- Verified in Play mode: 40 asteroids spawned; ramming the nearest small one took it from 0.37 to 6.94 u/s; HUD text "SPEED 3.1 / 10 | FA ON [Z] | BOOST READY [SHIFT]".
- Notes: AsteroidField numbers live on the component for now; D2.2 moves the belt into SystemData. The debug HUD uses Unity's built-in font until a pixel font is chosen.

## D1.12 — Juice — DONE
- What changed:
  - `Assets/Scripts/Ship/ThrusterEffects.cs` (base Ship prefab): five pooled exhaust ParticleSystems under `Thrusters/` (Main rear, ReverseL/R front, Left/Right side). Emission rate follows `ShipThrusters.AppliedCommand`, so Flight Assist corrections are visible too (side puffs while turning). ×1.8 when boosting. World-space particles, 1–2 px, max 64 each, inherit 60% of ship velocity. Color over lifetime steps (Fixed gradient, no blending) through palette #fbff86 → #f9c22b → #f79617 → #fb6b1d → #b33831. `EngineGlow` Point Light 2D (#f79617, r 1.6) eases between 0.15 idle, 0.7 full and 1.3 boost.
  - `Assets/Scripts/Ship/CollisionShake.cs` + CinemachineImpulseSource (PlayerShip): impacts above 1.5 u/s shake the camera along the contact normal, strength by impact speed (capped). CinemachineImpulseListener (2D distance) on FollowCam.
  - `Assets/Scripts/Ship/ThrusterAudio.cs` + AudioSource (PlayerShip): engine loop, volume 0.08 → 0.45 and pitch 0.7 → 1.15 (+0.25 boosting) following thrust. It doesn't play until ClickToStart has been clicked.
  - `Assets/Audio/SFX/sfx_thruster_loop.wav`: generated 2 s seamless brown-noise + 55 Hz hum loop (CC0, original). `Assets/Scripts/Editor/AudioImporterRules.cs` makes all of Assets/Audio Vorbis + mono; SFX Decompress On Load, `Audio/Music/` streams.
  - `Assets/Art/VFX/particle_px.png` (1×1 white, tinted by the palette gradient). CREDITS.md updated.
- How to test: click to start; there's a low hum. W: orange exhaust from the rear, the hull glows warmer, the hum rises in pitch. S/A/D: small puffs from the front/sides. Shift: longer exhaust and higher pitch. Ram an asteroid at speed: the camera kicks.
- Verified in Play mode: audio not playing and listener paused before the click; after it idle vol 0.08 / pitch 0.70, full thrust 0.44 / 1.14, boost pitch 1.40. Main exhaust 26 particles at full thrust, 52 boosting; reverse 0 while thrusting forward; left nozzle fires on strafe right. Impact at 12 u/s into a heavy rock: impulse active 15 frames, peak 22 px. Shake was then reduced (forcePerSpeed 0.06 → 0.04, max 0.8 → 0.5, about 15 px for a full-speed crash). Glow lowered (full 1.2 → 0.7, boost 2.2 → 1.3) because it washed the hull out to white.
- Notes: juice numbers are serialized on the components (not in a ScriptableObject); move them to a data asset if the tester wants per-ship tuning.

## Day 1 wrap-up
- REVIEW.md had no open items all day.
- `TEST.md` written for the tester (flight feel, FA style, boost, shake, audio, bloom, black bars, performance).
- Web build: Succeeded, 0 errors, 0 warnings, 10.8 MB, about 3.5 minutes. Upload zip: `Builds/ApexPerilous-Web-Day1.zip`. Ready for the human to upload to the itch.io draft.

## D2.1 — Flight tuning — DONE
- Tester feedback (2026-12-12): "it looks and feels really good, we can move on." REVIEW.md had no open items.
- No changes: StarterShip numbers stay (main 12 / reverse 6 / strafe 6 N, turn 270°/s, angular accel 900°/s², max 10 u/s, boost ×2 for 1.5 s, 4 s cooldown). Flight Assist keeps the "release W = stop" style; the tester didn't ask for the Elite-style alternative.

## D2.2 — SystemData — DONE
- What changed:
  - `Assets/Scripts/World/SystemData.cs`: ScriptableObject (Create > EliteClone > System Data) with systemId, displayName, star (sprite, position, light color/radius/intensity), `planets` (name, sprite, position), `stations` (stationId, name, position), `asteroidBelt` (center, inner/outer radius, count, drift, spin, seed), `playerStart`, `jumpArrival`; `FindStation(id)`.
  - `Assets/Scripts/World/SystemLoader.cs`: builds a SystemData under one `System_<id>` root. The star uses the unlit sprite material (full bright, blooms) plus a Point Light 2D. Planets are rotated so their lit side faces the star. Stations come from the station prefab (empty placeholders until D2.3). The belt goes through AsteroidField. The player is placed at the given position and the Cinemachine camera is told about the warp. `Unload()` destroys it all (for jumps). Exposes Current, Star, Planets, Stations and the `SystemLoaded` event (for nav HUD/minimap).
  - `AsteroidField` now spawns from an `AsteroidBelt` when called (no more self-spawn on Start). The scene's test `AsteroidField` object is removed.
  - `Assets/ScriptableObjects/Systems/SystemA_Halcyon.asset`: star at (0,0); Halcyon I (green, 120,40), Halcyon II (rust, -180,-90), Halcyon III (gas giant, 320,-260); stations `halcyon_agri` "Verdance Agri-Hub" (126,49) and `halcyon_rust` "Rustworks Yard" (-171,-82); belt ring 60–80 around the star, 140 rocks, seed 1001; player starts at (124,54) beside the Agri-Hub; jump arrival (0,-18).
  - Generated placeholder sprites in `Assets/Art/Sprites/Celestial/` (dithered spheres, palette ramps only, 0 off-palette pixels). CREDITS.md updated.
- How to test: Play. The green planet is just up-left of the start. Fly toward the middle of the system (down-left) to reach the asteroid ring and the star. Without the nav HUD (D2.6) things are hard to find; distances get tuned in D2.7.
- Verified in Play mode: Halcyon loaded with the star, 3 planets (rotated 108°/297°/51° to face the star), 2 station placeholders at their positions, 140 asteroids, player at (124,54). Screenshots near the planet and star look right.
- Problems: the first setup run happened while the Editor was in Play mode (the tester was playing), so the scene edit failed and the loader's `startingSystem` reference was saved empty. Reassigned it after Play mode was stopped. Claude now checks the Editor's Play-mode state before running editor setup scripts (D2.3 onward: the scripts abort if Play mode is on).

## D2.3 — Station — DONE
- What changed:
  - `Assets/Prefabs/Station.prefab`: generated sprite `Art/Sprites/Stations/station_ring.png` (192×128: ring hull, hangar, landing pad, hazard-striped slot at local -Y, solar panels). Kinematic Rigidbody2D spun by `MoveRotation` (8°/s). One C-shaped PolygonCollider2D matching the ring, with the 1.5-unit slot cut out, plus box colliders for the panels. `DockingBay` trigger (r 1.2) in the hangar, `DockPoint` facing out of the slot, two slot lights (Light2D, red #e83b3b / green #1ebc73).
  - `Assets/Scripts/World/Station.cs`: Init(StationEntry) (id + name from SystemData), static `Active` list + `FindNearest`, `RequestDocking(pos, speed)` → Granted / OutOfRange / TooFast, clearance timer, slot light color, `EndClearance()`.
  - `Assets/Scripts/World/DockingRules.cs` + `Assets/ScriptableObjects/DockingRules.asset`: request range 20, request max speed 6, clearance 90 s, landing max speed 3, alignment ±35°, station spin 8°/s.
  - `Assets/Scripts/World/DockingBay.cs`: reports a ship in the hangar every physics step.
  - `Assets/Scripts/Ship/ShipDocking.cs` (PlayerShip): F → request from the nearest station. Lands when in the hangar AND cleared AND speed ≤ 3 AND nose within 35° of the slot's inward direction. Docked = physics off, snapped to DockPoint every frame (turns with the station), `Docked`/`Undocked` events, `Undock(launchSpeed)` ready for D2.4, player-facing `Message` strings.
  - `Assets/Scripts/UI/HudMessage.cs` (on DebugHud): bottom-centre status line (3.5 s, no alpha fade so colors stay on-palette).
  - `PlayerShipInput`: F requests docking; no control while docked. `SystemLoader` calls `Station.Init` with the SystemData entry.
- How to test: from the start, fly to the station just below-left (the Agri-Hub is ~5 units from spawn). Slow down and press F: "docking granted", the slot lights turn green. Line up with the hazard-striped slot (it rotates), drift in slowly nose-first, and the ship snaps onto the pad and rides the station round. Try F while fast or far: you're told why it's refused. Try entering without clearance: a hint, no dock. Ram the hull: it's solid.
- Verified in Play mode (scripted autopilot): requests refused at 40 units ("out of range") and 9 u/s ("too fast"); hull blocks a ship from the solid side (it never got inside the ring); entering the hangar without clearance gives the hint and no dock; with clearance the ship docked (`simulated=false`, clearance consumed) and stayed exactly on the dock point (offset 0.000) while the station turned 8°/s.
- Notes: the hull has default friction, so scraping the rotating ring drags the ship around a little; add a low-friction material if the tester finds that annoying. Undock and the station menu come in D2.4.

## D2.4 — Station menu UI — DONE
- What changed:
  - `Assets/Scripts/Core/GamePause.cs`: static pause owner. Systems call `Request(this)`/`Release(this)`, and timeScale is 0 while anyone holds a pause (resets on play).
  - `Assets/Scripts/UI/StationMenu.cs` + `StationMenuCanvas` in Game (uGUI, Screen Space Overlay, 960×540 reference, palette teal frame #0b8a8f, background #2e222f, buttons #0b5e65 / hover #0b8a8f / press #0eaf9b, text #8ff8e2, no color fades). Added an EventSystem with InputSystemUIInputModule. Opens on `ShipDocking.Docked` with the station's name and pauses the game. Buttons: 1 Refuel, 2 Repair (wired in D2.5), 3 Market and 4 Upgrades (placeholder messages: Day 3 / Day 6), 5 Undock. Keys 1–5 or F work as well as the mouse. Exposes `Opened` and the Refuel/Repair buttons for D2.5.
  - `ShipDocking.Undock()`: pushes the ship out of the slot at `DockingRules.launchSpeed` (5 u/s) and holds Flight Assist + pilot input off for `launchSeconds` (1 s) so FA doesn't brake it to a stop inside the slot. `IsLaunching` is true meanwhile.
  - `ThrusterAudio`: engine loop pauses while the game is paused.
- How to test: dock (D2.3 steps). The panel appears, everything behind it freezes, and the engine hum stops. Click Market/Upgrades (or 3/4): a "coming" message. Press F or 5 (or click Undock): the ship slides out of the slot and you get control back after about a second.
- Verified in Play mode: on dock the menu opened with title "VERDANCE AGRI-HUB", timeScale 0, station rotation frozen; Market shows its placeholder; Undock closed the menu, timeScale 1, ship launched at 5.0 u/s with FA off; after 1.3 s it was 6.39 units from the centre (hull radius 1.94), FA back on, then braked to 0.

## D2.5 — Fuel + hull — DONE
- What changed:
  - `ShipData`: new Fuel fields (fuelCapacity 100, fuelPerSecond 1, emptyTankThrust 0.15) and Hull fields (hullMax 100, collisionDamageMinSpeed 4, collisionDamagePerSpeed 3). StarterShip uses these values.
  - `Assets/Scripts/Ship/Fuel.cs` (on Ship.prefab, so pirates get it too): burns in proportion to the thrust actually applied, so the pilot, Flight Assist and boost all count, with boost burning extra. An empty tank drops engine power to 15% (`ShipThrusters.PowerLimit`), so you can limp to a station. `TrySpend` is ready for the jump cost (D5.2), and `Set` for saves.
  - `Assets/Scripts/Ship/Health.cs` (on Ship.prefab): hull with Damage/Repair/SetHull and `Damaged`/`Destroyed` events. Hits above 4 u/s cost 3 hull per u/s over that. Shields come in D4.1 and death/respawn in D4.6.
  - `ShipThrusters.PowerLimit` / `EffectiveThrustScale` (boost × power), with FlightAssist using the effective scale so braking stays exact when power is low.
  - Economy: `EconomyRules` SO (`Assets/ScriptableObjects/EconomyRules.asset`: start 1,000 CR, fuel 3 CR/unit, repair 4 CR/hull point), `Wallet` (on PlayerShip), and `StationServices` (pricing plus a partial fill or repair if you can't afford the full one).
  - `StationServicesUI` (on StationMenuCanvas): Refuel/Repair buttons show their price, or FULL / 100%. A status line shows credits, fuel and hull (#8fd3ff), and the info line gives the result ("Refuelled 63 units for 189 CR", "Not enough credits").
  - DebugHud: FUEL / HULL / CREDITS lines.
- How to test: watch FUEL in the top-left go down as you thrust or boost (about 5 per station trip). Ram an asteroid hard with FA off (Z) to lose hull. Dock: the Refuel/Repair buttons show prices; press 1 and 2 and the credits go down.
- Verified in Play mode: start 1000 CR / 100 fuel / 100 hull. A 30 s boosted trip burned 5.0 fuel. With an empty tank, power was 0.15 and the ship reached only 1.8 u/s in 1 s. A 12 u/s crash took the hull from 100 to 76. In the menu, refuel 63 units cost 189 CR (1000→811) and repair 24 hull cost 96 CR (811→715), with labels switching to FULL/100%. With 10 CR and 50 fuel missing, it bought 3.3 units for 10 CR, and then said "Not enough credits".
- Decisions: the fuel rate was raised from 0.2/s to 1/s after measuring, because FA coasts at the speed cap with almost no thrust, so 0.2/s barely moved the gauge. Jump fuel cost will be set in D5.2 against the 100 tank.

## D2.6 — Navigation HUD — DONE
- What changed:
  - `Assets/Scripts/UI/NavHud.cs` (new `NavHud` object in Game): builds its own overlay canvas (sorting 90, under the debug HUD and menus) and rebuilds its markers on `SystemLoader.SystemLoaded`.
    - Every station (#8ff8e2) and planet (#8fd3ff) gets a name + distance label. On screen, the label sits under the body. Off screen, an arrow sits at the edge of the camera's view rect, pointing at it, with the label just inside. It uses `cam.pixelRect`, so it follows the Pixel Perfect windowbox.
    - Labels that would overlap (a station next to its planet) are pushed apart vertically. Stations are placed first, so they keep their spot.
    - Minimap, top-right: north-up, 160 units to the rim, with the star (#f9c22b), planets and stations as dots. Far objects sit on the rim, and the player marker (#ffffff) turns with the ship. Rim #0b8a8f, fill #2e222f.
    - Hidden before the title click, while docked and while paused.
    - No garbage while flying: distance strings come from a lazy cache and only change when the rounded distance changes.
  - Generated white sprites in `Assets/Art/UI/` (nav_arrow, ui_disc, ui_ring, ui_dot, ui_ship_marker), tinted in code. Added to CREDITS.md.
- How to test: fly around. The arrows at the screen edge point to each station and planet, with names and distances that count down as you approach. When a target comes on screen, its arrow disappears and the label sits under it. Use the minimap (top-right) to see where things are relative to you.
- Verified in Play mode: 5 labelled markers and 6 minimap dots. Arrows pointed the right way from two spots, for example from (150,10) Verdance Agri-Hub was at the top edge at 46 and Halcyon III at the bottom at 319. Overlapping Rustworks Yard / Halcyon II labels were separated. 0 console errors.

## D2.7 — Distances — DONE
- What changed:
  - `SystemA_Halcyon.asset` scaled 1.5× out from the star. Planets: Halcyon I (180,60), II (-270,-135), III (480,-390). Each station keeps its offset from its planet: Verdance Agri-Hub (186,69), Rustworks Yard (-261,-127). Player start (184,74). The belt moved to 95–115 with 210 rocks (same density). The jump arrival point near the star is unchanged.
  - Fuel burn `fuelPerSecond` 1 → 0.4 (ShipData default and StarterShip).
  - NavHud: labels are clamped inside the camera view, so long names near the side edges no longer run off.
- How to test: undock from Verdance Agri-Hub and fly to Rustworks Yard using its arrow, pressing Shift whenever boost is ready. It should take about 40 s, or about 50 s without boost. The direct route passes the star and crosses the asteroid belt.
- Verified in Play mode (autopilot, colliders off so asteroids don't skew the timing): slot-to-slot is 488 units. Spamming boost took 37.7 s (average 12.9 u/s, top 20.1). Without boost it works out to about 50 s at the 10 u/s cap. Both are inside the 30–60 s target.
- Decisions: the first timing (324 units) gave 25.6 s and burned 23 fuel. Each boost speeds up to 20, and FA spends thrust braking back to 10. After the change, a fully boosted trip costs 13 fuel (of 100) and a cruising trip about 3, which is still "slow" but noticeable. Jump costs in D5.2 should be sized against this, e.g. 20–30 per jump. Systems B and C (Day 5) should use similar spacing: stations about 450–500 units apart.

## Day 2 wrap-up — DONE
- TEST.md rewritten for Day 2 (stations, docking, menu, fuel/hull, navigation, trip length).
- Web build: Succeeded, 0 errors / 0 warnings, 11.0 MB build. `Builds/ApexPerilous-Web-Day2.zip` was made with forward-slash paths and index.html at the root.

## D3.1 — CommodityData — DONE
- What changed: `Assets/Scripts/Economy/CommodityData.cs` (SO: stable `id` for saves, `displayName`, `basePrice` per ton; 1 unit = 1 ton). Five assets in `Assets/ScriptableObjects/Commodities/`: Food 40, Water 25, Metals 90, Electronics 220, Medicine 160 CR.
- How to test: nothing visible on its own. The prices show in the market (D3.4).
- Notes: the ids (food, water, metals, electronics, medicine) are what saves will store, so don't rename them.

## D3.2 — Station economy — DONE
- What changed:
  - `StationType` enum (Agricultural, Industrial, Mining, HighTech). `StationTypeProfile` SO (price multiplier per commodity: below 1 = produced here and cheap, above 1 = wanted here and pays well). Four assets in `Assets/ScriptableObjects/StationTypes/`.
  - `MarketCatalog` SO (`Assets/ScriptableObjects/MarketCatalog.asset`): all commodities, the four profiles, and spread 0.1. A station charges base × multiplier × 1.05 (rounded up) and pays base × multiplier × 0.95 (rounded down), so buying and selling at the same station always loses a little.
  - `StationMarket` component on Station.prefab. `SystemData.StationEntry.type` sets it through `Station.Init`. Verdance Agri-Hub = Agricultural, Rustworks Yard = Industrial.
  - Multipliers (Food, Water, Metals, Electronics, Medicine):
    - Agricultural 0.65, 0.80, 1.30, 1.25, 1.15
    - Industrial 1.30, 1.20, 0.70, 0.85, 1.10
    - Mining 1.25, 1.35, 0.60, 1.20, 1.25
    - HighTech 1.15, 1.10, 1.20, 0.65, 0.75
- How to test: in the markets (D3.4), compare the two Halcyon stations. Green prices are the good deals.
- Decisions: markets have unlimited stock and prices don't move when you trade. The 8 t hold is the limit for now. Mining and HighTech are ready for Systems B and C.

## D3.3 — Cargo — DONE
- What changed:
  - `ShipData.cargoCapacity` (StarterShip 8 t).
  - `Assets/Scripts/Ship/Cargo.cs` on Ship.prefab (pirates have one too, for loot later). Tracks tons and total paid per commodity, with average paid, `Add`/`Remove` (removing gives back the matching share of what was paid), `Clear`, `Capacity = ShipData + BonusCapacity` (for the Cargo Rack upgrade), and a `Changed` event.
  - `Assets/Scripts/Economy/Trade.cs`: `MaxBuy`, `Buy`, `Sell` (returns income and profit) between Wallet, Cargo and StationMarket.
- How to test: through the market (D3.4). Cargo fills up to 8/8 t and Buy then says HOLD FULL.
- Verified (with D3.4): bought 8 t of Food for 224 CR, then held food:8 at 28.0 average. Selling 8 at 49 gave +168 profit and emptied the hold.

## D3.4 — Market UI — DONE
- What changed:
  - `Assets/Scripts/UI/MarketUI.cs` on StationMenuCanvas, built in code with Resurrect 64 colors. Opens from the station menu's Market button (or 3) and hides the services panel. Esc/Backspace or the BACK button returns to it.
    - One row per commodity: BUY, SELL, HOLD, PAID (average) and PROFIT/T if sold here. A buy price is green where the station produces the good, a sell price is green where it wants it. Profit is green when positive, red when negative (#1ebc73 / #e83b3b).
    - Quantity: − / + / MAX buttons, or ←/→. Selecting a row defaults to selling everything you hold, or else buying as much as you can afford and fit.
    - `[B] BUY n t · cost` and `[S] SELL n t · income` buttons (also B and S). The amounts are capped to what you can afford, fit, or hold. When a button can't be used it is greyed out with the reason: HOLD FULL / NO CREDITS / NONE IN HOLD.
    - Profit preview: if you hold the good, "Sell 8 t here: paid 224 CR, get 392 CR → +168 CR (+75%)". If not, "Best sale in system: Rustworks Yard pays 49 CR/t (+75% on 28)", which helps new players find a route.
    - A result line after each trade, plus a footer with credits and cargo used.
  - `StationMenu`: `MarketRequested` event, `SetSubscreen(bool)` (hides the panel and ignores its 1–5/F keys while a sub-screen is up), and `IsOpen` now tracks the whole docked session.
  - The scene wiring is in the D3.6 commit (one scene save for both).
- How to test: dock at Verdance Agri-Hub, press 3. Food is green at 28. Press B to buy 8 t (224 CR). Esc, undock, fly to Rustworks Yard, dock, press 3, select FOOD, press S: +168 CR. Then select METALS, press B, and take them back to the Agri-Hub.
- Verified in Play mode: the full loop above. Credits went 1000 → 776 → 1168 → 632 with 8 t of Metals. Electronics showed HOLD FULL (disabled), and selling Medicine with none in the hold said "You have no Medicine". Back returned to the services panel. 0 console errors.

## D3.5 — Profit check — DONE
- Prices in System A (buy / sell, CR per ton):

  | Commodity | Verdance Agri-Hub (Agricultural) | Rustworks Yard (Industrial) |
  |---|---|---|
  | Food | 28 / 24 | 55 / 49 |
  | Water | 21 / 19 | 32 / 28 |
  | Metals | 123 / 111 | 67 / 59 |
  | Electronics | 289 / 261 | 197 / 177 |
  | Medicine | 194 / 174 | 185 / 167 |

- Routes (8 t hold):

  | Route | Buy → sell | Margin | Profit per load | Cost of a full load |
  |---|---|---|---|---|
  | Food Agri → Rust | 28 → 49 | +75% | +168 | 224 |
  | Water Agri → Rust | 21 → 28 | +33% | +56 | 168 |
  | Metals Rust → Agri | 67 → 111 | +66% | +352 | 536 |
  | Electronics Rust → Agri | 197 → 261 | +32% | +512 | 1,576 (not affordable at the start) |
  | Medicine | none | loses both ways | — | — |

- A round trip (Food out, Metals back) makes +520 CR for about 80–100 s of flying plus docking, minus about 6–40 CR of fuel. Within 15 minutes a new player should end up with roughly 3–4k CR. Day 6 upgrade prices should be set against that.
- Verified in Play mode: bought Food at 28, sold at 49 for +168 (+75%), matching the table.

## D3.6 — HUD — DONE
- What changed:
  - `Assets/Scripts/UI/StatusHud.cs` (new `StatusHud` object in Game): a status block in the top-right under the minimap showing credits ("1,168 CR"), "CARGO 8/8 t", "FUEL 87/100" and "HULL 100/100". Fuel and hull turn red (#e83b3b) at 25% or below. Text is only rebuilt when a value changes, so no garbage per frame. Hidden before the title click and while docked.
  - DebugHud: the FUEL/HULL/CREDITS lines moved out of it, so it shows only speed, FA and boost.
  - Game.unity: adds MarketUI (D3.4) to StationMenuCanvas and the StatusHud object.
- How to test: fly. The top-right shows your credits and cargo, and both update after trading. Burn fuel or take hull damage and watch them count down, going red when low.
- Verified in Play mode: after the trade loop, it showed "632 CR / CARGO 8/8 t / FUEL 100/100 / HULL 100/100".

## Day 3 wrap-up — DONE
- TEST.md rewritten for Day 3 (trade loop, market controls, what to judge).
- Web build: Succeeded, 0 errors / 0 warnings, 11.1 MB build. `Builds/ApexPerilous-Web-Day3.zip` is 10.6 MB, with forward-slash paths and index.html at the root.
