using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Spins this object at a constant speed. Put it on a child with only a sprite.</summary>
    /// <remarks>
    /// Sets the world rotation, after <see cref="EnemyFacing"/> has turned the parent in Update, so turning
    /// doesn't speed the spin up or slow it down. Uses scaled time, so it stops while paused.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class BladeSpin : MonoBehaviour
    {
        [SerializeField] private float _degreesPerSecond = 360f;

        private float _angle;

        private void LateUpdate()
        {
            _angle = SpinMath.Advance(_angle, _degreesPerSecond, Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, 0f, _angle);
        }
    }
}
