using UnityEngine;
using UnityEngine.InputSystem;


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

    [Header("애니메이션 컴포넌트")]
    [SerializeField] private AnimationController animationController;
    public float MousSensivity => mouseSensivity;

    private CharacterController _controller;
    private PlayerInput _playerInput;
    private Vector3 _verticalVelocity = Vector3.zero;
    private Vector2 _movementInput;
    private bool _isSprint;


    private void Awake()
    {
        if (_playerInput == null) _playerInput = GetComponent<PlayerInput>();

        if (_controller == null) _controller = GetComponent<CharacterController>();

        if (cameraTransform == null) cameraTransform = Camera.main.transform;

        if (animationController == null)
        {
            animationController = GetComponent<AnimationController>();
        }
    }


    // 캐릭터 이동, 회전, 애니메이션 처리
    private void Update()
    {
        // 인벤토리 활성화 시 입력 차단, 정지
        if (InventoryUI.IsOpen)
        {
            _movementInput = Vector2.zero;
            _isSprint = false;
            
            if (!_controller.isGrounded)
            {
                _verticalVelocity.y += gravity * Time.deltaTime;
                _controller.Move(new Vector3(0f, _verticalVelocity.y * Time.deltaTime, 0f));
            }
            else
            {
                _verticalVelocity.y = -2.0f;
            }

            if (animationController != null)
            {
                animationController.UpdateMoveAnimation(0f);
            }
            return;
        }

        _movementInput = InputManager.Movement;
        _isSprint = InputManager.IsSprint;
        Vector3 currentmovement = Move() + Jump();
        _controller.Move(currentmovement * Time.deltaTime);
        RotateCharacter();

        if (animationController != null)
        {
            Vector3 horizontalVelocity = new Vector3(_controller.velocity.x, 0f, _controller.velocity.z);
            float flatSpeed = horizontalVelocity.magnitude;
            animationController.UpdateMoveAnimation(flatSpeed);
        }
    }

    private Vector3 Move()
    {
        Vector2 input = _movementInput;

        if (input.sqrMagnitude > 0.01f)
        {
            input = input.normalized;
        }
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 move = cameraForward * input.y + cameraRight * input.x;

        if (_isSprint) return move * sprintSpeed;
        else return move * walkSpeed;
    }

    private Vector3 Jump()
    {
        if (_controller.isGrounded)
        {
            if (_verticalVelocity.y < 0) _verticalVelocity.y = -2.0f;

            if (InputManager.IsJump)
            {
                _verticalVelocity.y = Mathf.Sqrt(jumpHight * -2f * gravity);
                InputManager.EndJump();

                if (animationController != null)
                {
                    animationController.TriggerJump();
                }
            }
        }
        else
        {
            _verticalVelocity.y += gravity * Time.deltaTime;
        }
        return _verticalVelocity;
    }

    private void RotateCharacter()
    {
        if (cameraTransform == null) return;
        Vector3 targetFoward = cameraTransform.forward;
        targetFoward.y = 0;

        if (targetFoward.sqrMagnitude > 0.001f)
        {
            targetFoward.Normalize();
            Quaternion lookRotation = Quaternion.LookRotation(targetFoward);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSmoothTime);
        }
    }
}
