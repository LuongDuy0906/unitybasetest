using UnityEngine;

public class RotatingTrap : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;

    private Vector3 rotationCenter;

    private void Start()
    {
        rotationCenter = GetComponent<Renderer>().bounds.center;
    }

    private void FixedUpdate()
    {
        transform.RotateAround(rotationCenter, Vector3.right, rotationSpeed * Time.fixedDeltaTime);
    }
}
