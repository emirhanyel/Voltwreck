using Game.Gameplay.Enemies;

namespace Game.Gameplay.Waves
{
    /// <summary>Performs the spawns a <see cref="WaveScheduler"/> asks for (in the game: pick a point, take from a pool).</summary>
    public interface IWaveSpawnHandler
    {
        /// <summary>Spawns one enemy of the given type.</summary>
        /// <returns>
        /// True if an enemy is now alive. False if it could not be spawned; the scheduler then drops it,
        /// so a wave can never wait for an enemy that does not exist. A boss wave is blocked instead.
        /// </returns>
        bool TrySpawn(EnemyDefinitionSO enemy);
    }
}
