using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStateManager : BaseStateManager
{
    [SerializeField] private UnitData unitDate;
    
    [Header("피격 이펙트 설정")]
    [SerializeField] private Color flashColor = Color.red;      // 피격 시 변할 색상
    [SerializeField] private float flashDuration = 0.15f;      // 색상이 유지될 시간 (초)

    private Renderer[] _renderers;
    private Dictionary<Renderer, Color> _originalColors = new Dictionary<Renderer, Color>();
    private Coroutine _flashCoroutine;

    public UnitData UnitData => unitDate;

    public override void Start()
    {
        base.Start();
        MaxHP = unitDate.BaseHealth;
        CurrentHP = MaxHP;

        // 1. 에너미 자신 및 자식 오브젝트들의 모든 Renderer를 찾아 원래 색상 백업
        _renderers = GetComponentsInChildren<Renderer>();
        foreach (var r in _renderers)
        {
            if (r == null) continue;

            // URP Lit 셰이더는 기본 색상 프로퍼티명이 "_BaseColor"입니다.
            if (r.material.HasProperty("_BaseColor"))
            {
                _originalColors[r] = r.material.GetColor("_BaseColor");
            }
            // 레거시 셰이더 대응을 위한 예외 처리
            else if (r.material.HasProperty("_Color"))
            {
                _originalColors[r] = r.material.GetColor("_Color");
            }
        }
    }

    // 2. BaseStateManager의 TakeDamage를 재정의(Override)
    public override void TakeDamage(float damage)
    {
        float previousHP = CurrentHP; // 데미지 적용 전 체력 백업

        base.TakeDamage(damage); // 부모 클래스의 데미지 차감 로직 수행

        // 실제로 체력이 깎였고, 아직 살아있는 상태일 때만 피격 플래시 실행
        if (CurrentHP < previousHP && CurrentHP > 0)
        {
            // 연속 피격 시 이전 연출 초기화 및 재시작
            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
            }
            _flashCoroutine = StartCoroutine(HitFlashRoutine());
        }
    }

    // 3. 색상을 변경했다가 일정 시간 대기 후 되돌리는 코루틴
    private IEnumerator HitFlashRoutine()
    {
        // 모든 렌더러의 색상을 피격 색상으로 변경
        foreach (var r in _renderers)
        {
            if (r == null) continue;
            
            if (r.material.HasProperty("_BaseColor"))
            {
                r.material.SetColor("_BaseColor", flashColor);
            }
        }

        // 잠깐 대기
        yield return new WaitForSeconds(flashDuration);

        // 백업해 두었던 원래 색상으로 복구
        foreach (var r in _renderers)
        {
            if (r == null) continue;

            if (_originalColors.TryGetValue(r, out Color originalColor))
            {
                if (r.material.HasProperty("_BaseColor"))
                {
                    r.material.SetColor("_BaseColor", originalColor);
                }
            }
        }

        _flashCoroutine = null;
    }

    public override void Die()
    {
        Destroy(gameObject);
    }
}
