using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class StartUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject StartUIPanel;
    public GameObject SettingsPanel;

    [Header("Audio")]
    public AudioMixer audioMixer;


    public void StartGame()
    {
        SceneManager.LoadScene("AlchemyWheel"); 
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game"); 
    }

    public void OpenSettings ()
     {
       SettingsPanel. SetActive (true);
     }
    public void CloseSettings ()
     {
         SettingsPanel.SetActive (false);
     }
     
    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("Volume", volume);
    }
}