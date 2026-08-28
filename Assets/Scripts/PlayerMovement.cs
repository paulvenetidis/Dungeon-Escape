using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float rotationSpeed = 10f;

    private Vector2 moveInput;
    private CharacterController controller;
    private float verticalVelocity;

    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void Update()
    {
        // Movement based on world direction
        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        // Rotate player towards movement direction
        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Keep player grounded
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMovement = movement;
        finalMovement.y = verticalVelocity;

        controller.Move(finalMovement * speed * Time.deltaTime);

        // Idle / Run animation
        if (animator != null)
        {
            animator.SetFloat("Speed", moveInput.magnitude);
        }
    }
}