using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4.5f;

    private void Update()
    {
        Vector3 movement = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) movement += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) movement += Vector3.back;
        if (Input.GetKey(KeyCode.A)) movement += Vector3.left;
        if (Input.GetKey(KeyCode.D)) movement += Vector3.right;

        if (movement.sqrMagnitude > 0f)
        {
            transform.position += movement.normalized * speed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(movement);
        }
    }
}
