
using System;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class AlchemyStoryBridge : MonoBehaviour
{
    [Serializable]
    public class CraftedItemFlag
    {
        public IngredientSO item;
        public string yarnFlag;

        [Header("Story Lock")]
        [Tooltip("Yarn bool that must already be true before this craft sets yarnFlag or plays success dialogue.")]
        public string requiredFlag;

        [Header("Success Dialogue")]
        public string successNode;
        public string dialogueDoneFlag;

        [Header("Inventory")]
        public bool addToInventory;
    }

    [Header("Yarn")]
    public DialogueRunner dialogueRunner;

    [Header("Inventory")]
    public IngredientBarUI inventory;

    [Header("Crafted Items")]
    public CraftedItemFlag[] craftedItems;

    [Header("Act I Dialogue")]
    public string successNode = "A1_HealingTonicSuccess";
    public string failNode = "A1_CraftFailed";
    public string repeatFailNode = "A1_CraftFailedAgain";

    private int failCount;
    private bool successPlayed;

    private IngredientSO pendingResult;
    private string pendingSuccessNode;

    private readonly HashSet<IngredientSO> playedSuccessItems =
        new HashSet<IngredientSO>();

    public void RecordCraft(IngredientSO result)
    {
        if (result == null || dialogueRunner == null)
            return;

        foreach (CraftedItemFlag entry in craftedItems)
        {
            if (entry.item != result)
                continue;

            if (!string.IsNullOrEmpty(entry.requiredFlag))
            {
                dialogueRunner.VariableStorage.TryGetValue<bool>(
                    entry.requiredFlag.Trim(),
                    out bool allowed
                );

                if (!allowed)
                {
                    Debug.Log(
                        "[CRAFT] " + result.ingredientName +
                        " crafted before " + entry.requiredFlag.Trim() +
                        "; skipping story flag and dialogue."
                    );
                    return;
                }
            }

            bool wasCrafted = false;

            // Record the crafted item in Yarn.
            if (!string.IsNullOrEmpty(entry.yarnFlag))
            {
                dialogueRunner.VariableStorage.TryGetValue<bool>(
                    entry.yarnFlag,
                    out wasCrafted
                );

                dialogueRunner.VariableStorage.SetValue(
                    entry.yarnFlag,
                    true
                );
            }

            // Preserve the original Act I glow behavior.
            if (entry.yarnFlag == "$healingTonicCrafted")
            {
                StoryGlow.Unhighlight("AlchemyTable");
            }

            // Add selected crafted products to Inventory.
            if (entry.addToInventory && !wasCrafted)
            {
                if (inventory != null)
                {
                    inventory.AddItem(result);
                }
                else
                {
                    Debug.LogWarning(
                        "[CRAFT] IngredientBarUI not assigned!"
                    );
                }
            }

            // Trim so a trailing space or tab in the Inspector cannot miss the Yarn node.
            string node = entry.successNode?.Trim();

            // Keep compatibility with the old Healing Tonic setup.
            if (string.IsNullOrEmpty(node) &&
                entry.yarnFlag == "$healingTonicCrafted")
            {
                node = successNode?.Trim();
            }

            bool dialogueDone = false;

            if (!string.IsNullOrEmpty(entry.dialogueDoneFlag))
            {
                dialogueRunner.VariableStorage.TryGetValue<bool>(
                    entry.dialogueDoneFlag,
                    out dialogueDone
                );
            }

            if (!dialogueDone &&
                !playedSuccessItems.Contains(result) &&
                !string.IsNullOrEmpty(node))
            {
                pendingResult = result;
                pendingSuccessNode = node;
            }

            Debug.Log(
                "[CRAFT] " + result.ingredientName +
                " | Flag: " + entry.yarnFlag +
                " | Dialogue: " + node
            );

            return;
        }

        Debug.LogWarning(
            "[CRAFT] No Crafted Items entry for: " +
            result.ingredientName
        );
    }

    public void NotifyCraftFailed()
    {
        if (successPlayed ||
            dialogueRunner == null ||
            dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        failCount++;

        string node = failCount == 1
            ? failNode
            : repeatFailNode;

        if (!string.IsNullOrEmpty(node))
        {
            dialogueRunner.StartDialogue(node);
        }
    }

    public bool PlayPendingSuccessDialogue()
    {
        if (pendingResult == null ||
            string.IsNullOrEmpty(pendingSuccessNode) ||
            dialogueRunner == null)
        {
            return false;
        }

        if (dialogueRunner.IsDialogueRunning)
        {
            Debug.LogWarning(
                "[CRAFT] Cannot start dialogue while another is running."
            );
            return false;
        }

        IngredientSO result = pendingResult;
        string node = pendingSuccessNode;

        pendingResult = null;
        pendingSuccessNode = null;

        Debug.Log("[CRAFT] Starting dialogue: " + node);

        dialogueRunner.StartDialogue(node);

        playedSuccessItems.Add(result);

        if (node == successNode)
        {
            successPlayed = true;
        }

        return true;
    }
}
