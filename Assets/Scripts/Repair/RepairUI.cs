using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class RepairUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerRepair playerRepair;
    [SerializeField] private PlayerInventory playerInventory;

    [Header("UI")]
    [SerializeField] private GameObject repairPanel;
    [SerializeField] private TMP_Text objectNameText;
    [SerializeField] private TMP_Text conditionText;
    [SerializeField] private TMP_Text scrapText;
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private Image progressFill;

    private void LateUpdate()
    {
        Repairable target = playerRepair.CurrentTarget;
        if (target == null ||
            (target.IsFullyRepaired && target.HideUIWhenRepaired))
        {
            repairPanel.SetActive(false);
            return;
        }
        repairPanel.SetActive(true);
        objectNameText.text = target.ObjectName;
        conditionText.text = $"{playerRepair.DisplayedCondition:F0}%";
        progressFill.fillAmount = playerRepair.DisplayedCondition / 100f;
        scrapText.text = "Available Scrap: " + playerInventory.Scrap;

        if (target.IsFullyRepaired)
        {
            interactionText.text = "Fully Repaired";
        }
        else if (playerInventory.Scrap == 0)
        {
            interactionText.text = "Not enough scraps";
        }
        else if (playerRepair.IsRepairing)
        {
            interactionText.text = "Repairing...";
        }
        else
        {
            interactionText.text = "Hold [E] to repair";
        }
    }
}
