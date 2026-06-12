using System;
using System.Collections.Generic;

using UnityEngine;


public class PlayerCombat : MonoBehaviour, IAttackable

{

    [SerializeField] private Transform attackPos;
    [SerializeField] private Vector3 attackRange;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float attackInterval = 0.3f;
    public float CurrentDamage { get; private set; }
    private float _attackTimer;
    private List<EnemyStateManager> _targetEnemies = new List<EnemyStateManager>();
    private UnitData unitData;
    private AnimationController animationController;


    private void Awake()
    {
        unitData = this.GetComponent<PlayerStateManager>().UnitData;
        animationController = this.GetComponent<AnimationController>();
    }


    private void Start()
    {
        CurrentDamage = unitData.BaseDamage;
        _attackTimer = 0f;
    }


    private void Update()
    {
        _attackTimer += Time.deltaTime;
        CheckingTarget();

        if (InputManager.IsAttack && _attackTimer >= attackInterval)
        {
            Attack();
            _attackTimer = 0;
            InputManager.EndAttack();
        }
    }

    private void CheckingTarget()
    {
        Collider[] traget = Physics.OverlapBox(attackPos.position,attackRange * 0.5f,attackPos.rotation,targetLayer);
        _targetEnemies.Clear();

        foreach (Collider col in traget)
        {
            EnemyStateManager tragetEnemy = col.GetComponent<EnemyStateManager>();

            if (tragetEnemy != null)
            {
                _targetEnemies.Add(tragetEnemy);
            }
        }
    }

    public void Attack()
    {
        animationController.TriggerAttack();

        foreach (EnemyStateManager enemy in _targetEnemies)
        {
            enemy.TakeDamage(CurrentDamage);
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPos.position, attackRange);
    }
}
