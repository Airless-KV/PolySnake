using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player movement inputs using Unity's input system.
/// Implements accelerating rotation speed based on turning duration and keeps linear velocity aligned forward.
/// </summary>
public class MainPlayerInputHandler : MonoBehaviour
{
    [Tooltip("Forward movement speed of the snake.")]
    public float moveSpeed = 15f;

    [Tooltip("Minimum speed of turning when rotation starts.")]
    public float minRotationSpeed = 80f;

    [Tooltip("Maximum speed of turning after accelerating.")]
    public float maxRotationSpeed = 200f;

    [Tooltip("Rate at which rotation speed increases per second.")]
    public float rotationAcceleration = 150f;

    private Rigidbody rb;

    private float currentRotationSpeed;
    private float lastInputDirection = 0f;

    void Start()
    {
        // Cache the Rigidbody component and initialize turn speed to baseline
        rb = GetComponent<Rigidbody>();
        currentRotationSpeed = minRotationSpeed;
    }

    void FixedUpdate()
    {
        // Require Keyboard input source to be active
        if (Keyboard.current == null) return;

        // Read binary input value for horizontal turn: D key (right, positive) minus A key (left, negative)
        float h = Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue();

        if (h != 0)
        {
            // Reset turning speed acceleration if switching turning directions
            if (lastInputDirection != 0 && Mathf.Sign(h) != Mathf.Sign(lastInputDirection))
            {
                currentRotationSpeed = minRotationSpeed;
            }

            // Increase turn rate over time the longer the key is held down
            currentRotationSpeed += rotationAcceleration * Time.fixedDeltaTime;
            currentRotationSpeed = Mathf.Clamp(currentRotationSpeed, minRotationSpeed, maxRotationSpeed);

            // Compute turn angle step and apply to rigidbody rotation
            float turnAmount = h * currentRotationSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0, turnAmount, 0);
            rb.MoveRotation(rb.rotation * turnRotation);

            // Save turning direction for direction switch checks
            lastInputDirection = h;
        }
        else
        {
            // Reset turning acceleration parameters when input is released
            currentRotationSpeed = minRotationSpeed;
            lastInputDirection = 0f;
        }

        // Keep forward movement vector locked to the player's forward direction
        Vector3 forwardVelocity = transform.forward * moveSpeed;
        
        // Preserve any gravity or vertical velocity acting on the player
        Vector3 verticalVelocity = Vector3.Project(rb.linearVelocity, transform.up);
        
        // Set final velocity combining forward drive with vertical gravity fall
        rb.linearVelocity = forwardVelocity + verticalVelocity;
    }
}
