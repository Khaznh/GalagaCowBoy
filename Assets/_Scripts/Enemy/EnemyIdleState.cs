using UnityEngine;

public class EnemyIdleState : State
{
    public EnemyIdleState(FSM fsm, Entity entity) : base(fsm, entity)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Idle");
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        if (TimeInState() > ((EnemyAI)entity).enemyIdleTime)
        {
            if (((EnemyAI)entity).attackStage != null)
            {
                fsm.ChangeState(((EnemyAI)entity).attackStage);
            }
        }
    }
}
