using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MiddleFormation : MonoBehaviour
{
    [SerializeField] private int xNumber = 3;
    [SerializeField] private int yNumber = 2;

    [SerializeField] private float xDis = 1f;
    [SerializeField] public List<Vector3> formationPos = new();
    private float xOffset;
    private float yOffset = 1f;

    private void OnDrawGizmos()
    {
        formationPos.Clear();
        CalcOffset();

        int t = 0;

        for (int i = 0; i < xNumber; i++)
        {
            for (int j = 0; j < yNumber; j++)
            {
                Vector3 pos = new Vector3(transform.position.x - xOffset * i, transform.position.y - yOffset * j, 0);

                Handles.Label(pos, t.ToString());
                formationPos.Add(pos);
                t++;
            }
        }
    }

    private void CalcOffset()
    {
        xOffset = (Camera.main.ViewportToWorldPoint(new Vector2(1,1)).x * 2 - (xDis * 2))/ (xNumber-1);
    }
}
