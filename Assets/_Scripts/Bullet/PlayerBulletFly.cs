using UnityEngine;

public class PlayerBulletFly : BulletFly
{
    protected override void Awake()
    {
        base.Awake();
        moveVector = Vector3.up;
    }
}
