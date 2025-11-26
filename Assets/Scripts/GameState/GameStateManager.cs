using Unity.Netcode;
using UnityEngine;

public enum GameState
{
    LOBBY,
    PREPARATION,
    INPROGRESS,
    GAMEOVER,
    COMPLETED
}

public class GameStateManager : NetworkBehaviour
{
    
}
