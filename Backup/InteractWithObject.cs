using UnityEngine;
using UnityEngine.UI;

public class InteractWithObject : MonoBehaviour
{
    #region VARIABLES
    [SerializeField] private Transform MyCamera;
    [SerializeField] private float raycastDistance = 500;
    [SerializeField] private Text interactText;
    [SerializeField] private LayerMask pickUpLayerMask;
    [SerializeField] private Transform objectGrabPointTransform;
    bool active = false;
    // Creation of Link between the two scripts.
    private ObjectGrabable objectGrabable;
    private ObjectGrabable lookedAtObject;
    #endregion

    /// <summary>
    /// Update is executed once/frame. A raycast is created, based on the mouse position on screen. If the raycast hits an gameobject (with a collider attached),
    /// and the gameobject is tagged as "interactableObject", then a message appears on screen prompting the user to interact with the gameobject by pressing "E".
    /// An additional check has been implemented to check if the user has already interacted an object. If yes, then by pressing "E" again the object is released.
    /// </summary>

    //TODO Snap object to assembly

    void Update()
    {
        RaycastHit hit;
        bool lookingAtInteractable = Physics.Raycast(MyCamera.position, MyCamera.forward, out hit, raycastDistance, pickUpLayerMask)
                                     && hit.collider.CompareTag("interactableObject");

        // Show the "Press E" text if looking at an interactable and not already grabbing something
        if (lookingAtInteractable && objectGrabable == null)
        {
            interactText.text = $"Press E to grab {hit.collider.gameObject.name}";
            lookedAtObject = hit.transform.GetComponent<ObjectGrabable>();
        }
        else
        {
            interactText.text = "";
            lookedAtObject = null;
        }

        // Pressing E logic
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (objectGrabable == null && lookedAtObject != null)
            {
                lookedAtObject.Grab(objectGrabPointTransform);
                objectGrabable = lookedAtObject;
            }
            else if (objectGrabable != null)
            {
                objectGrabable.Drop();
                objectGrabable = null;
            }
        }
    }
}