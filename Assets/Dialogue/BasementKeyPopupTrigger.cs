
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
            basementKeyAsset == null)
            return;

        bool letterRead = false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a2LetterRead",
            out letterRead
        );

        if (!letterRead)
            return;

        // Wait until the letter dialogue finishes
        if (dialogueRunner.IsDialogueRunning)
            return;

        popupShown = true;

        craftPopup.Show(basementKeyAsset);

        Debug.Log("[STORY] Basement Key acquired!");
    }
}
