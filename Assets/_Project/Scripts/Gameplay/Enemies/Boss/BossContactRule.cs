namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Pure rule: how much touching the boss hurts in each state.</summary>
    public static class BossContactRule
    {
        /// <summary>
        /// The dash damage while dashing, nothing while it recovers (a dash that hit leaves the boss standing on the
        /// player, who would pay twice), the normal contact damage otherwise.
        /// </summary>
        public static float Damage(BossState state, float contactDamage, float dashDamage)
        {
            switch (state)
            {
                case BossState.Dash:
                    return dashDamage;

                case BossState.Recover:
                    return 0f;

                default:
                    return contactDamage;
            }
        }
    }
}
