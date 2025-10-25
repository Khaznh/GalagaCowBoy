using UnityEngine;
using vari;

public class NormalDamageDealer : BaseDamageDealer
{
    public override DamageType Type => DamageType.Normal;

    public override void DealDamage(int damage, IDamagable damageTaker)
    {
        damageTaker.TakeDamage(damage);

        if (damageTaker.CurrentHealth <= 0)
        {
            damageTaker.Die();
        }
    }
}
