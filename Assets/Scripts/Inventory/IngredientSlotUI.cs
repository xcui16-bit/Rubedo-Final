using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientSlotUI : MonoBehaviour
{
    public Image itemIcon;
    public TMP_Text nameText;
    public Button slotButton;
    public GameObject highlight;
    private IngredientSO currentItem;

    public void SetItem(IngredientSO item)
    {
        currentItem = item;

        if (itemIcon != null)
        {
            if (item.Icon != null)
                itemIcon.sprite = item.Icon;
            itemIcon.enabled = true;
        }

        if (nameText != null)
            nameText.text = item.ingredientName;

        if (slotButton != null)
        {
            slotButton.onClick = new Button.ButtonClickedEvent();
            slotButton.onClick.AddListener(UseItem);
        }

        gameObject.SetActive(true);
    }

    public void ClearSlot()
    {
        currentItem = null;

        if (itemIcon != null)
            itemIcon.enabled = false;

        if (nameText != null)
            nameText.text = "";

        if (slotButton != null)
            slotButton.onClick = new Button.ButtonClickedEvent();

        gameObject.SetActive(false);
    }

    public bool IsEmpty()
    {
        return currentItem == null;
    }

    public IngredientSO GetItem()
    {
        return currentItem;
    }

    public void SetSelected(bool selected)
    {
        if (highlight != null)
            highlight.SetActive(selected);
    }

    void UseItem()
    {
        if (currentItem == null)
            return;

        AlchemyWheelPrototype wheel = FindFirstObjectByType<AlchemyWheelPrototype>();
        if (wheel != null)
            wheel.SelectIngredient(currentItem);
    }
}
