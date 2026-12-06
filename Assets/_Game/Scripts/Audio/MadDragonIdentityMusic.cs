using UnityEngine;

/// <summary>Persistent prerecorded theme; independent of gameplay and SFX.</summary>
public sealed class MadDragonIdentityMusic : MonoBehaviour
{
    public const string ResourcePath = "Music/identity-theme";
    private const string VolumeKey = "15_MD.music.volume";
    private const string MutedKey = "15_MD.music.muted";
    private static MadDragonIdentityMusic instance;
    private AudioSource source;
    private float volume = 0.25f;
    private bool muted;
    private bool focusPaused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOwner() { instance = null; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance == null) new GameObject("15_MDMusic").AddComponent<MadDragonIdentityMusic>();
    }

    private void Awake()
    {
        if (Application.isPlaying)
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.25f));
        // Batch-mode Editor runs include PlayMode tests. Mute before StartMusic()
        // so test scenes never start an audible loop before the test runner can act.
        muted = Application.isBatchMode || PlayerPrefs.GetInt(MutedKey, 0) != 0;
        StartMusic();
    }

    public void StartMusic()
    {
        if (source == null)
        {
            source = GetComponent<AudioSource>();
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.clip = Resources.Load<AudioClip>(ResourcePath);
        }
        ApplyVolume();
        if (Application.isPlaying && source.clip != null && !source.isPlaying && !focusPaused) source.Play();
    }

    public void SetMusicVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        ApplyVolume();
        if (Application.isPlaying) { PlayerPrefs.SetFloat(VolumeKey, volume); PlayerPrefs.Save(); }
    }

    public void SetMusicMuted(bool value)
    {
        muted = value;
        ApplyVolume();
        if (Application.isPlaying) { PlayerPrefs.SetInt(MutedKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    private void ApplyVolume() { if (source != null) source.volume = muted ? 0f : volume; }

    private void OnApplicationFocus(bool focused)
    {
        if (source == null) return;
        if (!focused) { focusPaused = source.isPlaying; if (focusPaused) source.Pause(); }
        else if (focusPaused) { focusPaused = false; source.UnPause(); }
    }

    private void OnDestroy() { if (instance == this) instance = null; }
}
