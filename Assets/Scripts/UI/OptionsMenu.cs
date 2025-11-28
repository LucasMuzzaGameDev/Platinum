using System;
using UnityEngine;
using UnityEngine.UIElements;

public enum OptionsSettings
{
    NONE,
    GENERAL,
    VIDEO,
    AUDIO,
    CONTROLS,
}

public class OptionsMenu 
{
    private UIDocument _optionsMenuUIDoc;
    private VisualTreeAsset _bindTemplate;
    private UIManager _uiManager;
    private OptionsSettings currentOptionsSetting;

    private bool _isGeneralSettingOpened;
    private bool _isVideoSettingOpened;
    private bool _isAudioSettingOpened;
    private bool _isControlsSettingOpened;

    private VisualElement _rootVisualElement;

    private VisualElement _optionsContainer;
    private VisualElement _buttonsContainer;
    private VisualElement _optionsVisualizerContainer;

    private Button _generalButton;
    private Button _videoButton;
    private Button _audioButton;
    private Button _controlsButton;
    
    // General Settings
    private VisualElement _generalContainer;
    private Slider _titleFontSlider;
    private Slider _textFontSlider;
    private Slider _buttonFontSlider;
    
    // Video/Graphic Settings
    private VisualElement _videoContainer;
    private Toggle _fullscreenToggle;
    private Toggle _vSyncToggle;
    private DropdownField _resolutionsDropdownField;
    private DropdownField _qualityDropdownField;
    private Resolution[] _resolutions;

    private int _currentResolutionIndex;
    private int _currentQualityIndex;

    // Audio Settings
    private VisualElement _audioContainer;
    private Slider _masterVolumeSlider;
    private Slider _sfxVolumeSlider;
    private Slider _musicVolumeSlider;
    
    // Font size storage
    private float _currentTitleFontSize = 40f;
    private float _currentTextFontSize = 26f;
    private float _currentButtonFontSize = 40f;

    public OptionsMenu(UIManager uiManager, UIDocument optionsMenuUIDoc, VisualTreeAsset bindTemplate)
    {
        _uiManager = uiManager;

        _optionsMenuUIDoc = optionsMenuUIDoc;
        _bindTemplate = bindTemplate;

        InitializeOptionsMenu();
        InitializeGeneralSettings();
        InitializeGraphicSettings();
        InitializeAudioSettings();
    }
    
    private void InitializeOptionsMenu()
    {   
        _rootVisualElement = _optionsMenuUIDoc.rootVisualElement;

        _optionsContainer = _rootVisualElement.Q<VisualElement>("optionsContainer");
        _buttonsContainer = _optionsContainer.Q<VisualElement>("buttonsContainer");
        _optionsVisualizerContainer = _optionsContainer.Q<VisualElement>("optionsVisualizerContainer");
        _generalContainer = _optionsVisualizerContainer.Q<VisualElement>("generalContainer");
        _videoContainer = _optionsVisualizerContainer.Q<VisualElement>("videoContainer");
        _audioContainer = _optionsVisualizerContainer.Q<VisualElement>("audioContainer");

        _generalButton = _buttonsContainer.Q<Button>("generalButton");
        _videoButton = _buttonsContainer.Q<Button>("videoButton");
        _audioButton = _buttonsContainer.Q<Button>("audioButton");

        _generalButton.clicked += () => OpenSelectedSettings(OptionsSettings.GENERAL);
        _videoButton.clicked += () => OpenSelectedSettings(OptionsSettings.VIDEO);
        _audioButton.clicked += () => OpenSelectedSettings(OptionsSettings.AUDIO);
    }

    #region General Settings Functions
    private void OpenGeneralSettings()
    {
        
        if (currentOptionsSetting != OptionsSettings.GENERAL) return;
        
        Debug.Log("Opening general settings");

        _isGeneralSettingOpened = true;
        _generalContainer.style.display = DisplayStyle.Flex;
    }
    
    private void InitializeGeneralSettings()
    {
        
        if (_generalContainer == null) return;

        _titleFontSlider = _generalContainer.Q<Slider>("titleFontSlider");
        _textFontSlider = _generalContainer.Q<Slider>("textFontSlider");
        _buttonFontSlider = _generalContainer.Q<Slider>("buttonFontSlider");

        // Set initial values
        _titleFontSlider.value = _currentTitleFontSize;
        _textFontSlider.value = _currentTextFontSize;
        _buttonFontSlider.value = _currentButtonFontSize;

        // Register callbacks
        _titleFontSlider.RegisterValueChangedCallback(evt =>
        {
            _currentTitleFontSize = evt.newValue;
            UpdateFontSize("titleText", evt.newValue);
        });

        _textFontSlider.RegisterValueChangedCallback(evt =>
        {
            _currentTextFontSize = evt.newValue;
            UpdateFontSize("normalText", evt.newValue);
        });

        _buttonFontSlider.RegisterValueChangedCallback(evt =>
        {
            _currentButtonFontSize = evt.newValue;
            UpdateFontSize("buttonText", evt.newValue);
        });
    }

