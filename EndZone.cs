using UnityEngine;

public class EndZone : MonoBehaviour
{
    public PalletGrid palletGrid;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item") || other.CompareTag("Grabbable") || other.CompareTag("ShelfItem"))
        {
            palletGrid.PlaceItem(other.gameObject);
        }
    }
}