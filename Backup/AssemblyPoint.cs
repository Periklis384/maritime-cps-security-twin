using UnityEngine;
using System;

public class AssemblyPoint : MonoBehaviour
{
    public string requiredPartTag;
    public Transform snapTransform;

    public bool IsOccupied => isOccupied;

    public Action onPartSnapped;

    private bool isOccupied = false;

    public bool CanAcceptPart(GameObject part)
    {
        return !isOccupied && part.CompareTag(requiredPartTag);
    }

    public void SnapPart(GameObject part)
    {
        isOccupied = true;

        Rigidbody rb = part.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        part.transform.position = snapTransform.position;
        part.transform.rotation = snapTransform.rotation;
        part.transform.SetParent(this.transform);

        onPartSnapped?.Invoke();
    }
}