using UnityEngine;

public class ReturnItself : MonoBehaviour
{
    [SerializeField] private float returnTime = 0.1f;

    private float timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < returnTime)
        {
            timer += Time.deltaTime;
        }
        else
        {
            PoolingObject.Instance.Return(gameObject);
            timer = 0;
        }
    }
}
