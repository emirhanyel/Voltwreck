# Voltwreck

[![Tests](https://github.com/emirhanyel/Voltwreck/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/emirhanyel/Voltwreck/actions/workflows/tests.yml)

[![Play Voltwreck on itch.io](https://img.shields.io/badge/Play%20Voltwreck-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://yelapps.itch.io/voltwreck) [![My puzzle game: Botsplosion](https://img.shields.io/badge/My%20puzzle%20game-Botsplosion-7B61FF?style=for-the-badge&logo=itch.io&logoColor=white)](https://yelapps.itch.io/botsplosion)

Voltwreck is a 2D top-down arena shooter I'm developing with Unity. You fight your way through waves of hostile robots in a closed arena.

![Voltwreck gameplay](docs/media/gameplay.gif)

My main goal with this project is to build a complete game from scratch while improving my skills in game programming, software architecture and performance optimization.

## Gameplay

- Survive five waves of increasingly difficult enemy robots.
- Three enemy types: **Chaser** rushes at you, **Gunner** keeps its distance and fires telegraphed shots, **Charger** winds up and dashes.
- Enemies walk around walls, spread out, and only attack with a clear line.
- Pick 1 of 3 random upgrades after waves 1-4. There are 8 stackable upgrades: fire rate, damage, max HP, speed, multishot, piercing, healing and HP per kill.
- Every offer includes at least one damage upgrade while one is available.
- Game feel: hit-stop, screen shake, hit sparks, explosions, scorch marks and muzzle flash.
- HUD panels fade when the player or the boss is under them.
- Wave 5 is a two-phase boss fight with telegraphed attacks and summons.
- Sound effects for every action, and music that crossfades between menu, battle and boss.
- Music and sound settings, and a saved best score and best time.

**Controls:** Move: drag anywhere on the left side of the screen (up to the arena edge). Aim and fire: drag on the right side. Pause: the button in the top-right corner, or the Back button. On desktop: WASD to move, mouse to aim, hold left click to fire, Esc to pause. The pause screen has Resume, Restart, Settings and Menu.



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
| Game.Gameplay | Combat, enemies, waves, upgrades and camera |
| Game.UI | Main menu, HUD, touch controls, upgrade screen, pause and result screens |
| Game.Services | Audio, saved data and platform-specific integrations |
| Game.Bootstrap | Game initialization and dependencies |

All game scripts are located under `Assets/_Project/Scripts`.

## Implementation Details

### Stat System

A modifier-based stat system, used by the upgrades; percentage bonuses add up instead of compounding. Stat values are cached and recalculated only when a modifier changes.

### Event System

Gameplay and UI communicate through ScriptableObject-based event channels. This allows me to change the interface without having to modify gameplay code.

### Game Configuration

Player, enemy, wave and game-feel settings are defined using ScriptableObjects, making it easier to balance the game directly from the Unity Editor.

### Audio

All sounds are set up in one ScriptableObject library with a volume, pitch range, minimum interval and voice limit per sound. AudioSources are pooled, and a volley plays one sound no matter how many projectiles it fires.

### Performance

Since I'm targeting mobile devices, I'm focusing on keeping memory allocations low and reusing frequently spawned objects such as projectiles, enemies and visual effects through object pooling.

Enemy wall checks run about 10 times per second per enemy, spread over frames, using non-allocating Physics2D queries.

Measured on a Samsung Galaxy A31 (2020, 60 Hz screen) in a release IL2CPP build, with a small frame recorder that is only compiled into test builds:

| Metric | Median of 3 full runs |
| --- | --- |
| Average FPS (capped at 60) | 59.3 |
| Average FPS in the boss wave | 59.3 |
| 1% low FPS | 34.3 |
| Frames longer than 25 ms | 0.6% |
| Garbage collections during a run | 0 |

The longest frame was 33.6 ms, except for a single 150.7 ms hitch in the first wave of one run.

## Running the Project

1. Clone the repository.

   ```bash
   git clone https://github.com/emirhanyel/Voltwreck.git
   ```

2. Open the project through Unity Hub using Unity 6.3 LTS.
3. Allow Unity to resolve the required packages.
4. Open `Assets/_Project/Scenes/Sandbox.unity` and enter Play Mode.

For Android, switch platform to Android and run **Voltwreck > Apply Android Settings**. Requires Android 7.1 or newer (ARM64).

For iOS, run **Voltwreck > Apply iOS Settings**. I don't have a Mac, so a manually started GitHub Actions workflow exports the Xcode project, signs it and uploads it to TestFlight. Requires iOS 15 or newer.

## Testing

I keep most of the game logic independent of MonoBehaviour so that I can test it using EditMode tests (1000+ tests). They run on every push to `main` through GitHub Actions.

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
| Android | In closed testing on Google Play |
| iOS | In internal testing on TestFlight |

## Development

This is a personal project I'm developing in my spare time.

I occasionally use Claude Code to explore different implementation approaches, review code and help troubleshoot issues during development.

The UI is built from code: run Voltwreck > Rebuild UI in the Editor to regenerate the canvas, panels and 9-slice sprites.

The art is applied from code too: Voltwreck > Art > Apply Volt Lab sets up the sprites, prefabs and arena theme.

## Author

**Emirhan Yel**

[GitHub](https://github.com/emirhanyel)