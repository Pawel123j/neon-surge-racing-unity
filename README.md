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

## Platforms

| Platform | What exists in the repo | Confirmed by |
|---|---|---|
| Windows (x64) | Standalone build target, keyboard controls | `Unity player builds` workflow (needs Unity licence secrets) |
| Linux (x64) | Standalone build target, keyboard controls | `Unity player builds` workflow (needs Unity licence secrets) |
| Android | Touch pads, landscape lock, safe-area layout, debug-signed APK target | `Unity player builds` workflow (APK build only) and the touch-pad tests; no phone test yet |
| iOS | Player settings and the same touch code, no Xcode project | Nothing: an iOS build needs macOS and Xcode and is not part of CI |
| macOS / WebGL | Not configured | — |

A platform counts as working only after its build job has passed. Until the Unity licence secrets are added, those jobs are skipped with a warning and no platform is confirmed by a build.

## Tests and build

Three layers check the project:

1. **Game logic tests without Unity** (`.github/workflows/logic-tests.yml`, runs on every push and PR). `Tools/LogicTests` compiles `RaceProgress.cs`, `TouchDriveLayout.cs` and their EditMode tests straight from `Assets/` and runs them with .NET 8 and NUnit. Only `Rect`, `Vector2` and `Mathf` are replaced by small stand-ins that follow Unity's documented behaviour. This covers the lap and checkpoint rules and the touch pads: safe-area placement, no overlaps, multi-touch, opposing pads cancelling, screen-to-GUI conversion, and keyboard plus touch combined. Run it locally with:

   ```bash
   dotnet test Tools/LogicTests/NeonSurge.LogicTests.csproj
   ```

   The folder sits outside `Assets/`, so Unity does not import it.

2. **The full EditMode suite in Unity** (`Assets/Scripts/Tests/EditMode`). Besides the tests above it covers trial start, repeated contacts with the same gate, a restart through the race manager that parks the car on the grid, the circuit layout (four gates counter-clockwise, the last segment closing on the start/finish gate, the car behind it, no seam gap in the road ring), and a check that the saved scene holds exactly one bootstrap and no prebuilt car, race manager, camera, or audio listener. In Unity, open **Window → General → Test Runner**, choose **EditMode**, and run the suite. CI runs it in `.github/workflows/unity-editmode.yml` (GameCI, Unity 6000.0.30f1) and uploads the NUnit XML as the `editmode-test-results` artifact. It needs the same Unity licence secrets as the player builds below; without them the test job is skipped with a warning, not reported as passed.

3. **Player builds** (`.github/workflows/unity-build.yml`). GameCI builds Windows x64, Linux x64 and an Android APK with Unity 6000.0.30f1, checks that the player files exist, and uploads each player as an artifact. It needs these repository secrets: `UNITY_EMAIL`, `UNITY_PASSWORD`, and either `UNITY_LICENSE` (contents of a personal `.ulf` file, see https://game.ci/docs/github/activation) or `UNITY_SERIAL`. Without them the `licence` job prints "Unity licence missing" and the builds are skipped, not reported as passed. Fork PRs never receive secrets.

The static job in `.github/workflows/unity-structure.yml` needs only Python 3. It validates `.meta` GUIDs, the package manifest and scene registration, and rejects committed signing files and licences.

To build by hand, open the project in Unity 6000.0.30f1, select a target in **Build Profiles**, and build. `Assets/Scenes/NeonSurge.unity` is the only scene in `ProjectSettings/EditorBuildSettings.asset`. For Android, install the Android module in Unity Hub, build an APK, and install it with `adb install NeonSurge.apk`.

**Validation status:** the race rules and touch-pad logic pass their tests in CI with .NET (15 tests). The Unity editor import, the full EditMode run in Unity, the player builds and a test on a real phone have **not** been run yet: the repository has no Unity licence secrets, and this work was done without a Unity editor. Nothing in this README claims they passed.

### Manual check on a phone

Once the Android build job has produced `NeonSurge-Android`, install the APK and check:

- the game opens in landscape and stays there when the phone is rotated;
- all five pads are visible and not hidden by a notch or rounded corners;
- one thumb on **<** or **>** and the other on **GAS** steer and accelerate at the same time;
- **BRAKE** slows the car and then reverses it;
- **II** pauses, and the pause screen's resume and restart buttons work;
- the Android back button pauses and resumes;
- a full three-lap run finishes and the best time is still shown after restarting the app.

## Scope

The car uses an intentionally simple arcade controller. There are no AI opponents, online records, imported art, or vehicle damage. Mobile support covers on-screen touch controls, a landscape lock, and safe-area layout; an Android APK can be built in CI once the licence secrets exist, and an iOS build is not set up. The game is a small offline time-trial demo.
