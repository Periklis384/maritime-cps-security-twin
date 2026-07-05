using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]

public class ShelfGrid : MonoBehaviour
{
    #region VARIABLES
    [Header("Setup of available shelf slots:")]
    public int columns = 4;
    public int rows = 4;
    public int levels = 4;
    [Header("Slot Spacing:")]
    public Vector3 slotSpacing = new Vector3(0.3f, 0.3f, 0.3f);
    [Header("Slot Offset:")]
    public Vector3 slotOffset = Vector3.zero;

    private List<Vector3> gridPositions = new List<Vector3>();
    private Dictionary<int, GameObject> occupiedSlots = new Dictionary<int, GameObject>();
    #endregion
    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        gridPositions.Clear();
        occupiedSlots.Clear();

        for (int level = 0; level < levels; level++)
        {
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    Vector3 localOffset = slotOffset + new Vector3(
                    col * slotSpacing.x,
                    level * slotSpacing.y,
                    row * slotSpacing.z
                );

                    Vector3 worldPos = transform.TransformPoint(localOffset); // Convert local to world
                    gridPositions.Add(worldPos);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Debug.Log("Drawing gizmos for ShelfGrid");
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            GenerateGrid(); // Make sure the grid is always available in Edit Mode
        }
#endif

        Gizmos.color = Color.green;

        foreach (Vector3 pos in gridPositions)
        {
            Gizmos.DrawSphere(pos, 0.5f); // You can increase this if objects are small
        }
    }

    public bool TryPlaceItem(GameObject item)
    {
        for (int i = 0; i < gridPositions.Count; i++)
        {
            if (!occupiedSlots.ContainsKey(i))
            {
                item.transform.position = gridPositions[i];
                item.transform.rotation = Quaternion.identity;
                item.GetComponent<Rigidbody>().isKinematic = true;

                // Auto-tagging
                item.tag = "Grabbable";

                // Auto-layering
                int interactableLayer = LayerMask.NameToLayer("Interactable");
                if (interactableLayer != -1)  // make sure the layer exists
                {
                    item.layer = interactableLayer;
                }
                else
                {
                    Debug.LogWarning("Layer 'Interactable' not found. Please define it in Unity.");
                }

                occupiedSlots[i] = item;
                return true;
            }
        }
        return false;
    }

    public int GetFreeSlotCount()
    {
        return gridPositions.Count - occupiedSlots.Count;
    }

    public void RemoveItem(GameObject item)
    {
        foreach (var kvp in occupiedSlots)
        {
            if (kvp.Value == item)
            {
                item.transform.parent = null; // Optional, detach from shelf if parented
                occupiedSlots.Remove(kvp.Key);
                break;
            }
        }
    }

    public bool IsFull() => occupiedSlots.Count >= gridPositions.Count;
}