using System;
using Unity.Cinemachine;
using UnityEngine;

public class HealPack : MonoBehaviour, IHealingable
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private HealPackGenerator generator;
    public float HealAmount { get; private set; }

    private IDamageable _target;

    private void Start()
    {
        HealAmount = itemData.Value;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            _target = other.GetComponent<IDamageable>();
            Heal();
        }
    }

    public void Heal()
    {
        if (_target == null) return;
        _target.TakeHeal(HealAmount);
        generator.UseHealPack();
        Debug.Log("힐 성공");
        
    }

    public void Init(HealPackGenerator _generator)
    {
        generator = _generator;
    }
}
