using UnityEngine;

/// <summary>
/// 클릭으로 문을 열고 닫습니다.
/// doorLock이 연결된 경우, 자물쇠가 해제되기 전까지 상호작용할 수 없습니다.
/// </summary>
[RequireComponent(typeof(DoorController))]
public class DoorInteractable : MonoBehaviour, IInteractable
{
    [Header("Lock")]
    [Tooltip("문에 연결된 자물쇠 오브젝트. 없으면 잠금 없는 문으로 동작합니다.")]
    [SerializeField] private LockInteractable doorLock;

    private DoorController _doorController;

    public bool RequiresHold => false;

    private void Awake()
    {
        _doorController = GetComponent<DoorController>();
    }

    public bool CanInteract(PlayerToolHolder toolHolder)
    {
        if (doorLock != null && !doorLock.IsUnlocked) return false;
        return true;
    }

    public void Interact()
    {
        _doorController.Toggle();
    }

    public string GetBlockedHint(PlayerToolHolder toolHolder) => "";

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        bool locked = doorLock != null && !doorLock.IsUnlocked;
        Gizmos.color = locked ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
#endif
}
