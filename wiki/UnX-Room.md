# RBI UnX Room

The retro bedroom props. Use **EDX Assets > RBI Hub > UnX Room** (or the **EDX Assets > UnX Room** menu).

## Screens and light

| Tool | What you get |
|---|---|
| **Create CRT TV** / **Create CRT Monitor** | A chunky set (smoke plastic) or a see-through Haze monitor. The screen is `RBI/UnX/CRT Screen`: curved glass, an RGB grille and scanlines up close that fade with distance (no shimmer), dark corners, a rolling bar, snow when there's no signal, and the room reflected in the glass. Its red button switches it for everyone: on, it warms up from a dot, and off, it collapses to one. |
| **Create Screen Glow and Projector Beam** | The video lights the room. A few times a second the picture is shrunk to 16 × 16 and read back with VRChat's async GPU readback (no stall), and its colour tints one realtime light with no shadows. The colour is shared as `_Udon_RBIScreenGlow`, which the dusty projector beam uses. |

**The picture:** the builders find VideoRBI's `VideoRBICRT` render texture and use it, so the wall projector and every CRT play the same video with no extra wiring. Without VideoRBI, set any render texture on the CRT material, or tick *Use the video player* to read `_Udon_VideoTex` (VideoRBI's *Set Global VideoTex*).

## The warm and teal lights

- **Lava lamp:** the wax is drawn inside the bottle by the shader (ray-marched blobs): it rises, stretches, merges and sinks, lit from the bulb below. Click it to switch. The wax takes a couple of minutes to warm up and cools more slowly. That's worked out from server time, so everyone, late joiners included, sees the same lamp.
- **Fish tank:** a teal glow, light rippling on the back and the gravel, bubbles, and fish swimming at different depths in parallax, all in one material on the glass.

## Clocks, music and blinds

- **Create Segment Clock:** a Rose plastic desk clock with a 7-segment display drawn by the shader. It can be a glowing LED or an LCD with faint unlit segments. It shows the time (12 or 24 hour) with a blinking colon, and every so often scrolls the weather and the date past. With RBI Daylight in the scene it shows the sky's time, so with *real time shared* everyone's clock agrees. Hour, minute and second hands can be added for an analogue clock.
- **Wrap Selected in a Clock Shell:** puts a Haze Y2K plastic shell with a warm backlight round anything, such as your EDX Live Weather display.
- **Create Boombox:** add your songs (audio you have the rights to). Play, pause, skip and back work for everyone. It runs on server time, so everyone hears the same song at the same moment, and it nudges itself back in step if it drifts. Volume is each player's own.
- **Create Blinds for Selected Window:** venetian slats sized to the window. Click the headrail to tilt them, and call `_UpDown` to pull them up. If the room uses RBI Atmos Window Light, the sun patches dim as the slats close.

## Materials for your own models

**Make Selected** gives you:
- **Y2K Plastic** in Rose, Haze, Neon, Lime, Grape, Clear or Smoke. It's deeper in colour where it's thicker, with a bright rim, a glossy shine, an optional inner glow and an optional texture of what's inside (a circuit board) seen through the shell.
- **Rainy Window (Quest):** beads that gather and evaporate, drops that hang then run, trails, and fog creeping up from the sill, following RBI Atmos rain. City light (Neon and Sodium) glows through each drop.
- **Rainy Window (Refraction, PC):** the same rain, but each drop bends and blurs the real view behind the glass. It falls back to the Quest version where grab passes aren't allowed.
- **Holo Panel UI:** a Rose-to-Haze holographic glass for world-space UI images (for example VideoRBI's controls by the bed), with drifting scanlines and a glowing edge. Text stays crisp.

## Set Up Night Room Lighting

The Rainy Tower bake guide in one click:
- the ambient light set to the colour Night `#160c12`, so unlit corners fall into deep plum
- lightmap compression off, so dark gradients don't band green and purple
- 3 bounces and a lightmap resolution of 30
- a box-projected reflection probe round the selected room
- light probes filling it (with RBI World Tools)

Then mark the room Static, set emissive props (fairy lights, tank, lava lamp) to Baked, and bake. Neon and the screen stay the only moving lights.

## Tested

Every push checks the CRT curve, the 7-segment table, every minute of the clock in 12 and 24 hour time, the scrolling text, the lava lamp's heat and wax, the boombox timing (two players a second apart stay in step), the blinds and the screen glow.
