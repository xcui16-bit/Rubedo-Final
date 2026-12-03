
using UnityEngine;
using Yarn.Unity;

public class Act2Starter : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public GameObject anselm;
    public ClockSlideshow clockSlideshow;

    public void BeginAct2()
    {
        if (dialogueRunner == null)
            return;

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogWarning("Dialogue is still running.");
            return;
        }

        if (ClockSlideshow.IsOpen)
        {
            Debug.LogWarning("Clock transition is still open.");
            return;
        }

        dialogueRunner.VariableStorage.SetValue(
            "$act2Started", true
        );

        if (anselm != null)
            anselm.SetActive(false);

        if (clockSlideshow == null)
        {
            Debug.LogError("Act2Starter: ClockSlideshow is not assigned.", this);
            return;
        }

        clockSlideshow.PlayBeforeDialogue("Act2Open");
    }
}
