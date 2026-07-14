# CLAUDE.md — DoorwayToPlay

Unity 6000.4.7f1 game. Steam library rendered as 3D corridor; 1 door = 1 owned game; interact → Steam launches it.

## Source of truth

`SPEC.md` contains the authoritative technical specification (system goals, architectural constraints, API/config schemas, and runtime invariants). All changes and implementations must strictly adhere to the constraints and invariants defined in `SPEC.md`.

* **Verification**: Prior to merging or staging changes, run the full validation pipeline (import resources, bootstrap, and run tests) to ensure no invariants are violated.

## Architecture

- `Assets/Scripts/Core/` → `DoorwayToPlay.Core` asmdef. Pure logic, no scene deps: parser, layout math, `GameLibrary`, config SO. Unit-testable headless. New logic ! go here when testable.
- `Assets/Scripts/` → Assembly-CSharp MonoBehaviours (`SteamManager`, `LibraryFetcher`, `CorridorManager`, `DoorController`, `PlayerController`, `InteractionController`, `MainMenuUI`, `HUDController`).
- `Assets/Editor/ProjectBootstrap.cs` → generates ALL scenes/prefabs/materials/config. Scenes + prefabs ⊥ hand-edited — change bootstrap, regenerate (idempotent, menu `Tools/DoorwayToPlay/Bootstrap Project` or headless).
- `Assets/Tests/EditMode/` → NUnit tests, reference Core asmdef only (+ TMP for V11 check).

## Commands

`UNITY=/Applications/Unity/Hub/Editor/6000.4.7f1/Unity.app/Contents/MacOS/Unity`, run from repo root:

```sh
# 1. one-time on fresh clone if Assets/TextMesh Pro missing (spec V11, B1):
$UNITY -quit -batchmode -nographics -projectPath . -importPackage "$(ls Library/PackageCache/com.unity.ugui*/Package\ Resources/TMP\ Essential\ Resources.unitypackage | head -1)"
# 2. compile + regenerate scenes/prefabs:
$UNITY -quit -batchmode -nographics -projectPath . -executeMethod DoorwayToPlay.EditorTools.ProjectBootstrap.Bootstrap
# 3. tests:
$UNITY -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```

## Hard rules (from Invariants)

- **API Key Security**: Steam Web API key must not be hardcoded or written to serialized assets (runtime UI + PlayerPrefs only).
- **Game Launch Verification**: Doors must only launch owned game AppIDs verified in the library payload.
- **Unified Messages**: Exact user-facing error strings live in `Core/Messages.cs` — do not duplicate or hardcode them elsewhere.
- **Performance**: No full-library instantiation in a single frame; use progressive spawning and distance-based culling.
- **Bootstrap Integrity**: Editor bootstrap execution must not rely on async editor APIs completing in-pass.

## Gotchas & Regression Prevention

- **Prerequisites**: TextMesh Pro essential resources must be present before executing the bootstrap script.
- **JSON Parsing**: `JsonUtility` default-constructs nested objects. Verify the presence of the `"response"` root key before deserialization to avoid passing invalid empty data as valid.
- **Launch Protocol**: Launch games using `Application.OpenURL("steam://rungameid/<appid>")` since `SteamApps.RunAppID` is not supported in this environment.
