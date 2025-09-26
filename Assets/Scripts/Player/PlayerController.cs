// PlayerController.cs
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float boundarySize = 10f;
    public bool usePhysicsMovement = true;

    [Header("Physics Settings")]
    public float movementForce = 10f;
    public float maxVelocity = 5f;
    public float dragForce = 5f;

    [Header("Interaction Settings")]
    public float interactionRange = 2f;
    public LayerMask interactableLayer = 1 << 9; // Layer 9 for Interactable

    [Header("Mobile Controls")]
    public bool useTouchControls = true;
    public float touchMoveThreshold = 0.5f;

    private Vector3 moveDirection;
    private PlayerInventory inventory;
    private Camera mainCamera;
    private IInteractable currentInteractable;
    private Rigidbody rb;
    private CharacterController characterController;
    private bool isUsingCharacterController = false;

    // Input handling
    private Vector2 inputVector;
    private bool hasInput = false;

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();

        // Determine movement type
        isUsingCharacterController = characterController != null;

        // Configure Rigidbody if using physics movement
        if (rb != null && usePhysicsMovement && !isUsingCharacterController)
        {
            rb.drag = dragForce;
            rb.angularDrag = 10f;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
    }

    void Update()
    {
        HandleInput();
        HandleInteraction();
        CheckForInteractables();
    }

    void FixedUpdate()
    {
        if (usePhysicsMovement && !isUsingCharacterController && rb != null)
        {
            HandlePhysicsMovement();
        }
        else
        {
            HandleTransformMovement();
        }
    }

    void HandleInput()
    {
        // Keyboard/Gamepad input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        inputVector = new Vector2(horizontal, vertical);
        hasInput = inputVector.magnitude > 0.1f;

        // Mobile touch controls
        if (useTouchControls && Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                // Convert touch position to world position
                Vector3 touchWorldPos = mainCamera.ScreenToWorldPoint(
                    new Vector3(touch.position.x, touch.position.y, mainCamera.nearClipPlane + 10f)
                );

                // Calculate direction to touch point
                Vector3 direction = touchWorldPos - transform.position;
                direction.y = 0; // Keep movement on horizontal plane

                if (direction.magnitude > touchMoveThreshold)
                {
                    direction = direction.normalized;
                    inputVector = new Vector2(direction.x, direction.z);
                    hasInput = true;
                }
            }
        }

        moveDirection = new Vector3(inputVector.x, 0, inputVector.y).normalized;
    }

    void HandlePhysicsMovement()
    {
        if (!hasInput)
        {
            // Apply extra drag when not moving for better stopping
            rb.drag = dragForce * 2f;
            return;
        }

        rb.drag = dragForce;

        // Check boundaries before applying force
        Vector3 futurePosition = transform.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
        Vector3 constrainedDirection = moveDirection;

        // Apply boundary constraints
        if (Mathf.Abs(futurePosition.x) > boundarySize)
        {
            constrainedDirection.x = 0;
        }
        if (Mathf.Abs(futurePosition.z) > boundarySize)
        {
            constrainedDirection.z = 0;
        }

        // Apply movement force
        if (constrainedDirection.magnitude > 0.1f)
        {
            Vector3 force = constrainedDirection * movementForce;
            rb.AddForce(force, ForceMode.Force);

            // Limit velocity
            if (rb.velocity.magnitude > maxVelocity)
            {
                rb.velocity = rb.velocity.normalized * maxVelocity;
            }

            // Rotate to face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(constrainedDirection);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * 5f);
        }
    }

    void HandleTransformMovement()
    {
        if (!hasInput) return;

        if (isUsingCharacterController)
        {
            HandleCharacterControllerMovement();
        }
        else
        {
            HandleDirectTransformMovement();
        }
    }

    void HandleCharacterControllerMovement()
    {
        // Apply boundary constraints
        Vector3 futurePosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;
        Vector3 constrainedDirection = moveDirection;

        if (Mathf.Abs(futurePosition.x) > boundarySize)
            constrainedDirection.x = 0;
        if (Mathf.Abs(futurePosition.z) > boundarySize)
            constrainedDirection.z = 0;

        if (constrainedDirection.magnitude > 0.1f)
        {
            // Move with Character Controller (includes collision detection)
            Vector3 moveVector = constrainedDirection * moveSpeed * Time.deltaTime;
            moveVector.y = -9.81f * Time.deltaTime; // Apply gravity

            characterController.Move(moveVector);

            // Rotate to face movement direction
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(constrainedDirection),
                Time.deltaTime * 5f
            );
        }
        else
        {
            // Apply gravity when not moving
            Vector3 gravityVector = Vector3.down * 9.81f * Time.deltaTime;
            characterController.Move(gravityVector);
        }
    }

    void HandleDirectTransformMovement()
    {
        // Fallback to transform-based movement (less ideal for collision)
        Vector3 newPosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        // Apply boundaries
        newPosition.x = Mathf.Clamp(newPosition.x, -boundarySize, boundarySize);
        newPosition.z = Mathf.Clamp(newPosition.z, -boundarySize, boundarySize);

        transform.position = newPosition;

        if (moveDirection.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
    }

    void HandleInteraction()
    {
        bool interactInput = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);

        // Touch interaction - tap to interact (separate from movement)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began && touch.tapCount == 2) // Double tap to interact
            {
                interactInput = true;
            }
        }

        if (interactInput && currentInteractable != null)
        {
            currentInteractable.Interact(this);
        }
    }

    void CheckForInteractables()
    {
        // Use OverlapSphere with Interactable layer only
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRange, interactableLayer);

        IInteractable closestInteractable = null;
        float closestDistance = float.MaxValue;

        foreach (Collider col in colliders)
        {
            // Check both the collider's GameObject and its parent for IInteractable
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable == null)
            {
                interactable = col.GetComponentInParent<IInteractable>();
            }

            if (interactable != null && interactable.CanInteract(this))
            {
                float distance = Vector3.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }

        currentInteractable = closestInteractable;
        if (currentInteractable != null)
            UIManager.Instance.UpdateNotification(currentInteractable.GetInteractionText());
    }

    // Public methods for external control
    public bool IsMoving()
    {
        if (isUsingCharacterController)
            return characterController.velocity.magnitude > 0.1f;
        else if (rb != null)
            return rb.velocity.magnitude > 0.1f;
        else
            return hasInput;
    }

    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void EnableMovement(bool enable)
    {
        enabled = enable;
        if (!enable && rb != null)
        {
            rb.velocity = Vector3.zero;
        }
    }

    public IInteractable GetCurrentInteractable()
    {
        return currentInteractable;
    }

    // Boundary checking
    bool IsWithinBoundaries(Vector3 position)
    {
        return Mathf.Abs(position.x) <= boundarySize && Mathf.Abs(position.z) <= boundarySize;
    }

    void OnDrawGizmosSelected()
    {
        // Draw interaction range
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        // Draw movement boundaries
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(boundarySize * 2, 1, boundarySize * 2));

        // Draw current interactable connection
        if (currentInteractable != null && Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            MonoBehaviour interactableMB = currentInteractable as MonoBehaviour;
            if (interactableMB != null)
            {
                Gizmos.DrawLine(transform.position, interactableMB.transform.position);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Optional: Handle collision events
        // You can add sound effects, particles, etc. here
    }

    void OnTriggerEnter(Collider other)
    {
        // Handle trigger interactions if needed
        // This is separate from the main interaction system
    }
}