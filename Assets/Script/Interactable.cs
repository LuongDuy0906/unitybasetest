using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private PlayerMovement player;
    public static event Action<Interactable> OnInteracted;

    public PlayerMovement Player => player;

    private void Awake()
    {
        interactionUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled || !other.CompareTag("Character")) return;

        interactionUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Character")) return;
        interactionUI.SetActive(false);
    }

    public void Interact()
    {
        if (isActiveAndEnabled && interactionUI.activeInHierarchy && player != null
            && player.isActiveAndEnabled && player.CanInteract)
        {
            OnInteracted?.Invoke(this);
        }
    }

    private void OnDisable()
    {
        if (interactionUI != null) interactionUI.SetActive(false);
    }
}
