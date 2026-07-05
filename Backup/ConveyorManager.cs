using UnityEngine;

public class ConveyorManager : MonoBehaviour
{
    public ConveyorBelt[] conveyors;

    public void PauseAllConveyors()
    {
        foreach (var conveyor in conveyors)
        {
            conveyor.Toggle(false); // Pause each conveyor
        }

        Debug.Log("All conveyors paused.");
    }

    public void ResumeAllConveyors()
    {
        foreach (var conveyor in conveyors)
        {
            conveyor.Toggle(true); // Resume each conveyor
        }

        Debug.Log("All conveyors resumed.");
    }
}