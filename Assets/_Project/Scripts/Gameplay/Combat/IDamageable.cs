namespace Game.Gameplay.Combat
{
    /// <summary>Anything a projectile can damage. Put the implementing component on the object with the collider.</summary>
    public interface IDamageable
    {
        void TakeDamage(float amount);
    }
}
