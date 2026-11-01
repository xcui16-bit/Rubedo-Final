
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlchemyWheelUI : MonoBehaviour
{
    [Header("UI Text")]
    public TMP_Text plantText;
    public TMP_Text waterText;
    public TMP_Text mineralText;
    public TMP_Text moonText;
    public TMP_Text mercuryText;
    public TMP_Text selectedText;
    public TMP_Text reactionText;
    public TMP_Text resultText;

    [Header("Wheel Image")]
    public Image wheelImage;

    // 更新罗盘显示
    public void UpdateUI(
        string plant,
        string water,
        string mineral,
        string moon,
        string mercury,
        string selected,
        string reaction)
    {
        plantText.text = "Plant: " + plant;
        waterText.text = "Water: " + water;
        mineralText.text = "Mineral: " + mineral;
        moonText.text = "moon: " + moon;
        mercuryText.text="mercury"+mercury;
        selectedText.text = "Selected: " + selected;
        reactionText.text = "Reaction: " + reaction;
    }

    // 显示反应结果
    public void ShowResult(string message)
    {
        resultText.text = message;

        bool success = message.StartsWith("Success");
        bool failed = message.StartsWith("Failed");

        if (success)
        {
            resultText.color =
                new Color(0.45f, 1f, 0.45f);

            if (wheelImage != null)
                wheelImage.color =
                    new Color(0.22f, 0.42f, 0.2f);
        }
        else if (failed)
        {
            resultText.color =
                new Color(1f, 0.42f, 0.35f);

            if (wheelImage != null)
                wheelImage.color =
                    new Color(0.48f, 0.16f, 0.12f);
        }
        else
        {
            resultText.color =
                new Color(1f, 0.93f, 0.65f);

            if (wheelImage != null)
                wheelImage.color =
                    new Color(0.28f, 0.18f, 0.1f);
        }
    }
}
