/// <summary>
/// 상호작용 가능한 오브젝트의 공통 인터페이스.
/// 문 외에 다른 인터랙터블(레버, 상자 등)도 이 인터페이스를 구현해 PlayerInteractionSystem과 연동합니다.
/// </summary>
public interface IInteractable
{
    /// <summary>현재 플레이어가 이 오브젝트와 상호작용할 수 있는지 여부</summary>
    bool CanInteract(PlayerToolHolder toolHolder);

    /// <summary>true면 홀드 입력, false면 클릭 입력으로 처리</summary>
    bool RequiresHold { get; }

    /// <summary>상호작용 실행</summary>
    void Interact();

    /// <summary>상호작용 불가 상태일 때 표시할 안내 메시지. 표시 필요 없으면 빈 문자열 반환</summary>
    string GetBlockedHint(PlayerToolHolder toolHolder);
}
