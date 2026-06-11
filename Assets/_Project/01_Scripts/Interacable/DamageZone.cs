using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour, IAttackable
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Vector3 range;
    [SerializeField] private Vector3 offset = new Vector3(0,1,0);
    [SerializeField] private float damageInterval;
    [SerializeField] private LayerMask targetLayer;

    private Vector3 _currentPos;
    private float _timer;
    private int _attackLevel;
    private List<BaseStateManager> _targets;
    public float CurrentDamage { get; private set; }
    

    private void Awake()
    {
        _attackLevel = 1;
        CurrentDamage = itemData.Value * _attackLevel;
        _timer = 0;
        _targets = new List<BaseStateManager>();
        _currentPos = transform.position + offset;
    }


    private void Update()
    {
        _timer += Time.deltaTime;
        CheckInUnit();
        if (_targets != null && _timer >= damageInterval)
        {
            Attack();
        }
        if (_targets.Count <= 0)
        {
            _attackLevel = 1;
            CurrentDamage = itemData.Value * _attackLevel;
        }
    }

    private void CheckInUnit()
    {
        if (_targets != null)
        {
            _targets.Clear();
        }
        Collider[] targets = Physics.OverlapBox(_currentPos, range,Quaternion.identity, targetLayer);

        foreach (Collider target in targets)
        {
            if (target.GetComponent<BaseStateManager>() != null)
            {
                _targets.Add(target.GetComponent<BaseStateManager>());
            }
        }
    }
    
    public void Attack()
    {
        if (_targets == null || _targets.Count == 0)return;
        foreach (IDamageable target in _targets)
        {
            target.TakeDamage(CurrentDamage);
        }

        _attackLevel++;
        CurrentDamage = itemData.Value * _attackLevel;
        _timer = 0;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position + offset, range);
    }
}
