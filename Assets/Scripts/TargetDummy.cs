using UnityEngine;

public class TargetDummy : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 30;
    public int PointValue { get; private set; } = 10;

    public bool TakeDamage(int damageAmount)
    {
        health -= damageAmount;
        Debug.Log("Target Dummy health:" + health);
        if (health <= 0)
        {
            Debug.Log("Target Dummy Destroyed!");
            Destroy(gameObject);
            return true;
        }
        else
        {
            return false;
        }
    }
}
