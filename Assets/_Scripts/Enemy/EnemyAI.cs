using UnityEngine;

public class EnemyAI : Entity
{
    public FSM fsm;

    public Path path;
    public MiddleFormation middleFormation;
    public int formationIndex;

    public float enemySpeed = 2f;
    public float enemyIdleTime = 3f;
    public float enemyAttackSpeed = 10f;

    public FlyFollowPath flyFollowPath;
    public EnemyIdleState enemyIdleState;
    public State attackStage;

    private void OnEnable()
    {
        flyFollowPath.curisPointIndex = 0;
        fsm.Init(flyFollowPath);
    }

    protected override void Awake()
    {
        base.Awake();

        fsm = new FSM();
        flyFollowPath = new FlyFollowPath(fsm,this);
        enemyIdleState = new EnemyIdleState(fsm, this);

        fsm.Init(flyFollowPath);
    }

    private void Update()
    {
        fsm.curentState.UpdateLogic();
    }

    private void FixedUpdate()
    {
        fsm.curentState.UpdatePhysic();
    }
}