    private void UpdateFontSize(string className, float fontSize)
    {
        
        // Remove the dot from class name if present
        string cleanClassName = className.StartsWith(".") ? className.Substring(1) : className;

        // Update current document
        UpdateDocumentFontSize(_optionsMenuUIDoc, cleanClassName, fontSize);

        // Update all other UIDocuments in the scene
        UpdateAllUIDocumentsFontSize(cleanClassName, fontSize);
    }

    private void UpdateDocumentFontSize(UIDocument document, string className, float fontSize)
    {
        
        if (document == null || document.rootVisualElement == null) return;

        var elements = document.rootVisualElement.Query<VisualElement>(className: className).Build();
        foreach (var element in elements)
        {
            element.style.fontSize = fontSize;
        }
    }

    private void UpdateAllUIDocumentsFontSize(string className, float fontSize)
    {
        
        var allUIDocuments = GameObject.FindObjectsByType<UIDocument>(FindObjectsSortMode.None);

        foreach (var doc in allUIDocuments)
        {
            if (doc != _optionsMenuUIDoc)
            {
                UpdateDocumentFontSize(doc, className, fontSize);
            }
        }
    }
    
    private void CloseGeneralSettings()
    {
        
        currentOptionsSetting = OptionsSettings.NONE;
        _isGeneralSettingOpened = false;
        _generalContainer.style.display = DisplayStyle.None;
    }
    
    #endregion

    #region Options Menu Functions

    private void Update()
    {
        
        _uiManager.isAnySettingOpen = IsAnySettingOpened();
        
        if (IsAnySettingOpened() && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseAnyOpenedSettings();
        }
    }
    
    public void OpenOptions()
    {
        
        _optionsContainer.style.display = DisplayStyle.Flex;	
        
        _generalButton.pickingMode = PickingMode.Position;
        _videoButton.pickingMode = PickingMode.Position;
        _audioButton.pickingMode = PickingMode.Position;
    }
    
    public void CloseOptions()
    {
        
        _optionsContainer.style.display = DisplayStyle.None;	
    
        _generalButton.pickingMode = PickingMode.Ignore;
        _videoButton.pickingMode = PickingMode.Ignore;
        _audioButton.pickingMode = PickingMode.Ignore;
    }
    
    private void OpenSelectedSettings(OptionsSettings optionsSetting)
    {
        
        if (IsAnySettingOpened()) CloseAnyOpenedSettings();

        currentOptionsSetting = optionsSetting;
        
        switch (optionsSetting)
        {
            case OptionsSettings.GENERAL:
                OpenGeneralSettings();
                break;
                
            case OptionsSettings.VIDEO:
                OpenVideoSettings();
                break;
                
            case OptionsSettings.AUDIO:
                OpenAudioSettings();
                break;
                
            case OptionsSettings.CONTROLS:
                break;
        }
    }

    public void CloseAnyOpenedSettings()
    {           
        if (_isGeneralSettingOpened) CloseGeneralSettings();
        if (_isVideoSettingOpened) CloseVideoSettings();
        if (_isAudioSettingOpened) CloseAudioSettings();
    }
    
    public bool IsAnySettingOpened()
    {
        return _isGeneralSettingOpened || _isVideoSettingOpened || _isAudioSettingOpened || _isControlsSettingOpened;
    }
    
    #endregion
    
    #region Graphics Settings Functions

    private void OpenVideoSettings()
    {
        
        if (currentOptionsSetting != OptionsSettings.VIDEO) return;

        Debug.Log("Opening video settings");

        _isVideoSettingOpened = true;

        _videoContainer.style.display = DisplayStyle.Flex;

        _fullscreenToggle.pickingMode = PickingMode.Position;
        _resolutionsDropdownField.pickingMode = PickingMode.Position;
        _qualityDropdownField.pickingMode = PickingMode.Position;
    }
    
    private void CloseVideoSettings()
    {
        
        currentOptionsSetting = OptionsSettings.NONE;

        _isVideoSettingOpened = false;

        Debug.Log("Closing video settings");
        
        _videoContainer.style.display = DisplayStyle.None;

        _fullscreenToggle.pickingMode = PickingMode.Ignore;
        _resolutionsDropdownField.pickingMode = PickingMode.Ignore;
        _qualityDropdownField.pickingMode = PickingMode.Ignore;
    }

