using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HotbarSlotUI : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private GameObject highlight;
    [SerializeField] private TMP_Text amountText;

    public void UpdateSlot(HotbarSlot slot, bool isSelected)
    {
        highlight.SetActive(isSelected);

        if (slot.item == null || slot.amount <= 0)
        {
            itemIcon.enabled = false;
            itemIcon.sprite = null;
            amountText.text = "";

            return;
        }

        itemIcon.sprite = slot.item.icon;
        itemIcon.enabled = true;

        if (slot.item.stackable)
        {
            amountText.text = slot.amount.ToString();
        }
        else
        {
            amountText.text = "";
        }
    }
}