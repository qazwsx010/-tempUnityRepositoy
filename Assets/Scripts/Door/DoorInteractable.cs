using UnityEngine;

public enum DoorType { Basic, Locked }

/// <summary>
/// Basic  : 도구 없이 클릭으로 즉시 열림
/// Locked : 지정 도구 소지 시 홀드로 잠금 해제, 이후 기본 문과 동일하게 동작
/// </summary>
[RequireComponent(typeof(DoorController))]
public class DoorInteractable : MonoBehaviour, IInteractable
{
    [Header("Door Type")]
    [SerializeField] private DoorType doorType = DoorType.Basic;

    [Header("Locked Door Settings")]
    [Tooltip("DoorType이 Locked일 때만 사용됩니다.")]
    [SerializeField] private string requiredToolId = "lockpick";

    private DoorController _doorController;
    private bool _isUnlocked;

    // Basic은 항상 클릭, Locked는 해제 전까지만 홀드
    public bool RequiresHold => doorType == DoorType.Locked && !_isUnlocked;

    private void Awake()
    {
        _doorController = GetComponent<DoorController>();

        if (doorType == DoorType.Basic)
            _isUnlocked = true;
    }

    public bool CanInteract(PlayerToolHolder toolHolder)
    {
        if (_isUnlocked) return true;
        return toolHolder != null && toolHolder.IsHolding(requiredToolId);
    }

    public void Interact()
    {
        if (!_isUnlocked)
            _isUnlocked = true;

        _doorController.Toggle();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = doorType == DoorType.Locked ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
#endif
}
