# AI log

One line per task done with Claude Code: what was asked and what came out of it.

| Date | Task | Summary |
|------|------|---------|
| 2026-12-13 | 1. Skeleton + test loop + Stat system | Asmdef skeleton (Core <- Gameplay/UI/Services <- Bootstrap), batchmode test scripts (ps1 + sh), Stat/StatModifier with dirty caching, EventChannelSO<T> + VoidEventChannelSO, EditMode tests. |
| 2026-12-13 | 2. Player movement, aim, shooting | Controls.inputactions + generated wrapper (PassThrough Aim to mix mouse/stick), PlayerConfigSO -> Stat-based PlayerStats/WeaponStats, motor/aim/weapon adapters driven by PlayerController, CircleCast projectiles (no physics contacts) in ObjectPool, CameraFollow (no Cinemachine), touch-stick visibility, 48 new EditMode tests. |
