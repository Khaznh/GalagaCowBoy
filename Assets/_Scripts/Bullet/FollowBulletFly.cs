using UnityEngine;

public class FollowBulletFly : MonoBehaviour
{
    Vector2 moveVec = Vector2.up;

    private Transform enemyTransform;
    private Rigidbody2D rid;
    private float bulletSpeed = 20f;

    private void OnEnable()
    {
        enemyTransform = null;
    }

    private void Awake()
    {
        rid = transform.parent.GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (enemyTransform == null)
        {
            rid.MovePosition(rid.position + moveVec * Time.deltaTime * bulletSpeed);
            return;
        }

        Vector2 direction = (enemyTransform.position - transform.position).normalized;
        rid.MovePosition(rid.position + direction * Time.deltaTime * bulletSpeed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (enemyTransform == null)
            {
                enemyTransform = collision.transform;
            }
        }
    }
}
