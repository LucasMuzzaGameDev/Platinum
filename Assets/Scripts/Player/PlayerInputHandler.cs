using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : NetworkBehaviour
{
    [SerializeField] private PlayerInput playerInput;

    private void Awake()
    {
        playerInput.enabled = false; // Off until owned
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
            playerInput.enabled = true; // Only owner reads input
    }

    // Called by Unity Input System
    public void OnMove(InputValue value)
    {
        if (!IsOwner) return;

        PlayerInputData input;
        input.Move = value.Get<Vector2>();

        SendInputToServerRpc(input);
    }

    [ServerRpc]
    private void SendInputToServerRpc(PlayerInputData input,
        ServerRpcParams rpcParams = default)
    {
        // Which client sent this?
        ulong senderClientId = rpcParams.Receive.SenderClientId;

        // Forward to ServerInputManager
    }
}
