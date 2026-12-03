using Invector.vCharacterController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;


public class RecipeBookUI : MonoBehaviour
{
    [Header("Story Page Unlock")]
    public DialogueRunner dialogueRunner;

    public BookSection assignment37Section = BookSection.Task;
    public int assignment37PageIndex = 1;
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
    bool suppressTab;
    BookSection section = BookSection.Task;
    int taskPage;
    int notePage;


int GetMaxUnlockedPageIndex()
{
    GameObject[] pages = ActivePages;

    if (pages == null || pages.Length == 0)
        return 0;

    int lastIndex = pages.Length - 1;

    if (section != assignment37Section)
        return lastIndex;

    bool unlocked = false;

    if (dialogueRunner != null &&
        dialogueRunner.VariableStorage != null)
    {
        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a2Assignment37Unlocked",
            out unlocked
        );
    }

    int assignmentIndex = Mathf.Clamp(
        assignment37PageIndex, 0, lastIndex
    );

    if (unlocked)
        return assignmentIndex;

    return Mathf.Max(0, assignmentIndex - 1);
}


    void Start()
    {
        if (bookPanel) bookPanel.SetActive(false);
        ShowPage(0);
    }

    void Update()
    {
        if (suppressTab)
            return;

        if (!Input.GetKeyDown(KeyCode.Tab))
            return;

        if (isOpen)
            Close();
        else if (CanOpen())
            Open();
    }

    bool CanOpen()
    {
        if (DialogueInputLock.IsLocked)
            return false;
        if (TableInteract.Current != null)
            return false;
        return true;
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

    public bool OpenNotePage(GameObject page)
    {
        int index = FindPage(notePages, page);
        if (index < 0)
        {
            Debug.LogError("RecipeBookUI: the lunar note page is not in notePages.", page);
            return false;
        }

        section = BookSection.Note;
        SetGroupActive(taskPages, false);
        SetGroupActive(notePages, true);

        isOpen = true;
        if (bookPanel) bookPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerInput) playerInput.enabled = false;
        ShowPage(index);
        return true;
    }

    public void SetTabSuppressed(bool suppressed)
    {
        suppressTab = suppressed;
    }

    static int FindPage(GameObject[] pages, GameObject page)
    {
        if (pages == null || page == null)
            return -1;

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] == page)
                return i;
        }

        return -1;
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

        int page = Mathf.Clamp(
        index,
    0,
        GetMaxUnlockedPageIndex()
        );
        if (section == BookSection.Task) taskPage = page;
        else notePage = page;

        for (int i = 0; i < active.Length; i++)
            if (active[i]) active[i].SetActive(i == page);
    }
}
