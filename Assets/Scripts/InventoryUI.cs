using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text scrapText;
    [SerializeField] private TMP_Text leatherText;
    [SerializeField] private TMP_Text partsText;

    private void Start()
    {
        UpdateUI();
    }

    private void OnEnable()
    {
        inventory.OnInventoryChanged += UpdateUI;
    }

    private void OnDisable()
    {
        inventory.OnInventoryChanged -= UpdateUI;
    }

    public void UpdateUI()
    {
        woodText.text = inventory.Wood.ToString();
        scrapText.text = inventory.Scrap.ToString();
        leatherText.text = inventory.Leather.ToString();
        partsText.text = inventory.Parts.ToString();
    }

}
