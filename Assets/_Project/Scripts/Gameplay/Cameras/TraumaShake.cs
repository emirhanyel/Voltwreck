using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Trauma-based shake: hits add trauma (0..1), trauma decays linearly, and the offset is
    /// trauma² × smooth noise. Squaring keeps small hits subtle and makes big ones stand out.
    /// Plain C#, allocation-free.
    /// </summary>
    public sealed class TraumaShake
    {
        // Two distant rows of the same noise, so X and Y move independently.
        private const float NoiseRowX = 0.37f;
        private const float NoiseRowY = 57.73f;

        private float _noiseTime;

        /// <summary>Current trauma, 0 to 1.</summary>
        public float Trauma { get; private set; }

        /// <summary>Shake strength, 0 to 1: trauma squared.</summary>
        public float Intensity => Trauma * Trauma;

        /// <summary>Adds trauma, up to a total of 1. Values that are not positive are ignored.</summary>
        public void AddTrauma(float amount)
        {
            if (amount > 0f)
            {
                Trauma = Mathf.Min(1f, Trauma + amount);
            }
        }

        /// <summary>Stops the shake at once.</summary>
        public void Clear()
        {
            Trauma = 0f;
        }

        /// <summary>Advances decay and noise. A delta of 0 (paused) changes nothing.</summary>
        public void Tick(float deltaTime, float decayPerSecond, float frequency)
        {
            if (!(deltaTime > 0f) || Trauma <= 0f)
            {
                return;
            }

            Trauma = Mathf.Max(0f, Trauma - decayPerSecond * deltaTime);

            // Restart the noise between shakes, so the value never grows until float precision suffers.
            _noiseTime = Trauma > 0f ? _noiseTime + frequency * deltaTime : 0f;
        }

        /// <summary>Current offset; each axis stays within ±<paramref name="maxOffset"/> × <see cref="Intensity"/>.</summary>
        public Vector2 Offset(float maxOffset)
        {
            float strength = maxOffset * Intensity;
            if (strength <= 0f)
            {
                return Vector2.zero;
            }

            return new Vector2(SignedNoise(NoiseRowX) * strength, SignedNoise(NoiseRowY) * strength);
        }

        private float SignedNoise(float row)
        {
            // PerlinNoise can return values slightly outside 0..1.
            return Mathf.Clamp01(Mathf.PerlinNoise(_noiseTime, row)) * 2f - 1f;
        }
    }
}
