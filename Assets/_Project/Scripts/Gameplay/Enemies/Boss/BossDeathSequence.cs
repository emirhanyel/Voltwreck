using Game.Gameplay.Cameras;
using Game.Gameplay.Effects;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// The boss's death moment: a flickering copy of its sprite with explosions and camera shake. Only visual; the
    /// boss itself is already back in its pool, and <see cref="Flow.GameManager"/> times the victory.
    /// </summary>
    /// <remarks>Uses scaled time, so it waits while the game is paused.</remarks>
    [DisallowMultipleComponent]
    public sealed class BossDeathSequence : MonoBehaviour
    {
        [SerializeField] private BossDefeatedEventChannelSO _bossDefeated;
        [SerializeField] private SpriteEffectPool _pool;
        [SerializeField] private SpriteEffectDefinitionSO _explosion;
        [SerializeField] private CameraShake _shake;

        [Tooltip("Optional. Pieces that fly out of every explosion.")]
        [SerializeField] private ShardBurstSO _shards;

        [Tooltip("Shows the copy of the boss. A child with only a SpriteRenderer.")]
        [SerializeField] private SpriteRenderer _wreck;

        [Tooltip("Seconds between turning the copy off and on.")]
        [SerializeField, Min(0.01f)] private float _flickerSeconds = 0.06f;

        private Vector2 _center;
        private Color _shardColor;
        private float _radius;
        private float _seconds;
        private float _elapsed;
        private int _explosions;
        private int _played;
        private bool _isPlaying;

        private void Awake()
        {
            if (_bossDefeated == null || _pool == null || _explosion == null || _shake == null || _wreck == null)
            {
                Debug.LogError($"{nameof(BossDeathSequence)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _wreck.enabled = false;
        }

        private void OnEnable()
        {
            _bossDefeated.OnEventRaised += OnBossDefeated;
        }

        private void OnDisable()
        {
            if (_bossDefeated != null)
            {
                _bossDefeated.OnEventRaised -= OnBossDefeated;
            }
        }

        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            int due = BurstSchedule.DueCount(_elapsed, _seconds, _explosions);
            while (_played < due)
            {
                Explode();
            }

            // The last explosion takes the copy with it, so none is left when the victory panel freezes time.
            _isPlaying = _played < _explosions;
            _wreck.enabled = _isPlaying && (int)(_elapsed / _flickerSeconds) % 2 == 0;
        }

        private void OnBossDefeated(BossDefeatedInfo info)
        {
            _center = info.Position;
            _radius = info.Radius;
            _shardColor = info.ShardColor;
            _seconds = info.Seconds;
            _explosions = info.Explosions;
            _elapsed = 0f;
            _played = 0;
            _isPlaying = true;

            // Not the material: the killing hit has just swapped it for the flash.
            Transform look = info.Look.transform;
            _wreck.sprite = info.Look.sprite;
            _wreck.color = info.Look.color;
            _wreck.transform.SetPositionAndRotation(look.position, look.rotation);
            _wreck.transform.localScale = look.lossyScale;
            _wreck.enabled = true;
        }

        private void Explode()
        {
            _played++;
            Vector2 position = _center + Random.insideUnitCircle * _radius;
            _pool.Play(_explosion, position);
            if (_shards != null)
            {
                _pool.PlayBurst(_shards, position, _shardColor);
            }

            _shake.AddKillShake();
        }
    }
}
