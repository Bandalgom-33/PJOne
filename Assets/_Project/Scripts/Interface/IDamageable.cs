using UnityEngine;


public interface IDamageable
{
    float CurrentHP { get; }
    
    void TakeDamage(float damage);
    void TakeHeal(float healAmount);
    void Die();
}