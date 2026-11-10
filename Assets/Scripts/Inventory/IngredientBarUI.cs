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

    private IngredientPager ingredientPager;

    private List<IngredientSO> ingredients;

    private void Awake()
    {
        Instance = this;

        ingredients = new List<IngredientSO>();

        ingredientPager = GetComponent<IngredientPager>();

        if (ingredientPager == null)
        {
            Debug.LogError("IngredientPager component is missing!");
        }
    }

    // ==============================
    // ADD INGREDIENT

    public bool AddItem(IngredientSO itemData)
    {
        // Check ingredient
        if (itemData == null)
            return false;

        if (IngredientPrefab == null || ingredientPager == null)
        {
            Debug.LogError("Ingredient UI references are missing!");
            return false;
        }

        // Prevent duplicate ingredients
        if (ingredients.Contains(itemData))
            return false;

        // Find the correct page
        Transform page = ingredientPager.GetPageForItemIndex(
            ingredients.Count
        );

        if (page == null)
            return false;

        // Create ingredient UI
        IngredientUI newIngredient = Instantiate(
            IngredientPrefab,
            page,
            false
        );

        // Initialize ingredient button
        newIngredient.Initialize(itemData);

        // Record collected ingredient
        ingredients.Add(itemData);

        Debug.Log(
            "Added: " + itemData.ingredientName +
            " | Total: " + ingredients.Count
        );

        return true;
    }

    // USE SELECTED ITEM


    public void UseSelectedItem()
    {
        Debug.Log("UseSelectedItem called");
    }
}