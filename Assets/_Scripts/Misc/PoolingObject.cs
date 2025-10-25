using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameObjectPool
{
    // chua source prefab
    public GameObject m_Source;

    // chua list pool cua prefab do
    public List<GameObject> m_Pools;

    public GameObjectPool(GameObject source)
    {
        m_Source = source;
        m_Pools = new List<GameObject>();
    }

    // sinh ra truoc
    public void Warm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var instance = GameObject.Instantiate(m_Source, Vector3.zero, Quaternion.identity);
            instance.transform.localScale = Vector3.one;

            instance.SetActive(false);
            // dua vao pool
            m_Pools.Add(instance);
        }
    }

    public GameObject Get()
    {
        var find = m_Pools.Find(t => !t.activeInHierarchy);
        if (find == null)
        {
            /// Tao moi pool
            find = GameObject.Instantiate(m_Source, Vector3.zero, Quaternion.identity);
            find.transform.localScale = Vector3.one;

            find.SetActive(false);
            // dua vao pool
            m_Pools.Add(find);
        }

        find.SetActive(true);
        return find;
    }
}

public sealed class PoolingObject : MonoBehaviour
{
    public static PoolingObject Instance;
    private List<GameObjectPool> m_ListPools;
    private void Awake()
    {
        // Tao singleton
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        //DontDestroyOnLoad(gameObject);
        Instance = this;

        m_ListPools = new List<GameObjectPool>();
    }

    public void Return(GameObject poolGameobject)
    {
        poolGameobject.SetActive(false);
    }


    public GameObject GetGameObjectToSpawn(GameObject gameObject)
    {
        //
        var find = m_ListPools.Find(t => t.m_Source == gameObject);
        if (find == null)
        {
            find = new GameObjectPool(gameObject);
            m_ListPools.Add(find);
            Debug.Log("Add" + gameObject.name);
        }

        return find.Get();
    }

    public GameObject Spawnn(GameObject gameObject, Transform p)
    {
        var go = GetGameObjectToSpawn(gameObject);
        go.transform.SetParent(p);
        return go;
    }

    public void ReturnObjectToPool(GameObject gameObject)
    {
        if (gameObject == null)
        {
            return;
        }

        gameObject.SetActive(false);
    }
}
