using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float mouseSensitivity = 3f;

    private Vector3 previousTargetPosition;
    private Vector2 mouseDelta;
    private bool dragStartedOnUI;

    private void OnEnable()
    {
        if (target == null)
        {
            Debug.LogError("ThirdPersonCamera requires a target.", this);
            enabled = false;
            return;
        }

        previousTargetPosition = target.position;
        mouseDelta = Vector2.zero;
        // Chờ lần nhấn mới, tránh kéo camera bằng cú click nút Play.
        dragStartedOnUI = true;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragStartedOnUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        mouseDelta = Input.GetMouseButton(0) && !dragStartedOnUI
            ? new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"))
            : Vector2.zero;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Follow the character's displacement without changing the authored view.
        transform.position += target.position - previousTargetPosition;
        previousTargetPosition = target.position;

        if (mouseDelta.sqrMagnitude == 0f) return;

        transform.RotateAround(target.position, Vector3.up, mouseDelta.x * mouseSensitivity);
        transform.RotateAround(target.position, transform.right, -mouseDelta.y * mouseSensitivity);
    }
}
