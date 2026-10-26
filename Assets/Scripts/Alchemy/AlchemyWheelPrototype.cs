using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlchemyWheelPrototype : MonoBehaviour
{
    public TMP_Text plantText;
    public TMP_Text waterText;
    public TMP_Text mineralText;
    public TMP_Text selectedText;
    public TMP_Text reactionText;
    public TMP_Text resultText;

    enum Ingredient
    {
        None,
        Herb,
        Water,
        Salt
    }

    enum Reaction
    {
        None,
        Heat,
        Grind,
        Distill
    }

    Ingredient selected;
    Ingredient plant;
    Ingredient water;
    Ingredient mineral;
    Reaction reaction;
    Image wheelImage;

    void Start()
    {
        var wheelObject = GameObject.Find("WheelImage");
        if (wheelObject != null)
            wheelImage = wheelObject.GetComponent<Image>();

        PlaceResultInView();
        BringControlsOnScreen();
        ResetWheel();
    }

    public void SelectHerb()
    {
        Select(Ingredient.Herb);
    }

    public void SelectWater()
    {
        Select(Ingredient.Water);
    }

    public void SelectSalt()
    {
        Select(Ingredient.Salt);
    }

    public void PlacePlant()
    {
        Place(ref plant);
    }

    public void PlaceWater()
    {
        Place(ref water);
    }

    public void PlaceMineral()
    {
        Place(ref mineral);
    }

    public void SelectHeat()
    {
        reaction = Reaction.Heat;
        UpdateUI();
    }

    public void Combine()
    {
        if (reaction == Reaction.None)
        {
            ShowResult("Select a reaction.");
            return;
        }

        bool success =
            plant == Ingredient.Herb &&
            water == Ingredient.Water &&
            mineral == Ingredient.None &&
            reaction == Reaction.Heat;

        ShowResult(success
            ? "Success! Healing Tonic!"
            : "Failed Reaction. Try again.");
    }

    public void ResetWheel()
    {
        selected = Ingredient.None;
        plant = Ingredient.None;
        water = Ingredient.None;
        mineral = Ingredient.None;
        reaction = Reaction.None;
        ShowResult("Select your ingredients.");
        UpdateUI();
    }

    void Select(Ingredient item)
    {
        selected = item;
        ShowResult("Choose a position.");
        UpdateUI();
    }

    void Place(ref Ingredient slot)
    {
        if (selected == Ingredient.None)
        {
            ShowResult("Select an ingredient first.");
            return;
        }

        if (plant == selected)
            plant = Ingredient.None;
        if (water == selected)
            water = Ingredient.None;
        if (mineral == selected)
            mineral = Ingredient.None;

        slot = selected;
        selected = Ingredient.None;
        ShowResult("Ingredient placed.");
        UpdateUI();
    }

    void ShowResult(string message)
    {
        resultText.text = message;
        resultText.fontSize = 40;
        resultText.color = message.StartsWith("Success")
            ? new Color(0.45f, 1f, 0.45f)
            : message.StartsWith("Failed")
                ? new Color(1f, 0.42f, 0.35f)
                : new Color(1f, 0.93f, 0.65f);

        if (wheelImage == null)
            return;

        wheelImage.color = message.StartsWith("Success")
            ? new Color(0.22f, 0.42f, 0.2f, 1f)
            : message.StartsWith("Failed")
                ? new Color(0.48f, 0.16f, 0.12f, 1f)
                : new Color(0.28f, 0.18f, 0.1f, 1f);
    }

    void PlaceResultInView()
    {
        var panel = resultText.transform.parent as RectTransform;
        if (panel != null && panel.name == "StatusPanel")
        {
            panel.anchoredPosition = new Vector2(0f, -470f);
            panel.sizeDelta = new Vector2(1400f, 120f);
        }

        var rect = resultText.rectTransform;
        rect.SetParent(resultText.canvas.transform, false);
        rect.SetAsLastSibling();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -330f);
        rect.sizeDelta = new Vector2(1200f, 80f);
        resultText.alignment = TextAlignmentOptions.Center;
        resultText.textWrappingMode = TextWrappingModes.NoWrap;
        resultText.overflowMode = TextOverflowModes.Overflow;
    }

    void BringControlsOnScreen()
    {
        MoveControl("IngredientPanel", new Vector2(-500f, 40f), new Vector2(260f, 250f));
        MoveControl("HeatButton", new Vector2(500f, 110f), new Vector2(220f, 56f));
        MoveControl("CombineButton", new Vector2(500f, 40f), new Vector2(220f, 56f));
        MoveControl("ResetButton", new Vector2(500f, -30f), new Vector2(220f, 56f));
    }

    static void MoveControl(string objectName, Vector2 position, Vector2 size)
    {
        var target = GameObject.Find(objectName);
        if (target == null)
            return;

        var rect = target.GetComponent<RectTransform>();
        if (rect == null)
            return;

        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    void UpdateUI()
    {
        plantText.text = $"Plant: {plant}";
        waterText.text = $"Water: {water}";
        mineralText.text = $"Mineral: {mineral}";
        selectedText.text = $"Selected: {selected}";
        reactionText.text = $"Reaction: {reaction}";
    }
}
