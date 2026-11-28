
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IngredientDescriptionUI : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Image iconImage;

    public void ShowIngredient(IngredientSO item)
    {
        if (item == null)
            return;

        if (nameText != null)
            nameText.text = item.ingredientName;

        if (descriptionText != null)
            descriptionText.text = item.description;

        if (iconImage != null)
        {
            iconImage.sprite = item.Icon;
            iconImage.enabled = item.Icon != null;
        }
    }
}
