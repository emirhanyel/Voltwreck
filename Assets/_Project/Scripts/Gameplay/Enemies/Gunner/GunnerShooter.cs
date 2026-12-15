using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Fires telegraphed single shots at the target while it is in range, timed by
    /// <see cref="GunnerFireController"/>. Bullets are requested on a channel, so the pooled prefab
    /// needs no reference to the scene's enemy bullet pool.
    /// </summary>
    /// <remarks>
    /// Ticks with scaled <c>Time.deltaTime</c>, so it freezes whenever the game sets time scale 0.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class GunnerShooter : MonoBehaviour, IEnemyBehaviour
    {
        [SerializeField] private GunnerConfigSO _config;

        [Tooltip("Where bullets start. Empty = this object's position.")]
        [SerializeField] private Transform _muzzle;

        [Tooltip("Optional wind-up visual.")]
        [SerializeField] private TelegraphCue _cue;

        [Tooltip("Enemy bullet channel, listened to by the scene's ChannelProjectileLauncher.")]
        [SerializeField] private ProjectileLaunchEventChannelSO _launchChannel;

        private GunnerFireController _fire;
        private Transform _target;

        public void Initialize(EnemyStats stats)
        {
            if (_config == null || _launchChannel == null)
            {
                Debug.LogError($"{nameof(GunnerShooter)} on '{name}' has unassigned references.", this);
                return;
            }

            _fire = _config.CreateFireController();
        }

        public void OnSpawn(Transform target)
        {
            ResetState();
            _target = target;
        }

        public void OnDespawn()
        {
            _target = null;
            ResetState();
        }

        private void ResetState()
        {
            _fire?.Reset();
            if (_cue != null)
            {
                _cue.Clear();
            }
        }

        private void Update()
        {
            if (_fire == null || _target == null)
            {
                return;
            }

            Vector2 origin = MuzzlePosition();
            Vector2 targetPosition = _target.position;
            bool inRange = GunnerFireController.IsInRange(origin, targetPosition, _config.FireRange);

            bool fire = _fire.Tick(Time.deltaTime, inRange);
            if (_cue != null)
            {
                _cue.SetProgress(_fire.WindUpProgress);
            }

            if (fire)
            {
                // Aimed at where the target is now, at the end of the telegraph.
                _launchChannel.Raise(new ProjectileLaunchRequest(
                    origin,
                    targetPosition - origin,
                    _config.ProjectileSpeed,
                    _config.ProjectileLifetime,
                    _config.ProjectileDamage));
            }
        }

        private Vector2 MuzzlePosition()
        {
            return _muzzle != null ? (Vector2)_muzzle.position : (Vector2)transform.position;
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _cue = GetComponent<TelegraphCue>();
        }
    }
}
