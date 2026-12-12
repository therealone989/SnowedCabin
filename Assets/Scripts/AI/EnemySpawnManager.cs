using System;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private EnemySpawnPoint[] spawnPoints;
    [SerializeField] private DayNightCycle dayNightCycle;
    [Header("Spawn Settings")]
    [SerializeField] private float checkInterval = 0.5f;

    private float checkTimer;
     
    private void OnEnable()
    {
        dayNightCycle.OnNewDay += ResetAllSpawnPoints;
    }

    private void OnDisable()
    {
        dayNightCycle.OnNewDay -= ResetAllSpawnPoints;
    }
    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        checkTimer += Time.deltaTime;
        if (checkTimer >= checkInterval)
        {
            CheckSpawnPoints();
            checkTimer = 0f;
        }
    }

    private void CheckSpawnPoints()
    {
        foreach (EnemySpawnPoint spawnPoint in spawnPoints)
        {
            spawnPoint.TrySpawn(player);
        }
    }
    
    private void ResetAllSpawnPoints()
    {
        foreach (EnemySpawnPoint spawnPoint in spawnPoints)
        {
            spawnPoint.ResetForNewDay();
        }
    }
}