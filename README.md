# Neon Surge — Night Circuit

A compact Unity time trial built from procedural meshes and built-in primitives. The player races a neon GT around one oval circuit, crosses four ordered gates per lap, records split times, and completes a three-lap run. The local best is saved with `PlayerPrefs`.

## Open the project

This project is pinned to **[Unity 6.0.30f1](https://unity.com/releases/editor/whats-new/6000.0.30f1)**. Open this folder in that editor version through Unity Hub, then open `Assets/Scenes/NeonSurge.unity` and press Play.

The scene contains one bootstrap object. It builds the track, start line, checkpoints, car, lights, camera, and HUD at runtime. It uses no downloaded art or external packages beyond Unity Test Framework.

## Controls

Keyboard:

- **W** or **Up Arrow** — accelerate
- **S** or **Down Arrow** — brake and reverse
- **A/D** or **Left/Right Arrow** — steer
- **Escape** — pause or resume (the Android back button sends the same key)
- **R** — reset the trial and return to the start screen

Touch (phones, tablets, and any screen after its first touch):

- **< / >** pads, bottom left — steer
- **BRAKE** and **GAS** pads, bottom right — brake/reverse and accelerate
- **II** button above the GAS pad — pause; the pause screen has the resume and restart buttons

Pads are multi-touch, so one thumb can steer while the other holds GAS. They are placed inside `Screen.safeArea`, so notches and rounded corners do not cover them, and they scale with the shorter side of the screen. On mobile the game locks to landscape (both directions). In the editor, holding the left mouse button over a pad drives the car after the Game view has seen a touch, or in the Device Simulator. Keyboard and touch input can be used together.

Releasing the throttle brakes the car to a stop, and releasing steering stops the turn on the next frame.

Begin the trial, drive through the magenta start line, and follow the four gates in order. The clock starts on the first start-line crossing and stops after the third lap. Steer left through the course and ease off in the long bends.

## Tests and build

The EditMode suite in `Assets/Scripts/Tests/EditMode` covers the touch pad layout (safe area, no overlaps, multi-touch, opposing pads cancelling, screen-to-GUI conversion), trial start, checkpoint ordering, laps with a skipped gate, repeated contacts with the same gate, lap timing, finish state, and reset behavior, including a restart through the race manager that parks the car on the grid until the next start. It also builds the circuit to check the layout: the four gates run counter-clockwise, the last segment closes on the start/finish gate, the car starts behind that gate, and the road ring has no seam gap. Another test checks that the saved scene holds exactly one bootstrap and no prebuilt car, race manager, camera, or audio listener, so each time the scene loads there is exactly one of each. In Unity, open **Window → General → Test Runner**, choose **EditMode**, and run the suite.

The standalone scene is registered in `ProjectSettings/EditorBuildSettings.asset`. Select a target in Build Profiles / Build Settings and build when a Unity 6 editor is available.

CI has two workflows. `.github/workflows/unity-structure.yml` needs only Python 3 and validates `.meta` GUIDs, the package manifest, and scene registration; it does not compile scripts or run tests. `.github/workflows/unity-editmode.yml` runs the whole EditMode suite in the GameCI Unity 6000.0.30f1 image, writes a pass/fail summary to the run page, and uploads the NUnit XML as the `editmode-test-results` artifact. It needs a Unity licence stored as repository secrets: `UNITY_EMAIL`, `UNITY_PASSWORD`, and either `UNITY_LICENSE` (the contents of a personal `.ulf` file, see the [GameCI activation guide](https://game.ci/docs/github/activation)) or `UNITY_SERIAL` (Pro/Plus). Without those secrets the workflow prints a "Unity licence missing" warning and skips the test job instead of reporting a pass. Pull requests from forks never receive secrets, so the test job is skipped there too.

**Validation status:** project files and EditMode tests are included, but Unity has not been run on this branch. The touch layout logic and its tests were compiled with Mono against minimal `UnityEngine`/NUnit stand-ins and all seven tests passed; the editor import, the full EditMode run, a device test, and platform builds still need a Unity 6.0.30f1 environment.

## Scope

The car uses an intentionally simple arcade controller. There are no AI opponents, online records, imported art, or vehicle damage. Mobile support covers on-screen touch controls, a landscape lock, and safe-area layout; a native Android or iOS build has not been produced yet. The game is a small offline time-trial demo.
