using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EnemySpawnEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SnowmanAI snowmanAI;
    [SerializeField] private Collider enemyCollider;
    [SerializeField] private Renderer[] enemyRenderers;

    [Header("Spawn Settings")]
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private ParticleSystem spawnParticles;

    private List<Material> fadeMaterials = new();

    private void Awake()
    {
        snowmanAI.enabled = false;
        enemyCollider.enabled = false;

        foreach (Renderer renderer in enemyRenderers)
        {
            fadeMaterials.AddRange(renderer.materials);
        }

        SetAlpha(0f);
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        spawnParticles.Play();

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            SetAlpha(Mathf.Clamp01(elapsedTime / fadeDuration));

            yield return null;
        }

        SetAlpha(1f);

        snowmanAI.enabled = true;
        enemyCollider.enabled = true;
    }

    private void SetAlpha(float alpha)
    {
        foreach (Material material in fadeMaterials)
        {
            Color color = material.color;
            color.a = alpha;
            material.color = color;
        }
    }

    private void OnDestroy()
    {
        foreach (Material material in fadeMaterials)
        {
            Destroy(material);
        }

        fadeMaterials.Clear();
    }
}