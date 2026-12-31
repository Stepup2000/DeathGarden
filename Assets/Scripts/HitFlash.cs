
using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Material hitMaterial;
    [SerializeField] private float flashDuration = 0.05f;

    private Renderer[] renderers;
    private Material[][] originalMaterials;

    private Coroutine flashCoroutine;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        originalMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
    }

    public void TriggerHitEffect()
    {
        if (hitMaterial == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(HitEffectCoroutine());
    }

    private IEnumerator HitEffectCoroutine()
    {
        foreach (Renderer rend in renderers)
        {
            Material[] flashMaterials =
                new Material[rend.sharedMaterials.Length];

            for (int i = 0; i < flashMaterials.Length; i++)
            {
                flashMaterials[i] = hitMaterial;
            }

            rend.sharedMaterials = flashMaterials;
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sharedMaterials = originalMaterials[i];
        }

        flashCoroutine = null;
    }
}
