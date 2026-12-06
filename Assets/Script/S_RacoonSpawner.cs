using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

[System.Serializable]
public class RacoonSpawner
{
    [SerializeField] public GameObject RacoonSpawnerGameObject;
    [SerializeField] public bool canSpawnHere = false;
}

[System.Serializable]
public class WaveSpawnableRacoon
{
    [SerializeField] public GameObject RacoonPrefab;
    [SerializeField] [Range(0,100)] public int SpawnPercentile;
}


public class S_RacoonSpawner : MonoBehaviour
{
    [SerializeField] public List<RacoonSpawner> Spawners;
    
    [SerializeField] public List<WaveSpawnableRacoon> RacoonsType;
    
    [SerializeField] public float TimeBetweenSpawns = 5.0f;
    
    [SerializeField] public int totalOfRacoonToSpawn = 10;
    
    [SerializeField] public GameObject endMenuref;
    
    private int totalOfRacoon = 0;
    private int ExitedRacoon = 3;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        totalOfRacoon =  totalOfRacoonToSpawn;
        
        CheckRacoonSpawnTypePercentile();
        
        SpawnRacoon();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CheckRacoonSpawnTypePercentile()
    {
        int RacoonSpawnPercentile = 0;
        for (int i = 0; i < RacoonsType.Count; i++)
        {
            RacoonSpawnPercentile += RacoonsType[i].SpawnPercentile;
        }

        if (RacoonSpawnPercentile == 100)
        {
            print("Racoon Spawn percentile is 100");
            return;
        }
        print("not enough or too much percentile to have good  spawn, it is " + RacoonSpawnPercentile);
    }

    private void SpawnRacoon()
    {
        if (totalOfRacoonToSpawn <= 0)
        {
            //Wave finished, need to go to next level
            return;
        }
        
        int currentSpawnPercentile = 0;
        int randomRacoonSpawnNumber = Random.Range(1, 101);
        for (int i = 0; i < RacoonsType.Count; i++)
        {
            if (RacoonsType[i].SpawnPercentile == 0)
            {
                print("break as enemy spawn percentile is 0");
                break ;
            }
            
            if (currentSpawnPercentile + 1 <= randomRacoonSpawnNumber && currentSpawnPercentile + RacoonsType[i].SpawnPercentile >= randomRacoonSpawnNumber)
            {
                List<int> possibleSpawner = new List<int>();
                for (int j = 0; j < Spawners.Count; j++)
                {
                    if (Spawners[j].canSpawnHere)
                    {
                        possibleSpawner.Add(j);
                    }
                }
                int randomSpawner = Random.Range(0, possibleSpawner.Count);
                GameObject racoons = Instantiate(RacoonsType[i].RacoonPrefab, Spawners[possibleSpawner[randomSpawner]].RacoonSpawnerGameObject.transform.position, Spawners[possibleSpawner[randomSpawner]].RacoonSpawnerGameObject.transform.rotation);
                racoons.GetComponent<S_EnemyMovement>().extractionPoint = Spawners[possibleSpawner[randomSpawner]].RacoonSpawnerGameObject.transform;
                racoons.GetComponent<S_EnemyMovement>()._racoonSpawner = this;
                totalOfRacoonToSpawn -= 1;
                Invoke(nameof(SpawnRacoon), TimeBetweenSpawns);
                return;
            }
            currentSpawnPercentile += RacoonsType[i].SpawnPercentile;
        }
    }

    public void RemoveRacoonForWin()
    {
        totalOfRacoon -= 1;
        if (totalOfRacoon <= 0)
        {
            print("Make player win by defeating all racoons");
            Time.timeScale = 0.5f;
            Invoke(nameof(HasWon), 1.0f);
        }
    }

    public void LoseRacoon()
    {
        ExitedRacoon -= 1;
        if (ExitedRacoon <= 0)
        {
            print("Make player lose");
            Time.timeScale = 0.5f;
            Invoke(nameof(HasLost), 1.0f);
        }
    }

    private void HasLost()
    {
        endMenuref.GetComponent<S_GameEndMenu>().hasWon = false;
        endMenuref.SetActive(true);
    }

    private void HasWon()
    {
        endMenuref.GetComponent<S_GameEndMenu>().hasWon = true;
        endMenuref.SetActive(true);
    }
}
