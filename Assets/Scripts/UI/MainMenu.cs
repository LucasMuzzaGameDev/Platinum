using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class MainMenu : NetworkBehaviour
{
    [SerializeField] private UIDocument mainMenuUIDoc;

    private VisualElement _rootVisualElement;
    private VisualElement _buttonsContainer;

    private Button _createLobbyButton;
    private Button _joinLobbyButton;
    private Button _optionsButton;
    private Button _quitButton;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            mainMenuUIDoc.enabled = true;

            GatherUIElements();
        }

        else
        {
            mainMenuUIDoc.enabled = false;
        }
    }

    private void GatherUIElements()
    {
        _rootVisualElement = mainMenuUIDoc.rootVisualElement;

        _buttonsContainer = _rootVisualElement.Q<VisualElement>("buttonsContainer");

        _createLobbyButton = _buttonsContainer.Q<Button>("createLobbyButton");
        _joinLobbyButton = _buttonsContainer.Q<Button>("joinLobbyButton");
        _optionsButton = _buttonsContainer.Q<Button>("optionsButton");
        _quitButton = _buttonsContainer.Q<Button>("quitButton");

        _createLobbyButton.clicked += CreateLobby;
        _joinLobbyButton.clicked += JoinLobby;
        _optionsButton.clicked += OpenOptions;
        _quitButton.clicked += QuitButton;
    }

    private void CreateLobby()
    {
        if (!IsOwner) return;
        
    }

    private void JoinLobby()
    {
        if (!IsOwner) return;
        
    }

    private void OpenOptions()
    {
        if (!IsOwner) return;
        
    }

    private void QuitButton()
    {
        if (!IsOwner) return;

        Application.Quit();
    }
}