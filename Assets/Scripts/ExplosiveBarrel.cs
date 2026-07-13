using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour, IDamageable
{
    public int PointValue { get; private set; } = 30;

    public bool TakeDamage(int damageAmount)
    {
        Debug.Log("Barrel Explodes for massive damage!");
        Destroy(gameObject);
        return true;
    }
}
