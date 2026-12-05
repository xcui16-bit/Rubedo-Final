using Yarn.Unity;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftSuccessPopup : MonoBehaviour
{
    public GameObject popupPanel;
    public Image potionImage;
    public TMP_Text potionName;
    public TMP_Text obtainedText;
    [Header("Story Dialogue")]
    public DialogueRunner dialogueRunner;
    public IngredientSO vitalEssenceAsset;

    private IngredientSO currentResult;
    DialogueRunner wheelCloseRunner;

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
                "You get a" +
                result.ingredientName + ".";

        if (potionImage != null)
        {
            potionImage.sprite = result.Icon;
            potionImage.enabled = result.Icon != null;
        }

        popupPanel.SetActive(true);
        currentResult = result;

        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayCraftSuccess();
    }


public void Continue()
{
    Debug.Log("[POPUP] Continue clicked!");

    currentResult = null;
    Hide();
}


    

    public void Hide()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        AlchemyStoryBridge bridge =
            FindAnyObjectByType<AlchemyStoryBridge>();

        bool started = bridge != null && bridge.PlayPendingSuccessDialogue();

        if (started && bridge.dialogueRunner != null)
        {
            if (wheelCloseRunner != bridge.dialogueRunner)
            {
                UnsubscribeWheelClose();
                wheelCloseRunner = bridge.dialogueRunner;
                wheelCloseRunner.onDialogueComplete ??= new UnityEngine.Events.UnityEvent();
                wheelCloseRunner.onDialogueComplete.AddListener(CloseWheelAfterDialogue);
            }

            return;
        }

        if (wheelCloseRunner != null)
            return;

        CloseWheel();
    }

    void CloseWheelAfterDialogue()
    {
        UnsubscribeWheelClose();
        CloseWheel();
    }

    void CloseWheel()
    {
        if (TableInteract.Current != null)
            TableInteract.Current.ClosePanel();
    }

    void UnsubscribeWheelClose()
    {
        if (wheelCloseRunner == null)
            return;

        wheelCloseRunner.onDialogueComplete.RemoveListener(CloseWheelAfterDialogue);
        wheelCloseRunner = null;
    }

    void OnDestroy()
    {
        UnsubscribeWheelClose();
    }
}
