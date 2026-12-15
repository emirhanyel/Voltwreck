using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Scene bridge: launches a projectile from <see cref="_pool"/> for every request raised on
    /// <see cref="_channel"/>. Use one per projectile kind (e.g. enemy bullets), next to its pool.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ChannelProjectileLauncher : MonoBehaviour
    {
        [SerializeField] private ProjectileLaunchEventChannelSO _channel;
        [SerializeField] private ProjectilePool _pool;

        private void OnEnable()
        {
            if (_channel == null || _pool == null)
            {
                Debug.LogError($"{nameof(ChannelProjectileLauncher)} on '{name}' has unassigned references.", this);
                return;
            }

            _channel.OnEventRaised += OnLaunchRequested;
        }

        private void OnDisable()
        {
            if (_channel != null)
            {
                _channel.OnEventRaised -= OnLaunchRequested;
            }
        }

        private void OnLaunchRequested(ProjectileLaunchRequest request)
        {
            Projectile projectile = _pool.Get();
            projectile.Launch(request.Position, request.Direction, request.Speed, request.Lifetime, request.Damage);
        }

        // Editor-only: fills in the pool on the same object.
        private void Reset()
        {
            _pool = GetComponent<ProjectilePool>();
        }
    }
}
