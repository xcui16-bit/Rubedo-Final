
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(AlchemyWheelUI))]
public class AlchemyWheelPrototype : MonoBehaviour
{
    public static AlchemyWheelPrototype Instance;

    [Header("Ingredients")]
    [SerializeField] private IngredientSO herbAsset;
    [SerializeField] private IngredientSO waterAsset;
    [SerializeField] private IngredientSO saltAsset;

    [Header("Recipes")]
    [SerializeField] private RecipeSO[] recipes;

    public UnityEvent<IngredientSO> OnIngredientSelected;
    [Header("Crafting Events")]
    public UnityEvent<IngredientSO> OnCraftSucceeded;

    private AlchemyWheelUI ui;
    private IngredientSO selected;

    // Four Elements
    private IngredientSO fireSlot;
    private IngredientSO airSlot;
    private IngredientSO waterSlot;
    private IngredientSO earthSlot;

    private Reaction reaction;

    void Awake()
    {
        Instance = this;
        ui = GetComponent<AlchemyWheelUI>();
        BindResetButtons();
        BindWheelClickSounds();
        DisableBackgroundRaycasts();
    }

    void Start()
    {
        ResetWheel();
    }

    void BindResetButtons()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (button.gameObject.name != "ResetButton")
                continue;

            Canvas canvas = button.GetComponentInParent<Canvas>();
            button.onClick.AddListener(() => ResetCanvas(canvas));
        }
    }

    void BindWheelClickSounds()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (!IsWheelActionButton(button.gameObject.name))
                continue;

            button.onClick.AddListener(PlayWheelClick);
        }
    }

    static bool IsWheelActionButton(string objectName)
    {
        switch (objectName)
        {
            case "Fire":
            case "Air":
            case "Water":
            case "Earth":
            case "CombineButton":
            case "ResetButton":
                return true;
            default:
                return false;
        }
    }

    static void PlayWheelClick()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayClick();
    }

    void DisableBackgroundRaycasts()
    {
        foreach (var image in GetComponentsInChildren<Image>(true))
        {
            if (image.gameObject.name == "BGImage")
                image.raycastTarget = false;
        }
    }

    void ResetCanvas(Canvas canvas)
    {
        AlchemyWheelUI match = FindUi(canvas);
        if (match != null)
        {
            ui = match;
            FillMissingRefs(ui);
        }

        ClearWheel();
    }

    void EnsureUi()
    {
        Canvas currentCanvas = ui != null ? ui.GetComponentInParent<Canvas>() : null;
        if (currentCanvas != null && currentCanvas.gameObject.activeInHierarchy)
        {
            FillMissingRefs(ui);
            return;
        }

        foreach (var candidate in GetComponentsInChildren<AlchemyWheelUI>(true))
        {
            Canvas canvas = candidate.GetComponentInParent<Canvas>();
            if (canvas == null || !canvas.gameObject.activeInHierarchy)
                continue;

            ui = candidate;
            FillMissingRefs(ui);
            return;
        }
    }

    static AlchemyWheelUI FindUi(Canvas canvas)
    {
        if (canvas == null)
            return null;

        return canvas.GetComponentInChildren<AlchemyWheelUI>(true);
    }

    static void FillMissingRefs(AlchemyWheelUI target)
    {
        Canvas canvas = target.GetComponentInParent<Canvas>();
        if (canvas == null)
            return;

        Transform root = canvas.transform;
        if (target.fireText == null)
            target.fireText = FindNamedText(root, "FireText");
        if (target.airText == null)
            target.airText = FindNamedText(root, "AirText");
        if (target.waterText == null)
            target.waterText = FindNamedText(root, "WaterText");
        if (target.earthText == null)
            target.earthText = FindNamedText(root, "EarthText");
        if (target.selectedText == null)
            target.selectedText = FindNamedText(root, "SelectedText");
        if (target.reactionText == null)
            target.reactionText = FindNamedText(root, "ReactionText");
        if (target.resultText == null)
            target.resultText = FindNamedText(root, "ResultText");
        if (target.wheelImage == null)
        {
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.gameObject.name == "WheelImage")
                {
                    target.wheelImage = image;
                    break;
                }
            }
        }
    }

    static TMP_Text FindNamedText(Transform root, string objectName)
    {
        foreach (var label in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (label.gameObject.name == objectName)
                return label;
        }

        return null;
    }

    // SELECT INGREDIENTS

    public void SelectHerb()
    {
        Select(herbAsset);
    }

    public void SelectWater()
    {
        Select(waterAsset);
    }

    public void SelectSalt()
    {
        Select(saltAsset);
    }

    // Allows buttons to pass any IngredientSO
    public void SelectIngredient(IngredientSO item)
    {
        Select(item);
        if (item != null && GameAudio.Instance != null)
            GameAudio.Instance.PlayClip(item.selectClip);
        OnIngredientSelected.Invoke(item);
    }

    void Select(IngredientSO item)
    {
        if (item == null)
        {
            Debug.LogError("Ingredient asset is missing!");
            return;
        }

        selected = item;
        ui.ShowResult("Choose a position.");
        UpdateUI();
    }

    // PLACE INGREDIENTS

    public void PlaceFire()
    {
        Place(ref fireSlot);
    }

    public void PlaceAir()
    {
        Place(ref airSlot);
    }

    public void PlaceWater()
    {
        Place(ref waterSlot);
    }

    public void PlaceEarth()
    {
        Place(ref earthSlot);
    }

    void Place(ref IngredientSO slot)
    {
        if (selected == null)
        {
            ui.ShowResult("Select an ingredient first.");
            return;
        }

        // Remove the same ingredient from other slots
        if (fireSlot == selected)
            fireSlot = null;

        if (airSlot == selected)
            airSlot = null;

        if (waterSlot == selected)
            waterSlot = null;

        if (earthSlot == selected)
            earthSlot = null;

        slot = selected;
        selected = null;

        ui.ShowResult("Ingredient placed.");
        UpdateUI();
    }

    // REACTIONS

    public void SelectHeat()
    {
        reaction = Reaction.Heat;
        UpdateUI();
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayHeat();
    }

    public void SelectDistill()
    {
        reaction = Reaction.Distill;
        UpdateUI();
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDistill();
    }

    public void SelectGrind()
    {
        reaction = Reaction.Grind;
        UpdateUI();
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayGrind();
    }

    // COMBINE

    public void Combine()
{
    // Check reaction
    if (reaction == Reaction.None)
    {
        ui.ShowResult("Select a reaction.");
        return;
    }

    // Four elemental slots
    IngredientSO[] placed =
    {
        fireSlot,
        airSlot,
        waterSlot,
        earthSlot
    };

    // Corresponding elemental positions
    AlchemyPosition[] positions =
    {
        AlchemyPosition.Fire,
        AlchemyPosition.Air,
        AlchemyPosition.Water,
        AlchemyPosition.Earth
    };

    int count = 0;

    // Check ingredients and their positions
    for (int i = 0; i < placed.Length; i++)
    {
        if (placed[i] == null)
            continue;

        // Validate elemental position
        if (placed[i].correctPosition != positions[i])
        {
            ui.ShowResult(
                "Failed Reaction. Wrong position."
            );
            NotifyCraftFailed();
            return;
        }

        count++;
    }

    // Support 2 or 3 ingredients
    if (count != 2 && count != 3)
    {
        ui.ShowResult(
            "Select two or three ingredients."
        );
        return;
    }

    // Check RecipeSO assets
    if (recipes == null || recipes.Length == 0)
    {
        Debug.LogError("No RecipeSO assets assigned!");
        return;
    }

    // Find matching recipe
    foreach (RecipeSO recipe in recipes)
    {
        if (recipe == null)
            continue;

        if (recipe.Matches(placed, reaction))
        {
            if (recipe.result == null)
            {
                Debug.LogError(
                    "Recipe result is missing: " + recipe.name
                );
                return;
            }

          ui.ShowResult(
         "Prepared: " + recipe.result.ingredientName);
            OnCraftSucceeded?.Invoke(recipe.result);

            return;
        }
    }

    // No recipe matched
    ui.ShowResult("Failed Reaction. Try again.");
    NotifyCraftFailed();
}

