using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject StartUIPanel;
    public GameObject SettingsPanel;
    public GameObject StuffPanel;
    public GameObject menuRoot;

    [Header("Audio")]
    public AudioMixer audioMixer;
    public Slider volumeSlider;
    public Toggle sfxToggle;

    void Awake()
    {
        ApplySavedVolume();
    }

    void Start()
    {
        ApplySavedVolume();
        RefreshControls();
    }

    public void StartGame()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();
        SceneManager.LoadScene("AlchemyWheel");
    }

    public void QuitGame()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void OpenSettings()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        if (menuRoot != null)
            menuRoot.SetActive(false);

        SettingsPanel.SetActive(true);
        SettingsPanel.transform.SetAsLastSibling();
        RefreshControls();
    }

    public void CloseSettings()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        SettingsPanel.SetActive(false);
        if (menuRoot != null)
            menuRoot.SetActive(true);
    }

    public void OpenStuff()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        if (menuRoot != null)
            menuRoot.SetActive(false);

        if (StuffPanel == null)
            return;

        StuffPanel.SetActive(true);
        StuffPanel.transform.SetAsLastSibling();
    }

    public void CloseStuff()
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayUiClick();

        if (StuffPanel != null)
            StuffPanel.SetActive(false);

        if (menuRoot != null)
            menuRoot.SetActive(true);
    }

    public void SetVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(GameAudio.MasterVolumeKey, volume);
        if (audioMixer == null)
            return;

        float decibels = volume <= 0f ? -80f : Mathf.Log10(volume) * 20f;
        audioMixer.SetFloat("Volume", decibels);
    }

    public void SetSfxEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(GameAudio.SfxEnabledKey, enabled ? 1 : 0);
        if (GameAudio.Instance != null)
            GameAudio.Instance.sfxEnabled = enabled;
    }

    void ApplySavedVolume()
    {
        SetVolume(PlayerPrefs.GetFloat(GameAudio.MasterVolumeKey, GameAudio.DefaultMasterVolume));
    }

    void RefreshControls()
    {
        if (volumeSlider != null)
        {
            float volume = PlayerPrefs.GetFloat(GameAudio.MasterVolumeKey, GameAudio.DefaultMasterVolume);
            volumeSlider.SetValueWithoutNotify(volume);
        }

        if (sfxToggle != null)
        {
            bool enabled = PlayerPrefs.GetInt(GameAudio.SfxEnabledKey, 1) == 1;
            sfxToggle.SetIsOnWithoutNotify(enabled);
        }
    }
}