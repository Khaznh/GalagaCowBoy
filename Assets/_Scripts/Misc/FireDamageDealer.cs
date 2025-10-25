using UnityEngine;
using vari;

public class FireDamageDealer : BaseDamageDealer
{
    public override DamageType Type => DamageType.Fire;

    public override void DealDamage(int damage, IDamagable damageTaker)
    {
        damageTaker.TakeDamage(damage * 2);

        if (damageTaker.CurrentHealth <= 0)
        {
            damageTaker.Die();
        }
    }
}
