# RBI Rainy Tower Flat

Build the Rainy Tower flat, E_DX's cozy VRChat world: a Y2K bedroom on the tenth floor of a deck-access tower block on a rainy night, looking down the hill to a neon river. Use **EDX Assets > RBI Hub > Rainy Tower** (or the **EDX Assets > Rainy Tower** menu).

It is built from the other RBI packages, which VCC adds for you: **RBI UnX City** (towers, tenements, shops, the neon river, the viaduct and train, beacons, the skyline), **RBI UnX Room** (CRT TV, lava lamp, boombox, clock, fish tank, blinds, rainy glass), **RBI UnX OS** (the computer), **RBI World Kit** (doors, seats, mirror) and **RBI Atmos** (rain). The screen uses [VideoRBI](https://github.com/Edx-X11/VideoRBI) when it's in the project. Every mesh and texture is made by the builders; nothing is copied from any other asset.

## Build it all, or part by part

**Build Rainy Tower Flat** builds every part below under one *Rainy Tower Flat* object, round the origin of the open scene. Each part has its own button, building a part again replaces only that part, and if a part can't be built (a package still compiling, say) the others still are and a message names it.

| Part | What it builds |
|---|---|
| **Night Light and Fog** | A deep plum ambient (#160c12), violet exponential-squared fog and a dim blue moon. Other directional lights in the scene are turned off (with undo). These are scene settings. |
| **The Tower** | A 14-floor deck-access block (32 x 12 m) at the origin, walkways on the front (+z), lit windows and a red roof beacon. |
| **The Flat** | Floor 10, at the back: a 5.2 x 4.5 m room with woodchip wallpaper, deep carpet, a popcorn ceiling, gloss skirting and coving, sockets and a switch, and a white uPVC window with UnX Room's rainy glass and blinds. The front door takes you out to the deck walkway, and the door there brings you back (World Kit doors with the screen fade). Warm baked lamps, a neon spill from the street, a reflection probe and light probes. |
| **Flat Furniture** | Modelled, not boxes: a bed with a buttoned headboard, a duvet that hangs over the sides, pillows and a throw; a bedside cube with drawers and the CRT TV; a desk with keyboard, mouse, speakers, an anglepoise lamp, mug, pens, headphones and CDs; a gaming chair; shelves of books with a trailing plant; a wardrobe with a suitcase; the TV unit with a console, games, controllers and a violet LED strip; a shag rug, a teal beanbag, clothes, magazines and a pizza box; a radiator under the window; candles, a plant and a snow globe on the sill; voile curtains; coloured fairy lights on sagging cables; a photo string; coats on hooks, a laundry basket, the door handle and chain; a paper lantern, a smoke alarm and glow-in-the-dark stars; sockets with plugs; a floor lamp; the UnX OS computer and UnX Room props. The bed, beanbag and chair are World Kit seats. |
| **Screen (VideoRBI)** | VideoRBI's Lounge player on the door wall above the TV unit, facing the beanbag, its controls on the unit. Without VideoRBI it leaves a labelled slot: add VideoRBI and press the button again. |
| **The Hill** | Wet grass falling 14 m from the tower to the flat riverside, and the far bank rising behind its quay. Walkable. |
| **Street Details** | The winding road with kerbs, pavements, double yellow lines and a dashed centre line; the riverside street; a zebra crossing with Belisha beacons; a bus stop with a lit panel; street lamps with baked sodium pools; parked cars; puddles; bare street trees; the tower's lit entrance (Rosehill Court), a bin store and a play park; a doormat, plants and a bike on the deck by the flat. |
| **Neighbouring Blocks** | A twin tower, tenements stepping down the hill with chimney stacks, aerials and satellite dishes, and five shops with neon fascias, striped awnings and rooftop neon signs facing up to the flat: NEON ROLLS, LATE TAKEAWAY, HAIR · NAILS, MEGAMALL and 24HR VIDEO. |
| **The River** | UnX City's Neon River along the valley floor, 540 m long. |
| **Riverside** | The promenade, stone embankments with weed, copestones, mooring rings and ladders, railings, heritage lamps, benches and trees, a teal arch footbridge you can walk across, and two moored barges with lit cabins. |
| **Viaduct and Train** | UnX City's brick viaduct across the valley, with its train on the server clock, so everyone sees the same train. |
| **RBI Tower** | A 30-floor tower on the far bank with RBINDUSTRIES neon boards on all four faces, a rose band round the top, teal corner strips, a mast and red aircraft lights. |
| **Far Bank** | Quayside paving, converted brick warehouses with lit windows, rooftop neon (BAABUCKS, RBI CRATE, ETWORKS, UNX OS) and two dockside cranes over the water. |
| **River Reflections** | Points the Neon River's reflections at the nearest neon signs. |
| **Skyline** | UnX City's cut-out skyline layers beyond the far bank, hazed into the fog. |
| **Rain (RBI Atmos)** | RBI Atmos's weather, and an indoor zone over the flat so the rain stops falling and sounds muffled when you're inside. Set it to rain: the flat's glass streaks with it. |

## After building

1. Add the flat's **Arrival (In the Flat)** point as a spawn in your VRC Scene Descriptor.
2. Bake the lighting (**Window > Rendering > Lighting > Generate Lighting**).
3. Drop your own plushies and snacks on the slots, or delete them.

## The view

This is view A, the river. The flat's window looks down the hill to the river, the viaduct and the RBI Tower.
