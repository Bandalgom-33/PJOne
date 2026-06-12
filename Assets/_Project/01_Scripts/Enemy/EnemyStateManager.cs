using System.Collections;
using System.Collections.Generic;

using UnityEngine;


public class EnemyStateManager : BaseStateManager

{

    [SerializeField] private UnitData unitDate;

    [Header("피격 이펙트 설정")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    private Renderer[] _renderers;
    private Dictionary<Renderer, Color> _originalColors = new Dictionary<Renderer, Color>();
    private Coroutine _flashCoroutine;
    public UnitData UnitData => unitDate;


    public override void Start()
    {
        base.Start();
        MaxHP = unitDate.BaseHealth;
        CurrentHP = MaxHP;
        _renderers = GetComponentsInChildren<Renderer>();

        foreach (var r in _renderers)
        {
            if (r == null) continue;

            if (r.material.HasProperty("_BaseColor"))
            {
                _originalColors[r] = r.material.GetColor("_BaseColor");
            }
            else if (r.material.HasProperty("_Color"))
            {
                _originalColors[r] = r.material.GetColor("_Color");
            }
        }
    }

    public override void TakeDamage(float damage)
    {
        float previousHP = CurrentHP;
        base.TakeDamage(damage);

        if (CurrentHP < previousHP && CurrentHP > 0)
        {
            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
            }
            _flashCoroutine = StartCoroutine(HitFlashRoutine());
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        foreach (var r in _renderers)
        {
            if (r == null) continue;

            if (r.material.HasProperty("_BaseColor"))
            {
                r.material.SetColor("_BaseColor", flashColor);
            }
        }
        yield return new WaitForSeconds(flashDuration);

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
