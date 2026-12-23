using Game.Core.Pooling;
using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>Scene-level pool of <see cref="SpriteEffect"/>s. One pool can play any definition.</summary>
    [DisallowMultipleComponent]
    public sealed class SpriteEffectPool : ComponentPool<SpriteEffect>
    {
        [SerializeField] private SpriteEffect _prefab;

        protected override SpriteEffect Prefab => _prefab;

        /// <summary>Takes an effect from the pool and plays it.</summary>
        public SpriteEffect Play(SpriteEffectDefinitionSO definition, Vector2 position)
        {
            SpriteEffect effect = Get();
            effect.Play(definition, position);
            return effect;
        }

        /// <summary>Plays one burst of pieces flying out in all directions, tinted with <paramref name="tint"/>.</summary>
        public void PlayBurst(ShardBurstSO burst, Vector2 position, Color tint)
        {
            int count = Random.Range(burst.MinCount, burst.MaxCount + 1);
            float startAngle = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector2 travel = ShardPattern.Direction(i, count, startAngle) * Random.Range(burst.MinTravel, burst.MaxTravel);
                Get().Play(burst.Shard, position, tint, travel);
            }
        }

        protected override void OnCreated(SpriteEffect instance)
        {
            instance.Bind(Pool);
        }
    }
}
