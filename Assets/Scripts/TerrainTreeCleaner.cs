using System.Collections.Generic;
using UnityEngine;

public class TerrainTreeCleaner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private Texture2D pathMask;

    [Header("Settings")]
    [SerializeField] private bool flipVertically;
    [SerializeField] private float pathThreshold = 0.1f;
    [SerializeField] private float maxSlope = 35f;

    [ContextMenu("Clean Trees")]
    private void CleanTrees()
    {
        TerrainData data = terrain.terrainData;

        List<TreeInstance> validTrees = new();

        foreach (TreeInstance tree in data.treeInstances)
        {
            float u = tree.position.x;
            float v = tree.position.z;

            float maskV = flipVertically ? 1f - v : v;

            float mask = pathMask
                .GetPixelBilinear(u, maskV).grayscale;

            float slope = data.GetSteepness(u, v);

            if (mask >= pathThreshold)
                continue;

            if (slope > maxSlope)
                continue;

            validTrees.Add(tree);
        }

        int removedTrees = data.treeInstanceCount - validTrees.Count;

        data.SetTreeInstances(validTrees.ToArray(), false);

        Debug.Log($"Removed {removedTrees} trees.");
    }
}