using System;
using UnityEngine;

public abstract class BaseStateManager : MonoBehaviour, IDamageable
{
    public float CurrentHP { get; protected set; }
    public float MaxHP { get; protected set; }
    [SerializeField] protected GlobalEnums.UnitBaseState CurrentState = GlobalEnums.UnitBaseState.None;
    
    public virtual GlobalEnums.UnitBaseState State => CurrentState;

    public virtual void Start()
    {
        SetState(GlobalEnums.UnitBaseState.Alive);
    }

    public virtual void SetState(GlobalEnums.UnitBaseState state)
    {
        if( CurrentState == state || CurrentState == GlobalEnums.UnitBaseState.Dead) return;
        CurrentState = state;
    }
    
    public virtual void TakeDamage(float damage)
    {
        if (CurrentHP <= 0 || damage <= 0 ) return;
        CurrentHP= MathF.Max(0, CurrentHP - damage);
        if (CurrentHP > 0 && CurrentHP <= MaxHP / 2)
        {
            SetState(GlobalEnums.UnitBaseState.Deadly);
        }
        else if (CurrentHP <= 0)
        {
            SetState(GlobalEnums.UnitBaseState.Dead);
            Die();
        }
    }

    public virtual void TakeHeal(float healAmount)
    {
        if ( CurrentHP >=  MaxHP || healAmount <= 0 || CurrentState == GlobalEnums.UnitBaseState.Dead) return;
        CurrentHP = MathF.Min(MaxHP, CurrentHP + healAmount);
        if (CurrentState == GlobalEnums.UnitBaseState.Deadly && CurrentHP > MaxHP / 2)
        {
            SetState(GlobalEnums.UnitBaseState.Alive);
        }
    }

    public abstract void Die();
}
