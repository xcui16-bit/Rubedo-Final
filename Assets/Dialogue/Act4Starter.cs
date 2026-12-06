using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class Act4Starter : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public ClockSlideshow clockSlideshow;

    static Act4Starter instance;
    bool pendingAct4;
    bool listening;

    [YarnCommand("begin_act4")]
    public static void BeginAct4FromDialogue()
    {
        Act4Starter starter = instance != null
            ? instance
            : FindFirstObjectByType<Act4Starter>(FindObjectsInactive.Include);

        if (starter == null)
        {
            Debug.LogError("Act4Starter: begin_act4 ran, but no Act4Starter is in the loaded scene.");
            return;
        }

        instance = starter;
        starter.pendingAct4 = true;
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
        if (!pendingAct4)
            return;

        pendingAct4 = false;
        StartCoroutine(BeginAfterDialogue());
    }

    IEnumerator BeginAfterDialogue()
    {
        yield return null;
        BeginAct4();
    }

    public void BeginAct4()
    {
        if (dialogueRunner == null)
        {
            Debug.LogError("[ACT4] DialogueRunner missing!");
            return;
        }

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogWarning("[ACT4] Cannot start while dialogue is running.");
            return;
        }

        if (ClockSlideshow.IsOpen)
        {
            Debug.LogWarning("[ACT4] Clock transition is still open.");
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

        if (clockSlideshow == null)
        {
            Debug.LogError("[ACT4] ClockSlideshow is not assigned.", this);
            return;
        }

        Debug.Log("[ACT4] Starting Act IV");
        clockSlideshow.PlayBeforeDialogue("Act4Open");
    }

    [YarnCommand("load_end_scene")]
    public static void LoadEndScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("End Scene");
    }
}
