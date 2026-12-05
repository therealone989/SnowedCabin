using UnityEngine;

public class SnowFollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float heightOffset = 10f;
    [SerializeField] private WeatherManager weatherManager;
    private void LateUpdate()
    {
        float windSpeed = weatherManager.CurrentWindSpeed;
        float fallSpeed = weatherManager.CurrentFallSpeed;

        float fallTime = heightOffset / Mathf.Max(fallSpeed, 0.01f);
        float windOffset = windSpeed * fallTime;

        transform.position = player.position + Vector3.up * heightOffset - Vector3.right * windOffset;
    }
}
