using System;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>How often an attack may start and how long its warning lasts.</summary>
    [Serializable]
    public struct BossAttackTiming
    {
        [Tooltip("Shortest seconds between two starts of this attack.")]
        [SerializeField, Min(0f)] private float _interval;

        [Tooltip("Telegraph seconds before it happens.")]
        [SerializeField, Min(0f)] private float _windUpSeconds;

        public BossAttackTiming(float interval, float windUpSeconds)
        {
            _interval = interval;
            _windUpSeconds = windUpSeconds;
        }

        /// <summary>Shortest seconds between two starts of this attack.</summary>
        public float Interval => _interval;

        /// <summary>Telegraph seconds before it happens.</summary>
        public float WindUpSeconds => _windUpSeconds;
    }
}
