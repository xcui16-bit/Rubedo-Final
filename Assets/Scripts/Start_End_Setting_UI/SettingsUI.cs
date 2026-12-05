using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public AudioMixer audioMixer;
    public Slider volumeSlider;
    public Toggle sfxToggle;

    void Awake()
    {
        if (volumeSlider == null)
            volumeSlider = GetComponentInChildren<Slider>(true);
        if (sfxToggle == null)
            sfxToggle = GetComponentInChildren<Toggle>(true);
    }

    void OnEnable()
    {
        ApplySavedVolume();
        RefreshControls();
    }

    public void Open() => settingsPanel.SetActive(true);
    public void Close() => settingsPanel.SetActive(false);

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

    public void RefreshControls()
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

    void ApplySavedVolume()
    {
        SetVolume(PlayerPrefs.GetFloat(GameAudio.MasterVolumeKey, GameAudio.DefaultMasterVolume));
    }
}