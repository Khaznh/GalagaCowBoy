using System.Collections;
using UnityEngine;

public class BulletTimeSpan : MonoBehaviour
{
    [SerializeField] private float timeSpan = 4f;
    private PlayerAttack playerAttack;
    private float timeer = 0;

    public void Init(PlayerAttack playerAttack)
    {
        this.playerAttack = playerAttack;
        timeer = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeer >= timeSpan)
        {
            ReturnToPool();
        }
        timeer += Time.deltaTime;
    }


    public void ReturnToPool()
    {
        PoolingObject.Instance.Return(transform.parent.gameObject);
    }
}
