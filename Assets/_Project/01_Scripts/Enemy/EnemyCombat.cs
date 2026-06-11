using System;
using UnityEngine;

public class EnemyCombat : MonoBehaviour, IAttackable
{
    
    public float CurrentDamage { get; private set; }
    public string Name{get; private set;}
    
    private UnitData unitData;


    private void Awake()
    {
        unitData = this.GetComponent<EnemyStateManager>().UnitData;
    }

    private void Start()
    {
        CurrentDamage = unitData.BaseDamage;
        Name = unitData.UnitName;
    }
    
    
    public void Attack()
    {
        //이후 구현
    }
    
}

