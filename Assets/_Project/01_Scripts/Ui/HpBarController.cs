using System;
using UnityEngine;
using UnityEngine.UI;

public class HpBarController : MonoBehaviour
{
    [Header("참조 설정")]
    [SerializeField] private Slider hpSlider;
    
    [Header("Settings")]
    [SerializeField] private float smoothSpeed = 10f;
    
    private IDamageable _target;
    private float _targetProgress = 1f;

    private void Awake()
    {
        if (transform.parent != null && transform.parent.TryGetComponent<IDamageable>(out var unit))
        {
            _target = unit;
        }
    }

    public void Initialize(IDamageable unit)
    {
        //예외 처리
        _target = unit ?? throw new ArgumentNullException(nameof(unit));
        UpdateSliderInstant(1f);
        
    }

    private void Update()
    {
        if (_target != null)
        {
            _targetProgress = _target.CurrentHP / (float)_target.MaxHP;
        }
        
        if (Mathf.Abs(hpSlider.value - _targetProgress) > 0.001f)
        {
            hpSlider.value = Mathf.Lerp(hpSlider.value, _targetProgress, Time.deltaTime * smoothSpeed);
        }
        else
        {
            hpSlider.value = _targetProgress;
        }
    }

    public void UpdateSliderInstant(float normalizedHp)
    {
        _targetProgress = Mathf.Clamp01(normalizedHp);
        hpSlider.value = _targetProgress;
    }
    
}
