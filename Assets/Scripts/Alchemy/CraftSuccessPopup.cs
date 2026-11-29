
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftSuccessPopup : MonoBehaviour
{
    public GameObject popupPanel;
    public Image potionImage;
    public TMP_Text potionName;
    public TMP_Text obtainedText;

    void Awake()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    public void Show(IngredientSO result)
    {
        if (result == null || popupPanel == null)
            return;

        if (potionName != null)
            potionName.text = result.ingredientName;

        if (obtainedText != null)
            obtainedText.text =
                "You have obtained the " +
                result.ingredientName + ".";

        if (potionImage != null)
        {
            potionImage.sprite = result.Icon;
            potionImage.enabled = result.Icon != null;
        }

        popupPanel.SetActive(true);
    }

    public void Hide()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        if (TableInteract.Current != null)
            TableInteract.Current.ClosePanel();

        AlchemyStoryBridge bridge = FindAnyObjectByType<AlchemyStoryBridge>();
        if (bridge != null)
            bridge.PlayPendingSuccessDialogue();
    }
}
