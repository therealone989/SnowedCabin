using UnityEngine;
using UnityEngine.UI;

public class PWarmthUI : MonoBehaviour
{
    [SerializeField] private PlayerWarmth playerWarmth;
    [SerializeField] private Image warmthFill;

    private void OnEnable()
    {
        playerWarmth.OnWarmthChanged += UpdateWarmthUI;
    }

    private void OnDisable()
    {
        playerWarmth.OnWarmthChanged -= UpdateWarmthUI;
    }

    private void UpdateWarmthUI()
    {
        warmthFill.fillAmount = playerWarmth.GetWarmthNormalized();
    }

}
