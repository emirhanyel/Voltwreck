using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>Designer-tuned game feel values: hit-stop, screen shake, muzzle flash and decal cap.</summary>
    [CreateAssetMenu(fileName = "GameFeelConfig", menuName = "Voltwreck/Game Feel Config")]
    public sealed class GameFeelConfigSO : ScriptableObject
    {
        [Header("Hit-stop (on enemy death)")]
        [Tooltip("Real seconds the game nearly freezes. 0 = off. Rounded to whole frames.")]
        [SerializeField, Range(0f, 0.25f)] private float _hitStopDuration = 0.04f;

        [Tooltip("Time scale during the hit-stop. Never 0: gameplay code reads a time scale of 0 as 'paused'.")]
        [SerializeField, Range(0.01f, 1f)] private float _hitStopTimeScale = 0.05f;

        [Header("Screen shake")]
        [Tooltip("Trauma added per enemy death. Shake strength is trauma squared.")]
        [SerializeField, Range(0f, 1f)] private float _killTrauma = 0.35f;

        [Tooltip("Trauma added when the player takes damage.")]
        [SerializeField, Range(0f, 1f)] private float _playerHitTrauma = 0.7f;

        [Tooltip("Trauma lost per second.")]
        [SerializeField, Min(0.01f)] private float _traumaDecay = 1.8f;

        [Tooltip("Camera offset per axis at full trauma, in world units.")]
        [SerializeField, Min(0f)] private float _shakeMaxOffset = 0.8f;

        [Tooltip("How fast the shake wobbles. Higher = more nervous.")]
        [SerializeField, Min(0f)] private float _shakeFrequency = 22f;

        [Header("Muzzle flash")]
        [Tooltip("Seconds the flash stays visible per shot.")]
        [SerializeField, Min(0f)] private float _muzzleFlashDuration = 0.05f;

        [Header("Decals")]
        [Tooltip("Scorch marks on the floor at most; the oldest is recycled. Read once at scene start.")]
        [SerializeField, Min(1)] private int _maxDecals = 24;

        public float HitStopDuration => _hitStopDuration;
        public float HitStopTimeScale => _hitStopTimeScale;
        public float KillTrauma => _killTrauma;
        public float PlayerHitTrauma => _playerHitTrauma;
        public float TraumaDecay => _traumaDecay;
        public float ShakeMaxOffset => _shakeMaxOffset;
        public float ShakeFrequency => _shakeFrequency;
        public float MuzzleFlashDuration => _muzzleFlashDuration;
        public int MaxDecals => _maxDecals;
    }
}
