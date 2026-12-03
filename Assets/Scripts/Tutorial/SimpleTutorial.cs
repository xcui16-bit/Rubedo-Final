using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Invector.vCharacterController;
using Yarn.Unity;
using System;

public class SimpleTutorial : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public GameObject Group;   
        public Image Circle;       
        public CanvasGroup Text;    
        public Button BookButton;  
    }

    public Step[] Steps;
    public GameObject Overlay;         
    public GameObject BlurVolume;     
    public MonoBehaviour[] LockScripts; 

    [Header("Yarn")]
    public DialogueRunner dialogueRunner;
    public string afterTutorialNode = "A1_AfterTutorial";
    public RecipeBookUI recipeBook;
    public float lastStepHold = 1.2f;
    public vThirdPersonInput playerInput;

    int current;
    bool pending;
    bool running;
    bool done;
    bool advancing;

   void Awake()
    {
        dialogueRunner.AddCommandHandler("start_tutorial", () => {pending = true;});

        dialogueRunner.onDialogueComplete.AddListener(() =>
        {
            if(pending)
            {
                pending = false;
                StartTutorial();
            }
        });
    }

    private void StartTutorial()
    {
        if(running || done) return;
        running = true;
        if (Overlay) Overlay.SetActive(true);
        if (BlurVolume) BlurVolume.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Show(0);
    }

    void LateUpdate()
    {
        if (!running)
            return;

        if (playerInput == null)
            playerInput = FindFirstObjectByType<vThirdPersonInput>();

        if (playerInput != null)
            playerInput.suppressInput = true;
    }

    void Show(int index)
    {
        current = index;

        if (current >= Steps.Length)
        {
            running = false;
            done = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Overlay) Overlay.SetActive(false);
            if (BlurVolume) BlurVolume.SetActive(false);
            StartAfterTutorial();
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
        if (advancing)
            return;

        Step s = Steps[current];
        s.Circle.transform.DOKill();

        if (s.BookButton != null)
            s.BookButton.onClick.Invoke();

        bool last = current == Steps.Length - 1;
        if (!last)
            s.Group.SetActive(false);

        advancing = true;
        DOVirtual.DelayedCall(last ? lastStepHold : 0.4f, () =>
        {
            if (last)
                s.Group.SetActive(false);
            advancing = false;
            Show(current + 1);
        }).SetUpdate(true);
    }

    void StartAfterTutorial()
    {
        if (recipeBook != null)
            recipeBook.Close();

        if (dialogueRunner == null || dialogueRunner.IsDialogueRunning)
            return;

        if (string.IsNullOrEmpty(afterTutorialNode))
            return;

        dialogueRunner.StartDialogue(afterTutorialNode);
    }

    // void SetLock(bool on)
    // {
    //     Overlay.SetActive(on);
    //     BlurVolume.SetActive(on);
    //     foreach (var m in LockScripts) m.enabled = !on;

    //     Cursor.visible = on;
    //     Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked; 
    // }
}
