# DoorwayToPlay

Walk through a 3D corridor where every door is one of your Steam games. Approach a door, press **E**, and the real game launches through Steam.

Built with Unity. Your Steam library is fetched live from the Steam Web API and turned into an endless futuristic hallway — one door per game, with playtime info on the HUD, neon-lit walls, and doors that swing open as your game boots.

![Palette](https://img.shields.io/badge/style-dark%20blue%20%230A0F1F%20%2B%20neon%20cyan%20%2300E5FF-00E5FF)

## Requirements

| What | Version / notes |
|---|---|
| Unity | **6000.4.7f1** (Unity 6) — other 6000.x versions will likely work |
| Steam client | Installed and running (needed to auto-detect your account and to launch games) |
| Steam Web API key | Free, get yours at <https://steamcommunity.com/dev/apikey> |
| OS | Windows is the shipping target; macOS works for development |

The Steamworks.NET package is fetched automatically by the Unity Package Manager (requires `git` on your PATH).

## Quick start

1. **Clone and open**

   ```sh
   git clone <repo-url> DoorwayToPlay
   ```

   Open the folder in Unity Hub with editor `6000.4.7f1`. First import downloads Steamworks.NET and compiles everything.

2. **Play**

   Open `Assets/Scenes/MainMenu.unity` and press Play.

3. **Connect to Steam**

   - Paste your **Steam Web API key** (stored only in local PlayerPrefs — never in the project or repo).
   - Your **SteamID64** is auto-filled if Steam is running; otherwise type it manually (find it at [steamid.io](https://steamid.io)). You can also enter any other public profile's SteamID64 to browse their library.
   - Click **Load my Steam Library**.

4. **Walk and launch**

   | Input | Action |
   |---|---|
   | `WASD` | Move |
   | Mouse | Look |
   | `E` | Open door / launch the game |
   | `Esc` | Release mouse cursor |

## How it works

- `LibraryFetcher` calls `IPlayerService/GetOwnedGames/v1` with `include_appinfo=1&include_played_free_games=1` and parses appid, name, and playtime.
- `CorridorManager` builds the corridor at runtime: one door per game, doors every 5 m alternating left/right, corridor segments repeated to fit. Instantiation is spread across frames and distant doors are culled, so 2000-game libraries stay smooth.
- Pressing `E` on a door validates ownership against the fetched library, plays the door-opening animation, shows *"Launching …"*, and opens `steam://rungameid/<appid>` — the Steam client does the actual launch.
- Steam not running? The app still works: enter a SteamID64 manually. Games can't launch without Steam, though.

## Error messages you may see

| Message | Cause |
|---|---|
| `Could not load Steam library.` | Network failure, bad API key, or malformed API response |
| `No games found.` | Empty library — or the profile's game details are set to private |
| `Unable to launch this game.` | The door's game isn't in the fetched library |

## Project layout

```
Assets/
  Scripts/Core/     Pure logic (API parsing, corridor math, library state) — unit tested
  Scripts/          MonoBehaviours (player, doors, corridor, UI, Steam lifecycle)
  Editor/           ProjectBootstrap — regenerates every scene/prefab from code
  Scenes/           MainMenu, Corridor (generated — don't hand-edit)
  Prefabs/          DoorPrefab, CorridorSegment (generated)
  Tests/EditMode/   NUnit test suite
SPEC.md             Project spec: goal, invariants, tasks, bug log
CLAUDE.md           Instructions for AI-assisted development
CONTRIBUTING.md     Dev setup, headless commands, workflow
```

Audio note: `AudioSource` hooks for ambient music, footsteps and door sounds are wired but ship without clips — drop your own clips onto the `AmbientAudio` object, the player's footstep source, and the door prefab.

## Development

See [CONTRIBUTING.md](CONTRIBUTING.md) for the full developer guide: headless build/test commands, the spec-driven workflow, and how to regenerate scenes and prefabs.

## Roadmap ideas

Sorting/filter rooms by genre or playtime, themed rooms, library statistics (total hours, never-played shelf), Steam build + store page. See `plan.md` for the original phased plan.
