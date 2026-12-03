
using UnityEngine;
using Yarn.Unity;

public class ResearchArchiveHintController : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public GameObject hintMarker;

    void Update()
    {
        if (dialogueRunner == null || hintMarker == null)
            return;

        bool solventDialogueDone = false;
        bool trial08Read = false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a3UniversalDialogueDone",
            out solventDialogueDone
        );

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a3Trial08Read",
            out trial08Read
        );

        bool shouldShow =
            solventDialogueDone &&
            !trial08Read &&
            !dialogueRunner.IsDialogueRunning;

        if (hintMarker.activeSelf != shouldShow)
            hintMarker.SetActive(shouldShow);
    }
}
