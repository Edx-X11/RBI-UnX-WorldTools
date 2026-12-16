<p align="center"><img src="site/static/img/icon-256.png" width="96" alt=""></p>

<h1 align="center">RBI UnX WorldTools</h1>

<p align="center">Retro rooms and rainy cities for VRChat worlds, made for the Rainy Tower flat.<br>
<a href="https://unx.etworks.xyz/">unx.etworks.xyz</a> · <a href="https://github.com/Edx-X11/RBI-UnX-WorldTools/wiki">Guide</a> · <a href="vcc://vpm/addRepo?url=https%3A%2F%2Funx.etworks.xyz%2Fvpm.json">Add to VCC</a></p>

<p align="center">
<a href="https://github.com/Edx-X11/RBI-UnX-WorldTools/actions/workflows/ci.yml"><img src="https://github.com/Edx-X11/RBI-UnX-WorldTools/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
<a href="https://github.com/Edx-X11/RBI-UnX-WorldTools/releases"><img src="https://img.shields.io/github/v/release/Edx-X11/RBI-UnX-WorldTools?label=release&color=e7a3ad" alt="Latest release"></a>
<a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-3fa6a0" alt="MIT licence"></a>
</p>

## What's in it

| Package | What it is |
| --- | --- |
| **RBI UnX Room** | The retro bedroom:<br>• CRT TVs and monitors that show your VideoRBI video (curved glass, grille, scanlines, snow, the power-off dot)<br>• the video lighting the room, and a projector beam<br>• a lava lamp with real flowing wax<br>• a fish tank<br>• LED and LCD segment clocks that agree with the sky<br>• a boombox everyone hears in step<br>• venetian blinds<br>• see-through Y2K plastic<br>• rainy window glass (Quest, plus refraction on PC)<br>• holo panel UI<br>• the night-room lighting set-up in one click |
| **RBI UnX City** | The rainy city outside the window:<br>• a tower stacker for deck-access towers, tenements and low-rise shops<br>• cables that sag like real ones, with twinkling fairy lights<br>• a cut-out skyline in four hazy layers<br>• a neon river with streaky reflections and no probes (Quest-friendly)<br>• a viaduct train on the server clock, with a wire spark and rumble<br>• the roof beacon and lit water tank<br>• flickering neon signs<br>• an A/B/C view switcher everyone sees the same |
| **RBI Harborlight Loft** | Rebuild the Harborlight Loft world from scratch, in its own layout:<br>• the sea, the slate pier with amber bollards<br>• the quay, promenade, lamps, trees and road into two hill tunnels<br>• ledged cliffs, boulders, skerries, sea stacks and foam<br>• a lighthouse whose beams turn in time for everyone<br>• the DJ island and its causeway<br>• the three-tower red railway bridge, its viaduct and train<br>• one button for all of it, or each part on its own |
| **RBI Rainy Tower Flat** | Build the Rainy Tower flat world:<br>• a Y2K bedroom on floor 10 of a deck-access tower on a rainy night<br>• rainy glass, blinds, fairy lights, posters, seats, UnX Room props, the UnX OS computer and a VideoRBI screen<br>• the hill, tenements, riverside shops, the neon river, the viaduct and train, the RBI Tower and a skyline<br>• one button for all of it, or each part on its own |
| **RBI UnX OS** | A computer that runs inside VRChat:<br>• an E_DX Rose start-up screen and desktop<br>• eight original screensavers<br>• Notes, Photos, Music (the boombox), Weather and Clock (RBI Atmos)<br>• Sticky Notes that come back when players visit again<br>• Noughts & Crosses and a Daily Guess<br>• every app also as its own panel in the world, sharing what it shows with the computer<br>• windows that pop out beside the screen |

Everything is a button in the **RBI Hub** (EDX Assets > RBI Hub in Unity). It builds on E_DX Udon Core and [RBI Atmos](https://github.com/Edx-X11/RBI-Seedgen/wiki/Atmos), and works with [VideoRBI](https://github.com/Edx-X11/VideoRBI) and [EDX Live Weather](https://github.com/Edx-X11/E_DX-s-weather-script).

## Install

1. In the VRChat Creator Companion, add `https://unx.etworks.xyz/vpm.json` (Settings > Packages > Add Repository), or press **Add to VCC** above. The listing carries everything UnX needs.
2. Add **RBI UnX Room**, **RBI UnX City**, **RBI UnX OS**, **RBI Harborlight Loft** and/or **RBI Rainy Tower Flat** to your world project.
3. In Unity, open **EDX Assets > RBI Hub**.

You can also get a `.unitypackage` from the [releases](https://github.com/Edx-X11/RBI-UnX-WorldTools/releases). Needs the VRChat Worlds SDK 3.10.4 or newer.

## How it's built

```
vrchat/unity/Assets/EDX Assets/<package>/   world files: Runtime (UdonSharp), Shaders, Editor
vrchat/vpm/<package>/                        the VCC package: package.json, changelog, installer
vrchat/tests/                                the props' rules compiled with .NET and tested
site/                                        unx.etworks.xyz
wiki/                                        the GitHub wiki, published on push
```

Every push runs the Udon check (C# that UdonSharp can't compile), compiles every package against Unity 2022.3 and the VRChat SDK, builds the packages and tests the rules. When a package's version changes on `main`, its release is published, the VCC listing and site are redeployed, and the wiki is updated, with nothing to do by hand.

## Licence

MIT. Made by [Maddie/Matta (E_DX)](https://maddie.etworks.xyz/) for RB Industries, themed with [E_DX Rose](https://rose.etworks.xyz/). Not affiliated with VRChat.
