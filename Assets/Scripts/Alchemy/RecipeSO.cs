
using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Alchemy/Recipe")]
public class RecipeSO : ScriptableObject
{
    public IngredientSO ingredientA;
    public IngredientSO ingredientB;

    public Reaction reaction;

    public IngredientSO result;

//这里就是Match用的函数
    public bool Matches(
        IngredientSO first,
        IngredientSO second,
        Reaction selectedReaction)
    {
        if (reaction != selectedReaction)
            return false;

        return (first == ingredientA && second == ingredientB)
            || (first == ingredientB && second == ingredientA);
    }
}
