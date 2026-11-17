using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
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

    int current;
    bool pending;
    bool running;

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
        if(running || PlayerPrefs.GetInt("TutorialDone", 0) == 1) return;
        running = true;
        SetLock(true);
        Show(0);
    }

    void Show(int index)
    {
        current = index;

        if (current >= Steps.Length)
        {
            SetLock(false);
            PlayerPrefs.SetInt("TutorialDone", 1);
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
        Step s = Steps[current];
        s.Circle.transform.DOKill();
        s.Group.SetActive(false);

        s.BookButton.onClick.Invoke();

        DOVirtual.DelayedCall(0.4f, () => Show(current + 1)).SetUpdate(true);
    }

    void SetLock(bool on)
    {
        Overlay.SetActive(on);
        BlurVolume.SetActive(on);
        foreach (var m in LockScripts) m.enabled = !on;

        Cursor.visible = on;
        Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked; 
    }

    [ContextMenu("Reset Tutorial")]
    void ResetTutorial() => PlayerPrefs.DeleteKey("TutorialDone");
}
