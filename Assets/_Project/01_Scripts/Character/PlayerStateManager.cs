using System;

using UnityEngine;


public class PlayerStateManager : BaseStateManager

{

    [SerializeField] private UnitData unitData;
    public UnitData UnitData => unitData;
    public static event Action OnPlayerDead;


    public override void Start()
    {
        base.Start();
        MaxHP = unitData.BaseHealth;
        CurrentHP = MaxHP;
    }

    public override void Die()
    {
        Debug.Log($"플레이어 사망");
        OnPlayerDead?.Invoke();
    }
}
