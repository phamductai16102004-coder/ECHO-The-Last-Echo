
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Volume Text")]
    public TMP_Text masterValueText;
    public TMP_Text musicValueText;
    public TMP_Text sfxValueText;

    [Header("Display Settings")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;

    [Header("Buttons")]
    public Button resetButton;

    private SettingsManager manager;

    private List<Vector2Int> availableResolutions =
        new List<Vector2Int>();

    private bool initialized;

    private void OnEnable()
    {
        manager = SettingsManager.Instance;

        if (manager == null ||
            !manager.IsInitialized)
        {
            return;
        }

        InitializeUI();
    }

    private void Start()
    {
        if (!initialized)
        {
            manager = SettingsManager.Instance;

            if (manager != null &&
                manager.IsInitialized)
            {
                InitializeUI();
            }
        }
    }

    private void Update()
    {
        if (!initialized)
        {
            manager = SettingsManager.Instance;

            if (manager != null &&
                manager.IsInitialized)
            {
                InitializeUI();
            }
        }
    }

    private void InitializeUI()
    {
        RemoveListeners();

        SetupResolutions();
        RefreshUI();

        AddListeners();

        initialized = true;
    }

    private void SetupResolutions()
    {
        availableResolutions.Clear();

        Resolution[] resolutions = Screen.resolutions;

        foreach (Resolution resolution in resolutions)
        {
            Vector2Int size = new Vector2Int(
                resolution.width,
                resolution.height);

            if (!availableResolutions.Contains(size))
                availableResolutions.Add(size);
        }

        Vector2Int currentSize = new Vector2Int(
            manager.resolutionWidth,
            manager.resolutionHeight);

        if (!availableResolutions.Contains(currentSize))
            availableResolutions.Add(currentSize);

        availableResolutions.Sort((a, b) =>
        {
            int result = b.x.CompareTo(a.x);

            if (result == 0)
                result = b.y.CompareTo(a.y);

            return result;
        });

        List<string> options = new List<string>();

        foreach (Vector2Int size in availableResolutions)
        {
            options.Add(size.x + " x " + size.y);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    private void RefreshUI()
    {
        masterSlider.SetValueWithoutNotify(
            manager.masterVolume);

        musicSlider.SetValueWithoutNotify(
            manager.musicVolume);

        sfxSlider.SetValueWithoutNotify(
            manager.sfxVolume);

        fullscreenToggle.SetIsOnWithoutNotify(
            manager.fullscreen);

        Vector2Int selectedResolution = new Vector2Int(
            manager.resolutionWidth,
            manager.resolutionHeight);

        int index = availableResolutions.IndexOf(
            selectedResolution);

        resolutionDropdown.SetValueWithoutNotify(
            Mathf.Max(0, index));

        resolutionDropdown.RefreshShownValue();

        UpdateVolumeTexts();
    }

    private void UpdateVolumeTexts()
    {
        masterValueText.text =
            Mathf.RoundToInt(
                masterSlider.value * 100f) + "%";

        musicValueText.text =
            Mathf.RoundToInt(
                musicSlider.value * 100f) + "%";

        sfxValueText.text =
            Mathf.RoundToInt(
                sfxSlider.value * 100f) + "%";
    }

    private void AddListeners()
    {
        masterSlider.onValueChanged.AddListener(
            OnMasterChanged);

        musicSlider.onValueChanged.AddListener(
            OnMusicChanged);

        sfxSlider.onValueChanged.AddListener(
            OnSFXChanged);

        resolutionDropdown.onValueChanged.AddListener(
            OnResolutionChanged);

        fullscreenToggle.onValueChanged.AddListener(
            OnFullscreenChanged);

        resetButton.onClick.AddListener(
            OnResetClicked);
    }

    private void RemoveListeners()
    {
        masterSlider.onValueChanged.RemoveListener(
            OnMasterChanged);

        musicSlider.onValueChanged.RemoveListener(
            OnMusicChanged);

        sfxSlider.onValueChanged.RemoveListener(
            OnSFXChanged);

        resolutionDropdown.onValueChanged.RemoveListener(
            OnResolutionChanged);

        fullscreenToggle.onValueChanged.RemoveListener(
            OnFullscreenChanged);

        resetButton.onClick.RemoveListener(
            OnResetClicked);
    }

    private void OnMasterChanged(float value)
    {
        manager.SetMasterVolume(value);
        UpdateVolumeTexts();
    }

    private void OnMusicChanged(float value)
    {
        manager.SetMusicVolume(value);
        UpdateVolumeTexts();
    }

    private void OnSFXChanged(float value)
    {
        manager.SetSFXVolume(value);
        UpdateVolumeTexts();
    }

    private void OnResolutionChanged(int index)
    {
        if (index < 0 ||
            index >= availableResolutions.Count)
        {
            return;
        }

        Vector2Int size = availableResolutions[index];

        manager.SetResolution(size.x, size.y);
    }

    private void OnFullscreenChanged(bool value)
    {
        manager.SetFullscreen(value);
    }

    private void OnResetClicked()
    {
        manager.ResetToDefault();

        SetupResolutions();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (initialized)
        {
            RemoveListeners();

            if (manager != null)
                manager.SaveSettings();
        }

        initialized = false;
    }
}
