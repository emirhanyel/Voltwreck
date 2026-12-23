using UnityEngine;

namespace Game.UI.Upgrades
{
    /// <summary>Pure rules of the diamonds on an upgrade card: one per possible pick, filled for the owned ones.</summary>
    public static class StackPips
    {
        /// <summary>How many diamonds the card shows. None for an upgrade without a limit (0).</summary>
        public static int Count(int maxStacks)
        {
            return Mathf.Max(0, maxStacks);
        }

        /// <summary>Whether the diamond at a 0-based index stands for an owned upgrade.</summary>
        public static bool IsOwned(int index, int stacks)
        {
            return index < stacks;
        }
    }
}
