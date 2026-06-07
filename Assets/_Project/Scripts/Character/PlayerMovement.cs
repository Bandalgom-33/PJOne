using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float sprintSpeed = 10f; // 스프린트 속도 추가
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -20f;

    private CharacterController _controller;
    private PlayerInput _playerInput;
    private Transform _cameraTransform;
    
    private Vector3 _velocity;
    private bool _isGrounded;
    private int _jumpCount = 0;
    private bool _isSprinting = false; // 스프린트 상태 변수

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
        
        if (Camera.main != null) _cameraTransform = Camera.main.transform;

        // Input System 이벤트 바인딩
        _playerInput.actions["Jump"].performed += OnJump;
        
        // Sprint 버튼은 누를 때(started)와 뗄 때(canceled) 상태를 확인
        _playerInput.actions["Sprint"].started += _ => _isSprinting = true;
        _playerInput.actions["Sprint"].canceled += _ => _isSprinting = false;
    }

    private void Update()
    {
        _isGrounded = _controller.isGrounded;
        if (_isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f; // 바닥 밀착
            _jumpCount = 0;    // 점프 초기화
        }

        ApplyMovement();

        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }

    private void ApplyMovement()
    {
        Vector2 input = _playerInput.actions["Move"].ReadValue<Vector2>();
        Vector3 forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
        Vector3 move = (forward * input.y + right * input.x).normalized;

        // 스프린트 상태에 따라 속도 결정
        float currentSpeed = _isSprinting ? sprintSpeed : walkSpeed;
        
        if (move != Vector3.zero)
        {
            _controller.Move(move * currentSpeed * Time.deltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (_isGrounded || _jumpCount < 2)
            {
                _velocity.y = jumpForce;
                _jumpCount++;
            }
        }
    }
}