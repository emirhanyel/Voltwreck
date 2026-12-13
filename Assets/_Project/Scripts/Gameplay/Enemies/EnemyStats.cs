using System;
using Game.Core.Stats;

namespace Game.Gameplay.Enemies
{
    /// <summary>One enemy's runtime stats, built from an <see cref="EnemyDefinitionSO"/>.</summary>
    public sealed class EnemyStats
    {
        public EnemyStats(float maxHealth, float moveSpeed, float acceleration, float contactDamage)
        {
            MaxHealth = new Stat(maxHealth);
            MoveSpeed = new Stat(moveSpeed);
            Acceleration = new Stat(acceleration);
            ContactDamage = new Stat(contactDamage);
        }

        /// <summary>Hit points.</summary>
        public Stat MaxHealth { get; }

        /// <summary>World units per second.</summary>
        public Stat MoveSpeed { get; }

        /// <summary>World units per second².</summary>
        public Stat Acceleration { get; }

        /// <summary>Damage per touch.</summary>
        public Stat ContactDamage { get; }

        /// <summary>Creates fresh stats (no modifiers) from the definition's base values.</summary>
        public static EnemyStats FromDefinition(EnemyDefinitionSO definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            return new EnemyStats(definition.MaxHealth, definition.MoveSpeed, definition.Acceleration, definition.ContactDamage);
        }
    }
}
