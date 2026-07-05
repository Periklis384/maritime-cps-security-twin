using UnityEngine;

public class PalletGrid : MonoBehaviour
{
    public Transform[] gridSlots = new Transform[6];
    private bool[] slotOccupied = new bool[6];
    private GameObject[] placedItems = new GameObject[6];


    public ConveyorManager conveyorManager;
    public ControlPanelManager controlPanel;

    public GameObject capObject;
    public GameObject restartPopupUI;
    private bool waitingForRestart = false;

    public bool PlaceItem(GameObject item)
    {
        for (int i = 0; i < gridSlots.Length; i++)
        {
            if (!slotOccupied[i])
            {
                item.transform.position = gridSlots[i].position;
                item.transform.rotation = gridSlots[i].rotation;
                slotOccupied[i] = true;
                placedItems[i] = item;


                Rigidbody rb = item.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;

                // Check if this was the last slot
                if (IsFull())
                {
                    if (conveyorManager != null)
                        conveyorManager.PauseAllConveyors();

                    if (controlPanel != null)
                        controlPanel.TriggerOnOffSwitch();

                    if (capObject != null)
                        capObject.SetActive(true);

                    if (restartPopupUI != null)
                        restartPopupUI.SetActive(true);

                    waitingForRestart = true;
                }

                return true;
            }
        }

        Debug.Log("Pallet is full!");
        return false;
    }

    private bool IsFull()
    {
        foreach (bool occupied in slotOccupied)
        {
            if (!occupied) return false;
        }
        return true;
    }

    public void RestartPallet()
    {
        if (capObject != null)
            capObject.SetActive(false);

        for (int i = 0; i < placedItems.Length; i++)
        {
            if (placedItems[i] != null)
            {
                Destroy(placedItems[i]);
                placedItems[i] = null;
            }
        }

        for (int i = 0; i < slotOccupied.Length; i++)
            slotOccupied[i] = false;

        if (conveyorManager != null)
            conveyorManager.ResumeAllConveyors();

        if (controlPanel != null)
            controlPanel.TriggerOnOffSwitch();

        if (restartPopupUI != null)
            restartPopupUI.SetActive(false);

        waitingForRestart = false;
    }
    private void Update()
    {
        if (waitingForRestart && Input.GetKeyDown(KeyCode.Return))
        {
            RestartPallet();
        }
    }
}