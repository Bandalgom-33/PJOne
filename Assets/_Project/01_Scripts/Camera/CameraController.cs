using UnityEngine;

using Unity.Cinemachine;


public class CameraController : MonoBehaviour

{
    
    [Header("참조")]
    [Tooltip("카메라가 따라갈 타깃 Transform (캐릭터 Spine/Chest 본 권장)")]
    [SerializeField] private Transform cameraTarget;
    [Tooltip("씬에 배치된 Cinemachine Camera (Third Person Follow)")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [Header("마우스 감도")]
    [SerializeField] private float sensitivityX = 200f;
    [SerializeField] private float sensitivityY = 200f;
    [Header("수직 회전 제한 (도)")]
    [SerializeField] private float topClamp    =  20f;
    [SerializeField] private float bottomClamp = -10f;
    [Header("어깨 전환 (Tab)")]
    [Tooltip("우측 어깨 기준 ShoulderOffset X")]
    [SerializeField] private float rightShoulderOffsetX =  2.3f;
    [Tooltip("좌측 어깨 기준 ShoulderOffset X")]
    [SerializeField] private float leftShoulderOffsetX  = -2.3f;
    [Tooltip("어깨 전환 보간 속도")]
    [SerializeField] private float shoulderSwitchSpeed  =  8f;
    [Header("줌(우클릭 Hold)")]
    [Tooltip("기본 카메라 거리 (Inspector 값: 3.5)")]
    [SerializeField] private float normalDistance =  3.5f;
    [Tooltip("줌인 카메라 거리")]
    [SerializeField] private float zoomedDistance =  1.5f;
    [Tooltip("기본 ShoulderOffset Y (Inspector 값: -0.5)")]
    [SerializeField] private float normalOffsetY  = -0.5f;
    [Tooltip("줌인 ShoulderOffset Y")]
    [SerializeField] private float zoomedOffsetY  = -0.3f;
    [Tooltip("줌 전환 속도")]
    [SerializeField] private float zoomSpeed      = 10f;

    private CinemachineThirdPersonFollow _thirdPersonFollow;
    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;
    private bool  _isRightShoulder = true;
    private float _currentShoulderX;
    private bool  _isZoomed;
    private float _currentDistance;
    private float _currentOffsetY;

    private void Awake()
    {

        if (virtualCamera == null)
        {
            Debug.LogError("[CameraController] virtualCamera가 연결되지 않았습니다!");
            enabled = false;
            return;
        }
        _thirdPersonFollow = virtualCamera.GetCinemachineComponent(CinemachineCore.Stage.Body)
                             as CinemachineThirdPersonFollow;

        if (_thirdPersonFollow == null)
        {
            Debug.LogError("[CameraController] Body에 ThirdPersonFollow가 설정되지 않았습니다!");
            enabled = false;
            return;

        }
        _currentShoulderX = rightShoulderOffsetX;
        _currentDistance  = normalDistance;
        _currentOffsetY   = normalOffsetY;
        _thirdPersonFollow.ShoulderOffset = new Vector3(_currentShoulderX, _currentOffsetY, -1f); 
        _thirdPersonFollow.CameraDistance = _currentDistance;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;

    }


    // 카메라 전환, 줌 연산 수행
    private void Update()
    {
        // 인벤토리 활성화 시 연산 생략
        if (InventoryUI.IsOpen) return;

        HandleShoulderSwitch();
        HandleZoom();
    }


    // 카메라 회전, 값 적용
    private void LateUpdate()
    {
        // 인벤토리 활성화 시 회전 생략
        if (InventoryUI.IsOpen) return;

        RotateCamera();
        ApplyCameraValues();
    }


    private void RotateCamera()
    {
        float mouseX = InputManager.MouseMovement.x * sensitivityX * Time.deltaTime;
        float mouseY = InputManager.MouseMovement.y * sensitivityY * Time.deltaTime;
        _cinemachineTargetYaw   += mouseX;
        _cinemachineTargetPitch -= mouseY; 
        _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, bottomClamp, topClamp);
        if (cameraTarget != null)
        {
            cameraTarget.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0f);
        }
    }
    
    private void HandleShoulderSwitch()
    {
        if (InputManager.IsTap)
        {
            _isRightShoulder = false;
        }
        else
        {
            _isRightShoulder = true;
        }
        
        float targetX = _isRightShoulder ? rightShoulderOffsetX : leftShoulderOffsetX;
        _currentShoulderX = Mathf.Lerp(_currentShoulderX, targetX, Time.deltaTime * shoulderSwitchSpeed);

    }
    
    private void HandleZoom()
    {
        _isZoomed = InputManager.IsZoom;
        float targetDistance = _isZoomed ? zoomedDistance : normalDistance;
        float targetOffsetY  = _isZoomed ? zoomedOffsetY  : normalOffsetY;
        _currentDistance = Mathf.Lerp(_currentDistance, targetDistance, Time.deltaTime * zoomSpeed);
        _currentOffsetY  = Mathf.Lerp(_currentOffsetY,  targetOffsetY,  Time.deltaTime * zoomSpeed);
    }
    
    private void ApplyCameraValues()
    {
        _thirdPersonFollow.ShoulderOffset = new Vector3(
            _currentShoulderX,
            _currentOffsetY,
            _thirdPersonFollow.ShoulderOffset.z  
        );
        _thirdPersonFollow.CameraDistance = _currentDistance;
    }

    public bool IsZoomed => _isZoomed;
    public bool IsRightShoulder => _isRightShoulder;
}