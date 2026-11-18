using Invector.vCharacterController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeBookUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject bookPanel;

    public enum BookSection { Task, Note }

    public GameObject[] taskPages;
    public GameObject[] notePages;

    GameObject[] ActivePages =>
    section == BookSection.Task ? taskPages : notePages;

    [Header("Player")]
    public vThirdPersonInput playerInput;

    bool isOpen;
    BookSection section = BookSection.Task;
    int taskPage;
    int notePage;

    void Start()
    {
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
        ShowPage(section == BookSection.Task ? taskPage : notePage);
    }

    public void Close()
    {
        isOpen = false;
        if (bookPanel) bookPanel.SetActive(false);
        if (playerInput) playerInput.enabled = true;
    }

    public void Next()
    {
        GameObject[] active = ActivePages;
        int page = section == BookSection.Task ? taskPage : notePage;
        if (active == null || page >= active.Length - 1)
            return;
        ShowPage(page + 1);
    }

    public void Prev()
    {
        GameObject[] active = ActivePages;
        int page = section == BookSection.Task ? taskPage : notePage;
        if (active == null || page <= 0)
            return;
        ShowPage(page - 1);
    }

    public void ShowTask() => ShowSection(BookSection.Task);
    public void ShowNote() => ShowSection(BookSection.Note);
    
    public void ShowSection(BookSection next)
    {
    section = next;
    SetGroupActive(taskPages, next == BookSection.Task);
    SetGroupActive(notePages, next == BookSection.Note);
    ShowPage(0);
    }

    void SetGroupActive(GameObject[] group, bool active)
    {
    if (group == null)
        return;

    for (int i = 0; i < group.Length; i++)
    {
        if (group[i])
            group[i].SetActive(active);
    }
    }

    void ShowPage(int index)
    {
        GameObject[] active = ActivePages;
        if (active == null || active.Length == 0)
            return;

        int page = Mathf.Clamp(index, 0, active.Length - 1);
        if (section == BookSection.Task) taskPage = page;
        else notePage = page;

        for (int i = 0; i < active.Length; i++)
            if (active[i]) active[i].SetActive(i == page);
    }
}
