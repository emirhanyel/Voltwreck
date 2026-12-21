using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Upgrades
{
    /// <summary>The upgrades that can appear in a run, and how many are offered at a time.</summary>
    [CreateAssetMenu(fileName = "UpgradeSet", menuName = "Voltwreck/Upgrade Set")]
    public sealed class UpgradeSetSO : ScriptableObject
    {
        [SerializeField] private UpgradeDefinitionSO[] _upgrades = new UpgradeDefinitionSO[0];

        [Tooltip("Cards per offer. The upgrade screen has room for 3.")]
        [SerializeField, Range(1, 3)] private int _offerSize = 3;

        /// <summary>Cards per offer.</summary>
        public int OfferSize => _offerSize;

        /// <summary>The upgrades without empty slots (which are logged). Allocates: call once at load.</summary>
        public List<UpgradeDefinitionSO> CreateList()
        {
            var list = new List<UpgradeDefinitionSO>(_upgrades.Length);
            for (int i = 0; i < _upgrades.Length; i++)
            {
                if (_upgrades[i] != null)
                {
                    list.Add(_upgrades[i]);
                }
                else
                {
                    Debug.LogError($"{nameof(UpgradeSetSO)} '{name}' has an empty slot at index {i}; it is skipped.", this);
                }
            }

            return list;
        }
    }
}
