using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject settingsPanel;

    bool paused;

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
        paused = value;
        pausePanel.SetActive(value);
        Time.timeScale = value ? 0f : 1f;
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Start Scene");
    }
}