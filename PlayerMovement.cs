using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    #region VARIABLES
    [Header("Player Settings:")]
    public float moveSpeed = 5f;
    public float runMultiplier = 1.5f;
    public float mouseSensitivity = 2f;
    [Header("Camera Selection:")]
    public Transform playerCamera;

    [Header("Crouch Settings:")]
    public float standingHeight = 2f;
    public float crouchHeight = 0.5f;
    public Vector3 standingCenter = new Vector3(0, 1f, 0);
    private bool isCrouching = false;
    private Vector3 targetCameraPosition;
    private float standingCameraY;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraPitch = 0f;
    #endregion
    void Start()
    {
        targetCameraPosition = playerCamera.localPosition;
        standingCameraY = playerCamera.localPosition.y;
        float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1f);
        bool invertY = PlayerPrefs.GetInt("InvertY", 0) == 1;
        string forwardKeyName = PlayerPrefs.GetString("ForwardKey", "W");

        KeyCode forwardKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), forwardKeyName);

        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        // Set the default standing height and center based on what's already set in the CharacterController
        standingHeight = controller.height;
        standingCenter = controller.center;
    }

    void Update()
    {
        // Mouse look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -75f, 75f);
        playerCamera.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);

        // WASD movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.right * h + transform.forward * v;
        move.Normalize(); // Normalize ensures diagonal movement isn't faster

        // Check if Shift is held down
        float speedMultiplier = Input.GetKey(KeyCode.LeftShift) ? runMultiplier : 1f;

        // Gravity
        if (controller.isGrounded)
            verticalVelocity = -1f;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;

        move.y = verticalVelocity;
        //Debug.Log("Running: " + (Input.GetKey(KeyCode.LeftShift) ? "Yes" : "No"));

        // Toggle crouch on Left Ctrl press
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;

            float newY = isCrouching ? standingCameraY - crouchHeight : standingCameraY;
            targetCameraPosition = new Vector3(
                playerCamera.localPosition.x,
                newY,
                playerCamera.localPosition.z
            );
        }

        controller.Move(move * moveSpeed * speedMultiplier * Time.deltaTime);

        // Smooth camera movement
        playerCamera.localPosition = Vector3.Lerp(
            playerCamera.localPosition,
            targetCameraPosition,
            Time.deltaTime * 10f // smoothing speed
        );
    }
}