using UnityEngine;

public class GrabPointFollower : MonoBehaviour
{
    public Transform grabPoint;     // Drag your grabPoint here
    public Transform cameraTarget;  // Drag your Camera here
    public float distanceFromCamera = 1.0f;

    void LateUpdate()
    {
        grabPoint.position = cameraTarget.position + cameraTarget.forward * distanceFromCamera;
        grabPoint.rotation = cameraTarget.rotation;
    }
}