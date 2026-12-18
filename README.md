# Voltwreck

[![Play on itch.io](https://img.shields.io/badge/Play%20on-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://yelapps.itch.io/voltwreck)

Voltwreck is a 2D top-down arena shooter I'm developing with Unity. You control a robot, fight your way through waves of enemies and upgrade your build as you progress.

My main goal with this project is to build a complete game from scratch while improving my skills in game programming, software architecture and performance optimization.

## Gameplay

- Survive increasingly difficult waves of enemy robots.
- Choose one of three upgrades after each wave.
- Combine upgrades to create different builds.
- Defeat the boss in the fifth wave.

## Tech Stack

- Unity 6.3 LTS
- C#
- Universal Render Pipeline (2D)
- Unity Test Framework
- ScriptableObjects

## Project Structure

I split the project into separate assemblies to keep the codebase organized and make individual systems easier to maintain and test.

| Module | Responsibility |
| --- | --- |
| Game.Core | Shared systems, stats and events |
| Game.Gameplay | Combat, enemies, upgrades and wave management |
| Game.UI | Menus and in-game interface |
| Game.Services | Platform-specific integrations |
| Game.Bootstrap | Game initialization and dependencies |

All game scripts are located under `Assets/_Project/Scripts`.

## Implementation Details

### Stat System

I built a modifier-based stat system to handle player upgrades. Stat values are cached and recalculated only when a modifier changes.

### Event System

Gameplay and UI communicate through ScriptableObject-based event channels. This allows me to change the interface without having to modify gameplay code.

### Game Configuration

Enemy properties, wave configurations and upgrades are defined using ScriptableObjects, making it easier to balance the game directly from the Unity Editor.

### Performance

Since I'm targeting mobile devices, I'm focusing on keeping memory allocations low and reusing frequently spawned objects such as projectiles, enemies and visual effects through object pooling.

Performance benchmarks will be added as development progresses.

## Running the Project

1. Clone the repository.

   ```bash
   git clone https://github.com/emirhanyel/Voltwreck.git
   ```

2. Open the project through Unity Hub using Unity 6.3 LTS.
3. Allow Unity to resolve the required packages.
4. Open the game scene and enter Play Mode.

## Testing

I keep most of the game logic independent of MonoBehaviour so that I can test it using EditMode tests.

To run the tests, set the `UNITY_PATH` environment variable and execute the appropriate command.

**Windows**

```powershell
powershell -ExecutionPolicy Bypass -File ./tools/run-tests.ps1 editmode
```

**Linux / macOS**

```bash
./tools/run-tests.sh editmode
```

## Platforms

| Platform | Status |
|----------|--------|
| WebGL | [Play on itch.io](https://yelapps.itch.io/voltwreck) |
| Android | In development |
| iOS | Planned |

## Development

This is a personal project I'm developing in my spare time.

I occasionally use Claude Code to explore different implementation approaches, review code and help troubleshoot issues during development.

## Author

**Emirhan Yel**

[GitHub](https://github.com/emirhanyel)