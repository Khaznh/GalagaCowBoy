using UnityEngine;

public class RedEnemyAttack : State
{
    private Vector3 orginPos;
    private Vector2 tagetPos;

    private float distance = 0.4f;
    private bool isReturn = false;

    public RedEnemyAttack(FSM fsm, Entity entity) : base(fsm, entity)
    {
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

    }

    public override void UpdatePhysic()
    {
        base.UpdatePhysic();

        if (!isReturn)
        {
            GoForPlayer();
        } else
        {
            GoBack();
            if (Vector2.Distance(((EnemyAI)entity).rb.position, orginPos) < distance)
            {
                fsm.ChangeState(((EnemyAI)entity).enemyIdleState);
            }
        }
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Attack state");
        orginPos = ((EnemyAI)entity).rb.position;
        tagetPos = new Vector2(((EnemyAI)entity).rb.position.x, -5);
    }

    private void GoForPlayer()
    {
        ((EnemyAI)entity).rb.MovePosition(Vector2.MoveTowards(((EnemyAI)entity).rb.position, tagetPos, ((EnemyAI)entity).enemyAttackSpeed * Time.fixedDeltaTime));

        if (Vector2.Distance(((EnemyAI)entity).rb.position, tagetPos) < distance)
        {
            isReturn = true;
        }
    }

    private void GoBack()
    {
        ((EnemyAI)entity).rb.MovePosition(Vector2.MoveTowards(((EnemyAI)entity).rb.position, orginPos, ((EnemyAI)entity).enemyAttackSpeed * Time.fixedDeltaTime));

        if (Vector2.Distance(((EnemyAI)entity).rb.position, orginPos) < distance)
        {
            isReturn = false;
        }
    }
}
