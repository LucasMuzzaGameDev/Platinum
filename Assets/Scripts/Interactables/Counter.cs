using UnityEngine;
using Unity.Netcode;

public class Counter : NetworkBehaviour, IInteractable
{
    [SerializeField] private Transform counterItemHolder;

    private NetworkObject currentItemOnCounter;
    private PlayerController currentItemOwner;

    public NetworkVariable<bool> IsHoldingAnItem = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public void Interact(PlayerController player)
    {
        if (!IsServer) return;

        Debug.Log($"Interacting with: {gameObject.name} - Currently holding item: {IsHoldingAnItem.Value}");

        // If counter has item, try to give it to player
        if (IsHoldingAnItem.Value)
        {
            TryGiveItemToPlayer(player);
        }

        // If counter is empty and player has item, try to take it
        else if (IsPlayerHoldingAnItem(player, out NetworkObject playerItem))
        {
            PlaceItemOnCounter(player, playerItem);
        }
    }

    private void TryGiveItemToPlayer(PlayerController player)
    {
        if (currentItemOnCounter == null) return;
        if (IsPlayerHoldingAnItem(player, out _)) return; // Player already has item

        GiveItemToPlayerServerRpc(player.OwnerClientId);
    }

    [ServerRpc]
    private void GiveItemToPlayerServerRpc(ulong playerId)
    {
        if (currentItemOnCounter == null) return;

        // Find the player by ID
        foreach (var client in NetworkManager.ConnectedClientsList)
        {
            if (client.ClientId == playerId)
            {
                PlayerController player = client.PlayerObject.GetComponent<PlayerController>();
                if (player != null)
                {
                    // Transfer item to player
                    currentItemOnCounter.TrySetParent(player.transform);
                    currentItemOnCounter.transform.position = player.HandTransform.position;
                    
                    // Update item state
                    Item item = currentItemOnCounter.GetComponent<Item>();
                    if (item != null)
                    {
                        item.IsHeld.Value = true;
                    }

                    // Clear counter
                    currentItemOnCounter = null;
                    IsHoldingAnItem.Value = false;
                    
                    Debug.Log($"Gave item to player {playerId}");
                }
                break;
            }
        }
    }

    private void PlaceItemOnCounter(PlayerController player, NetworkObject item)
    {
        PlaceItemOnCounterServerRpc(player.OwnerClientId, item.NetworkObjectId);
    }

    [ServerRpc]
    private void PlaceItemOnCounterServerRpc(ulong playerId, ulong itemId)
    {
        if (IsHoldingAnItem.Value) return;

        // Find the item by NetworkObjectId
        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemId, out NetworkObject item))
        {
            // Find the player to verify ownership
            foreach (var client in NetworkManager.ConnectedClientsList)
            {
                if (client.ClientId == playerId)
                {
                    PlayerController player = client.PlayerObject.GetComponent<PlayerController>();
                    if (player != null && IsPlayerHoldingAnItem(player, out NetworkObject playersItem) && playersItem.NetworkObjectId == itemId)
                    {
                        // Set parent to counter's item holder
                        item.TrySetParent(counterItemHolder, false);
                        
                        // Set position and rotation relative to counter
                        item.transform.position = counterItemHolder.position;
                        item.transform.localRotation = Quaternion.identity;

                        // Update item state
                        Item itemComponent = item.GetComponent<Item>();
                        if (itemComponent != null)
                        {
                            itemComponent.IsHeld.Value = false;
                        }

                        // Update counter state
                        currentItemOnCounter = item;
                        IsHoldingAnItem.Value = true;
                        
                        Debug.Log($"Placed item on counter. Item position: {item.transform.position}");
                    }
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Checks if the player is holding any object that is an Item
    /// </summary>
    private bool IsPlayerHoldingAnItem(PlayerController playerController, out NetworkObject itemNetworkObject)
    {
        itemNetworkObject = null;
        
        if (playerController.transform.childCount > 0)
        {
            for (int i = 0; i < playerController.transform.childCount; i++)
            {
                Transform child = playerController.transform.GetChild(i);
                Item item = child.GetComponent<Item>();

                if (item != null)
                {
                    itemNetworkObject = child.GetComponent<NetworkObject>();
                    return itemNetworkObject != null;
                }
            }
        }
        
        return false;
    }
}