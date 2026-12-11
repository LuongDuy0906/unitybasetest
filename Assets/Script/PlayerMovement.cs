using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4.5f;
    [SerializeField, Min(0f)] private float jumpImpulse = 6f;

    private Rigidbody rb;
    private Animator animator;
    private Transform movementCamera;
    private readonly HashSet<Collider> groundColliders = new HashSet<Collider>();
    private Vector3 movementInput;
    private bool jumpRequested;
    private bool isInteracting;
    private bool isDead;

    public bool CanInteract => animator != null && !isDead && !isInteracting
        && groundColliders.Count > 0 && rb.velocity.y <= 0.1f;

    private static readonly int SpeedParameter = Animator.StringToHash("Speed");
    private static readonly int GroundedParameter = Animator.StringToHash("Grounded");
    private static readonly int JumpParameter = Animator.StringToHash("Jump");
    private static readonly int InteractParameter = Animator.StringToHash("Interact");
    private static readonly int DeadParameter = Animator.StringToHash("Dead");

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (Camera.main != null)
        {
            movementCamera = Camera.main.transform;
        }
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
    }

    private void Update()
    {
        if (isDead || isInteracting)
        {
            movementInput = Vector3.zero;
            jumpRequested = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        Vector3 movement = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) movement += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) movement += Vector3.back;
        if (Input.GetKey(KeyCode.A)) movement += Vector3.left;
        if (Input.GetKey(KeyCode.D)) movement += Vector3.right;

        movementInput = GetCameraRelativeMovement(movement);
    }

    private Vector3 GetCameraRelativeMovement(Vector3 input)
    {
        if (movementCamera == null) return input.normalized;

        Vector3 forward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up);
        Vector3 right = Vector3.ProjectOnPlane(movementCamera.right, Vector3.up);

        // At a vertical viewing angle, use the other camera axis to keep moving.
        if (forward.sqrMagnitude < 0.0001f) forward = Vector3.Cross(right, Vector3.up);
        if (right.sqrMagnitude < 0.0001f) right = Vector3.Cross(Vector3.up, forward);

        return (forward.normalized * input.z + right.normalized * input.x).normalized;
    }

    private void FixedUpdate()
    {
        if (isDead || isInteracting)
        {
            movementInput = Vector3.zero;
            jumpRequested = false;
        }

        Vector3 velocity = rb.velocity;
        velocity.x = movementInput.x * speed;
        velocity.z = movementInput.z * speed;
        rb.velocity = velocity;

        if (movementInput.sqrMagnitude > 0f)
        {
            rb.MoveRotation(Quaternion.LookRotation(movementInput));
        }

        if (jumpRequested && groundColliders.Count > 0 && rb.velocity.y <= 0.1f)
        {
            if (animator != null)
            {
                animator.SetTrigger(JumpParameter);
            }
            rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            groundColliders.Clear();
        }

        jumpRequested = false;
    }

    private void LateUpdate()
    {
        if (animator == null) return;

        Vector3 velocity = rb.velocity;
        animator.SetFloat(SpeedParameter, new Vector2(velocity.x, velocity.z).magnitude);
        animator.SetBool(GroundedParameter, groundColliders.Count > 0 && velocity.y <= 0.1f);
    }

    // Called by a nearby door/button after its interaction has been accepted.
    public void PlayInteract()
    {
        TryPlayInteract();
    }

    public bool TryPlayInteract()
    {
        if (!CanInteract) return false;

        isInteracting = true;
        movementInput = Vector3.zero;
        jumpRequested = false;
        animator.SetTrigger(InteractParameter);
        return true;
    }

    // Called by the Interact state's exit behaviour.
    public void FinishInteraction()
    {
        isInteracting = false;
    }

    // Called by traps or the fall/death system.
    public void Die()
    {
        if (isDead) return;

        isDead = true;
        isInteracting = false;
        movementInput = Vector3.zero;
        jumpRequested = false;
        if (animator != null)
        {
            animator.ResetTrigger(JumpParameter);
            animator.ResetTrigger(InteractParameter);
            animator.SetBool(DeadParameter, true);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        CheckGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        groundColliders.Remove(collision.collider);
    }

    private void CheckGroundContact(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Vector3.Dot(collision.GetContact(i).normal, Vector3.up) >= 0.5f)
            {
                groundColliders.Add(collision.collider);
                return;
            }
        }

        groundColliders.Remove(collision.collider);
    }
}
