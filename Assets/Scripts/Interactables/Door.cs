using Unity.Netcode;
using UnityEngine;

public class Door : NetworkBehaviour, IInteractable
{
    public InteractionType InteractionType => InteractionType.Door;

    public NetworkVariable<bool> IsOpen = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [SerializeField] private Animator animator; 
    [SerializeField] private Collider doorCollider;

    public override void OnNetworkSpawn()
    {
        if (IsOpen.OnValueChanged != null)
            IsOpen.OnValueChanged += OnDoorStateChanged;

        OnDoorStateChanged(false, IsOpen.Value);
    }

    private void OnDoorStateChanged(bool oldValue, bool newValue)
    {
        if (animator == null || doorCollider == null)
        {
            Debug.LogWarning("[Door] Animator or Collider has not been passed in the inspector!!");
            return;
        }

        if (animator != null)
        {
            animator.SetBool("IsOpen", newValue);
        }

        if (doorCollider != null)
        {
            doorCollider.enabled = !newValue;
        }
    }

    public void Interact(PlayerController player)
    {
        
    }
}