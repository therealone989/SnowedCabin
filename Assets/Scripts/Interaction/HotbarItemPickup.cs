using UnityEngine;

public class HotbarItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [SerializeField] private int amount = 1;

    private PlayerHotbar playerhotbar;
    void Start()
    {
        playerhotbar = FindFirstObjectByType<PlayerHotbar>();
    }

    public void Interact()
    {
        if (playerhotbar == null) return;

        int addedAmount = playerhotbar.AddItem(item, amount);

        amount -= addedAmount;

        if(amount <= 0)
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
