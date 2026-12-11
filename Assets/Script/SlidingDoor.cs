using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Interactable))]
public class SlidingDoor : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float openHeight = 3f;
    [SerializeField, Min(0.01f)] private float openingDuration = 1f;
    [SerializeField] private UnityEvent onOpened = new UnityEvent();

    private Vector3 closedPosition;
    private MeshCollider doorCollider;
    private SphereCollider interactionZone;
    private bool openingStarted;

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
        if (source.gameObject == gameObject) Open();
    }

    private void Awake()
    {
        closedPosition = transform.position;
        doorCollider = GetComponent<MeshCollider>();
        interactionZone = GetComponent<SphereCollider>();
    }

    public void Open()
    {
        if (openingStarted) return;

        openingStarted = true;
        GetComponent<Interactable>().enabled = false;
        if (interactionZone != null) interactionZone.enabled = false;
        StartCoroutine(SlideOpen());
    }

    private IEnumerator SlideOpen()
    {
        Vector3 openPosition = closedPosition + Vector3.up * openHeight;
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime / openingDuration;
            transform.position = Vector3.Lerp(closedPosition, openPosition, progress);
            yield return null;
        }

        transform.position = openPosition;
        if (doorCollider != null) doorCollider.enabled = false;
        onOpened.Invoke();
    }
}
