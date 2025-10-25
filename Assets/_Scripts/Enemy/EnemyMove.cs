using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [SerializeField] private float enemySpeed = 1f;

    [SerializeField] public Path path;
    [SerializeField] public MiddleFormation middleFormation;
    [SerializeField] public int formationIndex;
    
    private int curisPointIndex = 0;
    private float reachDistance = 0.4f;
    private float distance;
    private Rigidbody2D rb;

    private void Awake()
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
        MoveEnemy();
    }

    private void MoveEnemy()
    {
        distance = Vector3.Distance(transform.position, path.curisPointList[curisPointIndex]);
        rb.MovePosition(Vector2.MoveTowards(rb.position, path.curisPointList[curisPointIndex], enemySpeed * Time.fixedDeltaTime));

        if (distance <= reachDistance)
        {
            curisPointIndex++;
        }

        if (curisPointIndex >= path.curisPointList.Count - 1)
        {
            rb.MovePosition(Vector2.MoveTowards(rb.position, middleFormation.formationPos[formationIndex], enemySpeed * Time.fixedDeltaTime));
        }
    }
}
