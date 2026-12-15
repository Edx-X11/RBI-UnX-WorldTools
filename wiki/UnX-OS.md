# RBI UnX OS

A computer that runs inside VRChat. Use **EDX Assets > RBI Hub > UnX OS** (or the **EDX Assets > UnX OS** menu). It comes with E_DX Udon Core, RBI Atmos and RBI UnX Room, which VCC adds for you.

## Create UnX Computer

This builds a see-through Rose Y2K monitor running UnX OS:
- **Power** starts it with the E_DX Rose start-up screen: a rose opening and a progress bar.
- **The desktop** has an icon for every app and a taskbar with the clock and the power button.
- **Apps open in a window.** **Pop out** floats the window beside the monitor, bigger and easier to read in VR. **Close** puts it away.
- **The screensaver** starts after 90 seconds untouched (set *Idle Seconds*, or 0 for never). Touch the screen to wake it.

Everyone in the instance sees the same screen: on or off, which app is open, popped out or not, and the screensaver, late joiners too. Anyone can use it.

## Screensavers

Eight, all original and all drawn by one shader (`RBI/UnX/OS Screen`) with no textures. They change every 2 minutes. Each round plays them all once in a shuffled order, never the same one twice in a row.

| | |
|---|---|
| **Window Rain** | Drops gather and run down rose glass, with the city's lights blurred behind |
| **Neon Tunnel** | Rings of Neon and Haze rush past as you fall down a tube |
| **Wax Drift** | Lava-lamp blobs meet, merge and part |
| **Petal Storm** | Rose petals tumble towards you out of the dark |
| **Pipe Dream** | Haze and Lamp pipes lay themselves across a grid, then start again |
| **RBI Bounce** | The RBI badge drifts and bounces, changing colour at every wall |
| **Tower Lights** | A tower block at night, its windows going on and off, rain falling past, the roof beacon blinking |
| **Night Ribbons** | Slow aurora ribbons in Haze and Rose over a starry sky |

## Apps

| App | What it does | Where its content comes from |
|---|---|---|
| **Notes** | Pages to flick through; turning a page turns it for everyone | Titles and pages on *App: Notes* in the Inspector |
| **Photos** | A photo frame with a slideshow, the same photo for everyone | Pictures on *App: Photos* (your own, or ones you have the rights to), with captions |
| **Music** | Play, pause, skip and volume for the UnX Room boombox, with the song that's on | The boombox in the scene |
| **Weather** | The weather, how wet and windy it is, and the time, coloured to match | RBI Atmos weather and daylight in the scene |
| **Clock** | The time and date | RBI Daylight's sky time, or the player's own clock |
| **Sticky Notes** | Players stick notes up on a board | See below |
| **Noughts & Crosses** | Two players, synced. The first to play is X, the next is O. Play both sides on your own if you like; if someone leaves, anyone can take their seat | |
| **Daily Guess** | Today's number from 1 to 100, higher or lower until you get it. Everyone gets the same number all day | E_DX Udon Core's daily seed. Change *Topic* for your world's own number |

## Apps as panels in the world

Every app can also stand in the world on its own. **App Panel...** opens a small window: pick the app and a frame (**Y2K plastic**, **holo glass**, **CRT bezel** or **bare**), then press **Create Panel**. For example:

- Notes as a noticeboard by the door
- Photos as a frame on the shelf
- Music as a remote beside the bed
- Weather as a bedside display
- Clock on the wall
- Sticky Notes as a pinboard or on the fridge
- Noughts & Crosses on the coffee table

With **Share with the computer** on, the panel is another view of the same app as the computer's. Change the song on the remote, and the computer's Music window shows it. Stick a note on the fridge, and it's on the computer's board too. Turn it off for a separate copy. You can have as many panels as you like.

## Sticky Notes

- **Writing:** players pick a paper colour (Rose, Haze, Lamp or Neon), type a note and press **Stick it up**. Each player can have 3 notes up (set *Notes Per Player*, up to 6). A fourth takes down their oldest. **Take mine down** removes their newest.
- **Saving:** notes are saved in each player's own VRChat PlayerData for this world. A note shows while its writer is in the instance, and goes back up whenever they visit again, in any instance. Give two worlds the same *Save Key* and players' notes show in both.
- **Text:** notes are plain text, 140 characters at most. Formatting and line breaks are removed, and players' names show exactly as they are.
- **Moderation:** the instance owner (or the master, in group and public instances) can press a note's **x** to hide it for the instance, and **Show all** to bring them back. That never touches the writer's own saved note.
- **Across instances:** a shared board that collects notes from every instance at once needs a server outside VRChat. It's planned as a separate add-on, with notes approved in Discord before they appear.

## Scripts and shaders

| Script | What it does |
|---|---|
| `RBIUnXComputer` | Power, start-up, desktop, windows, pop-out, screensaver (manual sync) |
| `RBIOSNotes`, `RBIOSPhotos`, `RBIOSMusic`, `RBIOSWeather`, `RBIOSClock` | The apps. Each drives any number of views |
| `RBIOSStickyNotes` | PlayerData notes and the instance's hidden list |
| `RBIOSNoughts`, `RBIOSDailyGuess` | The games |

`RBI/UnX/OS Screen` draws the start-up screen, the wallpaper and the screensavers. The rules (screen state, the screensaver order, clock and date text, the slideshow, note packing and cleaning, noughts and crosses, and the daily number) are in `OSRules` and tested in CI on every push.
