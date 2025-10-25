using UnityEngine;

public class BulletFly : MonoBehaviour
{
    [SerializeField] private float bulletSpeed = 1f;

    protected Vector2 moveVector = Vector2.zero;
    private Rigidbody2D rb;

    protected virtual void Awake()
    {
        rb = transform.parent.GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        MoveBullet();
    }

    private void MoveBullet()
    {
        rb.MovePosition(rb.position + moveVector * Time.fixedDeltaTime * bulletSpeed);
    }
}
