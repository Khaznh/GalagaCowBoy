using System.IO;
using UnityEngine;
using vari;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class FlyFollowPath : State
{
    private EneState state = EneState.FlyToFormation;
    public int curisPointIndex = 0;
    private float reachDistance = 0.4f;
    private float distance = 9999;

    public FlyFollowPath(FSM fsm, Entity entity) : base(fsm, entity)
    {

    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit() 
    { 
        base.Exit(); 
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        MoveEnetyFollowPath();
    }

    private void MoveEnetyFollowPath()
    {

        if (curisPointIndex < ((EnemyAI)entity).path.curisPointList.Count)
        {
            Vector3 target = ((EnemyAI)entity).path.curisPointList[curisPointIndex];
            distance = Vector3.Distance(((EnemyAI)entity).rb.position, target);

            ((EnemyAI)entity).rb.MovePosition(
                Vector2.MoveTowards(((EnemyAI)entity).rb.position, target, ((EnemyAI)entity).enemySpeed * Time.fixedDeltaTime)
            );

            if (distance <= reachDistance)
            {
                curisPointIndex++;
            }
        }
        else
        {
            Vector3 formationPos = ((EnemyAI)entity).middleFormation.formationPos[((EnemyAI)entity).formationIndex];

            ((EnemyAI)entity).rb.MovePosition(
                Vector2.MoveTowards(((EnemyAI)entity).rb.position, formationPos, ((EnemyAI)entity).enemySpeed * Time.fixedDeltaTime)
            );

            if (Vector3.Distance(((EnemyAI)entity).rb.position, formationPos) <= reachDistance)
            {
                fsm.ChangeState(((EnemyAI)entity).enemyIdleState);
            }
        }
    }
}
