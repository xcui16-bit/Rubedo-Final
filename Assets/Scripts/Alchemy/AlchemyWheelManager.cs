
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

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
    }

    void Start()
    {
        ResetWheel();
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
    }

    public void SelectDistill()
    {
        reaction = Reaction.Distill;
        UpdateUI();
    }

    public void SelectGrind()
    {
        reaction = Reaction.Grind;
        UpdateUI();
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
    selected = null;

    fireSlot = null;
    airSlot = null;
    waterSlot = null;
    earthSlot = null;

    reaction = Reaction.None;

    ui.ShowResult("Select your ingredients.");

    // Restore the original wheel color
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

    // Change the currently controlled UI
    ui = newUI;

    // Clear materials and update the new interface
    ResetWheel();

    Debug.Log("Active Alchemy UI: " + newUI.gameObject.name);
}

}
