using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Ses Kaynakları (Boş Bırakılabilir)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Ses Klipleri")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip mirrorRotateClip;
    [SerializeField] private AudioClip laserReflectClip;
    [SerializeField] private AudioClip levelCompleteClip;

    private const string MuteKey = "IsMuted";
    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }

        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        ApplyMuteState();
    }

    private void Start()
    {
        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (musicSource != null) musicSource.mute = IsMuted;
        if (sfxSource != null) sfxSource.mute = IsMuted;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || IsMuted || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonClick() => PlaySFX(buttonClickClip);
    public void PlayMirrorRotate() => PlaySFX(mirrorRotateClip);
    public void PlayLaserReflect() => PlaySFX(laserReflectClip);
    public void PlayLevelComplete() => PlaySFX(levelCompleteClip);
}