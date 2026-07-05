using System.Collections.Generic;
using UnityEngine;
public class ConveyorBelt2 : MonoBehaviour
{
    #region VARIABLES
    public float speed = 1.5f;
    public Vector3 moveDirection = Vector3.forward;
    public bool isRunning = true;
    private readonly HashSet<Rigidbody> trackedObjects = new HashSet<Rigidbody>();
    #endregion
    private void FixedUpdate()
    {
        // Exit if conveyor is stopped or no objects are currently on it
        if (!isRunning || trackedObjects.Count == 0)
            return;
        if (isRunning)
        {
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
        //Debug.Log($"Tracked: {trackedObjects.Count}");
    }
    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        if (rb != null && !trackedObjects.Contains(rb))
        {
            trackedObjects.Add(rb);
            //Debug.Log($"ShelfItem tracked by COLLISION: {rb.name}");
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        if (rb != null && trackedObjects.Contains(rb))
        {
            trackedObjects.Remove(rb);
            //Debug.Log($"ShelfItem removed: {rb.name}");
        }
    }
    public void SetRunning(bool value)
    {
        isRunning = value;
        foreach (var rb in trackedObjects)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = !value;
            }
        }
    }
    public void Toggle(bool state)
    {
        isRunning = state;
    }
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
    public float GetSpeed()
    {
        return speed;
    }
}