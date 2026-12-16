# Changelog: RBI Harborlight Loft


## 1.0.13 (2026-12-16)

- Media Lounge: the VideoRBI player's controls stood just under the screen, inside the credenza, so you couldn't reach them. They now lie on the credenza's top near the front edge, tipped well back, below the screen and readable from the sofa.
- Media Lounge: the TV hangs 12 cm off the wall, and the wainscot stops behind it, so the rail no longer cuts across the picture. The pink bias-light panel behind the screen is gone (it showed as a bright frame); the rose bias lamp stays.
- Lobby and Media Lounge: the fish tanks faced the wall, so you saw their dark back and only one side of water. They face the room now.
- Rebuild Interiors > Lobby and Interiors > Media Lounge to pick these up.

## 1.0.12 (2026-12-15)

- New: the interiors, laid out as in the original world, each with its own button under Harborlight Loft > Interiors (or Build All Four):
  - Spawn Pier House (the arrival foyer): a brass spawn inlay, a coir mat, a walnut console and lamp, an umbrella stand, the world directory, a window bench, and RBI World Kit's mirror, guestbook and Welcome Guide with Night Mode.
  - Lobby: a stone hearth with a walnut mantel and flickering embers, a rose sofa and sage armchair round a coffee table, a sage kitchen with an oak worktop, sink, mugs and a kettle, a table for two by the window, and an aquarium (an RBI UnX Room fish tank) between the doors.
  - Media Lounge: a cinema wall with a VideoRBI Lounge player (when VideoRBI is in the project), a walnut credenza and floor speakers, a three-seat sofa, armchair and two beanbags, a walnut bar with stools and a bottle shelf, and a fish tank.
  - Bedroom: a double bed, nightstands with lamps, posters, fairy lights, curtains, a gaming desk with an RBI CRT monitor and lava lamp, a segment clock and a bookcase.
- Every seat, the sofas, stools and the bed are sittable (RBI World Kit seats), and every room has doors to the others (and the lobby has one back to the pier house): RBI World Kit doors that fade to black, move only you and fade back in (Interiors > Connect the Doors wires them; Build All does it for you). The bedroom has a World Kit mirror with Off, Low, Medium and High buttons.
- Generated textures for walnut, oak, woven fabrics, two rugs, three prints in the world's colours and book spines. Warm baked practicals, a mixed hearth light and TV bias light, a cool window fill, and a reflection probe and light probes in each room.
- The props the original world bought (books, plushies, its sofa and armchair) are left as labelled "Slot" markers, so you can drop your own in.
- Build Harborlight Loft now builds the interiors too. Needs RBI UnX Room 1.0.2 and RBI World Kit 1.0.4.

## 1.0.11 (2026-12-15)

- Town Blocks: roof variety from the original world's polish pass. About half the blocks get a setback storey (some two), with lit windows; many get a stair or lift house; some get a water tank on four legs with a conical lid.
- Town Blocks: about one window in twenty switches on and off over a slow 40 s loop (one mesh and an Animator on its own material; no Udon).
- Railway Bridge: a granite abutment where the steel deck meets the viaduct, so the girder rests on a bearing shelf instead of running into the side of the first pier. It has a wider footing at the waterline and two end pylons beside the track.

## 1.0.10 (2026-12-15)

- Fixed: the pier deck, coping, piles, the quay steps and the bridge were inside out (the shared UnX City builder wound their faces backwards), so the sea showed through the deck. Needs UnX City 1.1.2. Rebuild Harbour Pier, Quay Steps and Railway Bridge, or Build Harborlight Loft.

## 1.0.9 (2026-12-15)

- Dusk Light and Fog switches off any other directional light in the scene (Unity's default one, say), so only the low dusk sun lights the harbour: the default light put a bright midday glint on the sea. It can be undone, and the Console says which light it switched off.
- The sea is a little less glossy, so the sun's reflection is softer.

## 1.0.8 (2026-12-15)

- The pier deck no longer looks like water: it was plain dark slate, almost the sea's colour, so the walkways read as flooded (Unity's scene grid at y 0, just above the deck, made it worse). It is now pale slate flags with light stone coping, and its 40 cm sides are a dark wet-stone face down to the sea, so the deck stands clear of the water.

