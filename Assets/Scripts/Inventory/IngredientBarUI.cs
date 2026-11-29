
using System.Collections.Generic;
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

    [Header("Ingredient Prefab")]
    public IngredientUI IngredientPrefab;

    [Header("Inventory")]
    public IngredientButtonEntry[] buttons;

    [Header("Inventory Views")]
    public IngredientPager[] displayPagers;

    private List<IngredientSO> ingredients;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError(
                "Multiple IngredientBarUI instances found!"
            );
            enabled = false;
            return;
        }

        Instance = this;
        ingredients = new List<IngredientSO>();
    }

    public bool AddItem(IngredientSO itemData)
    {
        if (itemData == null)
            return false;

        if (ingredients.Contains(itemData))
            return false;

        if (IngredientPrefab == null ||
            displayPagers == null ||
            displayPagers.Length == 0)
        {
            Debug.LogError(
                "Inventory Prefab or Pagers are missing!"
            );
            return false;
        }

        // Find the destination page in every inventory
        List<Transform> targetPages = new List<Transform>();

        foreach (IngredientPager pager in displayPagers)
        {
            if (pager == null)
            {
                Debug.LogError("Inventory Pager is missing!");
                return false;
            }

            Transform page = pager.GetPageForItemIndex(
                ingredients.Count
            );

            if (page == null)
                return false;

            targetPages.Add(page);
        }

        // Add the same ingredient to every inventory UI
        foreach (Transform page in targetPages)
        {
            IngredientUI newIngredient = Instantiate(
                IngredientPrefab,
                page,
                false
            );

            newIngredient.Initialize(itemData);
        }

        // Save the ingredient only once
        ingredients.Add(itemData);

        Debug.Log(
            "Added: " + itemData.ingredientName +
            " | Total: " + ingredients.Count
        );

        return true;
    }

    public bool Has(IngredientSO item)
    {
        return item != null
            && ingredients != null
            && ingredients.Contains(item);
    }

    public void UseSelectedItem()
    {
        Debug.Log("UseSelectedItem called");
    }
}
