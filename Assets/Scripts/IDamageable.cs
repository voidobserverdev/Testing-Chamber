public interface IDamageable
{
    bool TakeDamage(int damageAmount);

    int PointValue { get; }
}
