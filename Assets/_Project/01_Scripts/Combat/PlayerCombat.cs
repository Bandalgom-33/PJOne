using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour, IAttackable, IDamageable
{
    [SerializeField] private UnitData unitData;
    [SerializeField] private Transform attackPos;
    [SerializeField] private Vector3 attackRange;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float attackInterval = 0.1f;
    
    public float CurrentDamage { get; private set; }
    public float CurrentHP { get; private set; }
    public float MaxHP { get; private set; }

    private float _attackTimer;
    private List<EnemyCombat> _targetEnemies = new List<EnemyCombat>();
    
    private void Start()
    {
        MaxHP = unitData.BaseHealth;
        CurrentHP = MaxHP;
        CurrentDamage = unitData.BaseDamage;
        _attackTimer = 0f;
    }

    private void Update()
    {
        _attackTimer += Time.deltaTime;
        CheckingTarget();
        if (InputManager.IsAttack && _attackTimer >= attackInterval)
        {
            Attack();
            _attackTimer = 0;
            InputManager.EndAttack();
        }
    }

    private void CheckingTarget()
    {
        Collider[] traget = Physics.OverlapBox(attackPos.position,attackRange * 0.5f,attackPos.rotation,targetLayer);
        _targetEnemies.Clear();
        foreach (Collider col in traget)
        {
            EnemyCombat tragetEnemy = col.GetComponent<EnemyCombat>();
            if (tragetEnemy != null)
            {
                _targetEnemies.Add(tragetEnemy);
            }
        }
    }

    
    public void Attack()
    {
        foreach (EnemyCombat enemy in _targetEnemies)
        {
            enemy.TakeDamage(CurrentDamage);
        }
    }

    public void TakeDamage(float damage)
    {
        CurrentHP -= damage;
        Debug.Log($"{unitData.UnitName}이 {damage} 만큼 데미지 받음");
    }

    public void TakeHeal(float healAmount)
    {
        if (CurrentHP >= unitData.BaseHealth)
        {
            Debug.Log("최대체력입니다.");
            return;
        }
        CurrentHP += healAmount;
        Debug.Log($"{unitData.UnitName}이 {healAmount} 만큼 회복, 현재 체력 : {CurrentHP}");
    }

    public void Die()
    {
        if (CurrentHP <= 0)
        {
            Debug.Log($"{unitData.UnitName} 이 죽음");
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPos.position, attackRange);
    }
}
