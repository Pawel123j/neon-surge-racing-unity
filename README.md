# Neon Surge — Night Circuit

A compact Unity time trial built from procedural meshes and built-in primitives. The player races a neon GT around one oval circuit, crosses four ordered gates per lap, records split times, and completes a three-lap run. The local best is saved with `PlayerPrefs`.

## Open the project

This project is pinned to **[Unity 6.0.30f1](https://unity.com/releases/editor/whats-new/6000.0.30f1)**. Open this folder in that editor version through Unity Hub, then open `Assets/Scenes/NeonSurge.unity` and press Play.

The scene contains one bootstrap object. It builds the track, start line, checkpoints, car, lights, camera, and HUD at runtime. It uses no downloaded art or external packages beyond Unity Test Framework.

## Controls

- **W** or **Up Arrow** — accelerate
- **S** or **Down Arrow** — brake and reverse
- **A/D** or **Left/Right Arrow** — steer
- **Escape** — pause or resume
- **R** — reset the trial and return to the start screen

Controls are keyboard-only. There is no touch or on-screen driving input. Releasing the throttle brakes the car to a stop, and releasing a steering key stops the turn on the next frame.

Begin the trial, drive through the magenta start line, and follow the four gates in order. The clock starts on the first start-line crossing and stops after the third lap. Steer left through the course and ease off in the long bends.

## Tests and build

The EditMode suite in `Assets/Scripts/Tests/EditMode` covers trial start, checkpoint ordering, laps with a skipped gate, repeated contacts with the same gate, lap timing, finish state, and reset behavior, including a restart through the race manager that parks the car on the grid until the next start. It also builds the circuit to check the layout: the four gates run counter-clockwise, the last segment closes on the start/finish gate, the car starts behind that gate, and the road ring has no seam gap. Another test checks that the saved scene holds exactly one bootstrap and no prebuilt car, race manager, camera, or audio listener, so each time the scene loads there is exactly one of each. In Unity, open **Window → General → Test Runner**, choose **EditMode**, and run the suite.

The standalone scene is registered in `ProjectSettings/EditorBuildSettings.asset`. Select a target in Build Profiles / Build Settings and build when a Unity 6 editor is available.

Without the editor, the only check is the static job in `.github/workflows/unity-structure.yml`. It needs only Python 3 and validates `.meta` GUIDs, the package manifest, and scene registration. It does not compile scripts or run tests.

**Validation status:** project files and EditMode tests are included, but this session did not run Unity. The user deferred the final editor import, EditMode run, and platform build to a Unity-enabled environment.

## Scope

The car uses an intentionally simple arcade controller. There are no AI opponents, online records, imported art, vehicle damage, or platform-specific systems. The game is a small offline time-trial demo.
