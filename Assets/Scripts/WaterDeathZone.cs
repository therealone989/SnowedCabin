using UnityEngine;

public class WaterDeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null) return;

        if (playerHealth.IsDead) return;

        playerHealth.TakeDamage(float.MaxValue);
    }
}