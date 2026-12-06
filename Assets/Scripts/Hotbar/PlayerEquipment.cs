using System;
using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    [Serializable]
    public class EquipmentEntry
    {
        public ItemData item;
        public GameObject model;
    }

    [SerializeField] private PlayerHotbar playerHotbar;

    [SerializeField] private EquipmentEntry[] equipment;

    private void OnEnable()
    {
        playerHotbar.OnSlotChanged += UpdateEquipment;
        playerHotbar.OnHotbarChanged += UpdateEquipment;
    }

    private void OnDisable()
    {
        playerHotbar.OnSlotChanged -= UpdateEquipment;
        playerHotbar.OnHotbarChanged -= UpdateEquipment;
    }

    private void Start()
    {
        UpdateEquipment();
    }

    private void UpdateEquipment()
    {
        ItemData selectedItem = playerHotbar.GetSelectedItem();

        foreach (EquipmentEntry entry in equipment)
        {
            if (entry.model == null) continue;

            bool shouldEquip = selectedItem != null && entry.item == selectedItem;

            entry.model.SetActive(shouldEquip);
        }
    }
}
