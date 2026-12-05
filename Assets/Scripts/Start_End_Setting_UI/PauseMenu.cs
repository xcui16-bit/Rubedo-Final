using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject settingsPanel;

    GameObject pauseButton;
    bool paused;

    void Awake()
    {
        Transform button = transform.Find("PauseButton");
        if (button != null)
            pauseButton = button.gameObject;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (!paused) return;
        if (settingsPanel.activeSelf) return;

        SetPaused(false);
    }

    public void OpenPause()
    {
        SetPaused(true);
    }

    public void SetPaused(bool value)
    {
        bool opening = value && !paused;
        paused = value;
        pausePanel.SetActive(value);
        if (!value)
        {
            settingsPanel.SetActive(false);
            if (pauseButton != null)
                pauseButton.SetActive(true);
        }

        Time.timeScale = value ? 0f : 1f;

        if (opening && GameAudio.Instance != null)
            GameAudio.Instance.PlayPausePanel();
    }

    public void OpenSettings()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        settingsPanel.transform.SetAsLastSibling();
        if (pauseButton != null)
            pauseButton.SetActive(false);
    }

    public void CloseSettings()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
        if (pauseButton != null)
            pauseButton.SetActive(true);
    }

    public void Restart()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Start Scene");
    }
}