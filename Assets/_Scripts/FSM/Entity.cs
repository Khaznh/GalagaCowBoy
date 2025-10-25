using UnityEngine;

public class Entity : MonoBehaviour
{
    public Rigidbody2D rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
}
