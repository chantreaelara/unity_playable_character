using UnityEngine;

public class MovementLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Auto-assign player body if not set
        if (playerBody == null)
        {
            playerBody = transform.parent;
        }

        if (playerBody == null)
        {
            Debug.LogError("Player Body is not assigned and no parent found!");
        }
    }

    void Update()
    {
        if (playerBody == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Vertical look (camera up/down)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal look (player left/right)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}