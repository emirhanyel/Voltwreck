using Game.Core.Pooling;
using UnityEngine;

namespace Game.UI.Popups
{
    /// <summary>Scene-level pool of <see cref="ScorePopup"/>s.</summary>
    [DisallowMultipleComponent]
    public sealed class ScorePopupPool : ComponentPool<ScorePopup>
    {
        [SerializeField] private ScorePopup _prefab;

        protected override ScorePopup Prefab => _prefab;

        protected override void OnCreated(ScorePopup instance)
        {
            instance.Bind(Pool);
        }
    }
}
