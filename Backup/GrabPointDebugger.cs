using UnityEngine;

public class GrabPointDebugger : MonoBehaviour
{
    public Transform grabPoint;

    void Start()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(grabPoint);
        cube.transform.localPosition = Vector3.zero;
        cube.transform.localRotation = Quaternion.identity;
        cube.transform.localScale = Vector3.one * 0.2f;
    }
}