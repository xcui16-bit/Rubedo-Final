
using UnityEngine;
using Yarn.Unity;

public class Act3EndingHints : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public GameObject notebookHint;

    void Update()
    {
        if (dialogueRunner == null || notebookHint == null)
            return;

        bool lunarDone = false;
        bool notebookRead = false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a3LunarDialogueDone", out lunarDone
        );

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a3PrivateNotebookRead", out notebookRead
        );

        bool shouldShow =
            lunarDone &&
            !notebookRead &&
            !dialogueRunner.IsDialogueRunning;

        if (notebookHint.activeSelf != shouldShow)
            notebookHint.SetActive(shouldShow);
    }
}
