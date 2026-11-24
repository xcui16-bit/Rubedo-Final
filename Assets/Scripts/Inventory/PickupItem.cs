using UnityEngine;
public class PickupItem : MonoBehaviour
{
    public IngredientSO itemData;
    public GameObject promptUI;

    [TextArea(2, 4)]
    public string[] pickupDialogue;

    public void PickUp()
{
    if (pickupDialogue != null && pickupDialogue.Length > 0)
    {
        // TutorialDialogueManager.instance.StartDialogue(pickupDialogue);
    }

    Destroy(gameObject);
}

    public void ShowPrompt(bool show)
    {
        if (promptUI != null)
        {
            promptUI.SetActive(show);
        }
    }
}
