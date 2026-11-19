using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Alchemy/Recipe")]
public class RecipeSO : ScriptableObject
{
    [Header("Ingredients")]
    public IngredientSO ingredientA;
    public IngredientSO ingredientB;

    // Optional third ingredient
    public IngredientSO ingredientC;

    [Header("Reaction")]
    public Reaction reaction;

    [Header("Result")]
    public IngredientSO result;


    // Supports both 2 and 3 ingredients
    public bool Matches(
        IngredientSO[] placed,
        Reaction selectedReaction)
    {
        // Reaction must match
        if (reaction != selectedReaction)
            return false;

        if (placed == null ||
            ingredientA == null ||
            ingredientB == null)
            return false;

        // Determine how many ingredients this recipe needs
        int requiredCount = ingredientC == null ? 2 : 3;

        int placedCount = 0;

        bool foundA = false;
        bool foundB = false;
        bool foundC = false;

        foreach (IngredientSO item in placed)
        {
            if (item == null)
                continue;

            placedCount++;

            if (!foundA && item == ingredientA)
            {
                foundA = true;
            }
            else if (!foundB && item == ingredientB)
            {
                foundB = true;
            }
            else if (ingredientC != null &&
                     !foundC &&
                     item == ingredientC)
            {
                foundC = true;
            }
            else
            {
                // Ingredient is not part of this recipe
                return false;
            }
        }

        // Ingredient count must match exactly
        if (placedCount != requiredCount)
            return false;

        return foundA &&
               foundB &&
               (ingredientC == null || foundC);
    }


    // Keep compatibility with older scripts
    public bool Matches(
        IngredientSO first,
        IngredientSO second,
        Reaction selectedReaction)
    {
        return Matches(
            new IngredientSO[] { first, second },
            selectedReaction
        );
    }
}