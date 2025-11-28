using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class PlayerController : NetworkBehaviour
{
    [Header("Inputs")]
    private PlayerControls playerControls;
    private Vector2 moveInput;

    [Space(10)]

    [Header("Movement Config")]
    [SerializeField] private bool canMove = true;
    [SerializeField] private float speed = 5f;

    [Space(10)]

    [Header("Interaction Config")]
    [SerializeField] private Transform handTransform;
    [SerializeField] private Transform interactionOriginPoint;
    [SerializeField] private float interactRange = 2f;
    [SerializeField] private LayerMask interactableLayer;

    [Space(10)]

    [Header("Collision")]
    [SerializeField] private LayerMask collisionLayer;
    [SerializeField] private float colliderPadding = 0.05f;

    public Transform HandTransform => handTransform;

    public UnityEvent onPauseGame = new UnityEvent();

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            playerControls = new PlayerControls();
            playerControls.Enable();

            playerControls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
            playerControls.Player.Move.canceled += ctx => moveInput = Vector3.zero;

            playerControls.Player.Interact.performed += ctx => RequestInteractServerRpc();
            playerControls.Player.Pause.performed += ctx => Pause();
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (moveInput.sqrMagnitude > 0.01f && IsOwner) MoveServerRpc(moveInput, Time.deltaTime);
    }

    private void Pause()
    {
        Debug.Log("Pausing!!");
        
        onPauseGame?.Invoke();
    }

    #region Server Side

    [ServerRpc]
    private void MoveServerRpc(Vector2 input, float deltaTime)
    {
        if (input.sqrMagnitude < 0.01f || !canMove) return;

        Vector3 direction = new Vector3(input.x, 0, input.y).normalized;
        Vector3 start = transform.position;

        transform.forward = direction;

        float maxDistance = speed * deltaTime;

        Vector3 target = start + direction * maxDistance;

        // Try full movement first
        if (IsValidMove(start, target))
        {
            transform.position = target;
            return;
        }

        // Otherwise try partial movement until collision point
        if (Physics.Raycast(start + Vector3.up * 0.5f, direction, out var hit, maxDistance, collisionLayer))
        {
            float allowedDistance = Mathf.Max(hit.distance - colliderPadding, 0f);
            Vector3 partialTarget = start + direction * allowedDistance;

            transform.position = partialTarget;
        }
    }

    [ServerRpc]
    private void RequestInteractServerRpc(ServerRpcParams rpcParams = default)
    {
        ulong sender = rpcParams.Receive.SenderClientId;
        PlayerController player = NetworkManager.Singleton.ConnectedClients[sender].PlayerObject.GetComponent<PlayerController>();

        if (player == null) return;

        // Check what the player is looking at
        if (Physics.Raycast(interactionOriginPoint.position, player.transform.forward, out RaycastHit hit, interactRange, interactableLayer))
        {
            if (hit.collider.TryGetComponent<IInteractable>(out var interactable))
            {
                // Server executes interaction
                if (hit.collider != null) Debug.Log($"Hit the object to interact: {hit.collider.gameObject.name}");

                interactable.Interact(player);
            }
        }
    }

    private bool IsValidMove(Vector3 start, Vector3 target)
    {
        float distance = Vector3.Distance(start, target);
        return !Physics.Raycast(start + Vector3.up * 0.5f, (target - start).normalized, distance, collisionLayer);
    }

    public void TryInteract()
    {
        if (!IsOwner) return;

        RequestInteractServerRpc();
    }

    #endregion
}
