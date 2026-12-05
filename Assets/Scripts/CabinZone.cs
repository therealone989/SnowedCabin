using UnityEngine;

public class CabinZone : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        PlayerWarmth playerWarmth = other.GetComponent<PlayerWarmth>();

        if(playerWarmth != null )
        {
            playerWarmth.SetInside(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerWarmth playerWarmth = other.GetComponent<PlayerWarmth>();

        if(playerWarmth != null )
        {
            playerWarmth.SetInside(false);
        }
    }
}
