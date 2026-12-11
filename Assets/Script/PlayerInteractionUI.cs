using UnityEngine;

// Only turns an active world-space UI toward the viewing camera.
[DefaultExecutionOrder(100)]
public class PlayerInteractionUI : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;

    private void LateUpdate()
    {
        if (viewCamera != null) transform.rotation = viewCamera.transform.rotation;
    }
}
