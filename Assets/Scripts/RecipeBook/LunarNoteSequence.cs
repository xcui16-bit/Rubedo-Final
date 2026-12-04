using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class LunarNoteSequence : MonoBehaviour
{
    [Header("References")]
    public RecipeBookUI book;
    public DialogueRunner dialogueRunner;
    public GameObject notePage;
    public RectMask2D textMask;
    public Button writeClick;

    [Header("Hidden while the note is being written")]
    public GameObject[] hideWhileWriting;

    [Header("Timing")]
    public float revealDuration = 2.2f;
    public float holdDuration = 1.5f;

    static LunarNoteSequence instance;

    bool listening;
    bool pending;
    bool playing;
    bool waitingForClick;
    bool[] chromeWasActive;
    Tween revealTween;

    [YarnCommand("write_lunar_note")]
    public static void WriteLunarNoteFromDialogue()
    {
        LunarNoteSequence sequence = instance != null
            ? instance
            : FindFirstObjectByType<LunarNoteSequence>(FindObjectsInactive.Include);

        if (sequence == null)
        {
            Debug.LogError("write_lunar_note ran, but no LunarNoteSequence is in the loaded scene.");
            return;
        }

        instance = sequence;
        sequence.pending = true;
        sequence.ListenForDialogueEnd();
    }

    void Awake()
    {
        instance = this;

        if (dialogueRunner == null)
            dialogueRunner = FindFirstObjectByType<DialogueRunner>();

        if (writeClick != null)
        {
            writeClick.onClick.AddListener(OnWriteClicked);
            writeClick.gameObject.SetActive(false);
        }

        HideText();
        ListenForDialogueEnd();
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;

        if (writeClick != null)
            writeClick.onClick.RemoveListener(OnWriteClicked);

        if (dialogueRunner != null && listening)
            dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueComplete);

        if (revealTween != null && revealTween.IsActive())
            revealTween.Kill();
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
        if (!pending || playing)
            return;

        pending = false;
        StartCoroutine(BeginAfterDialogue());
    }

    IEnumerator BeginAfterDialogue()
    {
        yield return null;

        if (book == null || notePage == null || textMask == null || writeClick == null)
        {
            Debug.LogError("LunarNoteSequence is missing a reference.", this);
            yield break;
        }

        if (!book.OpenNotePage(notePage))
            yield break;

        playing = true;
        book.SetTabSuppressed(true);
        HideChrome();

        yield return null;
        HideText();

        waitingForClick = true;
        writeClick.gameObject.SetActive(true);
    }

    void OnWriteClicked()
    {
        if (!waitingForClick)
            return;

        waitingForClick = false;
        StartCoroutine(RevealAndClose());
    }

   
IEnumerator RevealAndClose()
{
    Vector4 shown = textMask.padding;
    shown.y = 0f;

    revealTween = DOTween.To(
        () => textMask.padding,
        value => textMask.padding = value,
        shown,
        revealDuration
    ).SetEase(Ease.InOutSine);

    yield return new WaitForSeconds(revealDuration);
    yield return new WaitForSeconds(holdDuration);

    writeClick.gameObject.SetActive(false);
    RestoreChrome();
    playing = false;

    if (book != null)
    {
        book.SetTabSuppressed(false);
        book.Close();
    }

    // Wait one frame before starting the next dialogue
    yield return null;

    ContinueAct4AfterNote();
}


void ContinueAct4AfterNote()
{
    if (dialogueRunner == null ||
        dialogueRunner.VariableStorage == null ||
        dialogueRunner.IsDialogueRunning)
        return;

    var storage = dialogueRunner.VariableStorage;

    storage.TryGetValue<bool>(
        "$act4Started", out bool started);

    storage.TryGetValue<string>(
        "$a4Route", out string route);

    storage.TryGetValue<bool>(
        "$a4ChoiceDone", out bool choiceDone);

    if (started &&
        route == "research" &&
        !choiceDone)
    {
        dialogueRunner.StartDialogue("A4_LunarNote_Finished");
    }
}

    void HideText()
    {
        if (textMask == null)
            return;

        float height = textMask.rectTransform.rect.height;
        if (height < 1f)
            height = 2000f;

        Vector4 padding = textMask.padding;
        padding.y = height;
        textMask.padding = padding;
    }

    void HideChrome()
    {
        if (hideWhileWriting == null)
            return;

        chromeWasActive = new bool[hideWhileWriting.Length];
        for (int i = 0; i < hideWhileWriting.Length; i++)
        {
            GameObject item = hideWhileWriting[i];
            if (item == null)
                continue;

            chromeWasActive[i] = item.activeSelf;
            item.SetActive(false);
        }
    }

    void RestoreChrome()
    {
        if (hideWhileWriting == null || chromeWasActive == null)
            return;

        for (int i = 0; i < hideWhileWriting.Length && i < chromeWasActive.Length; i++)
        {
            if (hideWhileWriting[i] != null)
                hideWhileWriting[i].SetActive(chromeWasActive[i]);
        }
    }
}
