using UnityEngine;
using Yarn.Unity;

public class Act4Starter : MonoBehaviour
{
    public DialogueRunner dialogueRunner;

    public void BeginAct4()
    {
        if (dialogueRunner == null)
        {
            Debug.LogError("[ACT4] DialogueRunner missing!");
            return;
        }

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogWarning(
                "[ACT4] Cannot start while dialogue is running."
            );
            return;
        }

        bool alreadyStarted = false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$act4Started",
            out alreadyStarted
        );

        if (alreadyStarted)
        {
            Debug.Log("[ACT4] Already started.");
            return;
        }

        Debug.Log("[ACT4] Starting Act IV");

        dialogueRunner.StartDialogue("A4_Begin");
    }
}

