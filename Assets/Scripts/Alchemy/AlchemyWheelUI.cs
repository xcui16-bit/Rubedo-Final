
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

    // UPDATE WHEEL DISPLAY

    public void UpdateUI(
        string fire,
        string air,
        string water,
        string earth,
        string selected,
        string reaction)
    {
        fireText.text = "Fire: " + fire;
        airText.text = "Air: " + air;
        waterText.text = "Water: " + water;
        earthText.text = "Earth: " + earth;

        selectedText.text = "Selected: " + selected;
        reactionText.text = "Reaction: " + reaction;
    }

    // SHOW REACTION RESULT

  

public void ShowResult(string message)
{
    resultText.text = message;

    bool success = message.StartsWith("Success");
    bool failed = message.StartsWith("Failed");

    if (success)
    {
        // Success: Green
        resultText.color = new Color(0.45f, 1f, 0.45f);

        if (wheelImage != null)
            wheelImage.color = new Color(0.22f, 0.42f, 0.2f);
    }
    else if (failed)
    {
        // Failed: Red
        resultText.color = new Color(1f, 0.42f, 0.35f);

        if (wheelImage != null)
            wheelImage.color = new Color(0.48f, 0.16f, 0.12f);
    }
    else
    {
        // Normal: Only change text color
        resultText.color = new Color(1f, 0.93f, 0.65f);

        // Do NOT change wheelImage.color here!
    }
}

// Restore original wheel image color
public void ResetWheelColor()
{
    if (wheelImage != null)
        wheelImage.color = Color.white;
}


}
