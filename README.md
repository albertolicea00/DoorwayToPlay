# 🚪 DoorwayToPlay

[![Unity Version](https://img.shields.io/badge/Unity-6000.4.7f1%20(Unity%206)-blue.svg?style=for-the-badge&logo=unity)](https://unity.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg?style=for-the-badge)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS-lightgrey.svg?style=for-the-badge&logo=windows)](https://partner.steamgames.com/)
[![Style Palette](https://img.shields.io/badge/Theme-Neon%20Futuristic%20%2300E5FF-00E5FF?style=for-the-badge)](#-art--style)

Walk through a 3D corridor where every door represents one of your Steam games. Approach a door, press **E**, and launch the real game directly through Steam!

Built with Unity, **DoorwayToPlay** fetches your Steam library live from the Steam Web API and generates an endless futuristic hallway—complete with playtime stats, neon-lit walls, and door opening animations as your game boots.

---

## ✨ Features

* 🌍 **Live Steam Integration**: Dynamically loads your owned library using the Steam Web API.
* 🚪 **Infinite 3D Corridor Generation**: Alternates door layouts automatically with customizable spacing.
* ⚡ **Progressive Loading & Culling**: Spawns assets across frames and deactivates distant doors to support libraries with 2,000+ games smoothly.
* 🕹️ **Interactive Launcher**: Interact with doors using a raycast prompt system to boot games.
* 🖥️ **Manual SteamID Fallback**: Allows typing any public SteamID64 if the Steam client isn't active on your development machine.

---

## 📋 Requirements

| Component | Specification / Notes |
| :--- | :--- |
| **🎮 Unity Engine** | **6000.4.7f1** (Unity 6) — other 6000.x editor builds are likely compatible. |
| **💬 Steam Client** | Installed and active (required to auto-detect accounts and execute launches). |
| **🔑 Steam Web API Key** | Get yours for free at [steamcommunity.com/dev/apikey](https://steamcommunity.com/dev/apikey). |
| **💻 Supported OS** | Windows (shipping target) & macOS (supported for development). |

*Note: The project automatically fetches the `Steamworks.NET` package dependencies using the Unity Package Manager (requires `git` installed on your system PATH).*

---

## 🚀 Quick Start

### 1. Clone & Open
```sh
git clone https://github.com/albertolicea00/DoorwayToPlay.git
cd DoorwayToPlay
```
Open the folder in **Unity Hub** using editor `6000.4.7f1`. The initial import will automatically download Steamworks.NET and compile assemblies.

### 2. Run the Game
Open the Main Menu scene:
`Assets/Scenes/MainMenu.unity` and click **Play** in the editor.

### 3. Connect to Steam
* Enter your **Steam Web API key** (this is saved strictly in local player preferences and is never committed to version control).
* If Steam is running, your **SteamID64** is auto-filled. Otherwise, enter one manually (use a public profile ID).
* Click **Load my Steam Library**.

---

## 🕹️ Controls

| Key | Action |
| :--- | :--- |
| **`W` `A` `S` `D`** | Walk / Move around |
| **Mouse Move** | Look around |
| **`E`** | Interact / Open door & launch game |
| **`Esc`** | Release cursor lock |

---

## ⚙️ How It Works

1. **API Fetching**: `LibraryFetcher` performs a request to `IPlayerService/GetOwnedGames/v1` with names and playtime included.
2. **Corridor Spawning**: `CorridorManager` generates modular segment prefabs at runtime. Spawning is split across frames (`doorsPerFrame`) and distance culling is applied automatically based on the player position.
3. **Execution**: Interacting with a door triggers the door-swing animation, shows a *"Launching..."* message, and runs `Application.OpenURL("steam://rungameid/<appid>")` to let the Steam client handle the launch process.

---

## 📁 Project Layout

```
Assets/
  Scripts/Core/      Pure C# core logic (API parser, layout formulas, messages) — Unit tested
  Scripts/           Unity MonoBehaviours (Player, Corridor, Interaction, UI)
  Editor/            Bootstrap script for scene/prefab generation
  Scenes/            Generated scenes (MainMenu, Corridor) — Do not edit manually!
  Prefabs/           Generated meshes and prefab objects (DoorPrefab, CorridorSegment)
  Tests/EditMode/    NUnit test suite for Core assemblies
SPEC.md              Detailed system specifications and invariants
CLAUDE.md            Project architecture guide and shortcuts for developers
CONTRIBUTING.md      Headless compilation commands and developer workflow
```

---

## 🎵 Audio Details
The project includes pre-configured `AudioSource` bindings for ambient music, player footsteps, and door sounds. Audio clips are **not** bundled in the repository—simply drop your own audio assets onto the `AmbientAudio` source, the player prefab, and the door prefab to enable sound.

---

## 🛠️ Development & Guidelines
* To change scene structures or prefabs, modify `Assets/Editor/ProjectBootstrap.cs` and select **Tools ▸ DoorwayToPlay ▸ Bootstrap Project** to regenerate them.
* For verification pipelines, testing commands, and detailed workflows, see [CONTRIBUTING.md](CONTRIBUTING.md).
* For security guidelines, check [SECURITY.md](SECURITY.md).
