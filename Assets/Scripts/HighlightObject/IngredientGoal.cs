using UnityEngine;
using Yarn.Unity;

public class IngredientGoal : MonoBehaviour
{
    public static IngredientGoal Instance { get; private set; }

    public IngredientSO sage;
    public IngredientSO water;
    public DialogueRunner dialogueRunner;
    public string dialogueNode = "A1_IngredientsReady";

    bool started;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Debug.LogWarning("Multiple IngredientGoal instances.", this);

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void NotifyPickup()
    {
        if (started)
            return;

        if (sage == null || water == null)
        {
            Debug.LogWarning("IngredientGoal is missing Sage or Water.", this);
            return;
        }

        if (IngredientBarUI.Instance == null)
            return;

        if (!IngredientBarUI.Instance.Has(sage) ||
            !IngredientBarUI.Instance.Has(water))
            return;

        if (dialogueRunner == null ||
            dialogueRunner.IsDialogueRunning ||
            string.IsNullOrEmpty(dialogueNode))
            return;

        started = true;
        dialogueRunner.StartDialogue(dialogueNode);
    }
}
