using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    public Color gizmoColor = Color.green;
    public List<Transform> pathObjectList = new List<Transform>();
    public List<Vector3> curisPointList = new List<Vector3>();

    [SerializeField, UnityEngine.Range(1,100)] private int lineProgess = 1;

    private Transform[] objArray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void GetCompo()
    {
        objArray = GetComponentsInChildren<Transform>();
        pathObjectList.Clear();

        foreach (var item in objArray)
        {
            if (item != this.transform)
            {
                pathObjectList.Add(item);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;

        GetCompo();

        curisPointList.Clear();

        for (int i = 0; i < pathObjectList.Count; i++)
        {
            Vector3 current = pathObjectList[i].position;

            if (i > 0)
            {
                Vector3 previous = pathObjectList[i - 1].position;
                Gizmos.DrawLine(previous, current);
                Gizmos.DrawWireSphere(current, 0.3f);
            }
        }

        Vector3 startPoint = pathObjectList[0].position;

        for (int i = 0; i < pathObjectList.Count - 2; i+=2)
        {
            for (int j = 0; j <= lineProgess; j++)
            {
                Vector3 movePoint = GetPoint(pathObjectList[i].position, pathObjectList[i + 1].position, pathObjectList[i + 2].position, j / (float) lineProgess);

                Gizmos.color = Color.red;
                Gizmos.DrawLine(startPoint, movePoint);

                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(startPoint, 0.1f);
                startPoint = movePoint;

                curisPointList.Add(startPoint);
            }
        }
    }

    private Vector3 GetPoint(Vector3 t0, Vector3 t1, Vector3 t2, float progress)
    {
        return Vector3.Lerp(Vector3.Lerp(t0, t1, progress), Vector3.Lerp(t1, t2, progress), progress);
    }
}
