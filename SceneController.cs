using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SceneController : MonoBehaviour
{
    [Tooltip("All assembly points in the scene")]
    public List<AssemblyPoint> assemblyPoints = new List<AssemblyPoint>();

    [Tooltip("Triggered when all parts are correctly assembled")]
    public UnityEvent onAssemblyComplete;

    private bool assemblyComplete = false;
    public GameObject assemblyCompleteUI;

    void Awake()
    {
        if (assemblyCompleteUI != null)
            assemblyCompleteUI.SetActive(false);

        onAssemblyComplete.AddListener(() =>
        {
            if (assemblyCompleteUI != null)
                assemblyCompleteUI.SetActive(true);
        });
    }

    private void Start()
    {
        // Auto-collect if not manually populated in the inspector
        if (assemblyPoints.Count == 0)
        {
            AssemblyPoint[] foundPoints = FindObjectsOfType<AssemblyPoint>();
            assemblyPoints.AddRange(foundPoints);
        }

        // Subscribe to each AssemblyPoint's event
        foreach (var point in assemblyPoints)
        {
            point.onPartSnapped += CheckAssemblyStatus;
        }
    }

    private void CheckAssemblyStatus()
    {
        if (assemblyComplete) return;

        foreach (var point in assemblyPoints)
        {
            if (!point.IsOccupied)
                return; // Early exit if anything is still empty
        }

        assemblyComplete = true;
        Debug.Log("✅ All parts assembled!");

        if (onAssemblyComplete != null)
            onAssemblyComplete.Invoke();
    }
}