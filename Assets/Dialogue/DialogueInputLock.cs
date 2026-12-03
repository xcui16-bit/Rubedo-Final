using System.Collections.Generic;
using Invector.vCharacterController;
using UnityEngine;
using Yarn.Unity;

public class DialogueInputLock : MonoBehaviour
{
    public vThirdPersonInput playerInput;

    [Tooltip("These nodes leave movement and the camera unlocked. Empty uses the built-in door prompts.")]
    public string[] unlockedNodes;

    public static bool IsLocked { get; private set; }

    static readonly string[] DefaultUnlockedNodes =
    {
        "Door_LabToGarden",
        "Door_GardenToLab",
        "A2_BasementDoor",
        "A3_BasementExit",
    };

    DialogueRunner runner;
    CursorLockMode restoreCursorLock;
    bool restoreCursorVisible;
    HashSet<string> unlocked;

    void Awake()
    {
        runner = GetComponent<DialogueRunner>();
        if (runner == null)
            runner = FindFirstObjectByType<DialogueRunner>();

        if (runner == null)
        {
            Debug.LogError("DialogueInputLock: DialogueRunner was not found.", this);
            return;
        }

        string[] names = unlockedNodes != null && unlockedNodes.Length > 0
            ? unlockedNodes
            : DefaultUnlockedNodes;

        unlocked = new HashSet<string>();
        foreach (string name in names)
        {
            if (!string.IsNullOrWhiteSpace(name))
                unlocked.Add(name.Trim());
        }

        runner.onNodeStart ??= new UnityEventString();
        runner.onDialogueComplete ??= new UnityEngine.Events.UnityEvent();
        runner.onNodeStart.AddListener(OnNodeStarted);
        runner.onDialogueComplete.AddListener(Release);
    }

    void OnDestroy()
    {
        if (runner == null)
            return;

        runner.onNodeStart.RemoveListener(OnNodeStarted);
        runner.onDialogueComplete.RemoveListener(Release);

        if (IsLocked)
            Release();
    }

    void OnNodeStarted(string nodeName)
    {
        if (!string.IsNullOrEmpty(nodeName) && unlocked.Contains(nodeName.Trim()))
            Release();
        else
            Hold();
    }

    void Hold()
    {
        if (IsLocked)
            return;

        if (playerInput == null)
            playerInput = FindFirstObjectByType<vThirdPersonInput>();

        if (playerInput == null)
        {
            Debug.LogError("DialogueInputLock: vThirdPersonInput was not found.", this);
            return;
        }

        restoreCursorLock = Cursor.lockState;
        restoreCursorVisible = Cursor.visible;

        playerInput.suppressInput = true;
        playerInput.Halt();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        IsLocked = true;
    }

    void Release()
    {
        if (!IsLocked)
            return;

        IsLocked = false;

        if (playerInput != null)
            playerInput.suppressInput = false;

        Cursor.lockState = restoreCursorLock;
        Cursor.visible = restoreCursorVisible;
    }
}
