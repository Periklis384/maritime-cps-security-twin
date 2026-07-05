using UnityEngine;

public class ShelfTrigger : MonoBehaviour
{
    public ShelfGrid shelf;
    public ConveyorBelt2 conveyor;
    public ConveyorSpawner spawner;

    private bool wasFull = false;

    void Update()
    {
        if (shelf == null || conveyor == null || spawner == null) return;

        if (!shelf.IsFull() && wasFull)
        {
            conveyor.SetRunning(true);
            spawner.SetCanSpawn(true);
            Debug.Log("Shelf has free space again. Resuming conveyor and spawner.");
        }

        wasFull = shelf.IsFull(); // Update consistently at end of frame
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ShelfItem"))
        {
            bool placed = shelf.TryPlaceItem(other.gameObject);

            if (placed && shelf.IsFull())
            {
                conveyor.SetRunning(false);
                spawner.SetCanSpawn(false);
                Debug.Log("Shelf is full. Conveyor and spawner paused.");
            }

            if (!placed)
            {
                Debug.LogWarning("No slot available! Possibly trying to place too early.");
            }
        }
    }
}