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
            item.SetNearby(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PickupItem item = other.GetComponent<PickupItem>();

        if (item == null)
            return;

        item.SetNearby(false);

        if (currentItem == item)
        {
            item.ShowPrompt(false);
            currentItem = null;
        }
    }
}
