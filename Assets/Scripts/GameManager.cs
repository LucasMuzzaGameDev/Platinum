using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public enum GameState
{
    LOBBY,
    PREPARATION,
    INPROGRESS,
    GAMEOVER,
    COMPLETED
}

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public NetworkVariable<GameState> CurrentState = new NetworkVariable<GameState>(GameState.PREPARATION, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public UnityEvent OnGameStateChanged = new UnityEvent();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }

        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (!IsServer) return;
    }

    public void ChangeGameState(string gameStateName)
    {
        ChangeGameStateServerRpc(gameStateName);
    }

    [ServerRpc]
    private void ChangeGameStateServerRpc(string gameStateName)
    {
        if (!IsServer) return;

        if(Enum.TryParse<GameState>(gameStateName, out var parsedEnum))
        {
            CurrentState.Value = parsedEnum;
            OnGameStateChanged.Invoke();
        }

        else
        {
            Debug.LogError($"[GameStateManager] Invalid GameState string received: {gameStateName}");
        }
    }
}
