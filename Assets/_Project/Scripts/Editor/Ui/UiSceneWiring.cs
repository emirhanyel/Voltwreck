using Game.Gameplay.Cameras;
using Game.Gameplay.Flow;
using Game.Gameplay.Waves;
using Game.UI.Popups;
using Game.UI.Touch;
using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>Connects the scene's existing objects to the new channels and adds the world-space popup pool.</summary>
    internal static class UiSceneWiring
    {
        private const string PopupsName = "ScorePopups";

        /// <summary>Wires the open scene. Safe to run repeatedly.</summary>
        public static void Apply(UiAssets assets)
        {
            GameManager manager = Find<GameManager>();
            SerializedWiring.Set(manager, "_playRequested", assets.PlayRequested);
            SerializedWiring.Set(manager, "_menuRequested", assets.MenuRequested);
            SerializedWiring.Set(manager, "_pauseRequested", assets.PauseRequested);
            SerializedWiring.Set(manager, "_waveChanged", assets.WaveChanged);
            SerializedWiring.Set(manager, "_playerHealthChanged", assets.PlayerHealthChanged);
            SerializedWiring.Set(manager, "_phaseChanged", assets.PhaseChanged);

            SerializedWiring.Set(Find<WaveSpawner>(), "_phaseChanged", assets.PhaseChanged);

            GameObject camera = Find<CameraFollow>().gameObject;
            if (!camera.TryGetComponent(out ArenaEdgePublisher publisher))
            {
                publisher = camera.AddComponent<ArenaEdgePublisher>();
            }

            SerializedWiring.Set(publisher, "_leftEdgeChanged", assets.ArenaLeftEdgeChanged);
            SerializedWiring.Set(Find<TouchInputRouter>(), "_arenaLeftEdgeChanged", assets.ArenaLeftEdgeChanged);

            ScorePopupSpawner spawner = Object.FindAnyObjectByType<ScorePopupSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                spawner = new GameObject(PopupsName, typeof(ScorePopupPool)).AddComponent<ScorePopupSpawner>();
            }

            var pool = spawner.GetComponent<ScorePopupPool>();
            SerializedWiring.Set(pool, "_prefab", assets.ScorePopupPrefab);
            SerializedWiring.Set(spawner, "_pool", pool);
            SerializedWiring.Set(spawner, "_enemyKilled", assets.EnemyKilled);
        }

        /// <summary>Finds the one object of a type in the open scene, or throws.</summary>
        public static T Find<T>() where T : Component
        {
            T found = Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
            if (found == null)
            {
                throw new System.InvalidOperationException($"The open scene has no {typeof(T).Name}.");
            }

            return found;
        }
    }
}
