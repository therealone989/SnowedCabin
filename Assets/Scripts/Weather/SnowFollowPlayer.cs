using UnityEngine;

public class SnowFollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float heightOffset = 15f;

    private void LateUpdate()
    {
        transform.position = player.position + Vector3.up * heightOffset;
    }
}
