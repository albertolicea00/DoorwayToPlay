# Technical Specification — DoorwayToPlay

## 1. System Goal
A Unity 3D application that fetches a user's Steam game library at runtime and dynamically instantiates a 3D corridor where each door represents an owned game. Players can walk down the corridor, inspect playtime stats on a HUD, and interact with a door to launch the corresponding game via the Steam client.

---

## 2. System Constraints & Requirements
* **Unity Version**: Built-in Render Pipeline on Unity `6000.4.7f1`.
* **Runtime Target**: Windows PC (requires a running Steam client).
* **Development Environment**: macOS / Windows.
* **Input Handling**: Unity Legacy Input Manager (no package dependency on the New Input System).
* **Asset Integrity**: Scenes, prefabs, materials, and configurations must be generated programmatically via the editor bootstrap script (`Assets/Editor/ProjectBootstrap.cs`) to prevent binary YAML merge conflicts. 
* **Key Security**: The Steam Web API key must **never** be committed to the repository. It is input via UI at runtime and stored locally using Unity's `PlayerPrefs`.

---

## 3. Architecture & Project Layout

### Assembly Definitions
* **`DoorwayToPlay.Core`**: Pure, scene-independent C# logic (e.g., JSON DTO parsers, layout calculations, messages). Unit-testable without launching the Unity engine.
* **Assembly-CSharp (Default)**: Unity-dependent MonoBehaviours (`PlayerController`, `DoorController`, etc.).

### Directory Structure
```
Assets/
  Scripts/Core/      Pure C# core logic (API parser, layout formulas, messages)
  Scripts/           Unity MonoBehaviours (player, corridor, interaction, UI)
  Editor/            Bootstrap script for scene/prefab generation
  Scenes/            Generated scenes (MainMenu, Corridor)
  Prefabs/           Generated meshes and prefab objects (DoorPrefab, CorridorSegment)
  Tests/EditMode/    NUnit test suite for Core assemblies
```

---

## 4. Interface Definitions

### 4.1 Steam Web API Integration
* **Endpoint**: `GET https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/`
* **Query Parameters**:
  * `key`: Runtime-supplied user API key.
  * `steamid`: 64-bit Steam ID.
  * `include_appinfo=1`: Returns game names and icon metadata.
  * `include_played_free_games=1`: Includes free-to-play games that have playtime.
  * `format=json`: Response payload format.
* **Response Schema**:
  ```json
  {
    "response": {
      "game_count": 123,
      "games": [
        {
          "appid": 480,
          "name": "Spacewar",
          "playtime_forever": 1500
        }
      ]
    }
  }
  ```

### 4.2 Game Launch Mechanism
* Launching a game must open the Steam URL scheme: `steam://rungameid/{appid}` via `Application.OpenURL`.
* *Note*: Do not use `SteamApps.RunAppID` as it is not part of the standard Steamworks.NET client API wrapper.

### 4.3 Configuration Schema (`SteamConfig`)
Stored as a Unity ScriptableObject containing design-time tunables:
* `doorSpacing` (float): Distance in meters between sequential doors (default: `5.0`).
* `interactRange` (float): Raycast distance threshold for player interaction (default: `2.0`).
* `moveSpeed` (float): Player move speed (default: `4.0`).
* `mouseSensitivity` (float): Player mouse look sensitivity (default: `2.0`).
* `doorsPerFrame` (int): Progressive load rate (default: `20`).
* `cullDistance` (float): Visible rendering distance for door assets (default: `60.0`).
* `corridorWidth` (float): Wall-to-wall width of the corridor (default: `4.0`).

---

## 5. System Invariants & Rules

### 5.1 Security
* **Invariant 1**: Under no circumstances should the Steam Web API key be hardcoded or written to serialized assets (`.unity`, `.prefab`, `.asset`).

### 5.2 Layout Geometry
* **Invariant 2**: Doors must alternate on the left and right walls of the corridor.
* **Invariant 3**: Spacing between consecutive doors on the same side must be exactly `doorSpacing * 2` (resulting in a door every `doorSpacing` along the corridor axis).

### 5.3 Performance & Progressive Loading
* **Invariant 4**: To support large libraries (500–2000+ games), doors must be spawned progressively (no more than `doorsPerFrame` per frame).
* **Invariant 5**: Doors and segments further than `cullDistance` from the player must be culled or deactivated.

### 5.4 Safety & Error Resilience
* **Invariant 6**: If Steamworks initialization fails, the application must fall back to manual SteamID64 input and remain functional.
* **Invariant 7**: If the API request fails, returns a non-200 status, or returns a private profile payload, the UI must display `Could not load Steam library.` and fail gracefully without throwing null-reference exceptions.
* **Invariant 8**: If the library contains no games, the UI must display `No games found.`.
* **Invariant 9**: If a door interaction is triggered for a game not verified in the retrieved library, the UI must display `Unable to launch this game.`.

---

## 6. Regression & Verification Specs
The following requirements prevent regression of previously resolved bugs:
* **Prerequisite Batching**: Editor bootstrap execution requires TextMesh Pro essential resources to be present. The bootstrap code must check for these dependencies and throw an actionable exception instead of a NullReferenceException if they are missing.
* **JSON Envelope Guard**: The parser must explicitly verify the presence of the `"response"` root key before deserialization. Because Unity's `JsonUtility` default-constructs missing objects, an empty JSON `{}` otherwise evaluates as a valid empty response rather than an error payload.
