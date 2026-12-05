using UnityEngine;

[CreateAssetMenu(
    fileName = "NewIngredient",
    menuName = "Alchemy/Ingredient"
)]
public class IngredientSO : ScriptableObject
{
    public string ingredientName;
    public Sprite Icon;
    public AlchemyPosition correctPosition;
    public string description;
    public AudioClip selectClip;
    internal string itemID;
}

public enum AlchemyPosition
{
    Fire,
    Air,
    Water,
    Earth,
    
}
