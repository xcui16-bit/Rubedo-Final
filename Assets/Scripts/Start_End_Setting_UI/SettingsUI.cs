using UnityEngine;
using UnityEngine.Audio;

public class SettingsUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public AudioMixer audioMixer;

    public void Open() => settingsPanel.SetActive(true);
    public void Close() => settingsPanel.SetActive(false);

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("Volume", volume);
    }
}