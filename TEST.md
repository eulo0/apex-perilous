# TEST — Day 1 (Sun Dec 13): flight feel

Build: `Builds/ApexPerilous-Web-Day1.zip`. Upload it to the itch.io draft (replace the old file, keep
"This file will be played in the browser" ticked, viewport 960×540) and play it **in the browser**.

Everything is placeholder art. Today is only about **how flying feels**.

## What changed today
- A flyable ship with real momentum (Newtonian) and a **Flight Assist** toggle
- **Boost** with a cooldown
- A camera that follows the ship and leads a little in the direction you're moving
- A 3-layer parallax starfield and ~40 asteroids you can shove around
- Exhaust particles, an engine glow, an engine hum that rises with thrust, screen shake on crashes
- Debug readout top-left: speed, FA state, boost state

## Controls
| Key | Action |
|---|---|
| Mouse | Ship turns to face the cursor |
| W / S | Thrust forward / reverse |
| A / D | Strafe left / right |
| Shift | Boost (1.5 s, then 4 s cooldown) |
| Z | Flight Assist on/off |

## Steps to try (and what should happen)
1. **Load + click.** There's a loading bar, then "CLICK TO START". There must be no sound before you click.
   After clicking you hear a quiet low hum.
2. **FA on (default, HUD says `FA ON`).** Hold W: the ship speeds up to 10 and stops there.
   Let go: it brakes to a stop by itself. Turn while moving: the sideways slide gets cancelled
   (you'll see small side puffs doing it).
3. **FA off (press Z, HUD says `FA OFF`).** Thrust, then let go: the ship drifts forever.
   Turning doesn't change where you're going; you have to thrust against the drift. Press Z
   again mid-drift: the ship brakes to a stop.
4. **Strafe and reverse.** A/D slide sideways, S backs up. Small puffs come out of the matching side/front.
5. **Boost.** Hold W and tap Shift: speed jumps to 20 for 1.5 s with a longer flame and a higher
   engine pitch, then eases back to 10. The HUD counts the cooldown; Shift does nothing until `READY`.
6. **Asteroids.** Fly into some. Small ones get knocked away, big ones barely move. A hard hit
   kicks the camera; a gentle touch doesn't.
7. **Camera.** Fly fast in circles and boost. The ship should stay smooth on screen with no
   shaking or stutter, and the stars should slide at three different speeds.
8. **Pixels.** Everything should look crisp and chunky (no blur), including the ship while it rotates.

## What to judge (please answer these)
- **Turning:** does facing the mouse feel too slow, too fast, or right? (max 270°/s now)
- **Acceleration / top speed:** does 10 u/s feel sluggish or too twitchy? Does boost feel worth using?
- **Flight Assist style:** with FA on, letting go of W **stops** the ship. Do you like that, or
  should FA only kill sideways drift and spin while keeping your forward speed (more like Elite)?
- **FA off:** fun-hard or just annoying?
- **Screen shake:** too strong, too weak, or right on a hard crash?
- **Engine sound:** pleasant or irritating after a few minutes? Too loud?
- **Look:** is the glow (bloom) on bright stars and the engine nice, or too much / too little?
- **Black bars:** in fullscreen on your monitor, are there black borders? (The game keeps exact
  pixel scaling, so bars can appear when the screen isn't a multiple of 480×270.)
- **Performance:** any stutter or hitching in the browser? Which browser did you use?

Write notes in any form. They go into REVIEW.md for tomorrow's tuning task (D2.1).
