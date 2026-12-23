using Game.Core.Pooling;
using UnityEngine;

namespace Game.UI.Results
{
    /// <summary>Pool of <see cref="ConfettiPiece"/>s inside the victory panel.</summary>
    [DisallowMultipleComponent]
    public sealed class ConfettiPool : ComponentPool<ConfettiPiece>
    {
        [Tooltip("An inactive piece in the scene that is copied; it needs no prefab asset.")]
        [SerializeField] private ConfettiPiece _template;

        protected override ConfettiPiece Prefab => _template;

        protected override void OnCreated(ConfettiPiece instance)
        {
            instance.Bind(Pool);
        }
    }
}
