# Changelog: RBI UnX City

## 1.1.4 (2026-12-16)

- Rebuilding something whose mesh grew a lot (past 65,000 vertices, say) now really replaces the saved mesh. Before, the old geometry could stay in the asset while the builder reported success.

## 1.1.3 (2026-12-16)

- Generated textures, as in Harborlight Loft: the railway's ballast is gravel and its sleepers have a wood grain. Without RBI Weathered installed, walls fall back to textured brick, granite or concrete (with shuttering lines) instead of a flat colour.

## 1.1.2 (2026-12-15)

- Fixed: the builder wound every flat face, box, beam, cylinder and fan the wrong way round, so Unity drew their insides. Boxes looked hollow, and a slab's top was invisible from above. All faces now point outwards. Rebuild anything made with UnX City's tools to pick this up.

## 1.1.1 (2026-12-15)

- The railway bridge's cantilever arms now reach 24 m from each tower and narrow towards their tips, with four panels of bracing. The bridge is 222 m end to end.
- Builders can place the viaduct and the bridge anywhere, at any heading (`CreateViaduct(position, yaw)`, `CreateBridge(position, yaw)`), and set a tunnel portal's opening width.
## 1.1.0 (2026-12-15)

- New train: cab cars at both ends with raked windscreens, headlamps on the front, red tail lamps on the back and a lit destination panel; rounded roofs; separate lit windows with doors; a Rose band along the sides; bogies with round wheels, gangways between the cars, roof vents and a diamond pantograph that reaches the wire. One mesh per carriage.
- Viaduct with Train, rebuilt after Harborlight Loft's railway: real brick arches with voussoir rings, parapets, coping and a string course; ballast, sleepers and rails; overhead wire masts with a contact wire and catenary; and a tunnel portal at each end. The train now comes out of one tunnel and goes into the other, instead of appearing on the deck.
- New: Railway Bridge with Train. Two red steel cantilever towers with long arms that narrow towards their tips, a truss span between them, granite caissons and approach piers, lamps on the tower heads and tunnel portals at both ends. A train crosses every 160 s on the server clock.
- The wire spark now flashes at the top of the pantograph (new Spark Offset setting).

## 1.0.1 (2026-12-15)

- Fixed: the viaduct train and the roof beacon used % on uint numbers, which Udon doesn't have, so U# wouldn't compile. Same timing, now Udon-safe.

## 1.0.0 (2026-12-15)

- First release, for the Rainy Tower flat.
- Tower Stacker: deck-access towers with walkways and roof plant, tenements with sills, cornice and chimney pots, low-rise shops with lit fronts. One mesh per building, lit and dark windows seeded so they stay put.
- Cables and Fairy Lights: cables that sag like real ones between any objects, chained or fanned out, with twinkling bulbs (warm or mixed palette) drawn in one pass.
- Cut-out Skyline: four card layers with generated silhouettes, windows that switch on and off through the evening, lit strips and night haze by distance (thicker in RBI Atmos fog).
- Neon River: up to six lights reflected as broken streaks on rippling water, rain rings from RBI Atmos, no probes or grab pass.
- Viaduct with Train: arches, overhead wire, a three-carriage train every 75 s on the server clock, a blue wire spark and a rumble that fades in and out.
- Roof Beacon and Tank Lights, Sign Flicker, palette glow materials and an A/B/C Layout Switcher that everyone sees the same.
