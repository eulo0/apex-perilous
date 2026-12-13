# TEST — Day 2 (Mon Dec 14): stations, docking, fuel, navigation

Build: `Builds/ApexPerilous-Web-Day2.zip`. Upload it to the itch.io draft (replace the old file, keep
"This file will be played in the browser" ticked, viewport 960×540) and play it **in the browser**.

Art is still placeholder. Today is about **finding a station, docking, and the station menu**.

## What changed today
- **System A, Halcyon:** a star, 3 planets, an asteroid belt and **2 stations**, Verdance Agri-Hub
  (you start next to it) and Rustworks Yard (on the far side of the star).
- **Stations** turn slowly and have a docking slot (yellow hazard stripes) with two lights.
- **Docking:** ask for permission with F, then fly into the slot slowly, nose first.
- **Station menu** while docked: Refuel, Repair, Market (coming Day 3), Upgrades (coming Day 6), Undock.
  The game is paused behind it.
- **Fuel, hull and credits:** fuel burns slowly as you thrust, hard crashes damage the hull,
  and you start with 1,000 credits.
- **Navigation:** arrows at the screen edge point to every station and planet, with name and distance.
  There's a minimap in the top-right corner.

## Controls
| Key | Action |
|---|---|
| Mouse | Ship turns to face the cursor |
| W / S | Thrust forward / reverse |
| A / D | Strafe left / right |
| Shift | Boost |
| Z | Flight Assist on/off |
| **F** | **Request docking (near a station) / Undock (in the menu)** |
| **1–5** | **Station menu: Refuel, Repair, Market, Upgrades, Undock** (or click) |

## Steps to try (and what should happen)
1. **Start.** Click to start. Top-left shows SPEED / FA / BOOST, then FUEL 100, HULL 100, CREDITS 1000.
   A station is just off screen. Its arrow and the label "VERDANCE AGRI-HUB" with a small distance
   are at the screen edge. The minimap shows dots: yellow = star, light blue = planets, cyan = stations,
   white arrow = you.
2. **Refused docking.** Fly fast past the station and press F: "too fast". Fly far away and press F:
   "out of range". Both messages appear at the bottom of the screen.
3. **Docking.** Get within about 20 units, slow down, press F: "docking granted", and the two slot lights
   turn **green** (red before). Find the hazard-striped slot (it turns with the station), line up,
   slow below 3 and drift in nose first. The ship snaps onto the pad and the **station menu** opens.
4. **Try entering without permission** (before pressing F, or after the 90 s run out):
   you get a hint "No docking clearance" and nothing happens.
5. **Hull is solid.** Bump into the station's ring and solar panels: you can't pass through.
6. **Station menu.** Everything behind it is frozen and the engine hum stops. The menu shows your credits,
   fuel and hull. Refuel/Repair show a price, or FULL / 100%. Press 3 or 4: a "coming later" message.
7. **Undock.** Press F or 5 (or click Undock): the ship slides straight out of the slot and you get
   control back after about a second.
8. **Fuel and hull.** Boost around for a while: FUEL goes down slowly (a station-to-station trip costs
   about 3–13). Turn FA off (Z) and ram an asteroid hard: HULL drops. Gentle bumps don't hurt.
   Dock again and press 1 and 2: the fuel and hull fill up and the credits go down
   (fuel 3 CR per unit, repair 4 CR per hull point).
9. **Fly to the other station.** Follow the "RUSTWORKS YARD" arrow. With boost spammed it takes about
   40 s, or about 50 s without boost. You'll pass the star and cross the asteroid belt on the way.
   The distance should count down, and when it comes on screen the arrow turns into a label under it.

## What to judge
- **Docking:** is lining up with a rotating slot fun, or fiddly? Is the 3 u/s landing speed too strict?
  Is the slot easy to spot? Are the green and red lights visible enough?
- **Scraping the station ring** drags your ship around a bit. Annoying, or fine?
- **Trip length:** does 40–50 s between stations feel right, too long, or too empty?
- **Navigation:** can you always tell where to go? Are the labels readable, or do they get in the way?
  Is the minimap useful?
- **Station menu:** is it clear? Do the mouse and the 1–5 keys both work?
- **Fuel:** too fast, too slow, or don't care yet? (It matters later because jumps will cost fuel.)
- Any hitches, stutters, or text you can't read.

## Known / not yet
- Market and Upgrades are placeholders (Day 3 / Day 6). There are no pirates, weapons or saving yet.
- At 0 hull nothing happens yet (death comes Day 4).
- The black borders around the picture are intentional (sharp pixel scaling). Fullscreen makes the picture bigger.
