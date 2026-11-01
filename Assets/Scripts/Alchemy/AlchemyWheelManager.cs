
using UnityEngine;

[RequireComponent(typeof(AlchemyWheelUI))]
public class AlchemyWheelPrototype : MonoBehaviour
{
    [Header("Ingredients")]
    [SerializeField] private IngredientSO herbAsset;
    [SerializeField] private IngredientSO waterAsset;
    [SerializeField] private IngredientSO saltAsset;
    [Header("Recipes")]
    [SerializeField] private RecipeSO[] recipes;
    private AlchemyWheelUI ui;
    private IngredientSO selected;
    private IngredientSO plantSlot;
    private IngredientSO waterSlot;
    private IngredientSO mineralSlot;
    private IngredientSO moonSlot;
    private IngredientSO mercurySlot;
   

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

    //让按钮直接传入对应的 IngredientSO
    public void SelectIngredient(IngredientSO item)
    {
    Select(item);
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
    public void PlaceMoon()
    {
    Place(ref moonSlot);
    }

    public void PlaceMercury()
    {
    Place(ref mercurySlot);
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
        
        if (moonSlot == selected)
         moonSlot = null;

        if (mercurySlot == selected)
        mercurySlot = null;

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
    if (reaction == Reaction.None)
    {
        ui.ShowResult("Select a reaction.");
        return;
    }

    // 当前五个槽位中的材料
    IngredientSO[] placed =
    {
        plantSlot,
        waterSlot,
        mineralSlot,
        moonSlot,
        mercurySlot
    };

    // 每个槽位对应的符号
    AlchemyPosition[] positions =
    {
        AlchemyPosition.Plant,
        AlchemyPosition.Water,
        AlchemyPosition.Mineral,
        AlchemyPosition.Moon,
        AlchemyPosition.Mercury
    };

    IngredientSO first = null;
    IngredientSO second = null;
    int count = 0;

    for (int i = 0; i < placed.Length; i++)
    {
        if (placed[i] == null)
            continue;

        // 检查材料是否放在正确的符号位置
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

    // Conbine 我们当前的配方都需要恰好两种材料
    if (count != 2)
    {
        ui.ShowResult("Select exactly two ingredients.");
        return;
    }

    // 遍历所有 RecipeSO
    if (recipes == null || recipes.Length == 0)
    {
        Debug.LogError("No RecipeSO assets assigned!");
        return;
    }

    foreach (RecipeSO recipe in recipes)
    {
        if (recipe == null)
            continue;

        if (recipe.Matches(first, second, reaction))
        {
            if (recipe.result == null)
            {
                Debug.LogError("Recipe result is missing: " + recipe.name);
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


    //重置

    public void ResetWheel()
    {
        selected = null;
        plantSlot = null;
        waterSlot = null;
        mineralSlot = null;
        moonSlot = null;
        mercurySlot = null;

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
        GetItemName(moonSlot),
        GetItemName(mercurySlot),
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
