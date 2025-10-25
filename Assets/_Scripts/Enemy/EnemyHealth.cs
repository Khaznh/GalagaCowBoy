using System.Collections;
using UnityEngine;
using vari;

public class EnemyHealth : MonoBehaviour, IDamagable
{
    public int MaxHealth { get; set; } = 10;
    public int CurrentHealth
    {
        get => currentHealth;
        set => currentHealth = value;
    }

    [SerializeField] private GameObject buff;

    [SerializeField] private PlayerScore playerScore;
    [SerializeField] private int diePoint = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private GameObject diePrefap;
    [SerializeField] private HealthBar healthBar;

    private WaveSpawner waveSpawner;
    private DamageCalculator damageCalculator;
    private DamageImpact damageImpact;
    
    public bool isDie = false;

    private void Awake()
    {
        waveSpawner = GameObject.Find("WaveSpawner").GetComponent<WaveSpawner>();
        damageCalculator = transform.Find("EnemyDamageCalculation").GetComponent<DamageCalculator>();
        CurrentHealth = MaxHealth;
        healthBar = transform.GetComponentInChildren<HealthBar>();
        damageImpact = transform.GetComponentInChildren<DamageImpact>();
        playerScore = GameObject.Find("PlayerScore").GetComponent<PlayerScore>();
    }

    private void Start()
    {
        healthBar.SetMaxHealth(MaxHealth);
    }

    private void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            SpawnImpact(collision);
            damageCalculator.CalcDamage(1, DamageType.Normal, this);
        }

        if (collision.CompareTag("Player"))
        {
            damageCalculator.CalcDamage(9999, DamageType.Normal, this);
        }
    }

    public void Init()
    {
        CurrentHealth = MaxHealth;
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
        if (isDie)
        {
            return;
        }
        GameObject explosive = Instantiate(diePrefap, transform.position, Quaternion.identity);
        Destroy(explosive, 0.7f);
        float buffChance = Random.Range(0, 100);
        if (buffChance > 75)
        {
            Instantiate(buff, transform.position, Quaternion.identity);
        }

        gameObject.SetActive(false);

        playerScore.score += 100;
        waveSpawner.currentWave.enemyDie++;
        isDie = true;
    }
}
