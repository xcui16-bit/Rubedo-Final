using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientDetailUI : MonoBehaviour
{
    public GameObject detailPanel;
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Image iconImage;

    void Start()
    {
        if (detailPanel) detailPanel.SetActive(false);
    }

    public void Show(IngredientSO item)
    {
        if (item == null || detailPanel == null)
            return;

        detailPanel.SetActive(true);
        if (nameText) nameText.text = item.ingredientName;
        if (descriptionText) descriptionText.text = item.description;
        if (iconImage)
        {
            iconImage.sprite = item.icon;
            iconImage.enabled = item.icon != null;
        }
    }
}