void NotifyCraftFailed()
{
    AlchemyStoryBridge bridge = FindAnyObjectByType<AlchemyStoryBridge>();
    if (bridge != null)
        bridge.NotifyCraftFailed();
}

 // Reset
public void ResetWheel()
{
    EnsureUi();
    ClearWheel();
}

void ClearWheel()
{
    selected = null;

    fireSlot = null;
    airSlot = null;
    waterSlot = null;
    earthSlot = null;

    reaction = Reaction.None;

    if (ui == null)
        return;

    ui.ShowResult("Select your ingredients.");
    ui.ResetWheelColor();
    UpdateUI();
}


    // UPDATE DISPLAY

    void UpdateUI()
    {
        ui.UpdateUI(
            GetItemName(fireSlot),
            GetItemName(airSlot),
            GetItemName(waterSlot),
            GetItemName(earthSlot),
            GetItemName(selected),
            reaction.ToString()
        );
    }

    string GetItemName(IngredientSO item)
    {
        if (item == null)
            return "None";

        return item.ingredientName;
    }
    public void SetActiveUI(AlchemyWheelUI newUI)
{
    if (newUI == null)
    {
        Debug.LogError("Alchemy Wheel UI is missing!");
        return;
    }

    if (newUI.GetComponentInParent<Canvas>() == null)
    {
        EnsureUi();
        ClearWheel();
        return;
    }

    ui = newUI;
    FillMissingRefs(ui);
    ClearWheel();

    Debug.Log("Active Alchemy UI: " + newUI.gameObject.name);
}

}
