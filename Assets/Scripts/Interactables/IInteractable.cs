using UnityEngine;

public enum InteractionType
{
    Pickup,
    Door,
    UseMachine,
    Talk,
    Custom
}

public interface IInteractable
{
    void Interact(PlayerController player);
}