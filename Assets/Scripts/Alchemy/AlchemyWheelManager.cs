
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
        if (reaction == Reaction.None)
        {
            ui.ShowResult("Select a reaction.");
            return;
        }

        // Slot 顺序一定要一样: Fire, Air, Water, Earth
        IngredientSO[] placed =
        {
            fireSlot,
            airSlot,
            waterSlot,
            earthSlot
        };

        // Must match the slot order above
        AlchemyPosition[] positions =
        {
            AlchemyPosition.Fire,
            AlchemyPosition.Air,
            AlchemyPosition.Water,
            AlchemyPosition.Earth
        };

        IngredientSO first = null;
        IngredientSO second = null;
        int count = 0;

        for (int i = 0; i < placed.Length; i++)
        {
            if (placed[i] == null)
                continue;

            // Check whether the position is correct
            if (placed[i].correctPosition != positions[i])
            {
                ui.ShowResult("Failed Reaction. Wrong position.");
                return;
            }

            if (count == 0)
                first = placed[i];
            else if (count == 1)
                second = placed[i];

            count++;
        }

        // Exactly two ingredients are required，这里要修改这里写死了只有两个
        if (count != 2)
        {
            ui.ShowResult("Select exactly two ingredients.");
            return;
        }

        if (recipes == null || recipes.Length == 0)
        {
            Debug.LogError("No RecipeSO assets assigned!");
            return;
        }

        // Find a matching RecipeSO
        foreach (RecipeSO recipe in recipes)
        {
            if (recipe == null)
                continue;

            if (recipe.Matches(first, second, reaction))
            {
                if (recipe.result == null)
                {
                    Debug.LogError(
                        "Recipe result is missing: " + recipe.name
                    );
                    return;
                }

                ui.ShowResult(
                    "Success! " + recipe.result.ingredientName
                );
                return;
            }
        }

        ui.ShowResult("Failed Reaction. Try again.");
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
}
