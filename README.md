# Voltwreck

## About
Top-down 2D robot arena shooter for Android, iOS and WebGL. Fight waves of bots solo, pick
1 of 3 upgrades between waves, and beat the boss on wave 5. Built with Unity 6.3 LTS (URP 2D).

## Play it
_Coming soon: WebGL build link, Google Play and App Store links._

## Architecture
Code lives in `Assets/_Project/Scripts`, split into assemblies (asmdefs). The compiler enforces
the dependency direction:

```
             Game.Core            (references nothing)
            /    |     \
 Game.Gameplay  Game.UI  Game.Services
            \    |     /
            Game.Bootstrap
```

- **Core**: engine-light building blocks: the `Stat` system (modifiers with cached values) and
  `EventChannelSO` publish/subscribe assets.
- **Gameplay** never references **UI**. The two talk through event channel assets, not singletons.
- **Services** wraps platform SDKs behind interfaces with Null implementations.
- Game logic is plain C# and unit tested (EditMode). MonoBehaviours are thin adapters.
- Data (enemies, upgrades, waves) lives in ScriptableObjects.

Tests: `powershell -ExecutionPolicy Bypass -File ./tools/run-tests.ps1 editmode`
(or `./tools/run-tests.sh editmode` on CI). Needs `UNITY_PATH`.

## Performance
_To be measured._ Principles: no allocations in per-frame code, pooled projectiles/enemies/VFX
(`UnityEngine.Pool.ObjectPool<T>`), cached stat values recalculated only on change.

## How I built it with Claude Code
_Work in progress._ Each task follows the same loop: a project `CLAUDE.md` with architecture rules,
a plan reviewed before any code, EditMode tests run through the batchmode script, and a one-line
entry per task in [`docs/ai-log.md`](docs/ai-log.md).
