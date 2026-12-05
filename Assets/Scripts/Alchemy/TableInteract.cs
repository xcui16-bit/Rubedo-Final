using UnityEngine;

public class TableInteract : MonoBehaviour
{
    [Header("UI")]
    public GameObject promptUI;  
    public GameObject tablePanel; 
    [Header("Alchemy Wheel")]
    public AlchemyWheelPrototype wheelSystem;
    public AlchemyWheelUI wheelUI;

    [Header("Tutorial")]
    public WheelTutorial wheelTutorial;

    [Header("Setting")]
    public KeyCode interactKey = KeyCode.E;
    public string playerTag = "Player";
    // public bool pauseGameWhenOpen = false; 

    public static TableInteract Current { get; private set; }

    private bool playerInRange = false;
    private bool isOpen = false;

    void Start()
    {
        if (promptUI) promptUI.SetActive(false);
        if (tablePanel) tablePanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            if (isOpen) ClosePanel();
            else OpenPanel();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    public void OpenPanel()
    {
    
    if (tablePanel == null ||
        wheelSystem == null ||
        wheelUI == null)
    {
        Debug.LogError(
            gameObject.name +
            ": Table UI or Alchemy references are missing!"
        );
        return;
    }

    Current = this;
    isOpen = true;

    tablePanel.SetActive(true);

    if (GameAudio.Instance != null)
        GameAudio.Instance.PlayTableOpen();

    wheelSystem.SetActiveUI(wheelUI);

    if (wheelTutorial != null)
    wheelTutorial.OnWheelOpened();

    if (promptUI)
        promptUI.SetActive(false);

    // if (pauseGameWhenOpen)
    //     Time.timeScale = 0f;
    }

    public void ClosePanel()
    {
        if (Current == this)
            Current = null;

        isOpen = false;
        tablePanel.SetActive(false);
        if (promptUI && playerInRange) promptUI.SetActive(true);
        // if (pauseGameWhenOpen) Time.timeScale = 1f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerInRange = true;
        if (promptUI && !isOpen) promptUI.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerInRange = false;
        if (promptUI) promptUI.SetActive(false);
        if (isOpen) ClosePanel(); 
    }
}
