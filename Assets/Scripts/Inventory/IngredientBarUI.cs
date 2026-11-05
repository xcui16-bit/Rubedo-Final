using UnityEngine;

public class IngredientBarUI : MonoBehaviour
{
    public static IngredientBarUI Instance;

    [System.Serializable]
    public class IngredientButtonEntry
    {
        public IngredientSO ingredient;
        public GameObject button;
    }

    public IngredientButtonEntry[] buttons;

    private void Awake()
    {
        Instance = this;
        HideButtons();
    }

    void HideButtons()
    {
        if (buttons == null)
            return;

        foreach (IngredientButtonEntry entry in buttons)
        {
            if (entry.button != null)
                entry.button.SetActive(false);
        }
    }

    public bool AddItem(IngredientSO itemData)
    {
        if (itemData == null || buttons == null)
            return false;

        foreach (IngredientButtonEntry entry in buttons)
        {
            if (entry.button == null || entry.ingredient == null)
                continue;

            bool sameItem = entry.ingredient == itemData
                || entry.ingredient.ingredientName == itemData.ingredientName;

            if (!sameItem)
                continue;

            entry.button.SetActive(true);
            return true;
        }

        Debug.Log("No button for " + itemData.ingredientName);
        return false;
    }

    public void UseSelectedItem()
    {
        Debug.Log("UseSelectedItem called");
    }
}
