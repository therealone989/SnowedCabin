using UnityEngine;

public class ResourceSpawnArea : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private GameObject woodPrefab;
    [SerializeField] private GameObject scrapPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 15f;
    [SerializeField] private int woodAmount = 8;
    [SerializeField] private int scrapAmount = 2;
    [SerializeField] private float maxSlope = 30f;

    [ContextMenu("Generate Resources")]
    private void GenerateResources()
    {
        SpawnResources(woodPrefab, woodAmount);
        SpawnResources(scrapPrefab, scrapAmount);
    }
    
    [ContextMenu("Clear Resources")]
    private void ClearResources()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }
    private Vector3 GetRandomPosition()
    {
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;

        Vector3 position = transform.position + new Vector3(randomOffset.x, 0f, randomOffset.y);

        position.y = terrain.SampleHeight(position) + terrain.transform.position.y;

        return position;
    }
    
    private void SpawnResources(GameObject prefab, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 position = GetRandomPosition();

            Quaternion rotation = Quaternion.Euler(
                0f, Random.Range(0f, 360f), 0f
            ) * prefab.transform.rotation;

            Instantiate(prefab, position, rotation, transform);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}