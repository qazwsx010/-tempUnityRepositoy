using UnityEngine;

/// <summary>
/// 문에 부착되는 자물쇠 오브젝트.
/// 락픽 도구를 소지한 상태에서 홀드 상호작용 시 잠금 해제되고 오브젝트가 비활성화됩니다.
/// </summary>
public class LockInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string requiredToolId = "lockpick";

    public bool IsUnlocked { get; private set; }

    public bool RequiresHold => true;

    public bool CanInteract(PlayerToolHolder toolHolder)
    {
        if (IsUnlocked) return false;
        return toolHolder != null && toolHolder.IsHolding(requiredToolId);
    }

    public void Interact()
    {
        IsUnlocked = true;
        gameObject.SetActive(false);
    }

    public string GetBlockedHint(PlayerToolHolder toolHolder)
    {
        if (IsUnlocked) return "";
        if (toolHolder == null || !toolHolder.IsHolding(requiredToolId))
            return "Requires Lockpick";
        return "";
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsUnlocked ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
#endif
}
