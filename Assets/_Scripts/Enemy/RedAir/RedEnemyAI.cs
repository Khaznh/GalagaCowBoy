using UnityEngine;

public class RedEnemyAI : EnemyAI
{
    protected override void Awake()
    {
        base.Awake();
        attackStage = new RedEnemyAttack(fsm,this);
    }
}
