using UnityEngine;

/// <summary>
/// This script is attached to each gameobject that needs to be interactable/grabbable by the user.
/// </summary>
public class ObjectGrabable : MonoBehaviour
{
    private Rigidbody objectRigidBody;
    private Transform objectGrabPointTransform;
    public bool IsGrabbed => objectGrabPointTransform != null;

    private Vector3 originalScale;

    private void Awake()
    {
        objectRigidBody = GetComponent<Rigidbody>();
        objectRigidBody.interpolation = RigidbodyInterpolation.Interpolate;

        originalScale = transform.localScale;
    }

    public void Grab(Transform grabPoint)
    {
        ShelfGrid shelf = FindObjectOfType<ShelfGrid>();
        if (shelf != null)
        {
            shelf.RemoveItem(gameObject);
            Debug.Log($"{gameObject.name} removed from shelf.");
        }

        this.objectGrabPointTransform = grabPoint;

        transform.localScale = originalScale; // Reset to original
        objectRigidBody.useGravity = false;
        objectRigidBody.isKinematic = true;
        objectRigidBody.freezeRotation = true;
    }

    public void Drop()
    {
        objectGrabPointTransform = null;

        transform.localScale = originalScale; // Ensure correct scale after drop

        objectRigidBody.useGravity = true;
        objectRigidBody.isKinematic = false;
        objectRigidBody.freezeRotation = false;
        objectRigidBody.linearVelocity = Vector3.zero;
        objectRigidBody.angularVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (objectGrabPointTransform != null)
        {
            float lerpSpeed = 20f;

            Vector3 targetPos = objectGrabPointTransform.position;
            Quaternion targetRot = objectGrabPointTransform.rotation;

            Vector3 newPosition = Vector3.Lerp(transform.position, targetPos, Time.fixedDeltaTime * lerpSpeed);
            Quaternion newRotation = Quaternion.Lerp(transform.rotation, targetRot, Time.fixedDeltaTime * lerpSpeed);

            objectRigidBody.MovePosition(newPosition);
            objectRigidBody.MoveRotation(newRotation);
        }
    }
}