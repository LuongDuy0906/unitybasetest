using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4.5f;
    [SerializeField, Min(0f)] private float jumpImpulse = 6f;

    private const float MaxGroundedUpwardSpeed = 0.1f;
    private const float MinGroundNormalY = 0.5f;
    private const float MinPlanarDirectionSqrMagnitude = 0.0001f;

    private Rigidbody playerRigidbody;
    private Animator animator;
    private Transform movementCamera;
    private readonly HashSet<Collider> groundColliders = new HashSet<Collider>();

    private Vector3 movementDirection;
    private bool jumpRequested;
    private bool isInteracting;
    private bool isDead;

    private bool CanControl => !isDead && !isInteracting;
    private bool IsGrounded => groundColliders.Count > 0
        && playerRigidbody.velocity.y <= MaxGroundedUpwardSpeed;

    public bool CanInteract => CanControl && animator != null && IsGrounded;

    private static readonly int SpeedParameter = Animator.StringToHash("Speed");
    private static readonly int GroundedParameter = Animator.StringToHash("Grounded");
    private static readonly int JumpParameter = Animator.StringToHash("Jump");
    private static readonly int InteractParameter = Animator.StringToHash("Interact");
    private static readonly int DeadParameter = Animator.StringToHash("Dead");

    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        // Chặn xoay do va chạm; hướng mặt được điều khiển bằng MoveRotation.
        playerRigidbody.freezeRotation = true;

        Camera mainCamera = Camera.main;
        if (mainCamera != null) movementCamera = mainCamera.transform;

        animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        Interactable.OnInteracted += HandleInteraction;
    }

    private void OnDisable()
    {
        Interactable.OnInteracted -= HandleInteraction;
    }

    private void Update()
    {
        ReadInput();
    }

    private void FixedUpdate()
    {
        if (!CanControl) ClearInput();

        ApplyHorizontalMovement();
        FaceMovementDirection();
        HandleJumpRequest();
    }

    private void LateUpdate()
    {
        UpdateAnimator();
    }

    private void ReadInput()
    {
        if (!CanControl)
        {
            ClearInput();
            return;
        }

        Vector2 input = Vector2.zero;
        if (Input.GetKey(KeyCode.W)) input.y += 1f;
        if (Input.GetKey(KeyCode.S)) input.y -= 1f;
        if (Input.GetKey(KeyCode.A)) input.x -= 1f;
        if (Input.GetKey(KeyCode.D)) input.x += 1f;

        movementDirection = GetCameraRelativeDirection(input);
        if (Input.GetKeyDown(KeyCode.Space)) jumpRequested = true;
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (movementCamera == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 forward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up);
        Vector3 right = Vector3.ProjectOnPlane(movementCamera.right, Vector3.up);

        // Dùng trục còn lại khi camera nhìn gần thẳng đứng.
        if (forward.sqrMagnitude < MinPlanarDirectionSqrMagnitude)
        {
            forward = Vector3.Cross(right, Vector3.up);
        }
        if (right.sqrMagnitude < MinPlanarDirectionSqrMagnitude)
        {
            right = Vector3.Cross(Vector3.up, forward);
        }

        return (forward.normalized * input.y + right.normalized * input.x).normalized;
    }

    private void ApplyHorizontalMovement()
    {
        // Chỉ đặt X/Z; giữ vận tốc Y cho trọng lực và nhảy.
        Vector3 velocity = playerRigidbody.velocity;
        velocity.x = movementDirection.x * speed;
        velocity.z = movementDirection.z * speed;
        playerRigidbody.velocity = velocity;
    }

    private void FaceMovementDirection()
    {
        if (movementDirection.sqrMagnitude == 0f) return;

        Quaternion facing = Quaternion.LookRotation(movementDirection);
        playerRigidbody.MoveRotation(facing);
    }

    private void HandleJumpRequest()
    {
        if (!jumpRequested) return;
        jumpRequested = false;
        if (!CanControl || !IsGrounded) return;

        if (animator != null) animator.SetTrigger(JumpParameter);
        playerRigidbody.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
        groundColliders.Clear();
    }

    private void ClearInput()
    {
        movementDirection = Vector3.zero;
        jumpRequested = false;
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        Vector3 velocity = playerRigidbody.velocity;
        float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        animator.SetFloat(SpeedParameter, horizontalSpeed);
        animator.SetBool(GroundedParameter, IsGrounded);
    }

    private void HandleInteraction(Interactable source)
    {
        if (source.Player == this) PlayInteract();
    }

    public void PlayInteract()
    {
        TryPlayInteract();
    }

    public bool TryPlayInteract()
    {
        if (!CanInteract) return false;

        isInteracting = true;
        ClearInput();
        animator.SetTrigger(InteractParameter);
        return true;
    }

    // Được gọi khi Animator rời state Interact.
    public void FinishInteraction()
    {
        isInteracting = false;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        isInteracting = false;
        ClearInput();
        if (animator == null) return;

        animator.ResetTrigger(JumpParameter);
        animator.ResetTrigger(InteractParameter);
        animator.SetBool(DeadParameter, true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeathZone")) Die();
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        groundColliders.Remove(collision.collider);
    }

    private void UpdateGroundContact(Collision collision)
    {
        bool touchingGround = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y >= MinGroundNormalY)
            {
                touchingGround = true;
                break;
            }
        }

        if (touchingGround) groundColliders.Add(collision.collider);
        else groundColliders.Remove(collision.collider);
    }
}
