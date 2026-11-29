
using System;
using UnityEngine;
using Yarn.Unity;

public class AlchemyStoryBridge : MonoBehaviour
{
    [Serializable]
    public class CraftedItemFlag
    {
        public IngredientSO item;
        public string yarnFlag;
    }

    [Header("Yarn")]
    public DialogueRunner dialogueRunner;

    [Header("Crafted Items")]
    public CraftedItemFlag[] craftedItems;

    public string successNode = "A1_HealingTonicSuccess";
    public string failNode = "A1_CraftFailed";
    public string repeatFailNode = "A1_CraftFailedAgain";

    int failCount;
    bool successPlayed;
    bool pendingSuccess;


    public void RecordCraft(IngredientSO result)
    {
        if (result == null || dialogueRunner == null)
            return;

        foreach (CraftedItemFlag entry in craftedItems)
        {
            if (entry.item != result)
                continue;

            if (string.IsNullOrEmpty(entry.yarnFlag))
                return;

            dialogueRunner.VariableStorage.SetValue(
                entry.yarnFlag, true
            );

            if (entry.yarnFlag == "$healingTonicCrafted")
            {
                StoryGlow.Unhighlight("AlchemyTable");
                pendingSuccess = true;
            }

            Debug.Log(
                "Crafted: " + result.ingredientName +
                " | Flag: " + entry.yarnFlag
            );

            return;
        }
    }

    public void NotifyCraftFailed()
{
    if (successPlayed || dialogueRunner == null || dialogueRunner.IsDialogueRunning)
        return;

    failCount++;
    string node = failCount == 1 ? failNode : repeatFailNode;
    if (!string.IsNullOrEmpty(node))
        dialogueRunner.StartDialogue(node);
}
public void PlayPendingSuccessDialogue()
{
    if (!pendingSuccess || successPlayed || dialogueRunner == null)
        return;

    pendingSuccess = false;
    successPlayed = true;
    
    if (!dialogueRunner.IsDialogueRunning && !string.IsNullOrEmpty(successNode))
        dialogueRunner.StartDialogue(successNode);
}
}
