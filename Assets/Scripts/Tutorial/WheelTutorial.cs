using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Yarn.Unity;

public class WheelTutorial : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public GameObject Group;
        public Image Circle;
        public CanvasGroup Text;
        public Button TargetButton;
        public bool clickFirstIngredient;
    }

    public Step[] Steps;
    public GameObject Overlay;
    public GameObject BlurVolume;

    [Header("Yarn")]
    public DialogueRunner dialogueRunner;

    [Header("Wheel UI")]
    public IngredientPager ingredientPager;

    int current;
    bool armed;
    bool running;
    bool done;
    bool openWhenDialogueEnds;

    void Awake()
    {
        if (dialogueRunner == null)
            return;

        dialogueRunner.AddCommandHandler("arm_table_tutorial", () => { armed = true; });

        dialogueRunner.onDialogueComplete.AddListener(() =>
        {
            if (!openWhenDialogueEnds)
                return;

            openWhenDialogueEnds = false;
            Begin();
        });
    }

    public void OnWheelOpened()
    {
        if (!armed || running || done)
            return;

        if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
        {
            openWhenDialogueEnds = true;
            return;
        }

        Begin();
    }

    void Begin()
    {
        if (running || done || Steps == null || Steps.Length == 0)
            return;

        running = true;
        if (Overlay) Overlay.SetActive(true);
        if (BlurVolume) BlurVolume.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Show(0);
    }

    void Show(int index)
    {
        current = index;

        if (current >= Steps.Length)
        {
            running = false;
            done = true;
            if (Overlay) Overlay.SetActive(false);
            if (BlurVolume) BlurVolume.SetActive(false);
            return;
        }

        Step s = Steps[current];
        s.Group.SetActive(true);
        s.Circle.fillAmount = 0;
        s.Text.alpha = 0;

        DOTween.Sequence().SetUpdate(true)
            .Append(s.Circle.DOFillAmount(1, 0.6f))
            .Append(s.Text.DOFade(1, 0.3f))
            .OnComplete(() =>
                s.Circle.transform.DOScale(1.05f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true));
    }

    public void OnStepClicked()
    {
        if (!running)
            return;

        Step s = Steps[current];
        s.Circle.transform.DOKill();
        s.Group.SetActive(false);

        if (s.clickFirstIngredient)
            InvokeFirstIngredient();
        else if (s.TargetButton != null)
            s.TargetButton.onClick.Invoke();

        DOVirtual.DelayedCall(0.4f, () => Show(current + 1)).SetUpdate(true);
    }

    void InvokeFirstIngredient()
    {
        IngredientUI item = FindFirstIngredient();
        if (item != null && item.Button != null)
            item.Button.onClick.Invoke();
    }

    IngredientUI FindFirstIngredient()
    {
        if (ingredientPager == null)
            return null;

        return ingredientPager.GetComponentInChildren<IngredientUI>(false);
    }
}