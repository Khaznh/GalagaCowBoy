using UnityEngine;

public class DamageImpact : MonoBehaviour
{
    public GameObject impactGameObject;

    public GameObject SpawnImpact(Transform transform)
    {
        return PoolingObject.Instance.GetGameObjectToSpawn(impactGameObject);
    }
}
