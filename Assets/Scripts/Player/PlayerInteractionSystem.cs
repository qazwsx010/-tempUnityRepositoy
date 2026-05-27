using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerToolHolder))]
public class PlayerInteractionSystem : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private float holdDuration = 1.5f;

    private PlayerToolHolder _toolHolder;
    private float _holdTimer;

    public IInteractable CurrentInteractable { get; private set; }
    public bool CanInteractWithCurrent => CurrentInteractable != null
                                       && CurrentInteractable.CanInteract(_toolHolder);
    public float HoldProgress => holdDuration > 0f ? Mathf.Clamp01(_holdTimer / holdDuration) : 0f;
    public string BlockedHint => CurrentInteractable?.GetBlockedHint(_toolHolder) ?? "";

    private void Awake()
    {
        _toolHolder = GetComponent<PlayerToolHolder>();
    }

    private void Update()
    {
        CurrentInteractable = CastForInteractable();

        if (!CanInteractWithCurrent)
        {
            _holdTimer = 0f;
            return;
        }

        if (CurrentInteractable.RequiresHold)
            HandleHold();
        else
            HandleClick();
    }

    private void HandleHold()
    {
        if (Keyboard.current.eKey.isPressed)
        {
            _holdTimer += Time.deltaTime;
            if (_holdTimer >= holdDuration)
            {
                CurrentInteractable.Interact();
                _holdTimer = 0f;
            }
        }
        else
        {
            _holdTimer = 0f;
        }
    }

    private void HandleClick()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
            CurrentInteractable.Interact();
    }

    private IInteractable CastForInteractable()
    {
        Camera cam = Camera.main;
        if (cam == null) return null;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            return hit.collider.GetComponentInParent<IInteractable>();

        return null;
    }
}
