
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("움직임 속성 값")]
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float sprintSpeed = 10f; 
    [SerializeField] private float jumpHight = 8f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float mouseSensivity = 10f;
    [SerializeField] private float rotationSmoothTime = 15f;
    [Header("카메라 타겟 참조")]
    [SerializeField] private Transform cameraTransform;
    
    public float MousSensivity =>  mouseSensivity;

    private CharacterController _controller;
    private PlayerInput _playerInput;
    private Vector3 _verticalVelocity = Vector3.zero;
    private Animator _animator;
    private Vector2 _movementInput;
    private bool _isSprint;

    // Animator Parameters Hash IDs (performance optimization)
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int IsMoveHash = Animator.StringToHash("IsMove");
    private static readonly int IsSprintHash = Animator.StringToHash("IsSprint");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private void Awake()
    {
        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        if (_controller == null)
        {
            _controller = GetComponent<CharacterController>();
        }

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    private void Update()
    {
        // 1. Gather all inputs once per frame to prevent redundant calls and inconsistencies
        _movementInput = InputManager.Movement;
        _isSprint = InputManager.IsSprint;

        // 2. Perform Movement and Physics calculations
        Vector3 currentmovement = Move() + Jump();
        _controller.Move(currentmovement * Time.deltaTime);
        RotateCharacter();

        // 3. Update all Animator parameters in a single, consolidated method
        UpdateAnimationParameters();
    }
    
    
    // 캐릭터 이동
    private Vector3 Move()
    {
        Vector2 input = _movementInput; // Reuse consolidated input
        if (input.sqrMagnitude > 0.01f)
        {
            input = input.normalized;
            _animator.SetBool(IsMoveHash, true);
        }
        else
        {
            _animator.SetBool(IsMoveHash, false);
        }
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 move = cameraForward * input.y + cameraRight * input.x;
        if (_isSprint)
        {
            return move * sprintSpeed;
        }
        else
        {
            return move * walkSpeed;
        }
    }

    private Vector3 Jump()
    {
        if (_controller.isGrounded)
        {
            if (_verticalVelocity.y < 0) _verticalVelocity.y = -2.0f;
            if (InputManager.IsJump)
            {
                //위치 에너지 = 운동에너지 공식으로 목표 높이를 변수로 지정하기 위한 방식
                _verticalVelocity.y = Mathf.Sqrt(jumpHight * -2f * gravity);
                InputManager.EndJump();
            }

        }
        else
        {
            _verticalVelocity.y += gravity * Time.deltaTime;
        }
        return  _verticalVelocity;
    }
    private void RotateCharacter()
    {
        if(cameraTransform == null) return;
        Vector3 targetFoward = cameraTransform.forward;
        targetFoward.y = 0;
        if (targetFoward.sqrMagnitude > 0.001f)
        {
            targetFoward.Normalize();
            Quaternion lookRotation = Quaternion.LookRotation(targetFoward);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSmoothTime);
        }
    }

    /// <summary>
    /// Updates all animator parameters for locomotion, sprint, and ground state in a single method.
    /// </summary>
    private void UpdateAnimationParameters()
    {
        if (_animator == null) return;
        
        _animator.SetFloat(MoveXHash, _movementInput.x);
        _animator.SetFloat(MoveYHash, _movementInput.y);
        _animator.SetBool(IsSprintHash, _isSprint);
        _animator.SetBool(IsGroundedHash, _controller.isGrounded);
    }
}