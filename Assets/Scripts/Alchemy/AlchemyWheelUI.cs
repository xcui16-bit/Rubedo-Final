
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlchemyWheelUI : MonoBehaviour
{
    [Header("Four Element Slots")]
    public TMP_Text fireText;
    public TMP_Text airText;
    public TMP_Text waterText;
    public TMP_Text earthText;

    [Header("Other UI Text")]
    public TMP_Text selectedText;
    public TMP_Text reactionText;
    public TMP_Text resultText;

    [Header("Wheel Image")]
    public Image wheelImage;
    internal static object Instance;

    // UPDATE WHEEL DISPLAY

    public void UpdateUI(
        string fire,
        string air,
        string water,
        string earth,
        string selected,
        string reaction)
    {
        SetText(fireText, "Fire: " + fire);
        SetText(airText, "Air: " + air);
        SetText(waterText, "Water: " + water);
        SetText(earthText, "Earth: " + earth);

        SetText(selectedText, "Selected: " + selected);
        SetText(reactionText, "Reaction: " + reaction);
    }

    static void SetText(TMP_Text label, string value)
    {
        if (label != null)
            label.text = value;
    }

    // SHOW REACTION RESULT

  

public void ShowResult(string message)
{
    bool success = message.StartsWith("Success");
    bool failed = message.StartsWith("Failed");

    if (resultText != null)
    {
        resultText.text = message;
        if (success)
            resultText.color = new Color(0.45f, 1f, 0.45f);
        else if (failed)
            resultText.color = new Color(1f, 0.42f, 0.35f);
        else
            resultText.color = new Color(1f, 0.93f, 0.65f);
    }

    if (wheelImage == null)
        return;

    if (success)
        wheelImage.color = new Color(0.22f, 0.42f, 0.2f);
    else if (failed)
        wheelImage.color = new Color(0.48f, 0.16f, 0.12f);
}

// Restore original wheel image color
public void ResetWheelColor()
{
    if (wheelImage != null)
        wheelImage.color = Color.white;
}


}
