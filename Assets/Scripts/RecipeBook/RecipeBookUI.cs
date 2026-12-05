using Invector.vCharacterController;
using UnityEngine;
using Yarn.Unity;

public class RecipeBookUI : MonoBehaviour
{
    public enum BookSection
    {
        Task,
        Note
    }

    [Header("Story Page Unlock")]
    public DialogueRunner dialogueRunner;

    [Tooltip("One Yarn bool per page, in page order. An empty entry is available from the start. NoteLunar stays off this list.")]
    public string[] taskUnlockFlags =
    {
        "",
        "$a2Assignment37Unlocked",
        "$a3IndependentResearchUnlocked",
        "$a4EveningInfusionUnlocked"
    };

    [Tooltip("Note1 through Note3 only. Note4 is opened by LunarNoteSequence, not by flipping.")]
    public string[] noteUnlockFlags =
    {
        "$a1HealingTonicNoteUnlocked",
        "$a3AnselmResearchNoteUnlocked",
        "$a3Trial08NoteUnlocked"
    };

    public BookSection assignment37Section = BookSection.Task;
    public int assignment37PageIndex = 1;

    [Header("UI")]
    public GameObject bookPanel;
    public GameObject[] taskPages;
    public GameObject[] notePages;

    [Header("Player")]
    public vThirdPersonInput playerInput;

    bool isOpen;
    bool suppressTab;

    BookSection section = BookSection.Task;
    int taskPage;
    int notePage;
    int storyOpenedNoteIndex = -1;

    GameObject[] ActivePages =>
        section == BookSection.Task ? taskPages : notePages;

    string[] ActiveFlags =>
        section == BookSection.Task ? taskUnlockFlags : noteUnlockFlags;

    bool FlagOn(string flag)
    {
        if (string.IsNullOrWhiteSpace(flag))
            return true;

        if (dialogueRunner == null || dialogueRunner.VariableStorage == null)
            return false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            flag.Trim(),
            out bool unlocked
        );

