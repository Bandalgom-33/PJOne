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
        //게임 종료 이벤트 시작
        OnPlayerDead?.Invoke();
    }
}
