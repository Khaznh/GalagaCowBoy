using UnityEngine;
using vari;

public abstract class BaseDamageDealer : MonoBehaviour
{
    public abstract DamageType Type { get; }

    public virtual void DealDamage(int damage, IDamagable damageTaker)
    {
        damageTaker.TakeDamage(damage);
    }
}
