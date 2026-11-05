using Invector.vCharacterController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeBookUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject bookPanel;
    public GameObject[] pages;
    public Button bookButton;
    public Button prevButton;
    public Button nextButton;
    public Button closeButton;
    public TextMeshProUGUI pageLabel;

    [Header("Player")]
    public vThirdPersonInput playerInput;

    int currentPage;
    bool isOpen;

    void Start()
    {
        if (bookButton) bookButton.onClick.AddListener(Open);
        if (prevButton) prevButton.onClick.AddListener(Prev);
        if (nextButton) nextButton.onClick.AddListener(Next);
        if (closeButton) closeButton.onClick.AddListener(Close);

        if (bookPanel) bookPanel.SetActive(false);
        ShowPage(0);
    }

    void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    public void Open()
    {
        isOpen = true;
        if (bookPanel) bookPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerInput) playerInput.enabled = false;
        ShowPage(currentPage);
    }

    public void Close()
    {
        isOpen = false;
        if (bookPanel) bookPanel.SetActive(false);
        if (playerInput) playerInput.enabled = true;
    }

    public void Next()
    {
        if (pages == null || currentPage >= pages.Length - 1)
            return;
        ShowPage(currentPage + 1);
    }

    public void Prev()
    {
        if (currentPage <= 0)
            return;
        ShowPage(currentPage - 1);
    }

    void ShowPage(int index)
    {
        if (pages != null && pages.Length > 0)
            currentPage = Mathf.Clamp(index, 0, pages.Length - 1);
        else
            currentPage = 0;

        if (pages != null)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i])
                    pages[i].SetActive(i == currentPage);
            }
        }

        if (pageLabel)
            pageLabel.text = (currentPage + 1) + " / 4";
        if (prevButton)
            prevButton.interactable = currentPage > 0;
        if (nextButton)
            nextButton.interactable = pages != null && currentPage < pages.Length - 1;
    }
}
