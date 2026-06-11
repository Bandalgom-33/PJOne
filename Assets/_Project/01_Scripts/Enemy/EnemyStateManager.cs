using UnityEngine;

public class EnemyStateManager : BaseStateManager
{
    [SerializeField] private UnitData unitDate;
    
    public UnitData UnitData => unitDate;

    public override void Start()
    {
        base.Start();
        MaxHP = unitDate.BaseHealth;
        CurrentHP = MaxHP;
    }
    
    public override void Die()
    {
        Destroy(gameObject);
    }
}
