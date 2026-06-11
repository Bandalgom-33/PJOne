using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// TPS 카메라 컨트롤러
/// - 마우스 움직임으로 카메라 회전
/// - Tab키로 좌우 어깨 전환 (InputManager.IsTap)
/// - 우클릭(Hold)으로 줌 (InputManager.IsAim)
///
/// [씬 설정 방법]
/// 1. 빈 GameObject에 이 스크립트를 추가
/// 2. Inspector에서 각 필드 연결:
///    - cameraTarget : 카메라가 따라갈 Transform (캐릭터 Spine/Chest 본 권장)
///    - virtualCamera : Cinemachine Camera (Third Person Follow 컴포넌트)
/// 3. Cinemachine Camera Body → Third Person Follow 확인
/// </summary>
public class CameraController : MonoBehaviour
{
    // ─────────────────────────────────────────────
    //  Inspector 설정값
    // ─────────────────────────────────────────────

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

    // ─────────────────────────────────────────────
    //  내부 상태
    // ─────────────────────────────────────────────

    private CinemachineThirdPersonFollow _thirdPersonFollow;

    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;

    private bool  _isRightShoulder = true;
    private float _currentShoulderX;

    private bool  _isZoomed;
    private float _currentDistance;
    private float _currentOffsetY;

    // ─────────────────────────────────────────────
    //  Unity 콜백
    // ─────────────────────────────────────────────

    private void Awake()
    {
        if (virtualCamera == null)
        {
            Debug.LogError("[CameraController] virtualCamera가 연결되지 않았습니다!");
            enabled = false;
            return;
        }

        // Cinemachine 3.x API: Stage 열거형 + as 캐스팅
        _thirdPersonFollow = virtualCamera.GetCinemachineComponent(CinemachineCore.Stage.Body)
                             as CinemachineThirdPersonFollow;

        if (_thirdPersonFollow == null)
        {
            Debug.LogError("[CameraController] Body에 ThirdPersonFollow가 설정되지 않았습니다!");
            enabled = false;
            return;
        }

        // Inspector 초기값으로 동기화
        _currentShoulderX = rightShoulderOffsetX;
        _currentDistance  = normalDistance;
        _currentOffsetY   = normalOffsetY;

        _thirdPersonFollow.ShoulderOffset = new Vector3(_currentShoulderX, _currentOffsetY, -1f); // Z=-1 은 Inspector 값 유지
        _thirdPersonFollow.CameraDistance = _currentDistance;

        // 커서 잠금
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    private void Update()
    {
        HandleShoulderSwitch();
        HandleZoom();
    }

    private void LateUpdate()
    {
        RotateCamera();
        ApplyCameraValues();
    }

    // ─────────────────────────────────────────────
    //  카메라 회전
    // ─────────────────────────────────────────────

    private void RotateCamera()
    {
        float mouseX = InputManager.MouseMovement.x * sensitivityX * Time.deltaTime;
        float mouseY = InputManager.MouseMovement.y * sensitivityY * Time.deltaTime;

        _cinemachineTargetYaw   += mouseX;
        _cinemachineTargetPitch -= mouseY; // 위로 움직이면 피치 감소 → 올려봄

        _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, bottomClamp, topClamp);

        if (cameraTarget != null)
        {
            cameraTarget.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0f);
        }
    }

    // ─────────────────────────────────────────────
    //  어깨 전환 (Tab → InputManager.IsTap)
    // ─────────────────────────────────────────────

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

    // ─────────────────────────────────────────────
    //  줌 (우클릭 Hold → InputManager.IsAim)
    // ─────────────────────────────────────────────

    private void HandleZoom()
    {
        // InputManager에 IsAim(우클릭) 프로퍼티가 없다면 아래 직접 입력으로 임시 대체 가능:
        // _isZoomed = Input.GetMouseButton(1);
        _isZoomed = InputManager.IsZoom;

        float targetDistance = _isZoomed ? zoomedDistance : normalDistance;
        float targetOffsetY  = _isZoomed ? zoomedOffsetY  : normalOffsetY;

        _currentDistance = Mathf.Lerp(_currentDistance, targetDistance, Time.deltaTime * zoomSpeed);
        _currentOffsetY  = Mathf.Lerp(_currentOffsetY,  targetOffsetY,  Time.deltaTime * zoomSpeed);
    }

    // ─────────────────────────────────────────────
    //  Cinemachine ThirdPersonFollow에 값 반영
    // ─────────────────────────────────────────────

    private void ApplyCameraValues()
    {
        _thirdPersonFollow.ShoulderOffset = new Vector3(
            _currentShoulderX,
            _currentOffsetY,
            _thirdPersonFollow.ShoulderOffset.z  // Z는 Inspector 설정값(-1) 유지
        );
        _thirdPersonFollow.CameraDistance = _currentDistance;
    }

    // ─────────────────────────────────────────────
    //  공개 프로퍼티
    // ─────────────────────────────────────────────

    /// <summary>현재 줌(에임) 상태 여부</summary>
    public bool IsZoomed => _isZoomed;

    /// <summary>현재 우측 어깨 여부</summary>
    public bool IsRightShoulder => _isRightShoulder;
}