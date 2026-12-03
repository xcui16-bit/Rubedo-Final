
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
    bool highlighted;

    void Awake()
    {
        ResolvePlayer();

        nodeName = nodeName.Trim();
        requiredYarnFlag = requiredYarnFlag.Trim();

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

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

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

        bool canTalk =
            validFlag &&
            unlocked &&
            distance <= interactDistance &&
            !dialogueRunner.IsDialogueRunning &&
            !ClockSlideshow.IsOpen;

        if (!canTalk)
            return;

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
