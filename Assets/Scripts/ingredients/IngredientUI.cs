using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class IngredientUI : MonoBehaviour
{
    public IngredientSO Ingredient;
    public Button Button;
    public Image Image;
    public TMP_Text Text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Button.onClick.AddListener(OnButtonClick);
        // Image.sprite = Ingredient.Icon;

    }

    public void Initialize(IngredientSO ingredient)
    {
        Ingredient = ingredient;
        Button.onClick.AddListener(OnButtonClick);
        Image.sprite = Ingredient.Icon;
        Image.type = Image.Type.Simple;
        Image.preserveAspect = true;
        Text.text = Ingredient.ingredientName;
    }

    void OnButtonClick()
    {
        AlchemyWheelPrototype.Instance.SelectIngredient(Ingredient);
        //To do : Show Description
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
