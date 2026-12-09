
using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Default Audio Settings")]
    [Range(0f, 1f)]
    public float defaultMasterVolume = 1f;

    [Range(0f, 1f)]
    public float defaultMusicVolume = 0.6f;

    [Range(0f, 1f)]
    public float defaultSFXVolume = 0.8f;

    [Header("Default Display Settings")]
    public int defaultWidth = 1920;
    public int defaultHeight = 1080;
    public bool defaultFullscreen = true;

    [Header("Current Settings")]
    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;

    public int resolutionWidth;
    public int resolutionHeight;
    public bool fullscreen;

    public bool IsInitialized { get; private set; }

    private const string MasterKey = "ECHO_MasterVolume";
    private const string MusicKey = "ECHO_MusicVolume";
    private const string SFXKey = "ECHO_SFXVolume";

    private const string WidthKey = "ECHO_ResolutionWidth";
    private const string HeightKey = "ECHO_ResolutionHeight";
    private const string FullscreenKey = "ECHO_Fullscreen";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    private void Start()
    {
        ApplyAudioSettings();
        ApplyDisplaySettings();

        IsInitialized = true;
    }

    public void LoadSettings()
    {
        masterVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(
                MasterKey, defaultMasterVolume));

        musicVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(
                MusicKey, defaultMusicVolume));

        sfxVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(
                SFXKey, defaultSFXVolume));

        resolutionWidth = PlayerPrefs.GetInt(
            WidthKey, defaultWidth);

        resolutionHeight = PlayerPrefs.GetInt(
            HeightKey, defaultHeight);

        fullscreen = PlayerPrefs.GetInt(
            FullscreenKey,
            defaultFullscreen ? 1 : 0) == 1;

        ValidateResolution();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat(MasterKey, masterVolume);
        PlayerPrefs.SetFloat(MusicKey, musicVolume);
        PlayerPrefs.SetFloat(SFXKey, sfxVolume);

        PlayerPrefs.SetInt(WidthKey, resolutionWidth);
        PlayerPrefs.SetInt(HeightKey, resolutionHeight);

        PlayerPrefs.SetInt(
            FullscreenKey, fullscreen ? 1 : 0);

        PlayerPrefs.Save();
    }

    private float LinearToDecibel(float value)
    {
        if (value <= 0.0001f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }

    private void SetMixerVolume(
        string parameter, float value)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning(
                "GameAudioMixer is not assigned!");
            return;
        }

        bool success = audioMixer.SetFloat(
            parameter,
            LinearToDecibel(value));

        if (!success)
        {
            Debug.LogWarning(
                "Mixer parameter not found: " + parameter);
        }
    }

    public void ApplyAudioSettings()
    {
        SetMixerVolume("MasterVolume", masterVolume);
        SetMixerVolume("MusicVolume", musicVolume);
        SetMixerVolume("SFXVolume", sfxVolume);
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);

        SetMixerVolume(
            "MasterVolume", masterVolume);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);

        SetMixerVolume(
            "MusicVolume", musicVolume);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);

        SetMixerVolume(
            "SFXVolume", sfxVolume);
    }

    private void ValidateResolution()
    {
        Resolution[] resolutions = Screen.resolutions;

        if (resolutions.Length == 0)
        {
            resolutionWidth = Mathf.Max(
                640, resolutionWidth);

            resolutionHeight = Mathf.Max(
                480, resolutionHeight);

            return;
        }

        foreach (Resolution resolution in resolutions)
        {
            if (resolution.width == resolutionWidth &&
                resolution.height == resolutionHeight)
            {
                return;
            }
        }

        resolutionWidth = Screen.currentResolution.width;
        resolutionHeight = Screen.currentResolution.height;
    }

    public void SetResolution(int width, int height)
    {
        resolutionWidth = width;
        resolutionHeight = height;

        ApplyDisplaySettings();
        SaveSettings();
    }

    public void SetFullscreen(bool value)
    {
        fullscreen = value;

        ApplyDisplaySettings();
        SaveSettings();
    }

    public void ApplyDisplaySettings()
    {
        FullScreenMode mode = fullscreen
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;

        Screen.SetResolution(
            resolutionWidth,
            resolutionHeight,
            mode);
    }

    public void ResetToDefault()
    {
        masterVolume = defaultMasterVolume;
        musicVolume = defaultMusicVolume;
        sfxVolume = defaultSFXVolume;

        resolutionWidth = defaultWidth;
        resolutionHeight = defaultHeight;
        fullscreen = defaultFullscreen;

        ValidateResolution();

        ApplyAudioSettings();
        ApplyDisplaySettings();

        SaveSettings();
    }

    private void OnApplicationQuit()
    {
        if (Instance == this)
            SaveSettings();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && Instance == this)
            SaveSettings();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
