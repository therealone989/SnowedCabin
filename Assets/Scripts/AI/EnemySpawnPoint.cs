using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private SnowmanAI enemyPrefab;
    [SerializeField] private float activationDistance = 45f;

    private bool hasSpawnedToday;
    private SnowmanAI activeEnemy;
    
    public void TrySpawn(Transform player)
    {
        if (player == null) return;

        if (hasSpawnedToday || activeEnemy != null)
        {
            return;
        }

        float sqrDistance = (player.position - transform.position).sqrMagnitude;
        float sqrActivationDistance = activationDistance * activationDistance;

        if (sqrDistance <= sqrActivationDistance)
        {
            activeEnemy = Instantiate(
                enemyPrefab,
                transform.position,
                transform.rotation
            );

            activeEnemy.Initialize(player);

            hasSpawnedToday = true;
        }
    }

    public void ResetForNewDay()
    {
        hasSpawnedToday = false;
    }
    
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}