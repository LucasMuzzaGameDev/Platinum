using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using System.Collections;

public class UIManager : NetworkBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private UIDocument pauseMenuUIDoc;
    [SerializeField] private UIDocument optionsMenuUIDoc;
    [SerializeField] private VisualTreeAsset bindTemplate;
   
    public bool isAnyUIOpen;
    public bool isAnySettingOpen; 
    public bool isPauseMenuOpen;
    public bool isOptionsMenuOpen;
    
    private PauseMenu _pauseMenu;
    private OptionsMenu _optionsMenu;

    public UnityEvent OnPauseMenuOpened = new UnityEvent();
    public UnityEvent OnPauseMenuClosed = new UnityEvent();

    public UnityEvent OnOptionsMenuOpened = new UnityEvent();
    public UnityEvent OnOptionsMenuClosed = new UnityEvent();

    private void Awake()
    {
        pauseMenuUIDoc.enabled = false;
        // optionsMenuUIDoc.enabled = false;
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            enabled = true;
            pauseMenuUIDoc.enabled = true;
            // optionsMenuUIDoc.enabled = true;

            playerController = GetComponent<PlayerController>();

            if (playerController != null)
            {
                playerController.onPauseGame.AddListener(TogglePauseMenu);
            }
            else
            {
                Debug.LogError("[UIManager] PlayerController is null!");
            }

            CreateAllUIs();

            StartCoroutine(ForceUIRefresh());
        }
        else
        {
            Debug.Log($"[UIManager] Disabling UI for non-owner client");
            enabled = false;
            pauseMenuUIDoc.enabled = false;
            // optionsMenuUIDoc.enabled = false;
        }
    }

    private IEnumerator ForceUIRefresh()
    {
        yield return new WaitForEndOfFrame();
        
        if (pauseMenuUIDoc != null && pauseMenuUIDoc.rootVisualElement != null)
        {
            var root = pauseMenuUIDoc.rootVisualElement;
            
            // Reset transform to avoid any NaN issues
            root.style.translate = new StyleTranslate(new Translate(0, 0, 0));
            root.style.rotate = new StyleRotate(new Rotate(0));
            root.style.scale = new StyleScale(new Scale(Vector3.one));
            
            // Force UI refresh
            root.MarkDirtyRepaint();
            root.schedule.Execute(() => root.MarkDirtyRepaint()).ExecuteLater(100);
            
            Debug.Log($"[UIManager] UI Force Refresh - Root bounds: {root.worldBound}");
        }
        else
        {
            Debug.LogError("[UIManager] PauseMenu UIDocument or rootVisualElement is null!");
        }
    }

    private void CreateAllUIs()
    {
        if (IsHost) 
        {
            _pauseMenu = new PauseMenu(this, pauseMenuUIDoc, playerController, true);
        }
        else 
        {
            _pauseMenu = new PauseMenu(this, pauseMenuUIDoc, playerController, false);
        }

        // _optionsMenu = new OptionsMenu(this, optionsMenuUIDoc, bindTemplate);
    }

    public void TogglePauseMenu()
    {
        if(!IsOwner) return;

        if(!isPauseMenuOpen)
        {
            isPauseMenuOpen = true;
            _pauseMenu.TogglePauseMenu();
            return;
        }

        isPauseMenuOpen = false;

        _pauseMenu.TogglePauseMenu();
    }

    public void ToggleOptionsMenu()
    {
        if (!IsOwner) return;

        if (isOptionsMenuOpen && isAnySettingOpen)
        {
            _optionsMenu.CloseAnyOpenedSettings();
            return;
        }

        else if (isOptionsMenuOpen && !isAnySettingOpen)
        {
            isOptionsMenuOpen = false;
            _optionsMenu.CloseOptions();
            return;
        }

        isOptionsMenuOpen = true;
        _optionsMenu.OpenOptions();
        _pauseMenu.DisableUIElements();
    }

    public bool IsAnyUIOpen()
    {
        return isPauseMenuOpen || isOptionsMenuOpen;
    }
    
    public bool IsAllUIClosed()
    {
        return !isPauseMenuOpen && !isOptionsMenuOpen;
    }
}