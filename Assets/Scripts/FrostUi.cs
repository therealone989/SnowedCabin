using UnityEngine;
using UnityEngine.UI;

public class FrostUi : MonoBehaviour
{
    [SerializeField] private PlayerWarmth playerWarmth;
    [SerializeField] private Image frostOverlay;

    private Material frostMaterial;

    private void Awake()
    {
        frostMaterial = new Material(frostOverlay.material);
        frostOverlay.material = frostMaterial;
    }

    private void OnEnable()
    {
        playerWarmth.OnWarmthChanged += UpdateFrost;
    }

    private void Start()
    {
        UpdateFrost();
    }

    private void OnDisable()
    {
        playerWarmth.OnWarmthChanged -= UpdateFrost;
    }

    private void UpdateFrost()
    {
        float frostValue = 1f - playerWarmth.GetWarmthNormalized();

        frostMaterial.SetFloat("_Value", frostValue);
    }

    private void OnDestroy()
    {
        Destroy(frostMaterial);
    }
}
