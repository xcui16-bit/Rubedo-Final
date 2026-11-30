
using UnityEngine;
using Yarn.Unity;

public class Act2Starter : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public GameObject anselm;

    public void BeginAct2()
    {
        if (dialogueRunner == null)
            return;

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogWarning("Dialogue is still running.");
            return;
        }

        dialogueRunner.VariableStorage.SetValue(
            "$act2Started", true
        );

        if (anselm != null)
            anselm.SetActive(false);

        dialogueRunner.StartDialogue("A2_EmptyDesk");
    }
}
