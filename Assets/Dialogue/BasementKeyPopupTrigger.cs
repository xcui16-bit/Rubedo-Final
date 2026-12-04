using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class BasementKeyPopupTrigger : MonoBehaviour
{
    [Header("Yarn")]
    public DialogueRunner dialogueRunner;

    [Header("Popup")]
    public CraftSuccessPopup craftPopup;
    public IngredientSO basementKeyAsset;

    private bool popupShown = false;

    void Update()
    {
        if (popupShown)
            return;

        if (dialogueRunner == null ||
            craftPopup == null ||
            craftPopup.popupPanel == null ||
            basementKeyAsset == null)
            return;

        bool letterRead;

        if (!dialogueRunner.VariableStorage.TryGetValue<bool>(
                "$a2LetterRead", out letterRead) ||
            !letterRead)
            return;

        // Wait until the letter dialogue has finished.
        if (dialogueRunner.IsDialogueRunning)
            return;

        // Set this before starting the coroutine to prevent duplicates.
        popupShown = true;
        StartCoroutine(ShowKeyThenPlayHint());
    }

    private IEnumerator ShowKeyThenPlayHint()
    {
        craftPopup.Show(basementKeyAsset);
        Debug.Log("[STORY] Basement Key acquired!");

        // Continue() calls Hide(), which deactivates popupPanel.
        while (craftPopup != null &&
               craftPopup.popupPanel != null &&
               craftPopup.popupPanel.activeSelf)
        {
            yield return null;
        }

        // Stop if the popup or dialogue runner was destroyed.
        if (craftPopup == null ||
            craftPopup.popupPanel == null ||
            dialogueRunner == null)
            yield break;

        // Allow the popup's Hide() logic to finish.
        yield return null;

        // Hide() may also start a pending crafting dialogue.
        // Wait for it to finish before starting the basement hint.
        while (dialogueRunner != null &&
               dialogueRunner.IsDialogueRunning)
        {
            yield return null;
        }

        if (dialogueRunner != null)
        {
            dialogueRunner.StartDialogue("A2_AfterBasementKeyPopup");
        }
    }
}