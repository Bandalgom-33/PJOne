using UnityEngine;

public interface IHealingable 
{
    float HealAmount { get; }
    
    void Heal();
}
