# [Plugin Update][Windows] SP2 Free Camera — First-Person Target Lock and 0.7.8 Support

I first shared **SP2 Free Camera** here on September 6. The latest release is **v0.6.12**, built for **SimplePlanes 2 v0.7.8.103** on Windows x64. Since that first post, I have added target locking to the game's native first-person cameras and fixed a camera-cycle problem that could unexpectedly bring back freecam.

The plugin still provides local free-camera movement, target tracking, automatic FOV and camera controls for screenshots and video. It does not change vehicle physics or send game network messages.

**Download:** [Latest release and Windows x64 ZIP](https://github.com/EEEureka/SP2FreeCamera/releases/latest) · **Public source:** [EEEureka/SP2FreeCamera](https://github.com/EEEureka/SP2FreeCamera)

## New Since the September 6 Post

### Target locking in native first-person views

You can now keep a **native first-person camera** pointed at a target without entering freecam:

- Middle-click terrain, a moving ground target, or a part on another aircraft to lock the view onto it.
- Press `-` on the main keyboard to lock the target currently selected by the game. This does not change your weapon target.
- Press `Backspace` to release the lock and recenter the native first-person view. Recenter also works when nothing is locked.

This works with the player first-person view, classic cockpit view and ordinary first-person camera parts. Native camera position, FOV and mounting roll are preserved. **Look At Cockpit** keeps priority: `Backspace` recenters its observation offset without changing its cockpit target. Weapon/targeting pods, Chase, Orbit, Fly-by and VR are outside this feature. In freecam, `Backspace` still focuses on your own vehicle or avatar.

### Camera-cycle and game-update fixes in v0.6.12

Freecam is entered with `Insert` or its menu button. It is no longer selected by the game's native `C` camera cycle, which fixes the case where pressing `C` could unexpectedly return to freecam and make it appear stuck. Switching from freecam to a native camera now releases mouse-input ownership during that same switch.

The plugin has also been rebuilt and checked against the public SimplePlanes 2 **0.7.8.103** game assemblies. Compatibility fixes cover the game's updated Unity scene-handle and Rewired keyboard APIs.

## Freecam Features You May Have Missed

The free camera supports cinematic positioning for screenshots and video. Movement speeds default to **200 m/s** and **2000 m/s**; separate position accelerations default to **80 m/s²** and **800 m/s²** for normal and fast movement. Starts, stops and turns can ease into the shot without smoothing target aim.

![Cinematic free-camera framing](https://raw.githubusercontent.com/EEEureka/SP2FreeCamera/5826edd1d8db51b0a2b8b8433f7c30c19cae4400/doc/forum/v0.6.5/assets/01-cinematic-overview.png)

Press `0` on the main keyboard to switch between **cinematic mode** and **general mode**. Cinematic mode moves the camera with `W/A/S/D/Q/E`; general mode holds the camera position and returns those keys to the game's vehicle controls. The setting persists across game restarts.

Freecam can lock onto your own vehicle, the game's selected target, terrain, aircraft parts, released weapons and supported moving ground targets. Moving targets are sampled on each rendered frame, so the view keeps tracking them while the camera's position stays fixed once your movement has stopped.

![Per-render-frame moving-target focus](https://raw.githubusercontent.com/EEEureka/SP2FreeCamera/5826edd1d8db51b0a2b8b8433f7c30c19cae4400/doc/forum/v0.6.5/assets/02-dynamic-lock.gif)

Automatic FOV (`=`) compensates for changing target distance using a virtual unit sphere at the focus point. It does not need to know the real target's size. While a target is locked, the mouse wheel adjusts the desired reference area; the menu's FOV smoothing time controls how quickly the view zooms. Left-mouse dragging clears focus and returns to free look.

The current build also clears inherited camera roll when entering freecam and keeps mouse dragging and wheel input working while the pointer crosses HUD target boxes.

## Key Controls

- Enter or exit freecam: `Insert`
- Open the full settings menu: `ScrollLock`
- Toggle cinematic/general mode: `0` on the main keyboard
- Move the camera in cinematic mode: `W/A/S/D/Q/E`
- Switch normal/fast movement speed: `Keypad5`
- Focus your own vehicle/avatar in freecam; recenter native first-person view outside freecam: `Backspace`
- Focus the game's selected target: `-` on the main keyboard
- Pick a target under the pointer: Middle mouse button
- Toggle automatic FOV in freecam: `=` on the main keyboard
- Adjust FOV or automatic-FOV reference area: Mouse wheel
- Clear freecam focus and look freely: Hold and drag the left mouse button

## Download, Install and Upgrade

Download the **Windows x64 ZIP under Assets** from the [latest release](https://github.com/EEEureka/SP2FreeCamera/releases/latest), rather than GitHub's automatic source-code archives. The package includes **BepInEx 5.4.23.5**, so a separate BepInEx download is unnecessary.

For a first installation, close the game and extract the entire ZIP into the directory containing `SimplePlanes 2.exe`. Merge folders if Windows asks, then launch a flight scene and press `Insert`.

For an upgrade, close the game first:

- If BepInEx 5 Mono is already working, replace only `BepInEx/plugins/SP2FreeCamera.dll` with the DLL from the new ZIP.
- To refresh the bundled BepInEx files too, extract the entire new ZIP into the game directory and allow matching files to be replaced. Existing configuration is preserved because the ZIP contains no personal config.
- If Free Camera is the only BepInEx plugin and you want a clean BepInEx folder, back up `BepInEx/config/local.sp2.freecamera.cfg` and any other data you want to keep, delete the old `BepInEx` folder, extract the entire new ZIP, then restore the saved config. Keep the folder if other plugins use it.

Documentation: [English README](https://github.com/EEEureka/SP2FreeCamera/blob/main/README.md) · [简体中文 README](https://github.com/EEEureka/SP2FreeCamera/blob/main/doc/README.zh-CN.md) · [Latest release notes](https://github.com/EEEureka/SP2FreeCamera/releases/latest)

The source is publicly readable, but the Free Camera code does not currently declare an open-source license. If you run into a problem, please include the game version, plugin version and reproduction steps in a [GitHub issue](https://github.com/EEEureka/SP2FreeCamera/issues).
