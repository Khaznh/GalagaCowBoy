using UnityEngine;

public class EnemyBulletFly : BulletFly
{
    protected override void Awake()
    {
        base.Awake();
        moveVector = Vector2.down;
    }
}
