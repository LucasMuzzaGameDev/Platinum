using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenu
{
    private UIDocument _pauseMenuUIDoc;
    private UIManager _uiManager;
    private PlayerController _playerController;

    private VisualElement _rootVisualElement;
    private VisualElement _pauseMenuContainer;
    private VisualElement _buttonsContainer;

    private Button _resumeButton;
    private Button _lobbyButton;
    private Button _optionsButton;
    private Button _mainMenuButton;

    private bool _isPauseMenuOpen;
    private bool _isHost;

    public PauseMenu(UIManager uiManager, UIDocument pauseMenu, PlayerController playerController, bool isHost)
    {
        Debug.Log($"[PauseMenu] Constructor - isHost: {isHost}");

        _uiManager = uiManager;
        _playerController = playerController;
        _pauseMenuUIDoc = pauseMenu;
        _isHost = isHost;

        GatherUIElements();
        
        // Test if buttons are clickable immediately
        TestButtonInteractivity();
    }

    private void TestButtonInteractivity()
    {
        Debug.Log($"[PauseMenu] Testing button interactivity:");
        Debug.Log($"[PauseMenu] Resume Button: {_resumeButton != null}, pickingMode: {_resumeButton?.pickingMode}");
        Debug.Log($"[PauseMenu] Options Button: {_optionsButton != null}, pickingMode: {_optionsButton?.pickingMode}");
        Debug.Log($"[PauseMenu] MainMenu Button: {_mainMenuButton != null}, pickingMode: {_mainMenuButton?.pickingMode}");
        
        if (_isHost)
        {
            Debug.Log($"[PauseMenu] Lobby Button: {_lobbyButton != null}, pickingMode: {_lobbyButton?.pickingMode}");
        }
    }

    public void TogglePauseMenu()
    {
        Debug.Log($"[PauseMenu] TogglePauseMenu - Current state: {_isPauseMenuOpen}");

        if (_isPauseMenuOpen)
        {
            ResumeGame();
            return;
        }

        if (!_isPauseMenuOpen) 
        {
            OpenPauseMenu();
            TestButtonInteractivity(); // Test again when opening
        }
    }

    public void EnableUIElements()
    {
        Debug.Log("[PauseMenu] EnableUIElements");
        
        _pauseMenuContainer.style.display = DisplayStyle.Flex;   

        _resumeButton.pickingMode = PickingMode.Position;
        _lobbyButton.pickingMode = PickingMode.Position;
        _optionsButton.pickingMode = PickingMode.Position;
        _mainMenuButton.pickingMode = PickingMode.Position;

        // Force a layout recalculation
        _pauseMenuContainer.MarkDirtyRepaint();
    }

    public void DisableUIElements()
    {
        Debug.Log("[PauseMenu] DisableUIElements");
        
        _pauseMenuContainer.style.display = DisplayStyle.None;   

        _resumeButton.pickingMode = PickingMode.Ignore;
        _lobbyButton.pickingMode = PickingMode.Ignore;
        _optionsButton.pickingMode = PickingMode.Ignore;
        _mainMenuButton.pickingMode = PickingMode.Ignore;
    }

    private void OpenPauseMenu()
    {
        Debug.Log("[PauseMenu] OpenPauseMenu");
        _isPauseMenuOpen = true;
        EnableUIElements();
    }

    private void GatherUIElements()
    {
        try
        {
            _rootVisualElement = _pauseMenuUIDoc.rootVisualElement;   
            Debug.Log($"[PauseMenu] Root Visual Element: {_rootVisualElement != null}");

            _pauseMenuContainer = _rootVisualElement.Q<VisualElement>("pauseMenuContainer");
            _buttonsContainer = _pauseMenuContainer.Q<VisualElement>("buttonsContainer");

            Debug.Log($"[PauseMenu] PauseMenu Container: {_pauseMenuContainer != null}");
            Debug.Log($"[PauseMenu] Buttons Container: {_buttonsContainer != null}");

            _resumeButton = _buttonsContainer.Q<Button>("resumeButton");
            _optionsButton = _buttonsContainer.Q<Button>("optionsButton");
            _mainMenuButton = _buttonsContainer.Q<Button>("mainMenuButton");

            Debug.Log($"[PauseMenu] Resume Button: {_resumeButton != null}");
            Debug.Log($"[PauseMenu] Options Button: {_optionsButton != null}");
            Debug.Log($"[PauseMenu] MainMenu Button: {_mainMenuButton != null}");

            if (_isHost)
            {
                _lobbyButton = _buttonsContainer.Q<Button>("lobbyButton");
                _lobbyButton.style.display = DisplayStyle.Flex;
                _lobbyButton.clicked += OpenLobbyOptions;
                Debug.Log($"[PauseMenu] Lobby Button (Host): {_lobbyButton != null}");
            }
            else
            {
                _lobbyButton = _buttonsContainer.Q<Button>("lobbyButton");
                _lobbyButton.style.display = DisplayStyle.None;
                _lobbyButton.pickingMode = PickingMode.Ignore;
                Debug.Log($"[PauseMenu] Lobby Button (Client): {_lobbyButton != null} - Hidden");
            }

            // Add debug logging to button clicks
            _resumeButton.clicked += () => 
            {
                Debug.Log("[PauseMenu] Resume Button Clicked!");
                ResumeGame();
            };
            
            _optionsButton.clicked += () => 
            {
                Debug.Log("[PauseMenu] Options Button Clicked!");
                OpenOptions();
            };
            
            _mainMenuButton.clicked += () => 
            {
                Debug.Log("[PauseMenu] MainMenu Button Clicked!");
                MainMenu();
            };

            // Initially disable the UI
            DisableUIElements();
        }
        catch (Exception e)
        {
            Debug.LogError($"[PauseMenu] Error in GatherUIElements: {e.Message}");
        }
    }

    private void OpenLobbyOptions()
    {
        Debug.Log("[PauseMenu] OpenLobbyOptions");
    }

    private void ResumeGame()
    {
        Debug.Log("[PauseMenu] ResumeGame");
        _isPauseMenuOpen = false;
        DisableUIElements();
    }

    private void OpenOptions()
    {
        Debug.Log("[PauseMenu] OpenOptions");
        _uiManager.TogglePauseMenu();
    }

    private void MainMenu()
    {
        Debug.Log("[PauseMenu] MainMenu");
    }
}