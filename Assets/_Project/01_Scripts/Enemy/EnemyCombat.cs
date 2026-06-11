using System;
using UnityEngine;

public class EnemyCombat : MonoBehaviour, IDamageable, IAttackable
{
    [SerializeField] private UnitData unitData;
    
    public float CurrentHP {get; private set;}
    public float MaxHP { get; private set; }
    public float CurrentDamage { get; private set; }
    public string Name{get; private set;}

    private void Start()
    {
        MaxHP = unitData.BaseHealth;
        CurrentHP = MaxHP;
        CurrentDamage = unitData.BaseDamage;
        Name = unitData.UnitName;
    }

    private void Update()
    {
        Die();
    }


    public void Attack()
    {
        //이후 구현
    }

    public void TakeHeal(float healAmount)
    {
        
    }

    public void TakeDamage(float damage)
    {
        CurrentHP -= damage;
        Debug.Log($"{unitData.UnitName}이 {damage} 만큼 데미지 받음");
    }

    public void Die()
    {
        if (CurrentHP <= 0)
        {
            Debug.Log($"{unitData.UnitName} 이 죽음");
            Destroy(gameObject);
        }
    }
}

