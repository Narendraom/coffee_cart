// CameraFollow.cs
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public bool followPlayer = true;

    [Header("Follow Behavior")]
    public CameraFollowMode followMode = CameraFollowMode.SmoothFollow;

    [Header("Position Settings")]
    public Vector3 offset = new Vector3(0, 8, -8);
    public float followSpeed = 5f;
    public float rotationSpeed = 3f;

    [Header("Smooth Follow Settings")]
    [Range(0.01f, 1f)]
    public float smoothTime = 0.3f;

    [Header("Orbit Settings")]
    public float orbitSpeed = 2f;
    public bool canRotateWithInput = false;

    [Header("Boundary Settings")]
    public bool useBoundaries = true;
    public Vector2 boundaryX = new Vector2(-8f, 8f);
    public Vector2 boundaryZ = new Vector2(-8f, 8f);

    [Header("Look At Settings")]
    public bool lookAtTarget = true;
    public Vector3 lookOffset = Vector3.zero;

    [Header("Mobile Touch Controls")]
    public bool enableTouchOrbit = false;
    public float touchSensitivity = 2f;

    // Private variables
    private Vector3 velocity = Vector3.zero;
    private Vector3 currentRotation;
    private Vector3 smoothVelocity = Vector3.zero;
    private float currentX = 0f;
    private float currentY = 0f;

    // Camera follow modes
    public enum CameraFollowMode
    {
        FixedOffset,    // Camera maintains fixed offset from player
        SmoothFollow,   // Camera smoothly follows player
        Orbit,          // Camera orbits around player
        LookAt,         // Camera looks at player but doesn't follow position
        TopDown         // Fixed top-down view that follows player
    }

    void Start()
    {
        // If no target assigned, try to find player
        if (target == null && followPlayer)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
        }

        // Initialize camera position based on mode
        if (target != null)
        {
            InitializeCameraPosition();
        }

        offset = transform.position- target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleMobileInput();

        switch (followMode)
        {
            case CameraFollowMode.FixedOffset:
                FixedOffsetFollow();
                break;
            case CameraFollowMode.SmoothFollow:
                SmoothFollow();
                break;
            case CameraFollowMode.Orbit:
                OrbitFollow();
                break;
            case CameraFollowMode.LookAt:
                LookAtFollow();
                break;
            case CameraFollowMode.TopDown:
                TopDownFollow();
                break;
        }

        // Apply look at if enabled
        if (lookAtTarget)
        {
            Vector3 lookPosition = target.position + lookOffset;
            transform.LookAt(lookPosition);
        }
    }

    void InitializeCameraPosition()
    {
        if (followMode == CameraFollowMode.Orbit)
        {
            // Calculate initial orbit angles
            Vector3 angles = transform.eulerAngles;
            currentX = angles.y;
            currentY = angles.x;
        }
    }

    void FixedOffsetFollow()
    {
        Vector3 desiredPosition = target.position + offset;
        desiredPosition = ApplyBoundaries(desiredPosition);
        transform.position = desiredPosition;
    }

    void SmoothFollow()
    {
        Vector3 desiredPosition = target.position + offset;
        desiredPosition = ApplyBoundaries(desiredPosition);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );
    }

    void OrbitFollow()
    {
        // Handle rotation input
        if (canRotateWithInput)
        {
            currentX += Input.GetAxis("Mouse X") * orbitSpeed;
            currentY -= Input.GetAxis("Mouse Y") * orbitSpeed;
            currentY = Mathf.Clamp(currentY, -80f, 80f);
        }

        // Calculate orbit position
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 orbitPosition = target.position + rotation * offset;
        orbitPosition = ApplyBoundaries(orbitPosition);

        transform.position = Vector3.Slerp(transform.position, orbitPosition, followSpeed * Time.deltaTime);
        transform.LookAt(target.position + lookOffset);
    }

    void LookAtFollow()
    {
        // Camera stays in place but looks at target
        Vector3 lookPosition = target.position + lookOffset;
        Quaternion targetRotation = Quaternion.LookRotation(lookPosition - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void TopDownFollow()
    {
        Vector3 desiredPosition = new Vector3(target.position.x, transform.position.y, target.position.z) + offset;
        desiredPosition = ApplyBoundaries(desiredPosition);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Maintain downward angle
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    void HandleMobileInput()
    {
        if (!enableTouchOrbit || !canRotateWithInput) return;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 deltaPosition = touch.deltaPosition;
                currentX += deltaPosition.x * touchSensitivity * Time.deltaTime;
                currentY -= deltaPosition.y * touchSensitivity * Time.deltaTime;
                currentY = Mathf.Clamp(currentY, -80f, 80f);
            }
        }
    }

    Vector3 ApplyBoundaries(Vector3 position)
    {
        if (!useBoundaries) return position;

        position.x = Mathf.Clamp(position.x, boundaryX.x, boundaryX.y);
        position.z = Mathf.Clamp(position.z, boundaryZ.x, boundaryZ.y);

        return position;
    }

    // Public methods for runtime control
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
            InitializeCameraPosition();
    }

    public void SetFollowMode(CameraFollowMode newMode)
    {
        followMode = newMode;
        InitializeCameraPosition();
    }

    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }

    public void EnableCameraControl(bool enable)
    {
        canRotateWithInput = enable;
    }

    // Smooth transition to new offset
    public void TransitionToOffset(Vector3 newOffset, float transitionTime = 1f)
    {
        StartCoroutine(TransitionOffset(newOffset, transitionTime));
    }

    System.Collections.IEnumerator TransitionOffset(Vector3 newOffset, float time)
    {
        Vector3 startOffset = offset;
        float elapsedTime = 0f;

        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / time;
            offset = Vector3.Lerp(startOffset, newOffset, progress);
            yield return null;
        }

        offset = newOffset;
    }

    // Shake effect for juice
    public void ShakeCamera(float intensity = 0.5f, float duration = 0.2f)
    {
        StartCoroutine(CameraShake(intensity, duration));
    }

    System.Collections.IEnumerator CameraShake(float intensity, float duration)
    {
        Vector3 originalOffset = offset;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            Vector3 randomShake = Random.insideUnitSphere * intensity;
            randomShake.y = 0; // Don't shake vertically

            offset = originalOffset + randomShake;

            yield return null;
        }

        offset = originalOffset;
    }

    // Zoom functionality
    public void ZoomCamera(float zoomAmount, float zoomTime = 0.5f)
    {
        Vector3 newOffset = offset;
        newOffset = newOffset.normalized * (offset.magnitude + zoomAmount);
        TransitionToOffset(newOffset, zoomTime);
    }

    void OnDrawGizmosSelected()
    {
        if (target == null) return;

        // Draw camera bounds
        if (useBoundaries)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = new Vector3(
                (boundaryX.x + boundaryX.y) / 2f,
                target.position.y,
                (boundaryZ.x + boundaryZ.y) / 2f
            );
            Vector3 size = new Vector3(
                boundaryX.y - boundaryX.x,
                0.1f,
                boundaryZ.y - boundaryZ.x
            );
            Gizmos.DrawWireCube(center, size);
        }

        // Draw target connection
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, target.position);

        // Draw desired position
        Gizmos.color = Color.red;
        Vector3 desiredPosition = target.position + offset;
        Gizmos.DrawWireSphere(desiredPosition, 0.5f);
    }
}