        return unlocked;
    }

    bool FlagPrefixUnlocked(string[] flags, int count)
    {
        if (flags == null)
            return count <= 0;

        int last = Mathf.Min(count, flags.Length);
        for (int i = 0; i < last; i++)
        {
            if (!FlagOn(flags[i]))
                return false;
        }

        return true;
    }

    int LegacyMaxUnlockedPage()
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
            assignment37PageIndex,
            0,
            lastIndex
        );

        if (unlocked)
            return assignmentIndex;

        return Mathf.Max(0, assignmentIndex - 1);
    }

    bool CanVisit(int index)
    {
        GameObject[] pages = ActivePages;
        if (pages == null || index < 0 || index >= pages.Length)
            return false;

        string[] flags = ActiveFlags;
        if (flags == null || flags.Length == 0)
            return index <= LegacyMaxUnlockedPage();

        if (index < flags.Length)
            return FlagPrefixUnlocked(flags, index + 1);

        return section == BookSection.Note &&
            index == storyOpenedNoteIndex &&
            FlagPrefixUnlocked(flags, flags.Length);
    }

    int HighestVisitable(int index)
    {
        GameObject[] pages = ActivePages;
        if (pages == null || pages.Length == 0)
            return 0;

        int requested = Mathf.Clamp(index, 0, pages.Length - 1);
        for (int i = requested; i >= 0; i--)
        {
            if (CanVisit(i))
                return i;
        }

        return 0;
    }

    void Start()
    {
        if (bookPanel)
            bookPanel.SetActive(false);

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

    // 检查是否应该触发 A4 的任务选择对话。
    bool TryStartAct4TaskDialogue(bool allowReselect = false)
    {
        if (dialogueRunner == null ||
            dialogueRunner.VariableStorage == null ||
            dialogueRunner.IsDialogueRunning)
        {
            return false;
        }

        var storage = dialogueRunner.VariableStorage;

        storage.TryGetValue<bool>(
            "$act4Started",
            out bool started
        );

        storage.TryGetValue<bool>(
            "$a4TomasIntroDone",
            out bool talked
        );

        storage.TryGetValue<bool>(
            "$a4RouteFinished",
            out bool finished
        );

        storage.TryGetValue<bool>(
        "$a4ChoiceDone", out bool choiceDone);

        storage.TryGetValue<bool>(
            "$a4GameEnded",
            out bool ended
        );

        storage.TryGetValue<string>(
            "$a4Route",
            out string route
        );

       if (!started || !talked || choiceDone || finished || ended)
        return false;

        // 普通打开只在尚未选择路线时触发。
        // 点击任务标签时，允许重新选择未完成的路线。
        if (!allowReselect &&
            !string.IsNullOrEmpty(route) &&
            route != "none")
        {
            return false;
        }

        if (isOpen)
            Close();

        dialogueRunner.StartDialogue("A4_TodaysWork_Entry");
        return true;
    }

    public void Open()
    {
        // 满足 A4 条件时，先播放 Yarn 对话。
        if (TryStartAct4TaskDialogue())
            return;

        // 其他情况下正常打开任务书。
        bool opening = !isOpen;
        isOpen = true;

        if (bookPanel)
            bookPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerInput)
            playerInput.enabled = false;

        ShowPage(
            section == BookSection.Task ? taskPage : notePage
        );

        if (opening && GameAudio.Instance != null)
            GameAudio.Instance.PlayBookOpen();
    }

    public bool OpenNotePage(GameObject page)
    {
        int index = FindPage(notePages, page);

        if (index < 0)
        {
            Debug.LogError(
                "RecipeBookUI: the lunar note page is not in notePages.",
                page
            );

            return false;
        }

        section = BookSection.Note;

        SetGroupActive(taskPages, false);
        SetGroupActive(notePages, true);

        isOpen = true;

        if (bookPanel)
            bookPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerInput)
            playerInput.enabled = false;

        if (noteUnlockFlags != null && index >= noteUnlockFlags.Length)
            storyOpenedNoteIndex = index;

        ShowPage(index, true);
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
        bool closing = isOpen;
        isOpen = false;

        if (bookPanel)
            bookPanel.SetActive(false);

        if (playerInput)
            playerInput.enabled = true;

        if (closing && GameAudio.Instance != null)
            GameAudio.Instance.PlayBookClose();
    }

    public void Next()
    {
        GameObject[] active = ActivePages;
        int page = section == BookSection.Task ? taskPage : notePage;

        if (active == null || page >= active.Length - 1)
            return;

        if (!CanVisit(page + 1))
            return;

        ShowPage(page + 1);
        if (CurrentPage() != page && GameAudio.Instance != null)
            GameAudio.Instance.PlayPageTurn();
    }

    public void Prev()
    {
        GameObject[] active = ActivePages;
        int page = section == BookSection.Task ? taskPage : notePage;

        if (active == null || page <= 0)
            return;

        ShowPage(page - 1);
        if (CurrentPage() != page && GameAudio.Instance != null)
            GameAudio.Instance.PlayPageTurn();
    }

    int CurrentPage()
    {
        return section == BookSection.Task ? taskPage : notePage;
    }

    public void ShowTask()
    {
        // 点击任务标签时，允许重新选择尚未完成的 A4 路线。
        if (TryStartAct4TaskDialogue(true))
            return;

        bool switched = section != BookSection.Task;
        ShowSection(BookSection.Task);
        if (switched && GameAudio.Instance != null)
            GameAudio.Instance.PlaySection();
    }

    public void ShowNote()
    {
        bool switched = section != BookSection.Note;
        ShowSection(BookSection.Note);
        if (switched && GameAudio.Instance != null)
            GameAudio.Instance.PlaySection();
    }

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

    void ShowPage(int index, bool force = false)
    {
        GameObject[] active = ActivePages;

        if (active == null || active.Length == 0)
            return;

        int page = force
            ? Mathf.Clamp(index, 0, active.Length - 1)
            : HighestVisitable(index);

        if (section == BookSection.Task)
            taskPage = page;
        else
            notePage = page;

        for (int i = 0; i < active.Length; i++)
        {
            if (active[i])
                active[i].SetActive(i == page);
        }
    }
}