using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    private PickupItem currentItem;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressed");

            if (currentItem != null)
            {
                currentItem.PickUp();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PickupItem item = other.GetComponent<PickupItem>();

        if (item != null)
        {
            currentItem = item;
            item.ShowPrompt(true);

            ProximityHighlight highlight =
                other.GetComponent<ProximityHighlight>();
            if (highlight != null)
                highlight.Show();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ProximityHighlight highlight =
            other.GetComponent<ProximityHighlight>();
        if (highlight != null)
            highlight.Restore();

        PickupItem item = other.GetComponent<PickupItem>();

        if (item == null)
            return;

        if (currentItem == item)
        {
            item.ShowPrompt(false);
            currentItem = null;
        }
    }
}
