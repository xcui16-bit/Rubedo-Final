
using UnityEngine;
using Yarn.Unity;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class NPCDialogueInteract : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public DialogueRunner dialogueRunner;

    [Header("Dialogue")]
    public string nodeName;

    [Header("Interaction")]
    public float interactDistance = 2.5f;
    public GameObject interactPrompt;

    [Header("Story Requirement")]
    public string requiredYarnFlag = "";

    private bool validFlag = true;

    void Awake()
    {
        ResolvePlayer();

        nodeName = nodeName.Trim();
        requiredYarnFlag = requiredYarnFlag.Trim();

        // Yarn variable names must start with $
        if (!string.IsNullOrEmpty(requiredYarnFlag) &&
            !requiredYarnFlag.StartsWith("$"))
        {
            Debug.LogError(
                gameObject.name +
                ": Required Yarn Flag must start with $. " +
                "Current value: " + requiredYarnFlag
            );

            validFlag = false;
        }
    }

    void ResolvePlayer()
    {
        if (player != null && player.gameObject.activeInHierarchy)
            return;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null && found.activeInHierarchy)
            player = found.transform;
    }

    void Update()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
            ResolvePlayer();

        if (player == null || dialogueRunner == null)
            return;

        // Check player distance
        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        // Check Yarn story requirement
        bool unlocked = string.IsNullOrEmpty(requiredYarnFlag);

        if (!unlocked && validFlag)
        {
            var storage = dialogueRunner.VariableStorage;

            if (storage != null &&
                storage.TryGetValue<bool>(
                    requiredYarnFlag,
                    out bool flagValue))
            {
                unlocked = flagValue;
            }
        }

        // Interaction requirements
        bool canTalk =
            validFlag &&
            unlocked &&
            distance <= interactDistance &&
            !dialogueRunner.IsDialogueRunning &&
            !ClockSlideshow.IsOpen;

        // Show interaction prompt
        if (interactPrompt != null)
            interactPrompt.SetActive(canTalk);

        if (!canTalk)
            return;

        // Detect E key
        bool pressedE = false;

#if ENABLE_INPUT_SYSTEM
        pressedE =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

#elif ENABLE_LEGACY_INPUT_MANAGER
        pressedE = Input.GetKeyDown(KeyCode.E);
#endif

        if (pressedE)
        {
            if (string.IsNullOrEmpty(nodeName))
            {
                Debug.LogWarning(
                    gameObject.name +
                    ": Dialogue Node Name is empty!"
                );
                return;
            }

            dialogueRunner.StartDialogue(nodeName);
        }
    }
}
