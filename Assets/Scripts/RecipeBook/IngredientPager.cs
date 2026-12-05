using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientPager : MonoBehaviour
{
    public GameObject[] pages;
    [Header("Dynamic Page Generation")]
    public GameObject pagePrefab;
    public Transform pageParent;
    private const int ITEMS_PER_PAGE = 6;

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


//判断页数的函数，1-6，7-12，13-18
public Transform GetPageForItemIndex(int itemIndex)
{
    if (pages == null || pages.Length == 0 || pages[0] == null)
    {
        Debug.LogError("First inventory page is missing!");
        return null;
    }

    // Calculate which page this ingredient belongs to
    int pageIndex = itemIndex / ITEMS_PER_PAGE;

    // Create new pages only when necessary
    while (pages.Length <= pageIndex)
    {
        if (pagePrefab == null || pageParent == null)
        {
            Debug.LogError("Page Prefab or Page Parent is missing!");
            return null;
        }

        GameObject newPage = Instantiate(
            pagePrefab,
            pageParent,
            false
        );

        newPage.SetActive(false);

        // Add the new page to the existing pages array
        System.Array.Resize(ref pages, pages.Length + 1);

        pages[pages.Length - 1] = newPage;
    }

    // Refresh page label and navigation buttons
    ShowPage(currentPage);

    return pages[pageIndex].transform;
}

    public void Next()
    {
        if (pages == null || currentPage >= pages.Length - 1)
            return;

        int previousPage = currentPage;
        ShowPage(currentPage + 1);
        if (currentPage != previousPage && GameAudio.Instance != null)
            GameAudio.Instance.PlayPageTurn();
    }

    public void Prev()
    {
        if (currentPage <= 0)
            return;

        int previousPage = currentPage;
        ShowPage(currentPage - 1);
        if (currentPage != previousPage && GameAudio.Instance != null)
            GameAudio.Instance.PlayPageTurn();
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