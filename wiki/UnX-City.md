# RBI UnX City

The rainy city outside the window. Use **EDX Assets > RBI Hub > UnX City** (or the **EDX Assets > UnX City** menu). Everything here works on Quest. It reads rain and fog from [RBI Atmos](https://github.com/Edx-X11/RBI-Seedgen/wiki/Atmos) and uses [RBI Weathered](https://github.com/Edx-X11/RBI-Seedgen/wiki/Weathered) for walls when those are installed. Without them it still works, with plain materials and no rain.

## Buildings: the Tower Stacker

**Tower Stacker...** opens a small window. Pick a style, set the floors and size, and press **Build** (or **Build a Row of Five** for a varied street).

| Style | What it builds |
|---|---|
| **Deck-access tower** | Low, even concrete storeys (2.8 m). A walkway with a solid parapet runs along the front of every floor, with plant rooms and a lift motor room on the roof, and a red roof beacon if you want one. |
| **Tenement** | Tall storeys (3.3 m) in brick, with stone sills under every window, a cornice, and chimney stacks with pots. Up to 6 floors, as real ones are. |
| **Low-rise shops** | A lit shopfront at street level with a fascia band for a sign of your own, and flats above. |

Each building is one mesh with five materials (wall, dark glass, lit windows, trim, shopfront), so it's cheap to draw. Which windows are lit is seeded: the same seed always gives the same windows. Change it for the next building. The front faces +Z. Buildings get a mesh collider and are marked static for batching, GI and occlusion.

## Cables and fairy lights

**Cables and Fairy Lights...** strings cables between the selected objects: posts, walls, building corners. Click them one at a time in the order to string them, then press **String**. Each cable hangs from the top of one to the top of the next and sags the amount you set in the middle. The shape is a parabola, which for cables this shallow stays within a few millimetres of a true catenary (the tests check this). Turn off *Chain in order* to fan cables out from the first object instead, the way washing lines leave a pole.

With **Fairy lights** on, bulbs hang along every cable at the spacing you choose, warm or in the mixed Lamp, Rose, Neon and Haze palette. Each bulb twinkles on its own phase. A whole string is one additive draw (`RBI/UnX/Fairy Lights`), and the bulbs always face you.

## The far city

- **Create Cut-out Skyline:** four flat layers of city at 70, 130, 210 and 320 m, each with its own generated silhouette (blocks, stepped tops, the odd mast). `RBI/UnX/Skyline Card` draws the windows: some lit, a few switching on and off through the evening, and the odd building with a sharp neon strip along one floor. Further layers fade into the Haze colour, more so in RBI Atmos fog. Turn the root to face where your window looks out.
- **Create Neon River:** a 60 m × 300 m river. Put lights or signs on the far bank, select up to six, and use **Neon River: Reflect Selected Lights**. Each becomes a long broken streak down the water towards you, the way lights do on a real river at night. There are no reflection probes, mirrors or grab passes: it's one simple pass, fine on Quest. Rain from RBI Atmos roughens the water and adds rings.

## Things that move

- **Create Viaduct with Train:** a 180 m brick viaduct with 12 arches, parapets, rails and overhead wires, and a tunnel portal at each end. A three-carriage electric train comes out of one tunnel every 75 seconds, crosses and goes into the other, alternating direction. It runs on the server's clock, so everyone in the instance, late joiners included, sees the same train in the same place, with nothing synced. Where the wire has joints, the pantograph throws a brief blue spark, and the rumble fades in as it arrives and out as it leaves. Give **Rumble** a looping train sound (your own, or one with a licence that allows it). Move the **Track** points to bend the line.
- **Create Railway Bridge with Train:** a red steel cantilever bridge after the one in Harborlight Loft: two towers with long cantilever arms that narrow towards their tips, a truss span between them, granite caissons and approach piers, lamps on the tower heads and tunnel portals at both ends. A train crosses every 160 seconds. Put your water at y 0: the caissons stand in it.
- **The train:** cab cars at both ends with raked windscreens, headlamps at the front and red tail lamps at the back, a lit destination panel, rounded roofs, separate lit windows and doors, a Rose band, bogies with round wheels and gangways between the cars. Each carriage is one mesh.
- **Create Roof Beacon:** the red aviation flash. Select a tower first and it goes on the roof. It flashes on the server clock, so it blinks in time for everyone.
- **Create Tank Lights:** a lit water tank that breathes slowly in Haze.
- **Make Selected Neon:** Neon Pink, Haze Teal, Sodium Orange, Rose or Lamp Warm glow (`RBI/UnX/City Glow`) for tubes, letters and signs you model. The names on your signs should be made up (NEON ROLLS, LATE TAKEAWAY, HAIR · NAILS), never real shops or brands.
- **Add Sign Flicker to Selected:** the signs hum, and some fail: they stutter off in bursts and catch again, each with its own habit. *Fault* sets how many are failing. Add a buzz sound if you like; it gets louder while a sign stutters.

## Layouts

**Create Layout Switcher (A/B/C)** makes three empty roots, *A: River*, *B: Neon canyon* and *C: The hill*, plus a switch with the layout's name above it. Put each view's buildings, skyline and river under its root. Pressing the switch in VRChat changes the view for everyone, and late joiners see the one that's showing. Buttons can call `_ShowA`, `_ShowB` and `_ShowC`, and *Owner only* keeps it for the instance owner. Tip: put a baked reflection probe inside each layout's root, so the room's reflections change with the view.

## Scripts and shaders

| Script | What it does |
|---|---|
| `RBIViaductTrain` | Moves the carriages along the track on the server clock; spark light and rumble |
| `RBIBeacon` | Flash or slow pulse for City Glow lamps and a light |
| `RBISignFlicker` | Hum and failing flicker for City Glow signs, optional lights and buzz |
| `RBILayoutSwitcher` | Synced A/B/C view switch (manual sync, late-joiner safe) |

| Shader | Use |
|---|---|
| `RBI/UnX/City Glow` | Neon, signs, beacon, lit windows. `_Glow` is the dimmer the scripts drive (per object, GPU-instanced) |
| `RBI/UnX/Fairy Lights` | Camera-facing twinkling bulbs, one draw per string |
| `RBI/UnX/Skyline Card` | Cut-out distant buildings with windows, strips and haze |
| `RBI/UnX/Neon River` | Streaky neon reflections on rippling water |

The maths (storey heights, window bays, lit shares, cable sag and length, bulb counts, haze, the train's timetable, sparks, beacon and flicker) is in `CityRules` and tested in CI on every push.
