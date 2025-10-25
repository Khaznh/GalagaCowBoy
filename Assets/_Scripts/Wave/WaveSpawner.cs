using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public List<Wave> waves;
    public Wave currentWave;

    [SerializeField] private GameObject wave1Title;
    [SerializeField] private GameObject wave2Title;

    [SerializeField] private GameObject spawnPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //private IEnumerator SpawnEnemy()
    //{
    //    int currentWaveIndex = 0;

    //    while (currentWaveIndex >= waves.Count)
    //    {
    //        GameController.Instance.WinGame();
    //        yield break;
    //    }

    //    while (currentWaveIndex < waves.Count)
    //    {
    //        currentWave = waves[currentWaveIndex];
    //        float timer = 0;

    //        foreach (EneInWave enemyInWave in currentWave.EneInWaves)
    //        {
    //            yield return new WaitForSeconds(enemyInWave.timeSpawn - timer);
    //            timer = enemyInWave.timeSpawn;
    //            GameObject ene = PoolingObject.Instance.GetGameObjectToSpawn(enemyInWave.enemyPrefab);
    //            EnemyAI enemyAI = ene.GetComponent<EnemyAI>();
    //            EnemyHealth enemyHealth = ene.GetComponent<EnemyHealth>();

    //            ene.transform.position = spawnPoints.transform.position;
    //            enemyHealth.Init();
    //            enemyHealth.isDie = false;

    //            enemyAI.path = enemyInWave.path;
    //            enemyAI.middleFormation = enemyInWave.middleFormation;
    //            enemyAI.formationIndex = enemyInWave.formationIndex;
    //        }

    //        while (currentWave.enemyDie < currentWave.EneInWaves.Count)
    //        {
    //            yield return null;
    //        }

    //        currentWaveIndex++;
    //    }
        
    //}

    private IEnumerator SpawnEnemy()
    {
        int currentWaveIndex = 0;



        while (currentWaveIndex < waves.Count)
        {
            if (currentWaveIndex == 0)
            {
                wave1Title.SetActive(true);
            }
            else if (currentWaveIndex == 1)
            {
                wave2Title.SetActive(true);
            }
            currentWave = waves[currentWaveIndex];
            float timer = 0;

            foreach (EneInWave enemyInWave in currentWave.EneInWaves)
            {
                yield return new WaitForSeconds(enemyInWave.timeSpawn - timer);
                timer = enemyInWave.timeSpawn;

                GameObject ene = PoolingObject.Instance.GetGameObjectToSpawn(enemyInWave.enemyPrefab);
                EnemyAI enemyAI = ene.GetComponent<EnemyAI>();
                EnemyHealth enemyHealth = ene.GetComponent<EnemyHealth>();

                ene.transform.position = spawnPoints.transform.position;
                enemyHealth.Init();
                enemyHealth.isDie = false;

                enemyAI.path = enemyInWave.path;
                enemyAI.middleFormation = enemyInWave.middleFormation;
                enemyAI.formationIndex = enemyInWave.formationIndex;
            }

            while (currentWave.enemyDie < currentWave.EneInWaves.Count)
            {
                yield return null;
            }

            currentWaveIndex++;
        }
        GameController.Instance.WinGame();
    }
}
