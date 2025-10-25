using UnityEngine;

public interface IDamagable
{
    int MaxHealth { get; set; }
    int CurrentHealth { get; set; }

    void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
    }

    void Die();
}
