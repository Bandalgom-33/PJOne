using UnityEngine;


public interface IDamageable
{
    float CurrentHP { get; }
    float MaxHP { get; }
    
    void TakeDamage(float damage);
    void TakeHeal(float healAmount);
    void Die();
}