## 1.0.7 (2026-12-15)

- Fixed: Relay Station and Power Line stopped with an error at the hut's sign, and Build Harborlight Loft stopped with it, so the woods, the parked cars, the railway bridge and Harborlight Central were never built.
- The sea is lower (y -0.45, was -0.14), so the pier deck, the jetties and the bottom steps stand clear of it; the foam, the shore, the quay wall's weed band and the pier house's boat follow it.
- Harbour Water adds the far water: a ring of sea from the harbour's edge out to 1.5 km, so the world's edge never shows (the original world's FarWater_Ring).
- New: Far Headland and Train Tunnel. As in the original world, the railway bridge lands on a big rocky headland (about 190 m wide, near 40 m high, with a ledged sea cliff) and the train runs into a granite tunnel portal with a real arched opening.
- Build Harborlight Loft now builds every part on its own: if one fails, the rest are still built, and the failed parts are listed at the end. It also shows its progress.

## 1.0.6 (2026-12-15)

- Founders' Green gets the original world's last park polish: the HARBORLIGHT ESPRESSO café at the back of the park (brick, a slate roof and chimney, a glowing shopfront and door under a striped awning, the sign with a glowing cup, a terrace with tables, chairs, a chalkboard and planters, a door lamp and a terrace light), a café path, dark edging along every path and round the paved plaza, a stone rim round the pond, fourteen more trees, four more benches, three more lamps, warm flower beds, a greener lawn and a taller hedge.
- The road's centre dashes are yellow, as in the original.

## 1.0.5 (2026-12-15)

- New: Harborlight Central (Station). The elevated railway station on the viaduct's town end, as in the original world: two 38 m platforms with edge coping, parapets and corbels; a slate trainshed on twelve steel columns with a glazed ridge and pendant lamps; and the brick station building on a stone hall, with warm windows, a glowing street entrance, the HARBORLIGHT CENTRAL sign and a clock. The bridge's portal stands as the archway at the end of the platforms.
- New: Distant Mountains. As in the original world: two layered low-poly ranges round the land sides behind the hills, the farther one taller and paler in the haze, with sky gaps lined up with the hills' and the sunset side over the bridge left open.

## 1.0.4 (2026-12-15)

- Quay and Promenade rebuilt to the original world's waterfront: a coursed granite quay wall the full width of the harbour (it stopped at x ±58 before) with separate copestones, a weed band at the waterline, mooring rings, bollards and steel ladders; flagstone pavements on both sides, granite kerbs and an asphalt road with its centre dashes; the railing with ball-topped posts; the original's 48 streetlights on both sides of the road (a slim post with an arm and a lantern); the original's 18 promenade trees in granite planters and four benches facing the harbour; and the town's streets: asphalt between the blocks and a pavement round each. Every texture is generated.

## 1.0.3 (2026-12-15)

- New: Founders' Green. The park behind the town-side pavement, as in the original world: a lawn with three gentle rises, three gravel paths meeting at a plaza round an octagonal bandstand with a slate roof and a lit lantern, a clipped hedge with a gate between stone piers, an oval pond with edge rocks, seven park lamps (baked lights), six benches, flower beds, a litter bin, ten trees screening the town's back walls, the FOUNDERS' GREEN sign and a light-probe grid.
- New: Relay Station and Power Line. On the map-left headland, as in the original world: a 30 m red-and-cream lattice mast with a dish and two whips, a concrete hut with an amber window and the RBI RELAY 01 sign, and a red beacon that pulses every 3 s (an Animator; no Udon); nine wooden poles with sagging cables down the headland, across the road and the park's edge to the town. Both find their ground on the built coast and hills.
- New: RBIndustries HQ Tower. The tallest building in the town, at (29, 75.5) facing the loft, as in the original world: a stone base, a stepped upper block and a crown, about two-thirds of its windows lit, a bright lobby band, the RBINDUSTRIES sign on a steel frame, a lit roundel and a mast with a warm beacon. The sign is glowing text; the original's banner artwork is not included.
- New: Woods. As in the original world: treelines of flat silhouette trees along the crests seen from the rooftop and the lobby, and clumps of low-poly trees on the headlands' near slopes, weighted to hollows and kept off the shore, the road, the lighthouse, the relay station and the DJ island. One material, three meshes, about 6,000 triangles; they stand on the built coast and hills.
- New: Parked Cars. Six low-poly cars (a saloon, a hatchback, a van and a taxi) along both kerbs of the waterfront road, as in the original world, with glowing head and tail lights and the taxi's amber roof sign.

## 1.0.2 (2026-12-15)

- New: Loft Pavilions. The lobby, the Media Lounge and the Bedroom at the original world's sizes, each with its big front window, clad as the original: a slate plinth, walnut board siding, slate corner posts and window reveals, a slate parapet with a cap, walnut eaves with a warm strip light, and a roof membrane. The floors are walkable; rooms and furniture come later.
- New: Pavilion Roofs. Tar and gravel with galvanised flashing; an HVAC unit and two vents on each; the lit HARBORLIGHT LOFT sign and a hatch on the lobby; a satellite dish with its cable tray and a TV aerial on the Media Lounge; a skylight, plant pots and string lights on the Bedroom.
- Quay Steps now as in the original world: a stone flight along the quay wall beside each suite's deck, joined to the deck by a slate jetty, with an iron handrail, a lamp at the top, a lantern and a life ring at the bottom, and the railing gap at the top.
- The pier now fits the pavilions as in the original (1.6 m round each, walkways between them).
- New: Spawn Pier House. The arrival foyer at (15.6, -15.6), turned to face the lobby, as in the original world: red brick to 1.45 m, a walnut band and stained timber above, a 28° slate gable roof with fascia, gutters, downpipes, a chimney and a harbour flag, the arched back window, a panelled door with a glowing transom, three lit fake windows and the ARRIVALS sign, a timber platform on ten piles, a boardwalk with rope rails to the lobby's deck, a moored rowboat, crates, a rope coil, a life ring and two door lanterns. The room inside is walkable; it is furnished later.
- New: DJ Tower and Rooftop. The tower on the DJ island (18.8 x 16 x 14.8 m, as in the original) with warm windows on every side, and on its roof the covered pavilion: cedar slat ceiling, charcoal steel frame, warm cove strips, glass windbreaks and a battened back wall, two steps above an open terrace with glass balustrades and a warm handrail glow. Floors, walls and balustrades have colliders; the booth, cinema wall, bar and lounges come with the interiors.

## 1.0.1 (2026-12-15)

- New: Town Blocks. The town behind the promenade, laid out as in the original world (66 blocks), with parapets, roof plant and windows on every side, about a third of them lit.
- New: Dusk Light and Fog. The original world's mauve fog and ambient light, a low warm sun over the open sea, and a dusk sky if the scene has none. Build Harborlight Loft does this first, so the generated textures match the fog.
- Generated textures are rewritten whenever their content changes.

## 1.0.0 (2026-12-15)

- First release: the harbour of Harborlight Loft, built by tools ported from the editor scripts that made the original world, in its own layout (north is -z, out to sea; the water is at y -0.14). Every mesh and texture is generated.
- Build Harborlight Loft: every part below under one "Harborlight Loft" object. Each part can be rebuilt on its own.
- Harbour Water: one sea plane for the harbour and the open sea.
- Harbour Pier: dark slate deck under the lobby, the Media Lounge, the Bedroom and the spawn foyer, with walkways, coping, timber piles and amber bollards. Walkable.
- Quay and Promenade: the quay wall, the promenade with its railing, lamps and trees, kerbs, the road and the town-side pavement, running into the road tunnels. Walkable.
- Quay Steps: two stone stairs from the pier walkways up to the promenade.
- Coastline: the ledged left headland rising to a grass and heather plateau, the right headland, the northern shore and its channel, waterline boulders and talus, skerries, sea stacks and foam.
- Lighthouse Island: the island, the banded lighthouse with beams turning on the server clock, and the keeper's cottage.
- DJ Island and Causeway: the island and its plinth, a landing stage, a flagstone path and a timber causeway with rope rails and lanterns.
- Hills and Road Tunnels: rolling ranges round the town and a granite-headed road tunnel into each wing.
- Railway Bridge and Train: three Forth-style cantilever towers, a stone viaduct over the quay, a portal behind the town, and a green three-car train on the server clock.
- A triplanar rock shader, so cliffs and boulders never show stretched textures.
