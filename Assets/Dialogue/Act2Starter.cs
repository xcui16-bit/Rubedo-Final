
using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class Act2Starter : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public GameObject anselm;
    public ClockSlideshow clockSlideshow;

    static Act2Starter instance;
    bool pendingAct2;
    bool listening;

    [YarnCommand("begin_act2")]
    public static void BeginAct2FromDialogue()
    {
        Act2Starter starter = instance != null
            ? instance
            : FindFirstObjectByType<Act2Starter>(FindObjectsInactive.Include);

        if (starter == null)
        {
            Debug.LogError("Act2Starter: begin_act2 ran, but no Act2Starter is in the loaded scene.");
            return;
        }

        instance = starter;
        starter.pendingAct2 = true;
        starter.ListenForDialogueEnd();
    }

    void Awake()
    {
        instance = this;
        ListenForDialogueEnd();
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;

        if (dialogueRunner == null || !listening)
            return;

        dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueComplete);
        listening = false;
    }

    void ListenForDialogueEnd()
    {
        if (listening || dialogueRunner == null)
            return;

        dialogueRunner.onDialogueComplete ??= new UnityEngine.Events.UnityEvent();
        dialogueRunner.onDialogueComplete.AddListener(OnDialogueComplete);
        listening = true;
    }

    void OnDialogueComplete()
    {
        if (!pendingAct2)
            return;

        pendingAct2 = false;
        StartCoroutine(BeginAfterDialogue());
    }

    IEnumerator BeginAfterDialogue()
    {
        yield return null;
        BeginAct2();
    }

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
