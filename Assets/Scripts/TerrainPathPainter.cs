using UnityEngine;

public class TerrainPathPainter : MonoBehaviour
{
    [SerializeField] private Terrain terrain;
    [SerializeField] private Texture2D pathMask;
    [SerializeField] private bool flipVertically;

    [ContextMenu("Apply Path Mask")]
    private void ApplyPathMask()
    {
        TerrainData data = terrain.terrainData;

        int width = data.alphamapWidth;
        int height = data.alphamapHeight;

        if (data.alphamapLayers != 2)
        {
            Debug.LogError("Exactly two Terrain Layers required!");
            return;
        }

        float[,,] alphaMaps = new float[height, width, 2];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float u = (float)x / (width - 1);
                float v = (float)y / (height - 1);

                if (flipVertically)
                    v = 1f - v;

                float mask = pathMask.GetPixelBilinear(u, v).grayscale;

                alphaMaps[y, x, 0] = 1f - mask;
                alphaMaps[y, x, 1] = mask;
            }
        }

        data.SetAlphamaps(0, 0, alphaMaps);

        Debug.Log("Path Mask successfully applied!");
    }
}