    private void InitializeGraphicSettings()
    {
        
        _resolutions = Screen.resolutions;

        _fullscreenToggle = _videoContainer.Q<Toggle>("fullscreenToggle");
        _vSyncToggle = _videoContainer.Q<Toggle>("vSyncToggle");
        _resolutionsDropdownField = _videoContainer.Q<DropdownField>("resolutionsDropdownField");
        _qualityDropdownField = _videoContainer.Q<DropdownField>("qualityDropdownField");

        for (int i = 0; i < _resolutions.Length; i++)
        {
            string option = $"{_resolutions[i].width} x {_resolutions[i].height}";
            _resolutionsDropdownField.choices.Add(option);

            if (_resolutions[i].width == Screen.currentResolution.width && _resolutions[i].height == Screen.currentResolution.height)
            {
                _currentResolutionIndex = i;
                _resolutionsDropdownField.value = option;
            }
        }

        string[] qualityLevels = QualitySettings.names;

        for (int i = 0; i < qualityLevels.Length; i++)
        {
            string option = $"{qualityLevels[i]}";
            _qualityDropdownField.choices.Add(option);

            int index = Array.IndexOf(qualityLevels, option);

            if (index == QualitySettings.GetQualityLevel())
            {
                _currentQualityIndex = index;
                _qualityDropdownField.value = option;
            }
        }

        // Assigning to Events
        _fullscreenToggle.RegisterValueChangedCallback(evt =>
        {
            SetFullScreen(evt.newValue);
        });

        _vSyncToggle.RegisterValueChangedCallback(evt =>
        {
            SetVSync(evt.newValue);
        });

        _resolutionsDropdownField.RegisterValueChangedCallback(evt =>
        {
            int selectedIndex = _resolutionsDropdownField.choices.IndexOf(evt.newValue);
            if (selectedIndex >= 0 && selectedIndex < _resolutions.Length)
            {
                SetResolution(selectedIndex);
            }
        });

        _qualityDropdownField.RegisterValueChangedCallback(evt =>
        {
            int selectedQualityIndex = _qualityDropdownField.choices.IndexOf(evt.newValue);
            if (selectedQualityIndex >= 0 && selectedQualityIndex < qualityLevels.Length)
            {
                SetQuality(selectedQualityIndex);
            }
        });
        
        _fullscreenToggle.SetValueWithoutNotify(true);
        _vSyncToggle.SetValueWithoutNotify(true);
    }

    public void SetQuality(int qualityIndex)
    {

        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void SetFullScreen(bool isFullscreen)
    {

        Screen.fullScreen = isFullscreen;
    }
    
    public void SetVSync(bool isVsyncOn)
    {

        if (isVsyncOn) QualitySettings.vSyncCount = 1;
        if (!isVsyncOn) QualitySettings.vSyncCount = 0;
    }

    public void SetResolution(int resolutionIndex)
    {

        Resolution resolution = _resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    #endregion

    #region Audio Settings Functions
    private void InitializeAudioSettings()
    {
        
        _masterVolumeSlider = _audioContainer.Q<Slider>("masterVolumeSlider");
        _sfxVolumeSlider = _audioContainer.Q<Slider>("sfxVolumeSlider");
        _musicVolumeSlider = _audioContainer.Q<Slider>("musicVolumeSlider");

        _masterVolumeSlider.value = 100;
        _sfxVolumeSlider.value = 100;
        _musicVolumeSlider.value = 100;

        _masterVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            // _audioManagerInstance.UpdateMasterVolume(evt.newValue / 100);
        });

        _sfxVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            // _audioManagerInstance.UpdateSFXVolume(evt.newValue / 100);
        });

        _musicVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            // _audioManagerInstance.UpdateMusicVolume(evt.newValue / 100);
        });
    }

    private void OpenAudioSettings()
    {
        
        if (currentOptionsSetting != OptionsSettings.AUDIO) return;

        _isAudioSettingOpened = true;

        _audioContainer.style.display = DisplayStyle.Flex;
        
        _masterVolumeSlider.pickingMode = PickingMode.Position;
        _sfxVolumeSlider.pickingMode = PickingMode.Position;
        _musicVolumeSlider.pickingMode = PickingMode.Position;
    }

    private void CloseAudioSettings()
    {
        
        _isAudioSettingOpened = false;
        
        _audioContainer.style.display = DisplayStyle.None;
        
        _masterVolumeSlider.pickingMode = PickingMode.Ignore;
        _sfxVolumeSlider.pickingMode = PickingMode.Ignore;
        _musicVolumeSlider.pickingMode = PickingMode.Ignore;
    }
    
    #endregion
    
    private void OnEnable()
    {           
         
        _uiManager.OnOptionsMenuOpened.AddListener(OpenOptions);
        _uiManager.OnOptionsMenuClosed.AddListener(CloseOptions);
    }

    private void OnDisable()
    {
        
        if (_uiManager == null) return;
        
        _uiManager.OnOptionsMenuOpened.RemoveListener(OpenOptions);
        _uiManager.OnOptionsMenuClosed.RemoveListener(CloseOptions);
    }

    public void OnDestroy()
    {
        if (_uiManager == null) return;

        _uiManager.OnOptionsMenuOpened.RemoveListener(OpenOptions);
        _uiManager.OnOptionsMenuClosed.RemoveListener(CloseOptions);
    }
}