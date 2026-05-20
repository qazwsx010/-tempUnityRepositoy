using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -15f;

    [Header("Mouse Look")]
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float pitchClamp = 80f;

    private CharacterController _cc;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private float _verticalVelocity;
    private float _cameraPitch;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // PlayerInput (Behavior: Send Messages) 가 Action 이름 기준으로 자동 호출
    private void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();
    private void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    private void Update()
    {
        MouseLook();
        Move();

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void MouseLook()
    {
        // _lookInput은 Mouse Delta이므로 프레임 독립적으로 그대로 사용
        transform.Rotate(Vector3.up, _lookInput.x * mouseSensitivity);

        _cameraPitch -= _lookInput.y * mouseSensitivity;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -pitchClamp, pitchClamp);
        cameraRoot.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
    }

    private void Move()
    {
        Vector3 move = Vector3.ClampMagnitude(
            transform.right * _moveInput.x + transform.forward * _moveInput.y, 1f);

        if (_cc.isGrounded)
            _verticalVelocity = -1f;

        _verticalVelocity += gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _cc.Move(move * moveSpeed * Time.deltaTime);
    }
}
