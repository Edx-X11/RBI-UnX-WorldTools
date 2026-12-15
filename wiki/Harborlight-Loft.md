# RBI Harborlight Loft

Rebuild Harborlight Loft, E_DX's cozy harbour world, from scratch, in the original world's own layout. Use **EDX Assets > RBI Hub > Harborlight Loft** (or the **EDX Assets > Harborlight Loft** menu). It needs **RBI UnX City** 1.1.0 or newer (VCC adds it for you) for the train and its mesh tools, and uses [RBI Weathered](https://github.com/Edx-X11/RBI-Seedgen/wiki/Weathered) for aged quay stone when that's installed.

The builders are ported from the editor scripts that made the original world, so the shapes, positions and generated textures match it. Nothing is copied from any other asset: every mesh and texture is made by the builders.

## Build it all, or part by part

**Build Harborlight Loft** builds every part below under one *Harborlight Loft* object, round the origin of the open scene. It takes a minute. The parts are modular: each has its own button, building a part again replaces only that part, and each is its own object you can move or delete (the train and the lighthouse beams keep working wherever they go).

| Part | What it builds |
|---|---|
| **Harbour Water** | One sea plane for the harbour and the open sea (x ±220, z −260 to 12) at y −0.14. Swap *Mat_Harbour_Sea* for your favourite water shader if you have one. |
| **Harbour Pier** | The dark slate deck under the lobby (at the origin), the Media Lounge (x −35) and the Bedroom (x +35), 1.6 m round each, with walkways between them, lighter coping, timber piles and amber bollards. Walkable. |
| **Quay and Promenade** | The granite quay wall the full width of the harbour with copestones, a weed band, mooring rings, bollards and ladders; flagstone pavements, granite kerbs and the road; the railing; streetlights on both sides of the road (baked lights along the town's front); the promenade trees and benches; and the town's streets. Walkable. |
| **Quay Steps** | A stone flight along the quay wall beside each suite's deck, joined to the deck by a slate jetty, with an iron handrail, a lamp at the top, a lantern and a life ring at the bottom, and a gap in the railing at the top. Walkable. |
| **Loft Pavilions** | The lobby, the Media Lounge and the Bedroom at the original world's sizes, each with its big front window. Outside: a slate plinth, walnut board siding, slate corner posts and window reveals, a slate parapet with a cap, walnut eaves with a warm strip light. The floors are walkable; rooms and furniture come later. |
| **Pavilion Roofs** | Tar and gravel with galvanised flashing; an HVAC unit and vents on each; the lit HARBORLIGHT LOFT sign and a hatch on the lobby; a satellite dish and a TV aerial on the Media Lounge; a skylight, plant pots and string lights on the Bedroom. The sign uses TextMeshPro's default font: swap it for your own. |
| **Spawn Pier House** | The arrival foyer at (15.6, -15.6), turned to face the lobby: a brick and timber harbour house with a slate gable roof, chimney, flag, arched back window, door, lit fake windows and the ARRIVALS sign, on a timber platform with a boardwalk to the lobby's deck, a moored rowboat, crates, a rope coil and a life ring. The room inside is walkable and still empty. The sign uses TextMeshPro's default font. |
| **Woods** | Treelines along the hill crests seen from the rooftop and the lobby, and clumps of low-poly trees on the headlands. They stand on the built coast and hills, so rebuild them after you change those. |
| **Parked Cars** | Six low-poly cars along both kerbs of the waterfront road, with glowing head and tail lights. |
| **Harborlight Central (Station)** | The elevated station at the viaduct's town end: two platforms under a slate trainshed with lamps, and the brick station building with its sign and clock. Build the Railway Bridge too: its portal is the archway at the end of the platforms. |
| **Distant Mountains** | Two layered ranges round the land sides behind the hills, the farther one paler in the haze; the sunset side over the bridge stays open. |
| **Far Headland and Train Tunnel** | The big rocky headland at the railway bridge's far end, with a ledged sea cliff, and the granite tunnel portal the train runs into. |
| **DJ Tower and Rooftop** | The tower on the DJ island with warm windows, and on its roof (y 14) a covered timber-and-steel pavilion with a slat ceiling, warm coves and glass windbreaks, two steps above an open terrace with glass balustrades. Floors, walls and balustrades are solid. There is no way up yet: add a door teleport when you furnish it. |
| **Founders' Green (Park)** | The park behind the town-side pavement: a lawn with gentle rises, gravel paths with dark edging to a paved plaza and the bandstand, a hedge with a gate, a pond with a stone rim, lamps, benches, flower beds, trees, the sign, and the HARBORLIGHT ESPRESSO café with its terrace at the back. Its lamps are baked lights, so bake the lighting to see their pools. The signs use TextMeshPro's default font. |
| **RBIndustries HQ Tower** | The tallest building in the town, facing the loft: stone base, stepped upper block and crown, lit windows, the RBINDUSTRIES sign and a lit roundel, a mast and a beacon. The sign is glowing TextMeshPro text: swap in your own artwork if you have it. |
| **Relay Station and Power Line** | The red-and-cream lattice mast, hut and pulsing red beacon on the map-left headland, and nine wooden poles with sagging cables down to the town. They find their ground on what is already built, so build the Coastline, Hills and Promenade first (Build Harborlight Loft does). |
| **Coastline** | The big left headland: a low rocky foreshore, then a ledged cliff with buttresses and gullies rising to a 30–38 m grass and heather plateau. The lower right headland. The northern rocky shore either side of a channel to the open sea. Waterline boulders and talus, skerries, sea stacks and foam. Clear water is kept round the walkway, the islands, the causeway, the channel and the bridge. |
| **Lighthouse Island** | A rocky island with a flat top, a Scottish-style lighthouse (white with two red bands, a black gallery and lantern with a warm lamp), the keeper's cottage, and two soft beams turning once every 10 s on the server clock, so everyone sees the same sweep. |
| **DJ Island and Causeway** | The island for the rooftop DJ suite with its rocky plinth, a stone landing stage with a rope rail, a flagstone path to the suite's front door, and a timber causeway on pile bents with rope rails and four small lanterns from the lobby deck. The landing stage and the causeway are walkable. |
| **Hills and Road Tunnels** | Three rolling ranges behind the town with wings coming forward past x ±125 to meet the headlands, and a road tunnel into each wing at x ±130: a granite headwall with an arched portal, a short tube fading to black with dim lamps, and a hill cap. |
| **Railway Bridge and Train** | Three red double-diamond cantilever towers over the open water with suspended truss spans, granite caissons and approach piers; a stone viaduct over the right headland, the quay and the road; a granite abutment where the steel deck meets the viaduct; a granite portal behind the town; and a green three-car train crossing from the portal to the far end and back every 160 s on the server clock. |
| **Town Blocks** | The town's 66 blocks behind the promenade, laid out as in the original world, with parapets, setback storeys, stair and lift houses, water tanks on legs and windows on every side. About a third are lit, and a few switch on and off over a slow loop. |
| **Interiors: Lobby** | A stone hearth with a flickering ember glow, a rose sofa and sage armchair, a sage kitchen with an oak worktop and shelves of mugs, a table for two by the window, and an aquarium between the doors. |
| **Interiors: Media Lounge** | A cinema wall with a VideoRBI Lounge player, a walnut credenza and floor speakers, a sofa, armchair and beanbags, a walnut bar with stools, and a fish tank. |
| **Interiors: Bedroom** | A double bed, nightstands and lamps, posters, fairy lights, curtains, a gaming desk with an RBI CRT monitor and lava lamp, a clock and a bookcase. |
| **Interiors: Connect the Doors** | Wires each room's two doors to the other rooms' arrival points. Click a door to step through; only you move. |
| **Dusk Light and Fog** | The original world's mauve fog (exponential squared, density 0.011) and ambient light, a low warm sun over the open sea, and a dusk sky if the scene has none. These are scene settings. |

North is −z (out to sea) and the town side is +z. The coast, hills and bridge are distant scenery: not walkable, no shadows, cheap to draw. After building, bake the lighting. If you use RBI Atmos, its sky and weather take over from the dusk sky.

## Coming next

This version builds the harbour everything else sits on. Later versions add the loft building (lobby, suites, foyer, rooftop DJ suite), its rooms and furniture, the pier house, the park and woods, and the rest of the town.
