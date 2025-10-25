using UnityEngine;

public class EnemyBulletCollider : MonoBehaviour
{
    private EnemyBulletTimeSpan bulletTimeSpan;

    private void Awake()
    {
        bulletTimeSpan = transform.GetComponentInChildren<EnemyBulletTimeSpan>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PoolingObject.Instance.Return(gameObject);
        }
    }
}
