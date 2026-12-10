using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RabbitSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RabbitAI rabbitPrefab;
    [SerializeField] private Transform player;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawnDistance = 10f;
    [SerializeField] private float maxSpawnDistance = 20f;
    [SerializeField] private float despawnDistance = 35f;
    [SerializeField] private int maxRabbits = 5;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxSpawnAttempts = 10;
    
    [Header("Spawn Validation")]
    [SerializeField] private LayerMask noSpawnLayers;
    [SerializeField] private float spawnCheckRadius = 0.3f;
    
    private List<RabbitAI> activeRabbits = new List<RabbitAI>();
    private float spawnTimer;

    private void CleanUpRabbits()
    {
        for (int i = activeRabbits.Count - 1; i >= 0; i--)
        {
            RabbitAI rabbit = activeRabbits[i];

            if (rabbit == null || Vector3.Distance(rabbit.transform.position, player.position) > despawnDistance)
            {
                if (rabbit != null)
                {
                    Destroy(rabbit.gameObject);
                }

                activeRabbits.RemoveAt(i);
            }
        }
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized;

            float randomDistance = Random.Range(minSpawnDistance, maxSpawnDistance);

            Vector2 randomOffset = randomDirection * randomDistance;

            Vector3 targetPosition = player.position + new Vector3(randomOffset.x, 0f, randomOffset.y);

            if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                float distance = Vector3.Distance(hit.position, player.position);

                if (distance < minSpawnDistance || distance > maxSpawnDistance)
                {
                    continue;
                }
                if(Physics.CheckSphere(hit.position, spawnCheckRadius, noSpawnLayers, QueryTriggerInteraction.Collide))
                {
                    continue;
                }
                spawnPosition = hit.position;
                return true;
            }
        }
        spawnPosition = Vector3.zero;
        return false;
    }

    private void SpawnRabbit()
    {
        
    }
}