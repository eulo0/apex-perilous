# TEST — Day 3 (Tue Dec 15): trading

Build: `Builds/ApexPerilous-Web-Day3.zip`. Upload it to the itch.io draft (replace the old file, keep
"This file will be played in the browser" ticked, viewport 960×540) and play it **in the browser**.

Today is about **making money**: buy cheap at one station, sell for more at the other.

## What changed today
- **5 commodities:** Food, Water, Metals, Electronics, Medicine.
- **Station economies:** Verdance Agri-Hub is **Agricultural** (cheap food and water, pays well for
  metals and electronics). Rustworks Yard is **Industrial** (cheap metals and electronics, pays well for food and water).
- **Cargo hold:** 8 tons.
- **Market screen** (station menu → 3 MARKET).
- **Flight HUD** (top-right, under the minimap): credits, cargo, fuel, hull. Fuel and hull turn red when low.
  The top-left readout now only shows speed / FA / boost.

## Market controls
| Key | Action |
|---|---|
| Mouse | Click a row, − / + / MAX, BUY, SELL, BACK |
| ↑ / ↓ | Pick a commodity |
| ← / → | Quantity |
| B / S | Buy / Sell |
| Esc | Back to the station menu |

## Steps to try (and what should happen)
1. **Open the market.** Dock at Verdance Agri-Hub (next to the start) and press 3. You see 5 rows with BUY and SELL
   prices. Green prices are the good deals here: Food and Water are green in BUY.
   The line under the buttons says where each good sells best, e.g. "Rustworks Yard pays 49 CR/t (+75% on 28)".
2. **Buy.** Pick FOOD. The quantity is already 8 (as much as fits). Press B: "Bought 8 t Food for 224 CR".
   Credits drop to 776 and CARGO shows 8/8 t. HOLD shows 8 t, PAID 28. BUY now says HOLD FULL.
3. **Selling here loses money.** With FOOD selected, the preview says you'd get less than you paid (red).
   Don't sell.
4. **Fly it over.** Esc, then undock (5 or F). The top-right HUD shows 776 CR and CARGO 8/8 t. Follow the
   RUSTWORKS YARD arrow (about 40 s with boost) and dock.
5. **Sell for profit.** Press 3, pick FOOD. PROFIT/T is green (+21). The preview says "+168 CR (+75%)".
   Press S: "Sold 8 t Food for 392 CR (+168 CR profit)", and you have 1,168 CR.
6. **Trade on the way back.** Pick METALS (green, 67) and press B. Fly back to the Agri-Hub and sell them
   for about +352 CR.
7. **Edge cases.** Try buying Electronics with too little money (BUY shows NO CREDITS, or buys only as much as you can afford).
   Try selling something you don't have ("You have no …"). Use − / + and MAX and check the cost on the buttons updates.
8. **Keep going** for a few round trips and watch the credits climb.

## What to judge
- **Is the market screen clear?** Can you tell at a glance what's cheap here and what to buy?
  Do the green and red colors help? Is the text big enough in the browser?
- **Is it satisfying to sell?** Does +168 / +352 feel like a reward for a 40 s flight, or too little / too much?
- **Controls:** do mouse, arrows and B/S feel natural? Is anything missing (e.g. "sell all")?
- **Route finding:** without reading this file, would you figure out Food → Rustworks and Metals → Agri-Hub
  from the "Best sale in system" hint?
- **HUD:** is the top-right block readable, and does it get in the way?

## Known / not yet
- Prices don't change when you trade, and stations never run out. Your 8 t hold is the only limit.
- Medicine has no profitable route in this system (it will in other systems).
- Upgrades (Day 6) and saving (Day 6) aren't in yet, so credits reset when you reload.
- No pirates yet (tomorrow).
