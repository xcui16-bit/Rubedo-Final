using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientPager : MonoBehaviour
{
    public GameObject[] pages;
    public Button prevButton;
    public Button nextButton;
    public TMP_Text pageLabel;

    int currentPage;

    void Start()
    {
        if (prevButton) prevButton.onClick.AddListener(Prev);
        if (nextButton) nextButton.onClick.AddListener(Next);
        ShowPage(0);
    }

    public void Next()
    {
        if (pages != null && currentPage < pages.Length - 1)
            ShowPage(currentPage + 1);
    }

    public void Prev()
    {
        if (currentPage > 0)
            ShowPage(currentPage - 1);
    }

    void ShowPage(int index)
    {
        if (pages == null || pages.Length == 0)
            return;

        currentPage = Mathf.Clamp(index, 0, pages.Length - 1);
        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i])
                pages[i].SetActive(i == currentPage);
        }

        if (pageLabel)
            pageLabel.text = (currentPage + 1) + " / " + pages.Length;
        if (prevButton)
            prevButton.interactable = currentPage > 0;
        if (nextButton)
            nextButton.interactable = currentPage < pages.Length - 1;
    }
}