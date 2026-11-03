using UnityEngine;

[CreateAssetMenu(
    fileName = "NewIngredient",
    menuName = "Alchemy/Ingredient"
)]
public class IngredientSO : ScriptableObject
{
    public string ingredientName;
    public Sprite icon;
    public AlchemyPosition correctPosition;
    public string description;
}

public enum AlchemyPosition
{
    Fire,
    Air,
    Water,
    Earth,
    
}
