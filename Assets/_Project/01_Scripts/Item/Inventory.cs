using System;
using System.Collections.Generic;
using _Project._01_Scripts.Item;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }
    private const int MaxSlotCount = 12;
    private List<InventorySlot> _inventorySlots = new List<InventorySlot>();
    public static event Action<List<InventorySlot>> SlotChanged;

    private int _gold = 0;
    public int Gold => _gold;
    public static event Action<int> GoldChanged;

    // 골드 증가
    public bool AddGold(int amount)
    {
        if (amount < 0) return false;
        _gold += amount;
        GoldChanged?.Invoke(_gold);
        return true;
    }

    // 골드 감소
    public bool RemoveGold(int amount)
    {
        if (amount < 0 || _gold < amount) return false;
        _gold -= amount;
        GoldChanged?.Invoke(_gold);
        return true;
    }

    // 아이템 판매
    public bool SellItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlotCount) return false;

        InventorySlot slot = _inventorySlots[slotIndex];
        if (slot == null || slot.ItemData == null) return false;

        int sellPrice = slot.ItemData.Price;
        AddGold(sellPrice);
        slot.UseItem();

        SlotChanged?.Invoke(_inventorySlots);
        return true;
    }

    // 아이템 구매
    public bool BuyItem(ItemData data, out string failReason)
    {
        failReason = string.Empty;
        if (data == null) return false;

        if (_gold < data.Price)
        {
            failReason = "골드가 부족합니다.";
            return false;
        }

        bool addSuccess = AddItem(data, 1);
        if (!addSuccess)
        {
            failReason = "인벤토리가 가득 찼습니다.";
            return false;
        }

        RemoveGold(data.Price);
        return true;
    }

    // 싱글톤 초기화 및 슬롯 생성
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < MaxSlotCount; i++)
        {
            _inventorySlots.Add(new InventorySlot());
        }
    }

    // 초기 상태 이벤트 호출
    private void Start()
    {
        SlotChanged?.Invoke(_inventorySlots);
    }

    // 인벤토리 슬롯 반환
    public List<InventorySlot> GetSlots()
    {
        return _inventorySlots;
    }

    // 아이템 획득
    public bool AddItem(ItemData data, int amount = 1)
    {
        if (data == null) return false;

        for (int i = 0; i < MaxSlotCount; i++)
        {
            InventorySlot slot = _inventorySlots[i];
            if (slot.ItemData != null && slot.ItemData.ItemName == data.ItemName)
            {
                if (slot.Count < slot.ItemData.MaxStack)
                {
                    slot.Count += amount;
                    if (slot.Count > slot.ItemData.MaxStack)
                    {
                        slot.Count = slot.ItemData.MaxStack;
                    }
                    SlotChanged?.Invoke(_inventorySlots);
                    return true;
                }
            }
        }

        for (int i = 0; i < MaxSlotCount; i++)
        {
            InventorySlot slot = _inventorySlots[i];
            if (slot.ItemData == null)
            {
                _inventorySlots[i] = new InventorySlot(data, data.ItemName);
                _inventorySlots[i].Count = amount;
                SlotChanged?.Invoke(_inventorySlots);
                return true;
            }
        }

        Debug.LogWarning("인벤토리가 가득 차서 아이템을 획득할 수 없습니다.");
        return false;
    }

    // 아이템 사용
    public bool UseItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlotCount) return false;

        InventorySlot slot = _inventorySlots[slotIndex];
        if (slot.ItemData == null) return false;

        switch (slot.ItemData.ThisItemType)
        {
            case ItemData.ItemType.HealItem:
                PlayerStateManager playerState = FindFirstObjectByType<PlayerStateManager>();
                if (playerState != null)
                {
                    if (playerState.CurrentHP >= playerState.MaxHP)
                    {
                        Debug.Log("플레이어의 체력이 이미 최대입니다.");
                        return false;
                    }

                    playerState.TakeHeal(slot.ItemData.Value);
                    Debug.Log($"아이템 [{slot.ItemData.ItemName}]을(를) 사용하여 HP를 {slot.ItemData.Value} 회복했습니다. 현재 HP: {playerState.CurrentHP}/{playerState.MaxHP}");
                }
                else
                {
                    Debug.LogError("플레이어 상태 관리자를 씬에서 찾을 수 없습니다.");
                    return false;
                }
                break;

            case ItemData.ItemType.Potion:
                PlayerStateManager pState = FindFirstObjectByType<PlayerStateManager>();
                if (pState != null)
                {
                    pState.TakeHeal(slot.ItemData.Value);
                    Debug.Log($"아이템 [{slot.ItemData.ItemName}]을(를) 사용하여 HP를 {slot.ItemData.Value} 회복했습니다.");
                }
                break;

            default:
                Debug.LogWarning($"아이템 타입 {slot.ItemData.ThisItemType}에 대한 사용 로직이 구현되지 않았습니다.");
                break;
        }

        slot.UseItem();
        SlotChanged?.Invoke(_inventorySlots);
        return true;
    }
}
