using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private PlayerHotbar playerHotbar;
    [SerializeField] private HotbarSlotUI[] slotUIs;

    private void OnEnable()
    {
        playerHotbar.OnSlotChanged += UpdateUI;
        playerHotbar.OnHotbarChanged += UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnDisable()
    {
        playerHotbar.OnSlotChanged -= UpdateUI;
        playerHotbar.OnHotbarChanged -= UpdateUI;
    }

    private void UpdateUI()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            HotbarSlot slot = playerHotbar.GetSlot(i);

            bool isSelected = i == playerHotbar.SelectedSlot;

            slotUIs[i].UpdateSlot(slot, isSelected);
        }
    }
}