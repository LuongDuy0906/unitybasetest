using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private UnityEvent onInteract = new UnityEvent();

    private PlayerMovement nearbyPlayer;

    private void Awake()
    {
        interactionUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled) return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        nearbyPlayer = player;
        interactionUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != nearbyPlayer) return;

        nearbyPlayer = null;
        interactionUI.SetActive(false);
    }

    public void Interact()
    {
        if (isActiveAndEnabled && nearbyPlayer != null && nearbyPlayer.TryPlayInteract())
        {
            onInteract.Invoke();
        }
    }

    private void OnDisable()
    {
        nearbyPlayer = null;
        if (interactionUI != null) interactionUI.SetActive(false);
    }
}
