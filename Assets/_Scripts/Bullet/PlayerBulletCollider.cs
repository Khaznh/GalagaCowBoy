using UnityEngine;

public class PlayerBulletCollider : MonoBehaviour
{
    private BulletTimeSpan bulletTimeSpan;

    private void Awake()
    {
        bulletTimeSpan = transform.GetComponentInChildren<BulletTimeSpan>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            PoolingObject.Instance.Return(gameObject);
        }
    }
}
