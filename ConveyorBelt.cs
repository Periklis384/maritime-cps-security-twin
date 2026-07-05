using System.Collections.Generic;
using UnityEngine;
public class ConveyorBelt : MonoBehaviour
{
    #region VARIABLES
    // Speed at which objects move on the conveyor belt (units per second)
    public float speed = 2f;
    // Direction in which the conveyor belt moves objects (e.g., forward, right, etc.)
    public Vector3 moveDirection = Vector3.forward;
    // Whether the conveyor belt is currently active
    public bool isRunning = true;
    // Keeps track of all rigidbodies currently in contact with the conveyor
    private readonly HashSet<Rigidbody> trackedObjects = new HashSet<Rigidbody>();
    #endregion
    // Called once per physics update (useful for consistent movement)
    private void FixedUpdate()
    {
        // Exit if conveyor is stopped or no objects are currently on it
        if (!isRunning || trackedObjects.Count == 0)
            return;
        // Calculate movement vector based on direction, speed, and time
        Vector3 movement = moveDirection.normalized * speed * Time.fixedDeltaTime;
        // Move each tracked object along the conveyor direction
        foreach (var rb in trackedObjects)
        {
            if (rb != null && !rb.isKinematic)
            {
                // Move the object by applying a position offset
                rb.MovePosition(rb.position + movement);
            }
        }
    }
    // Called when an object with a collider first touches the conveyor
    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        // If the object has a rigidbody, start tracking it
        if (rb != null)
        {
            trackedObjects.Add(rb);
        }
    }
    // Called when an object stops touching the conveyor
    private void OnCollisionExit(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        // If the object has a rigidbody, stop tracking it
        if (rb != null)
        {
            trackedObjects.Remove(rb);
        }
    }
    // Public method to start or stop the conveyor
    public void Toggle(bool state)
    {
        isRunning = state;
        ConveyorBelt2 belt2 = GetComponent<ConveyorBelt2>();
        if (belt2 != null)
            belt2.SetRunning(state);
        Debug.Log("Conveyor isRunning set to: " + isRunning);
    }
    // Public method to set the conveyor speed
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        ConveyorBelt2 belt2 = GetComponent<ConveyorBelt2>();
        if (belt2 != null)
            belt2.speed = newSpeed;
    }
    // Public method to retrieve the current speed
    public float GetSpeed()
    {
        return speed;
    }
}