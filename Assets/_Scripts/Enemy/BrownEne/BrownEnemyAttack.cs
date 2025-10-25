using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrownEnemyAttack : State
{
    private GameObject bulletContainer;
    private GameObject attackTransContainer;
    private GameObject flashingOB;
    private GameObject spawnBulletOB;
    public BrownEnemyAttack(FSM fsm, Entity entity) : base(fsm, entity)
    {
    }

    public override void Enter()
    {
        base.Enter();
        attackTransContainer = ((EnemyAI)entity).transform.Find("EnemyAttack").gameObject;
        bulletContainer = GameObject.Find("BulletCointainer");
        flashingOB = attackTransContainer.transform.Find("Flashing").gameObject;
        spawnBulletOB = attackTransContainer.transform.Find("AttackPoint").gameObject;
        flashingOB.SetActive(false);

        ((BrownEnemyAI)entity).StartCoroutine(AttackCourotine());
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
    }

    private void Attack()
    {
        GameObject bulletEne = PoolingObject.Instance.GetGameObjectToSpawn(((BrownEnemyAI)entity).bulletPrefap);
        bulletEne.transform.position = spawnBulletOB.transform.position;
    }

    private IEnumerator AttackCourotine()
    {
        Attack();
        flashingOB.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        flashingOB.SetActive(false);

        yield return new WaitForSeconds(((BrownEnemyAI)entity).bulletDifTime);
        Attack();
        flashingOB.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        flashingOB.SetActive(false);

        yield return new WaitForSeconds(((BrownEnemyAI)entity).bulletDifTime);
        Attack();
        flashingOB.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        flashingOB.SetActive(false);

        fsm.ChangeState(((EnemyAI)entity).enemyIdleState);
    }
}
