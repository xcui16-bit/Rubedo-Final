using UnityEngine;
public class PickupItem : MonoBehaviour
{
    public IngredientSO itemData;
    public GameObject promptUI;

    [TextArea(2, 4)]
    public string[] pickupDialogue;

    public void PickUp()
    {
        Debug.Log("PickUp called on: " + gameObject.name);

        if (IngredientBarUI.Instance != null)
        {
            bool added = IngredientBarUI.Instance.AddItem(itemData);

            if (added)
            {
                if (pickupDialogue != null && pickupDialogue.Length > 0)
                {
//                    TutorialDialogueManager.instance.StartDialogue(pickupDialogue);
                }

                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning("IngredientBarUI.Instance is null");
        }
    }

    public void ShowPrompt(bool show)
    {
        if (promptUI != null)
        {
            promptUI.SetActive(show);
        }
    }
}
