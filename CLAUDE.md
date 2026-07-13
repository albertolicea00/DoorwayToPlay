# CLAUDE.md — DoorwayToPlay

Unity 6000.4.7f1 game. Steam library rendered as 3D corridor; 1 door = 1 owned game; interact → Steam launches it.

## Source of truth

`SPEC.md` = project spec (caveman-encoded, see FORMAT rules in spec skill). Sections: §G goal, §C constraints, §I interfaces, §V invariants, §T tasks, §B bugs.

- ⊥ edit SPEC.md by hand — mutate only via `spec` skill (new/amend/backprop).
- Implement via `build` skill against §T rows.
- Drift check via `check` skill.
- ∀ bug/test failure → backprop protocol: §B row always, §V invariant usually, test citing invariant.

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

## Hard rules (from §V)

- V1: Steam Web API key ⊥ anywhere in repo — runtime UI + PlayerPrefs only. `SteamConfig.asset` = tunables only, no secrets.
- V3: doors launch only owned appids (`GameLibrary.Owns`).
- V4/V5/V6: exact user-facing error strings live in `Core/Messages.cs` — don't fork them.
- V7: no full-library instantiation in one frame; progressive spawn + culling in `CorridorManager`.
- V11: bootstrap ⊥ rely on async editor APIs completing in-pass (`ImportPackage`, `delayCall`).

## Gotchas (from §B)

- B1: `AssetDatabase.ImportPackage` async in batchmode → prerequisites via CLI `-importPackage` phase.
- B2: `JsonUtility` default-constructs nested objects — absent JSON keys ≠ null objects; parser guards on `"response"` key presence.
- `SteamApps.RunAppID` ∉ Steamworks.NET — launching = `Application.OpenURL("steam://rungameid/<appid>")`.
