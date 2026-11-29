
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
                StoryGlow.Unhighlight("AlchemyTable");

            Debug.Log(
                "Crafted: " + result.ingredientName +
                " | Flag: " + entry.yarnFlag
            );

            return;
        }
    }
}
