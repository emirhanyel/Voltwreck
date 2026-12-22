using System;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Pure rule for how many summons fit under the cap on living ones.</summary>
    public static class SummonCap
    {
        /// <param name="living">Summons alive now.</param>
        /// <param name="cap">Most summons alive at once.</param>
        /// <param name="wanted">How many the attack would summon.</param>
        /// <returns>How many to summon, 0 to <paramref name="wanted"/>.</returns>
        public static int Allowed(int living, int cap, int wanted)
        {
            return Math.Max(0, Math.Min(wanted, cap - living));
        }
    }
}
