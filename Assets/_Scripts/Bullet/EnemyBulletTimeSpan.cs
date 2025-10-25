using System;
using System.Collections;
using UnityEngine;

public class EnemyBulletTimeSpan : MonoBehaviour
{
    [SerializeField] private float enemyFloatTimespan = 3f;
    private EnemyAttack enemyAttack;

    public void Init(EnemyAttack enemyAttack)
    {
        this.enemyAttack = enemyAttack;
        StartCoroutine(StopCountine());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator StopCountine()
    {
        yield return new WaitForSeconds(enemyFloatTimespan);
        ReturnToPool();
    }

    public void ReturnToPool()
    {
        PoolingObject.Instance.Return(transform.parent.gameObject);
    }
}
