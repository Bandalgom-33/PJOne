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

    // 플레이어 충돌 시 인벤토리 추가, 파괴
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Inventory.Instance != null)
            {
                bool success = Inventory.Instance.AddItem(itemData, 1);
                if (success)
                {
                    Debug.Log($"[아이템 획득] {itemData.ItemName}을 인벤토리에 추가했습니다.");
                    
                    if (generator != null)
                    {
                        generator.UseHealPack();
                    }
                    
                    //Destroy(gameObject);
                }
            }
        }
    }

    // IHealingable 인터페이스용 빈 메서드
    public void Heal()
    {
    }

    // 힐팩 생성기 초기 지정
    public void Init(HealPackGenerator _generator)
    {
        generator = _generator;
    }
}
