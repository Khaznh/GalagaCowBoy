using UnityEngine;

public class BrownEnemyAI : EnemyAI
{
    [SerializeField] public GameObject bulletPrefap;
    [SerializeField] public float bulletDifTime = 0.5f;

    protected override void Awake()
    {
        base.Awake();
        attackStage = new BrownEnemyAttack(fsm, this);
    }
}
