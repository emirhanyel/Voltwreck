using Game.Gameplay.Pooling;
using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Scene-level pool of <see cref="Projectile"/>s, shared by every weapon that references it.
    /// Pooling avoids Instantiate/Destroy (and their garbage) for every shot.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProjectilePool : ComponentPool<Projectile>
    {
        [SerializeField] private Projectile _prefab;

        protected override Projectile Prefab => _prefab;

        protected override void OnCreated(Projectile instance)
        {
            instance.Bind(Pool);
        }
    }
}
