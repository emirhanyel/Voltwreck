using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Fires telegraphed single shots at the target while it is in range and the <see cref="EnemyNavigator"/>
    /// sees a line of fire (no wind-up into a wall), timed by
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

        [Tooltip("Gun tip, where bullets start. Make it a child of the visual so it turns with the sprite. Empty = this object's position.")]
        [SerializeField] private Transform _muzzle;

        [Tooltip("Walls the gun tip must not shoot through when it pokes past them (the Wall layer).")]
        [SerializeField] private LayerMask _wallMask;

        [Tooltip("Optional wind-up visual.")]
        [SerializeField] private TelegraphCue _cue;

        [Tooltip("Enemy bullet channel, listened to by the scene's ChannelProjectileLauncher.")]
        [SerializeField] private ProjectileLaunchEventChannelSO _launchChannel;

        private GunnerFireController _fire;
        private EnemyNavigator _navigator;
        private Transform _target;

        public void Initialize(EnemyStats stats)
        {
            if (_config == null || _launchChannel == null)
            {
                Debug.LogError($"{nameof(GunnerShooter)} on '{name}' has unassigned references.", this);
                return;
            }

            _fire = _config.CreateFireController();

            // Optional: without a navigator the Gunner shoots whenever the player is in range.
            _navigator = GetComponent<EnemyNavigator>();
            if (_navigator != null)
            {
                _navigator.SetLineOfFireRadius(_config.LineOfFireRadius);
            }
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

            // Range is measured from the body: the muzzle moves as the sprite turns.
            Vector2 targetPosition = _target.position;
            bool inRange = GunnerFireController.IsInRange(transform.position, targetPosition, _config.FireRange);
            bool canStart = inRange && (_navigator == null || _navigator.HasLineOfFire);

            bool fire = _fire.Tick(Time.deltaTime, canStart);
            if (_cue != null)
            {
                _cue.SetProgress(_fire.WindUpProgress);
            }

            if (fire)
            {
                // Read after the cue has reset the visual's scale, which also moves the muzzle.
                Vector2 origin = ShotOrigin();

                // Aimed at where the target is now, at the end of the telegraph.
                _launchChannel.Raise(new ProjectileLaunchRequest(
                    origin,
                    targetPosition - origin,
                    _config.ProjectileSpeed,
                    _config.ProjectileLifetime,
                    _config.ProjectileDamage));
            }
        }

        private Vector2 ShotOrigin()
        {
            Vector2 center = transform.position;
            if (_muzzle == null)
            {
                return center;
            }

            // The gun tip reaches past the collider, so up against a thin wall it can be on the far side.
            // Starting from the center instead makes the bullet hit that wall.
            Vector2 muzzle = _muzzle.position;
            return Physics2D.Linecast(center, muzzle, _wallMask) ? center : muzzle;
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _cue = GetComponent<TelegraphCue>();
        }
    }
}
