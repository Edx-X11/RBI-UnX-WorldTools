# Changelog

## 1.0.5 (2026-12-16)

- Fish Tank: water on both ends now, not only the right, so it looks filled from either side. The water faces the front (its -z side): turn that side to the room.

## 1.0.4 (2026-12-16)

- Boombox: turned speakers (a rim, a cone dishing inwards and a dust cap) instead of flat discs, and the chrome handle stands on two posts.

## 1.0.3 (2026-12-16)

- CRT TV and CRT Monitor: the tube housing behind the cabinet tapers back, as on a real set, instead of being a smaller box.
- Fish Tank: a black frame on every edge and a bed of gravel, so it reads as a glass tank from any side.

## 1.0.2 (2026-12-15)

- Fixed: the CRT and holo panel shaders didn't compile (a variable was called `line`, a word shaders keep for themselves), so they drew pink or white.

## 1.0.1 (2026-12-15)

- Fixed: Segment Clock didn't compile (`VRCShader` needs `using VRC.SDKBase;`). If Unity opens in Safe Mode on this error, add that line under `using UnityEngine;` in RBISegmentClock.cs, or update to 1.0.1.

## 1.0.0 (2026-12-15)

First release: CRT Screen, Y2K Plastic, Lava Lamp, Fish Tank, Segment Display, Rainy Window (Quest and refraction), Holo Panel and Projector Beam shaders; Screen Glow (async readback), CRT Power, Lava Lamp, Segment Clock, Boombox and Blinds scripts; builders for every prop and the night room lighting set-up.
