using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EneInWave
{
    public GameObject enemyPrefab;
    public float timeSpawn;
    public Path path;
    public MiddleFormation middleFormation;
    public int formationIndex;
}
