using UnityEngine;

public class PlayerConsumable : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHotbar playerHotbar;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Healing Settings")]
    [SerializeField] private float healAmount = 25f;

    public bool TryUseConsumable()
    {
        ItemData selectedItem = playerHotbar.GetSelectedItem();

        if (selectedItem == null) return false;

        if (selectedItem.itemType != ItemType.Consumable)
            return false;

        if (playerHealth.IsDead) return false;

        if (playerHealth.GetHealthNormalized() >= 1f)
            return false;

        if (!playerHotbar.RemoveSelectedItem(1))
            return false;

        playerHealth.Heal(healAmount);

        return true;
    }
}