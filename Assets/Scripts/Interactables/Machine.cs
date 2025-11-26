using Unity.Netcode;

public class Machine : NetworkBehaviour, IInteractable
{
    public InteractionType InteractionType => InteractionType.UseMachine;

    public NetworkVariable<bool> IsBeingUsed = new (false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public void Interact(PlayerController player)
    {
        
    }
}