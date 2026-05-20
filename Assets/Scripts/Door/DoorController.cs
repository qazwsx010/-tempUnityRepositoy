using System.Collections;
using UnityEngine;

/// <summary>
/// DoorRoot의 localRotation을 Slerp로 보간하여 문을 열고 닫습니다.
///
/// [씬 구조]
///   DoorRoot  ← 이 컴포넌트가 붙는 곳 (경첩 위치)
///   └─ Door   ← 실제 메쉬 (localPosition 0,0,0.5)
///
/// localRotation을 사용하는 이유:
///   DoorRoot가 다른 오브젝트의 자식이거나 씬 내 임의 방향으로 배치돼 있을 때도
///   부모 기준 상대 회전만 변경하면 되므로 월드 좌표 변환 없이 안전하게 동작합니다.
/// </summary>
public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;

    // true → 위에서 봤을 때 시계 방향(-Y), false → 반시계 방향(+Y)
    [SerializeField] private bool openClockwise = true;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private Coroutine _rotateCoroutine;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        _closedRotation = transform.localRotation;

        // 닫힌 기준 회전에서 로컬 Y축으로 추가 회전을 곱해 열린 회전을 계산합니다.
        // 오른쪽에 곱하면 로컬 축 기준 회전이 적용됩니다.
        float angle = openClockwise ? -openAngle : openAngle;
        _openRotation = _closedRotation * Quaternion.Euler(0f, angle, 0f);
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        RotateTo(_openRotation);
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        RotateTo(_closedRotation);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    private void RotateTo(Quaternion target)
    {
        if (_rotateCoroutine != null)
            StopCoroutine(_rotateCoroutine);
        _rotateCoroutine = StartCoroutine(RotateCoroutine(target));
    }

    private IEnumerator RotateCoroutine(Quaternion target)
    {
        // Slerp의 지수적 감속을 이용해 부드러운 이징 효과를 냅니다.
        while (Quaternion.Angle(transform.localRotation, target) > 0.05f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                target,
                Time.deltaTime * openSpeed
            );
            yield return null;
        }

        // 오차 누적 방지를 위해 마지막에 정확한 목표 회전으로 스냅
        transform.localRotation = target;
        _rotateCoroutine = null;
    }
}
