# Changelog

## 1.0.2 (2026-12-15)

- Fixed: the CRT and holo panel shaders didn't compile (a variable was called `line`, a word shaders keep for themselves), so they drew pink or white.

## 1.0.1 (2026-12-15)

- Fixed: Segment Clock didn't compile (`VRCShader` needs `using VRC.SDKBase;`). If Unity opens in Safe Mode on this error, add that line under `using UnityEngine;` in RBISegmentClock.cs, or update to 1.0.1.

## 1.0.0 (2026-12-15)

First release: CRT Screen, Y2K Plastic, Lava Lamp, Fish Tank, Segment Display, Rainy Window (Quest and refraction), Holo Panel and Projector Beam shaders; Screen Glow (async readback), CRT Power, Lava Lamp, Segment Clock, Boombox and Blinds scripts; builders for every prop and the night room lighting set-up.
