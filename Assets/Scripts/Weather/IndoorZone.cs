using UnityEngine;

public class IndoorZone : MonoBehaviour
{
    [SerializeField] private WeatherManager weatherManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            weatherManager.SetInDoors(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            weatherManager.SetInDoors(false);
        }
    }
}
