using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private float enemyAttackRecharge = 1f;
    [SerializeField] private float flashingTime = 0.1f;
    [SerializeField] private GameObject bulletContainer;

    private List<Transform> attackPoints = new();
    private List<GameObject> flashinGO = new();

    private void Awake()
    {
        foreach (Transform t in transform)
        {
            if (t.gameObject.activeSelf)
            {
                attackPoints.Add(t);
            } else
            {
                flashinGO.Add(t.gameObject);
            }
        }

        bulletContainer = GameObject.Find("BulletCointainer");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(AttackCourotine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator AttackCourotine()
    {
        while (true)
        {
            yield return new WaitForSeconds(enemyAttackRecharge);
            Attack();
            FlashingTrue();
            yield return new WaitForSeconds(flashingTime);
            FlashingFalse();
        }
    }

    private void Attack()
    {
        foreach (Transform t in attackPoints)
        {
            GameObject bullet = PoolingObject.Instance.GetGameObjectToSpawn(enemyBullet);
            bullet.transform.position = t.position;
            bulletContainer.transform.parent = transform.transform;
        }
    }

    private void FlashingTrue()
    {
        foreach(GameObject t in flashinGO)
        {
            t.SetActive(true);
        }
    }

    private void FlashingFalse()
    {
        foreach(GameObject t in flashinGO)
        {
            t.SetActive(false);
        }
    }
}
