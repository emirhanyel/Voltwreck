# AI log

One line per task done with Claude Code: what was asked and what came out of it.

| Date | Task | Summary |
|------|------|---------|
| 2026-12-13 | 1. Skeleton + test loop + Stat system | Asmdef skeleton (Core <- Gameplay/UI/Services <- Bootstrap), batchmode test scripts (ps1 + sh), Stat/StatModifier with dirty caching, EventChannelSO<T> + VoidEventChannelSO, EditMode tests. |
| 2026-12-13 | 2. Player movement, aim, shooting | Controls.inputactions + generated wrapper (PassThrough Aim to mix mouse/stick), PlayerConfigSO -> Stat-based PlayerStats/WeaponStats, motor/aim/weapon adapters driven by PlayerController, CircleCast projectiles (no physics contacts) in ObjectPool, CameraFollow (no Cinemachine), touch-stick visibility, 48 new EditMode tests. |
| 2026-12-13 | 3. Chaser enemy + health/damage | HealthModel (Stat-driven max, died-once) behind a Health/IDamageable adapter, EnemyDefinitionSO -> EnemyStats, ChaserSteering (accel-limited) on a Dynamic Rigidbody2D, contact damage with cooldown, shared-material hit flash (batching-safe), ComponentPool<T> extracted from ProjectilePool + EnemyPool, EnemyKilled (Core) / PlayerDied channels, temporary DebugEnemySpawner, 117 EditMode tests passing. |
| 2026-12-14 | 4. Game state machine, score, HUD, Game Over | Reusable StateMachine/IState (queued re-entrant changes) in Core, GameFlow (Playing -> GameOver) with explicit ITimeScale handling behind a thin GameManager, ScoreModel on EnemyKilled, Int/HealthChanged/RunEnded Core channels so UI never references Gameplay, uGUI+TMP HUD (HP bar, score, kills) in a SafeAreaFitter, Game Over panel with Restart via channel + scene reload, 169 EditMode tests passing. |
