
using UnityEngine;

public class Moveit : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 100f;

    private Rigidbody rb;
    private Camera mainCamera;

    private Vector3 targetPosition;
    private Vector3 mouseOffset;

    private Plane movementPlane;

    private bool isDragging;

    private bool originalUseGravity;
    private bool originalIsKinematic;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
    }

    // 1. Mouse button pressed
    void OnMouseDown()
    {
        targetPosition = rb.position;

        // Create a plane facing the camera
        movementPlane = new Plane(
            -mainCamera.transform.forward,
            rb.position
        );

        // Calculate mouse offset
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (movementPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);
            mouseOffset = rb.position - mouseWorldPosition;
        }

        // Save original physics settings
        originalUseGravity = rb.useGravity;
        originalIsKinematic = rb.isKinematic;

        // Temporarily disable physics
        rb.useGravity = false;
        rb.isKinematic = true;

        isDragging = true;
    }

    // 2. Object dragging
    void OnMouseDrag()
    {
        if (!isDragging)
            return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (movementPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);

            // Update target position in 3D space
            targetPosition = mouseWorldPosition + mouseOffset;
        }
    }

    // 3. Physics movement
    void FixedUpdate()
    {
        if (isDragging)
        {
            float smoothFactor = 1f - Mathf.Exp(
                -30f * Time.fixedDeltaTime
            );

            Vector3 newPosition = Vector3.Lerp(
                rb.position,
                targetPosition,
                smoothFactor
            );

            rb.MovePosition(newPosition);
        }
    }

    // 4. Mouse released
  void OnMouseUp()
{
    if (!isDragging)
        return;

    isDragging = false;

    // Restore Rigidbody physics
    rb.isKinematic = false;
    rb.useGravity = true;

    // Remove all previous movement
    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;

    // Ensure physics simulation resumes
    rb.WakeUp();
}
}
