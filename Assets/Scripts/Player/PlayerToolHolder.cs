using UnityEngine;

/// <summary>
/// 플레이어가 현재 손에 들고 있는 도구 ID를 관리합니다.
///
/// [협업 지침]
///   인벤토리/장비 시스템 담당자는 SetHeldTool() / ClearHeldTool()을 호출하면 됩니다.
///   DoorInteractable 등 다른 시스템은 IsHolding()으로 상태만 조회합니다.
/// </summary>
public class PlayerToolHolder : MonoBehaviour
{
    // Inspector에서 초기 도구 ID를 설정하거나 런타임 상태를 확인할 수 있습니다.
    [SerializeField] private string currentToolId = "";

    public string CurrentToolId => currentToolId;

    /// <summary>인벤토리 시스템 호출 전용: 도구를 손에 장착합니다.</summary>
    public void SetHeldTool(string toolId)
    {
        currentToolId = toolId;
    }

    /// <summary>인벤토리 시스템 호출 전용: 손에서 도구를 내립니다.</summary>
    public void ClearHeldTool()
    {
        currentToolId = "";
    }

    /// <summary>지정한 도구를 현재 들고 있는지 반환합니다.</summary>
    public bool IsHolding(string toolId)
    {
        return !string.IsNullOrEmpty(currentToolId)
               && currentToolId == toolId;
    }
}
