using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class GameplayMenu : NetworkBehaviour
{
    [SerializeField] private UIDocument _gameplayMenuUIDoc;

    private VisualElement _rootVisualElement;
    private VisualElement _ordersContainer;
    private VisualElement _moneyVisualContainer;
    private VisualElement _timerVisualContainer;

    private Label _coinsAmountLabel;
    private Label _timerLabel;


    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            _gameplayMenuUIDoc.enabled = true;

            GatherUIElements();
        }

        else
        {
            _gameplayMenuUIDoc.enabled = false;
        }
    }

    private void GatherUIElements()
    {
        _rootVisualElement = _gameplayMenuUIDoc.rootVisualElement;   

        _ordersContainer = _rootVisualElement.Q<VisualElement>("ordersContainer");
        _moneyVisualContainer = _rootVisualElement.Q<VisualElement>("moneyVisualContainer");
        _timerVisualContainer = _rootVisualElement.Q<VisualElement>("timerVisualContainer");

        _coinsAmountLabel = _moneyVisualContainer.Q<Label>("coinsAmountLabel");
        _timerLabel = _timerVisualContainer.Q<Label>("timerLabel");
    }
}