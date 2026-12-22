using System;
using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Combat
{
    /// <summary>
    /// Thin Unity adapter around <see cref="HealthModel"/>, so projectiles and contact damage can find
    /// it on a collider's GameObject through <see cref="IDamageable"/>. Put it on the object with the collider.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        /// <summary>The model, or null before <see cref="Initialize"/>.</summary>
        public HealthModel Model { get; private set; }

        /// <summary>While true, damage is ignored. Set on the player once the run is won.</summary>
        public bool IsInvulnerable { get; set; }

        /// <summary>Raised with the damage applied. Forwarded from the model.</summary>
        public event Action<float> Damaged;

        /// <summary>Raised once per life when HP reaches zero. Forwarded from the model.</summary>
        public event Action Died;

        /// <summary>Raised with (current, max) whenever either changes. Forwarded from the model.</summary>
        public event Action<float, float> Changed;

        /// <summary>
        /// Builds the model from the owner's max HP stat. Call once, from the owner's Awake
        /// (pooled objects keep the same model and use <see cref="ResetToFull"/>).
        /// </summary>
        public void Initialize(Stat maxHealth)
        {
            DisposeModel();
            Model = new HealthModel(maxHealth);
            Model.Damaged += OnDamaged;
            Model.Died += OnDied;
            Model.Changed += OnChanged;
        }

        /// <inheritdoc />
        public void TakeDamage(float amount)
        {
            if (!IsInvulnerable)
            {
                Model?.TakeDamage(amount);
            }
        }

        /// <summary>Back to full HP; see <see cref="HealthModel.ResetToFull"/>.</summary>
        public void ResetToFull()
        {
            Model?.ResetToFull();
        }

        private void OnDestroy()
        {
            DisposeModel();
        }

        private void DisposeModel()
        {
            if (Model == null)
            {
                return;
            }

            Model.Damaged -= OnDamaged;
            Model.Died -= OnDied;
            Model.Changed -= OnChanged;
            Model.Dispose();
            Model = null;
        }

        private void OnDamaged(float amount)
        {
            Damaged?.Invoke(amount);
        }

        private void OnDied()
        {
            Died?.Invoke();
        }

        private void OnChanged(float current, float max)
        {
            Changed?.Invoke(current, max);
        }
    }
}
