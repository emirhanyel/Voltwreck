namespace Game.Gameplay.Upgrades
{
    /// <summary>What an upgrade does when picked. Saved in assets by number: add new ones at the end.</summary>
    public enum UpgradeEffectKind
    {
        /// <summary>Changes a stat for the rest of the run.</summary>
        StatModifier = 0,

        /// <summary>Restores HP once.</summary>
        Heal = 1,
    }
}
