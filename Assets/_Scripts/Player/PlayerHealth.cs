using System.Collections;
using TMPro;
using UnityEngine;
using vari;

public class PlayerHealth : MonoBehaviour, IDamagable
{
    [SerializeField] private GameObject diePrefap;
    [SerializeField] private TextMeshProUGUI lifeUI;

    private int life = 3;
    public int MaxHealth { get; set; } = 10;
    public int CurrentHealth
    {
        get => currentHealth;
        set => currentHealth = value;
    }

    [SerializeField] private int currentHealth;
    [SerializeField] private HealthBar healthBar;

    private DamageImpact damageImpact;
    private DamageCalculator damageCalculator;
    private float impactTime = 0.1f;

    private void Awake()
    {
        damageCalculator = transform.Find("PlayerDamageCalculation").GetComponent<DamageCalculator>();
        CurrentHealth = MaxHealth;
        damageImpact = transform.GetComponentInChildren<DamageImpact>();
    }

    private void Start()
    {
        healthBar.SetMaxHealth(CurrentHealth);
    }

    private void Update()
    {
        lifeUI.text = life + " x";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            SpawnImpact(collision);
            damageCalculator.CalcDamage(1,DamageType.Normal,this);
        }

        if (collision.CompareTag("Enemy"))
        {
            damageCalculator.CalcDamage(9999, DamageType.Normal, this);
        }
    }

    private void SpawnImpact(Collider2D collision)
    {
        GameObject impact = PoolingObject.Instance.GetGameObjectToSpawn(damageImpact.impactGameObject);

        impact.transform.position = collision.transform.position;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        healthBar.SetCurrentHealth(CurrentHealth);
    }

    public void Die()
    {
        if (life > 0)
        {
            life--;
            CurrentHealth = MaxHealth;
            return;
        }
        GameObject explosive = Instantiate(diePrefap, transform.position, Quaternion.identity);
        Destroy(explosive,0.7f);
        gameObject.SetActive(false);

        GameController.Instance.LoseGame();
    }
}
