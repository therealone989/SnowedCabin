using UnityEngine;
using UnityEngine.InputSystem;

public class MapUI : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Transform player;

    [SerializeField] private Terrain terrain;

    [Header("UI References")] [SerializeField]
    private GameObject mapPanel;

    [SerializeField] private RectTransform mapRect;
    [SerializeField] private RectTransform playerMarker;

    [Header("Map Calibration")]
    [SerializeField] private Vector2 mapOffset = Vector2.zero;
    [SerializeField] private Vector2 mapScale = Vector2.one;
    
    [Header("Input")] [SerializeField] private InputActionReference mapReference;

    private bool isMapOpen = false;

    private Vector3 terrainOrigin;
    private Vector3 terrainSize;

    private void Awake()
    {
        terrainOrigin = terrain.transform.position;
        terrainSize = terrain.terrainData.size;

        isMapOpen = false;
        mapPanel.SetActive(false);
    }

    private void OnEnable()
    {
        mapReference.action.Enable();
    }

    private void OnDisable()
    {
        mapReference.action.Disable();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (isMapOpen)
            {
                ToggleMap();
            }
            return;
        }
        if (mapReference.action.WasPressedThisFrame())
        {
            ToggleMap();
        }

        if (isMapOpen)
        {
            UpdatePlayerMarker();
        }
    }

    private void ToggleMap()
    {
        isMapOpen = !isMapOpen;
        mapPanel.SetActive(isMapOpen);
    }

    private void UpdatePlayerMarker()
    {
        Vector3 relativePosition = player.position - terrainOrigin;
        
        float normalizedX = relativePosition.x / terrainSize.x;
        float normalizedZ = relativePosition.z / terrainSize.z;
        
        float mapX = (normalizedX - 0.5f) * mapRect.rect.width;
        float mapY = (normalizedZ - 0.5f) * mapRect.rect.height;
        playerMarker.anchoredPosition = new Vector2(mapX * mapScale.x, mapY * mapScale.y) + mapOffset;
    }
}