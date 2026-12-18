using Game.Gameplay.Pooling;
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

        protected override void OnCreated(SpriteEffect instance)
        {
            instance.Bind(Pool);
        }
    }
}
