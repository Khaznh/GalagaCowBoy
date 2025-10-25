using UnityEngine;
using vari;

public class DamageCalculator : MonoBehaviour
{
    [SerializeField] protected BaseDamageDealer[] damageDealers;

    private void Awake()
    {
        damageDealers = GetComponents<BaseDamageDealer>();
    }
    public virtual void CalcDamage(int damage, DamageType damageType ,IDamagable damageTaken) 
    {
        foreach (var dama in damageDealers)
        {
            if (damageType == dama.Type)
            {
                dama.DealDamage(damage, damageTaken);
            }
        }
    }
}
