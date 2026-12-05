using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public IngredientSO itemData;
    public GameObject promptUI;

    public void PickUp()
    {
        Debug.Log("PickUp called on: " + gameObject.name);

        if (IngredientBarUI.Instance != null)
        {
            bool added = IngredientBarUI.Instance.AddItem(itemData);

            if (added)
            {
                ShowPrompt(false);
                if (IngredientGoal.Instance != null)
                    IngredientGoal.Instance.NotifyPickup();
                if (GameAudio.Instance != null)
                    GameAudio.Instance.PlayClip(itemData.selectClip);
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
