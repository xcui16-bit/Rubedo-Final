using UnityEngine;

public class TableInteract : MonoBehaviour
{
    [Header("UI")]
    public GameObject promptUI;  
    public GameObject tablePanel; 

    [Header("Setting")]
    public KeyCode interactKey = KeyCode.E;
    public string playerTag = "Player";
    public bool pauseGameWhenOpen = false; 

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
        isOpen = true;
        tablePanel.SetActive(true);
        if (promptUI) promptUI.SetActive(false);
        if (pauseGameWhenOpen) Time.timeScale = 0f;
    }

    public void ClosePanel()
    {
        isOpen = false;
        tablePanel.SetActive(false);
        if (promptUI && playerInRange) promptUI.SetActive(true);
        if (pauseGameWhenOpen) Time.timeScale = 1f;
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
