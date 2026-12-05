using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }

    public const string MasterVolumeKey = "MasterVolume";
    public const string SfxEnabledKey = "SfxEnabled";
    public const float DefaultMasterVolume = 0.8f;
    public const float MusicSourceVolume = 0.3f;
    public const float CrossfadeSeconds = 1.5f;

    public AudioClip earlyMusic;
    public AudioClip lateMusic;
    public AudioClip clickClip;

    [Header("Crafting")]
    public AudioClip craftSuccessClip;
    public AudioClip heatClip;
    public AudioClip grindClip;
    public AudioClip distillClip;

    [Header("Interface")]
    public AudioClip uiClickClip;
    public AudioClip bookOpenClip;
    public AudioClip pageTurnClip;
    public AudioClip sectionClip;
    public AudioClip pausePanelClip;
    public AudioClip tableOpenClip;

    public bool sfxEnabled = true;

    const float BookCloseVolumeScale = 0.7f;

    [SerializeField] AudioSource musicA;
    [SerializeField] AudioSource musicB;
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioMixerGroup musicGroup;
    [SerializeField] AudioMixerGroup sfxGroup;

    AudioSource current;
    AudioSource incoming;
    DialogueRunner runner;
    float fadeTime;
    bool fading;
    bool fadingToLate;
    bool playingLate;
    bool loggedMissingEarly;
    bool loggedMissingLate;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
        ApplySavedMasterVolume();
        ConfigureSources();
        StartEarly();
    }

    void OnEnable()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        runner = null;
    }

    void Update()
    {
        if (fading)
        {
            TickCrossfade();
            return;
        }

        bool wantLate = WantLateMusic();
        if (wantLate != playingLate)
            BeginCrossfade(wantLate);
    }

    public void PlayClick()
    {
        if (!sfxEnabled)
            return;

        PlayClipInternal(clickClip);
    }

    public void PlayClip(AudioClip clip)
    {
        if (!sfxEnabled)
            return;

        PlayClipInternal(clip != null ? clip : clickClip);
    }

    public void PlayCraftSuccess() => PlayAssignedClip(craftSuccessClip);

    public void PlayHeat() => PlayAssignedClip(heatClip);

    public void PlayGrind() => PlayAssignedClip(grindClip);

    public void PlayDistill() => PlayAssignedClip(distillClip);

    public void PlayUiClick() => PlayAssignedClip(uiClickClip);

    public void PlayBookOpen() => PlayAssignedClip(bookOpenClip);

    public void PlayBookClose() => PlayAssignedClip(bookOpenClip, BookCloseVolumeScale);

    public void PlayPageTurn() => PlayAssignedClip(pageTurnClip);

    public void PlaySection() => PlayAssignedClip(sectionClip);

    public void PlayPausePanel() => PlayAssignedClip(pausePanelClip);

    public void PlayTableOpen() => PlayAssignedClip(tableOpenClip);

    public void ApplySavedMasterVolume()
    {
        AudioMixer mixer = musicGroup != null ? musicGroup.audioMixer : null;
        if (mixer == null)
            return;

        float volume = PlayerPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume);
        float decibels = volume <= 0f ? -80f : Mathf.Log10(volume) * 20f;
        mixer.SetFloat("Volume", decibels);
    }

    bool WantLateMusic()
    {
        if (SceneManager.GetActiveScene().name == "Start Scene")
            return false;

        if (runner == null)
            runner = FindFirstObjectByType<DialogueRunner>();

        if (runner == null || runner.VariableStorage == null)
            return playingLate;

        bool act3Started = false;
        bool act4Started = false;
        runner.VariableStorage.TryGetValue("$act3Started", out act3Started);
        runner.VariableStorage.TryGetValue("$act4Started", out act4Started);
        return act3Started || act4Started;
    }

    void ConfigureSources()
    {
        ConfigureMusicSource(musicA);
        ConfigureMusicSource(musicB);
        ConfigureSfxSource(sfxSource);
    }

    void ConfigureMusicSource(AudioSource source)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = MusicSourceVolume;
        if (musicGroup != null)
            source.outputAudioMixerGroup = musicGroup;
    }

    void ConfigureSfxSource(AudioSource source)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = 1f;
        if (sfxGroup != null)
            source.outputAudioMixerGroup = sfxGroup;
    }

    void StartEarly()
    {
        current = musicA;
        incoming = musicB;
        playingLate = false;

        if (current == null)
            return;

        if (earlyMusic == null)
        {
            if (!loggedMissingEarly)
            {
                loggedMissingEarly = true;
                Debug.LogWarning("GameAudio: assign earlyMusic. No music will play until that clip is set.", this);
            }
            return;
        }

        current.clip = earlyMusic;
        current.volume = MusicSourceVolume;
        current.loop = true;
        current.Play();
    }

    void BeginCrossfade(bool toLate)
    {
        AudioClip next = toLate ? lateMusic : earlyMusic;
        if (next == null)
        {
            if (toLate && !loggedMissingLate)
            {
                loggedMissingLate = true;
                Debug.LogWarning("GameAudio: assign lateMusic. Act 3 and Act 4 stay on the early track until that clip is set.", this);
            }
            return;
        }

        if (current == null || incoming == null)
            return;

        incoming.clip = next;
        incoming.volume = 0f;
        incoming.loop = true;
        incoming.Play();
        fading = true;
        fadingToLate = toLate;
        fadeTime = 0f;
    }

    void TickCrossfade()
    {
        fadeTime += Time.unscaledDeltaTime;
        float t = CrossfadeSeconds <= 0f ? 1f : Mathf.Clamp01(fadeTime / CrossfadeSeconds);
        current.volume = Mathf.Lerp(MusicSourceVolume, 0f, t);
        incoming.volume = Mathf.Lerp(0f, MusicSourceVolume, t);
        if (t < 1f)
            return;

        current.Stop();
        current.volume = MusicSourceVolume;
        AudioSource finished = current;
        current = incoming;
        incoming = finished;
        playingLate = fadingToLate;
        fading = false;
    }

    void PlayClipInternal(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    void PlayAssignedClip(AudioClip clip, float volumeScale = 1f)
    {
        if (!sfxEnabled || clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip, volumeScale);
    }
}
