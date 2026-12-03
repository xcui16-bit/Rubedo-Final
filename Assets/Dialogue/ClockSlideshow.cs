using System;
using System.Collections.Generic;
using DG.Tweening;
using Invector.vCharacterController;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class ClockSlideshow : MonoBehaviour
{
    [Serializable]
    public class Cue
    {
        public string id;
        public Sprite first;
        public Sprite second;
        public string yarnNode;
    }

    [Header("Dialogue")]
    public DialogueRunner dialogueRunner;
    public string act1Node = "A1_OpeningThought";

    [Header("Act 1")]
    public Sprite act1Image;

    [Header("UI")]
    public GameObject panel;
    public Image slideImage;
    public Image blackImage;

    [Header("Player")]
    public vThirdPersonInput playerInput;

    [Header("Cues")]
    public Cue[] cues;

    public static bool IsOpen { get; private set; }

    const float FadeSeconds = 0.4f;
    const float BlackHoldSeconds = 0.1f;

    enum Phase { Idle, Act1, First, Second }

    Phase phase = Phase.Idle;
    Cue activeCue;
    bool animating;
    bool inputLocked;
    bool restorePlayerInput;
    Sequence fadeTween;

    void Awake()
    {
        SetBlackAlpha(0f);

        if (panel != null)
            panel.SetActive(false);

        IsOpen = false;
        ReportDuplicateCues();
    }

    void Start()
    {
        PlayAct1();
    }

    void OnDestroy()
    {
        KillFade();

        if (!IsOpen)
            return;

        IsOpen = false;
        RestoreInput();
    }

    public void PlayBeforeDialogue(string id)
    {
        if (IsOpen)
        {
            Debug.LogError("ClockSlideshow: a transition is already open.", this);
            return;
        }

        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError("ClockSlideshow: PlayBeforeDialogue was called with an empty id.", this);
            return;
        }

        int matches = CountCues(id, out Cue cue);

        if (matches == 0)
        {
            Debug.LogError("ClockSlideshow: no cue with id \"" + id + "\".", this);
            return;
        }

        if (matches > 1)
        {
            Debug.LogError("ClockSlideshow: cue id \"" + id + "\" is duplicated.", this);
            return;
        }

        if (cue.first == null || cue.second == null)
        {
            Debug.LogError(
                "ClockSlideshow: cue \"" + id + "\" is missing its " + MissingImages(cue) + ".",
                this);
            return;
        }

        if (string.IsNullOrEmpty(cue.yarnNode))
        {
            Debug.LogError("ClockSlideshow: cue \"" + id + "\" has an empty yarnNode.", this);
            return;
        }

        activeCue = cue;
        phase = Phase.First;

        if (!Open(cue.first))
        {
            activeCue = null;
            phase = Phase.Idle;
        }
    }

    public void Advance()
    {
        if (!IsOpen || animating)
            return;

        if (phase == Phase.Act1)
        {
            CloseAndStart(act1Node);
            return;
        }

        if (phase == Phase.First)
        {
            FadeToSecond();
            return;
        }

        if (phase == Phase.Second && activeCue != null)
            CloseAndStart(activeCue.yarnNode);
    }

    void PlayAct1()
    {
        if (act1Image == null)
        {
            Debug.LogError("ClockSlideshow: act1Image is not assigned.", this);
            return;
        }

        if (string.IsNullOrEmpty(act1Node))
        {
            Debug.LogError("ClockSlideshow: act1Node is empty.", this);
            return;
        }

        phase = Phase.Act1;

        if (!Open(act1Image))
            phase = Phase.Idle;
    }

    bool Open(Sprite sprite)
    {
        if (panel == null || slideImage == null)
        {
            Debug.LogError("ClockSlideshow: panel or slide Image is not assigned.", this);
            return false;
        }

        KillFade();
        slideImage.sprite = sprite;
        SetBlackAlpha(0f);
        panel.SetActive(true);
        LockInput();
        IsOpen = true;
        return true;
    }

    void FadeToSecond()
    {
        if (activeCue == null || activeCue.second == null || slideImage == null)
        {
            Debug.LogError("ClockSlideshow: cannot fade, the second image is missing.", this);
            return;
        }

        if (blackImage == null)
        {
            Debug.LogError("ClockSlideshow: blackImage is not assigned.", this);
            return;
        }

        animating = true;
        SetBlackAlpha(0f);

        Cue cue = activeCue;
        fadeTween = DOTween.Sequence().SetUpdate(true);
        fadeTween.Append(blackImage.DOFade(1f, FadeSeconds).SetEase(Ease.InOutSine));
        fadeTween.AppendCallback(() =>
        {
            if (slideImage != null)
                slideImage.sprite = cue.second;
        });
        fadeTween.AppendInterval(BlackHoldSeconds);
        fadeTween.Append(blackImage.DOFade(0f, FadeSeconds).SetEase(Ease.InOutSine));
        fadeTween.OnComplete(() =>
        {
            fadeTween = null;
            animating = false;
            SetBlackAlpha(0f);
            phase = Phase.Second;
        });
    }

    void CloseAndStart(string node)
    {
        if (string.IsNullOrEmpty(node))
        {
            Debug.LogError("ClockSlideshow: yarn node is empty.", this);
            return;
        }

        if (dialogueRunner == null)
        {
            Debug.LogError("ClockSlideshow: DialogueRunner is not assigned.", this);
            return;
        }

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogError(
                "ClockSlideshow: dialogue is already running, so \"" + node + "\" was not started.",
                this);
            return;
        }

        KillFade();

        if (panel != null)
            panel.SetActive(false);

        IsOpen = false;
        phase = Phase.Idle;
        activeCue = null;
        RestoreInput();
        dialogueRunner.StartDialogue(node);
    }

    void LockInput()
    {
        if (inputLocked)
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerInput == null)
        {
            Debug.LogError("ClockSlideshow: vThirdPersonInput is not assigned.", this);
        }
        else
        {
            restorePlayerInput = playerInput.enabled;
            playerInput.enabled = false;
        }

        inputLocked = true;
    }

    void RestoreInput()
    {
        if (!inputLocked)
            return;

        if (playerInput != null)
            playerInput.enabled = restorePlayerInput;

        inputLocked = false;
    }

    void KillFade()
    {
        if (fadeTween != null && fadeTween.IsActive())
            fadeTween.Kill();

        fadeTween = null;
        animating = false;
        SetBlackAlpha(0f);
    }

    void SetBlackAlpha(float alpha)
    {
        if (blackImage == null)
            return;

        Color color = blackImage.color;
        color.r = 0f;
        color.g = 0f;
        color.b = 0f;
        color.a = alpha;
        blackImage.color = color;
    }

    void ReportDuplicateCues()
    {
        if (cues == null)
            return;

        var seen = new HashSet<string>();
        var reported = new HashSet<string>();

        for (int i = 0; i < cues.Length; i++)
        {
            Cue cue = cues[i];

            if (cue == null || string.IsNullOrEmpty(cue.id))
            {
                Debug.LogError("ClockSlideshow: a cue has an empty id.", this);
                continue;
            }

            if (!seen.Add(cue.id) && reported.Add(cue.id))
                Debug.LogError("ClockSlideshow: cue id \"" + cue.id + "\" is duplicated.", this);
        }
    }

    int CountCues(string id, out Cue found)
    {
        found = null;
        int count = 0;

        if (cues == null)
            return 0;

        for (int i = 0; i < cues.Length; i++)
        {
            Cue cue = cues[i];

            if (cue == null || cue.id != id)
                continue;

            count++;

            if (found == null)
                found = cue;
        }

        return count;
    }

    static string MissingImages(Cue cue)
    {
        if (cue.first == null && cue.second == null)
            return "first and second images";

        if (cue.first == null)
            return "first image";

        return "second image";
    }
}
