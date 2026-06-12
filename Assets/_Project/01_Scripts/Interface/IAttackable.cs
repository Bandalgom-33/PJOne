using UnityEngine;


public interface IAttackable

{

    float CurrentDamage { get; }
    void Attack();
}
