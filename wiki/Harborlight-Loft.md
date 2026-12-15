# RBI Harborlight Loft

Rebuild Harborlight Loft, E_DX's cozy harbour world, from scratch, in the original world's own layout. Use **EDX Assets > RBI Hub > Harborlight Loft** (or the **EDX Assets > Harborlight Loft** menu). It needs **RBI UnX City** 1.1.0 or newer (VCC adds it for you) for the train and its mesh tools, and uses [RBI Weathered](https://github.com/Edx-X11/RBI-Seedgen/wiki/Weathered) for aged quay stone when that's installed.

The builders are ported from the editor scripts that made the original world, so the shapes, positions and generated textures match it. Nothing is copied from any other asset: every mesh and texture is made by the builders.

## Build it all, or part by part

**Build Harborlight Loft** builds every part below under one *Harborlight Loft* object, round the origin of the open scene. It takes a minute. The parts are modular: each has its own button, building a part again replaces only that part, and each is its own object you can move or delete (the train and the lighthouse beams keep working wherever they go).

| Part | What it builds |
|---|---|
| **Harbour Water** | One sea plane for the harbour and the open sea (x ±220, z −260 to 12) at y −0.14. Swap *Mat_Harbour_Sea* for your favourite water shader if you have one. |
| **Harbour Pier** | The dark slate deck under the lobby (at the origin), the Media Lounge (x −35), the Bedroom (x +35) and the spawn foyer, with walkways, lighter coping, timber piles and amber bollards. Walkable. |
| **Quay and Promenade** | The quay wall and copestones (the harbour edge at z 11.38), the promenade pavement with the railing, lamps every 11 m and trees, kerbs, a two-lane road with yellow centre dashes and the town-side pavement, running to the road tunnels and into them. Walkable. |
| **Quay Steps** | Two stone stairs from the pier walkways up to the promenade, with handrails. Walkable. |
| **Coastline** | The big left headland: a low rocky foreshore, then a ledged cliff with buttresses and gullies rising to a 30–38 m grass and heather plateau. The lower right headland. The northern rocky shore either side of a channel to the open sea. Waterline boulders and talus, skerries, sea stacks and foam. Clear water is kept round the walkway, the islands, the causeway, the channel and the bridge. |
| **Lighthouse Island** | A rocky island with a flat top, a Scottish-style lighthouse (white with two red bands, a black gallery and lantern with a warm lamp), the keeper's cottage, and two soft beams turning once every 10 s on the server clock, so everyone sees the same sweep. |
| **DJ Island and Causeway** | The island for the rooftop DJ suite with its rocky plinth, a stone landing stage with a rope rail, a flagstone path to the suite's front door, and a timber causeway on pile bents with rope rails and four small lanterns from the lobby deck. The landing stage and the causeway are walkable. |
| **Hills and Road Tunnels** | Three rolling ranges behind the town with wings coming forward past x ±125 to meet the headlands, and a road tunnel into each wing at x ±130: a granite headwall with an arched portal, a short tube fading to black with dim lamps, and a hill cap. |
| **Railway Bridge and Train** | Three red double-diamond cantilever towers over the open water with suspended truss spans, granite caissons and approach piers; a stone viaduct over the right headland, the quay and the road; a granite portal behind the town; and a green three-car train crossing from the portal to the far end and back every 160 s on the server clock. |
| **Town Blocks** | The town's 66 blocks behind the promenade, laid out as in the original world, with parapets, roof plant and windows on every side, about a third of them lit. |
| **Dusk Light and Fog** | The original world's mauve fog (exponential squared, density 0.011) and ambient light, a low warm sun over the open sea, and a dusk sky if the scene has none. These are scene settings. |

North is −z (out to sea) and the town side is +z. The coast, hills and bridge are distant scenery: not walkable, no shadows, cheap to draw. After building, bake the lighting. If you use RBI Atmos, its sky and weather take over from the dusk sky.

## Coming next

This version builds the harbour everything else sits on. Later versions add the loft building (lobby, suites, foyer, rooftop DJ suite), its rooms and furniture, the pier house, the park and woods, and the rest of the town.
