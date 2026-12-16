
using UnityEngine;

public class LabCameraLook : MonoBehaviour
{
    [Header("Mouse Sensitivity")]
    [SerializeField] private float mouseSensitivity = 2f;

    [Header("Vertical Look Limits")]
    [SerializeField] private float minVerticalAngle = -80f;
    [SerializeField] private float maxVerticalAngle = 80f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    private bool isLooking = false;

    void Update()
    {
        // Hold RIGHT mouse button to look around
        if (Input.GetMouseButtonDown(1))
        {
            isLooking = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Escape releases the cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isLooking = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Stop looking when right mouse button is released
        if (Input.GetMouseButtonUp(1))
        {
            isLooking = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (isLooking)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            rotationY += mouseX;
            rotationX -= mouseY;

            rotationX = Mathf.Clamp(
                rotationX,
                minVerticalAngle,
                maxVerticalAngle
            );

            transform.localRotation = Quaternion.Euler(
                rotationX,
                rotationY,
                0f
            );
        }
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
