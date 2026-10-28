
using UnityEngine;

[RequireComponent(typeof(AlchemyWheelUI))]
public class AlchemyWheelPrototype : MonoBehaviour
{
    [Header("Ingredients")]
    [SerializeField] private IngredientSO herbAsset;
    [SerializeField] private IngredientSO waterAsset;
    [SerializeField] private IngredientSO saltAsset;

    private AlchemyWheelUI ui;
    private IngredientSO selected;
    private IngredientSO plantSlot;
    private IngredientSO waterSlot;
    private IngredientSO mineralSlot;

    enum Reaction
    {
        None,
        Heat,
        Grind,
        Distill
    }

    private Reaction reaction;

    void Awake()
    {
        ui = GetComponent<AlchemyWheelUI>();
    }

    void Start()
    {
        ResetWheel();
    }

    // -选择材料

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

    // 放置材料

    public void PlacePlant()
    {
        Place(ref plantSlot);
    }

    public void PlaceWater()
    {
        Place(ref waterSlot);
    }

    public void PlaceMineral()
    {
        Place(ref mineralSlot);
    }

    void Place(ref IngredientSO slot)
    {
        if (selected == null)
        {
            ui.ShowResult("Select an ingredient first.");
            return;
        }

        // 同一种材料不能同时占两个位置
        if (plantSlot == selected)
            plantSlot = null;

        if (waterSlot == selected)
            waterSlot = null;

        if (mineralSlot == selected)
            mineralSlot = null;

        slot = selected;
        selected = null;

        ui.ShowResult("Ingredient placed.");
        UpdateUI();
    }

    //REACTION 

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

    //  COMBINE 

    public void Combine()
    {
        if (herbAsset == null ||
            waterAsset == null ||
            saltAsset == null)
        {
            Debug.LogError("Assign all ingredient assets!");
            return;
        }

        if (reaction == Reaction.None)
        {
            ui.ShowResult("Select a reaction.");
            return;
        }

        bool success =
            plantSlot == herbAsset &&
            waterSlot == waterAsset &&
            mineralSlot == null &&
            reaction == Reaction.Heat;

        if (success)
        {
            ui.ShowResult("Success! Healing Tonic!");
        }
        else
        {
            ui.ShowResult("Failed Reaction. Try again.");
        }
    }

    //重置

    public void ResetWheel()
    {
        selected = null;
        plantSlot = null;
        waterSlot = null;
        mineralSlot = null;

        reaction = Reaction.None;

        ui.ShowResult("Select your ingredients.");
        UpdateUI();
    }

    // UPDATE DISPLAY 

    void UpdateUI()
    {
        ui.UpdateUI(
            GetItemName(plantSlot),
            GetItemName(waterSlot),
            GetItemName(mineralSlot),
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
