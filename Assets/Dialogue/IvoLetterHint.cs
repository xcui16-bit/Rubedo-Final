
using UnityEngine;
using Yarn.Unity;

public class IvoLetterHint : MonoBehaviour
{
    public DialogueRunner dialogueRunner;

    [Header("Letter")]
    public GameObject letterObject;
    public GameObject hintMarker;

    [Header("Visibility")]
    public bool hideLetterBeforeUnlock = false;

    void Start()
    {
        if (hintMarker != null)
            hintMarker.SetActive(false);

        if (hideLetterBeforeUnlock && letterObject != null)
            letterObject.SetActive(false);
    }

    void Update()
    {
        if (dialogueRunner == null)
            return;

        bool unlocked = false;
        bool read = false;

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a2VitalReflectionDone", out unlocked
        );

        dialogueRunner.VariableStorage.TryGetValue<bool>(
            "$a2LetterRead", out read
        );

        // Optional: reveal the letter after the story event
        if (hideLetterBeforeUnlock && letterObject != null)
        {
            if (letterObject.activeSelf != unlocked)
                letterObject.SetActive(unlocked);
        }

        // Show the marker until the player reads the letter
        if (hintMarker != null)
        {
            bool shouldShow = unlocked && !read;

            if (hintMarker.activeSelf != shouldShow)
                hintMarker.SetActive(shouldShow);
        }
    }
}
