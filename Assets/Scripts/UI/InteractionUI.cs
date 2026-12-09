using System;
using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerRepair playerRepair;
    
    [Header("UI")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text objectNameText;
    [SerializeField] private TMP_Text interactionText;

    private bool IsRepairUIVisible()
    {
        Repairable target = playerRepair.CurrentTarget;

        if (target == null)
        {
            return false;
        }

        return !target.IsFullyRepaired || !target.HideUIWhenRepaired;
    }


    private void LateUpdate()
    {
        if (IsRepairUIVisible())
        {
            interactionPanel.SetActive(false);
            return;
        }

        if (playerInteraction.CurrentInteractable is IInteractionPrompt prompt)
        {
            interactionPanel.SetActive(true);
            interactionText.text = prompt.InteractionPrompt;
            objectNameText.text = prompt.InteractionName;
        }
        else
        {
            interactionPanel.SetActive(false);
        }
    }
}
