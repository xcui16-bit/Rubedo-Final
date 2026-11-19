
using UnityEngine;
using Yarn.Unity;

public class TeleportDoor : MonoBehaviour
{
    [Header("Yarn")]
    public DialogueRunner dialogueRunner;
    public string dialogueNode;

    private static float blockedUntil = 0f;

    public static void BlockTriggersFor(float seconds)
    {
        blockedUntil = Mathf.Max(
            blockedUntil,
            Time.time + seconds
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only the player can activate the door
        if (!other.CompareTag("Player"))
            return;

        // Prevent immediate re-trigger after teleport
        if (Time.time < blockedUntil)
            return;

        if (dialogueRunner == null)
            return;

        if (dialogueRunner.IsDialogueRunning)
            return;

        if (string.IsNullOrEmpty(dialogueNode))
            return;

        dialogueRunner.StartDialogue(dialogueNode);
    }
}
