using Unity.Netcode;
using UnityEngine;

public class Item : NetworkBehaviour, IInteractable
{
    [SerializeField] private string itemName;
    public InteractionType InteractionType => InteractionType.Pickup;

    public NetworkVariable<bool> IsHeld = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public void Interact(PlayerController player)
    {
        if (!IsServer) return;

        Debug.Log($"{player.OwnerClientId} picked up {itemName}");

        AttachToHandServerRpc(player.gameObject);
    }

    [ServerRpc]
    private void AttachToHandServerRpc(NetworkObjectReference interactor)
    {
        if (!IsOwner) return;

        // If the server founds the network object go ahead!
        if (interactor.TryGet(out NetworkObject interactorObject))
        {
            IsHeld.Value = true;

            NetworkObject itemNetObj = GetComponent<NetworkObject>();
            NetworkObject playerNetObj = interactorObject.GetComponentInChildren<NetworkObject>();

            itemNetObj.ChangeOwnership(playerNetObj.OwnerClientId);

            Transform hand = interactorObject.GetComponent<PlayerController>().HandTransform;

            itemNetObj.TrySetParent(playerNetObj, false);

            transform.position = hand.position;
            transform.localRotation = Quaternion.identity;
        }
    }
}