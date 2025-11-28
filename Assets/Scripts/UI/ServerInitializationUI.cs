using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class ServerInitializationUI : MonoBehaviour
{
    [SerializeField] private UIDocument serverInitializationUIDocument;
    [SerializeField] private PanelSettings panelSettings;

    private VisualElement _rootVisualElement;

    private Button _startHost;
    private Button _startClient;
    private Button _startServer;

    private void Start()
    {
        serverInitializationUIDocument = GetComponent<UIDocument>();
        _rootVisualElement = serverInitializationUIDocument.rootVisualElement;

        _startHost = _rootVisualElement.Q<Button>("startHost");
        _startClient = _rootVisualElement.Q<Button>("startClient");
        _startServer = _rootVisualElement.Q<Button>("startServer");

        _startHost.clicked += () => NetworkManager.Singleton.StartHost();
        _startClient.clicked += () => NetworkManager.Singleton.StartClient();
        _startServer.clicked += () => NetworkManager.Singleton.StartServer();

        Camera clientCam = Camera.main;

        if (clientCam != null)
        {
            panelSettings.targetTexture = null; 
            panelSettings.targetDisplay = clientCam.targetDisplay;
        }
    }
}
