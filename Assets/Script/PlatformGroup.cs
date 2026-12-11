using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class PlatformGroup : MonoBehaviour
{
    [SerializeField] private Transform[] platforms;
    [SerializeField, Min(0f)] private float additionalScaleZ = 3f;
    [SerializeField, Min(0.01f)] private float extendDuration = 1f;

    private bool extensionStarted;

    private void OnEnable()
    {
        Interactable.OnInteracted += HandleInteraction;
    }

    private void OnDisable()
    {
        Interactable.OnInteracted -= HandleInteraction;
    }

    private void HandleInteraction(Interactable source)
    {
        if (source.gameObject == gameObject) Extend();
    }

    public void Extend()
    {
        if (extensionStarted) return;
        extensionStarted = true;

        foreach (Transform platform in platforms)
        {
            StartCoroutine(ExtendPlatform(platform));
        }

        GetComponent<Interactable>().enabled = false;
        GetComponent<SphereCollider>().enabled = false;
    }

    private IEnumerator ExtendPlatform(Transform platform)
    {
        Renderer meshRenderer = platform.GetComponent<Renderer>();
        Vector3 center = meshRenderer.bounds.center;
        Vector3 initialScale = platform.localScale;
        Vector3 targetScale = initialScale;
        targetScale.z += additionalScaleZ;

        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime / extendDuration;
            platform.localScale = Vector3.Lerp(initialScale, targetScale, progress);
            platform.position += center - meshRenderer.bounds.center;
            yield return null;
        }
    }
}
