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
        currentResult = result;
    }


public void Continue()
{
    // Remember which potion was crafted
    IngredientSO result = currentResult;
    currentResult = null;

    // Close the popup
    if (popupPanel != null)
        popupPanel.SetActive(false);

    // Only Vital Essence triggers this dialogue
    if (result != vitalEssenceAsset || result == null)
        return;

    if (dialogueRunner == null)
    {
        Debug.LogError("[CRAFT] DialogueRunner missing!");
        return;
    }

    // Don't replay the same story dialogue
    bool alreadyPlayed = false;

    dialogueRunner.VariableStorage.TryGetValue<bool>(
        "$a2VitalReflectionDone",
        out alreadyPlayed
    );

    if (alreadyPlayed)
        return;

    if (dialogueRunner.IsDialogueRunning)
    {
        Debug.LogWarning("[CRAFT] Dialogue still running!");
        return;
    }

    Debug.Log("[CRAFT] Starting Vital Essence dialogue");

    dialogueRunner.StartDialogue(
        "A2_VitalEssence_Success"
    );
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
