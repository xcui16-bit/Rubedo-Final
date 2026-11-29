using UnityEngine;
using Yarn.Unity;

public class DialogueOnTop : MonoBehaviour
{
    public Canvas canvas;
    public CanvasGroup canvasGroup;
    public int sortWhileTalking = 200;

    DialogueRunner runner;

    void Awake()
    {
        runner = GetComponent<DialogueRunner>();
        runner.onDialogueStart.AddListener(Raise);
        runner.onDialogueComplete.AddListener(Lower);
        Lower();
    }

    void Raise()
    {
        if (canvas != null)
            canvas.sortingOrder = sortWhileTalking;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
    }

    void Lower()
    {
        if (canvas != null)
            canvas.sortingOrder = 0;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }
}
