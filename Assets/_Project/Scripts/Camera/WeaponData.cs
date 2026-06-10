using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "LooterShooter/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    
    [Header("Camera Settings")]
    [Tooltip("기본 상태에서의 카메라 FOV")]
    public float defaultFOV = 60f;
    [Tooltip("이 무기로 조준(줌)했을 때의 FOV (값이 낮을수록 확대됨)")]
    public float zoomFOV = 35f;
    
    [Tooltip("줌을 할 때 카메라가 당겨지는 속도")]
    public float zoomSpeed = 10f;
}