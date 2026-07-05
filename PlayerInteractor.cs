using UnityEngine;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRange = 3f;
    public LayerMask interactLayer;  // Should include both control panel and grabbables
    public TextMeshProUGUI interactPrompt;
    public Transform grabPoint; // Assign this in inspector: empty GameObject in front of player camera

    private ObjectGrabable currentlyHeld;

    void Update()
    {
        Debug.DrawRay(grabPoint.position, grabPoint.forward * 0.5f, Color.green);

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        bool lookingAtInteractable = false;

        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            GameObject hitObject = hit.transform.gameObject;
            string objName = hitObject.name;

            // === Control Panel Buttons ===
            if (objName == "OnOffSwitch" || objName == "SpeedUpButton" || objName == "SpeedDownButton" || objName == "EmergencySwitch")
            {
                lookingAtInteractable = true;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log("Pressed E on: " + objName);

                    ControlPanelManager manager = FindObjectOfType<ControlPanelManager>();
                    if (manager == null) return;

                    switch (objName)
                    {
                        case "OnOffSwitch": manager.TriggerOnOffSwitch(); break;
                        case "SpeedUpButton": manager.TriggerSpeedUp(); break;
                        case "SpeedDownButton": manager.TriggerSpeedDown(); break;
                        case "EmergencySwitch": manager.TriggerEmergency(); break;
                    }
                }
            }

            // === Grabbable Objects ===
            else if (hitObject.CompareTag("Grabbable") && currentlyHeld == null)
            {
                lookingAtInteractable = true;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    ObjectGrabable grabObj = hitObject.GetComponent<ObjectGrabable>();
                    if (grabObj != null)
                    {
                        Debug.Log("Grabbing object: " + grabObj.name);
                        grabObj.Grab(grabPoint);
                        currentlyHeld = grabObj;
                    }
                }
            }
        }

        // Drop logic, only runs if not just grabbed
        else if (currentlyHeld != null && Input.GetKeyDown(KeyCode.E) && !lookingAtInteractable)
        {
            Debug.Log("Dropping object: " + currentlyHeld.name);
            currentlyHeld.Drop();
            currentlyHeld = null;
        }

        // Show/hide prompt
        if (interactPrompt != null)
        {
            interactPrompt.enabled = lookingAtInteractable;
        }
    }
}