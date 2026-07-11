using UnityEngine;
using UnityEngine.UI;

namespace _Project._01_Scripts.Item
{
    public class InventorySlot
    {
        // 슬롯 이름
        private string _slotName;
        // 슬롯 아이콘 스프라이트
        private Sprite _slotIcon;
        // 할당된 아이템 데이터
        private ItemData _itemData;
        // 현재 아이템 수량
        private int _count = 0;
        
        public int Count { get => _count; set => _count = value; }
        public string SlotName => _slotName;
        public Sprite SlotIcon => _slotIcon;
        public ItemData ItemData => _itemData;

        // 빈 슬롯 생성
        public InventorySlot()
        {
            _itemData = null;
            _slotName = string.Empty;
            _slotIcon = null;
            _count = 0;
        }

        // 아이템 정보, 이름으로 슬롯 생성
        public InventorySlot(ItemData itemData, string slotName)
        {
            _itemData =  itemData;
            _slotName = slotName;
            _slotIcon = itemData.ItemIcon;
        }

        // 슬롯 아이템 수량 1개 추가
        public void AddItem()
        {
            if(_itemData == null) return;
            if(_count < _itemData.MaxStack) _count++;
        }

        // 슬롯 아이템 1개 소모, 남은 개수 반환
        public int UseItem()
        {
            if(_itemData == null) return 0;
            _count--;
            if(_count <= 0)
            {
                ClearSlot();
                return 0;
            }
            return _count;
        }

        // 추가 아이템 적재 가능 여부 확인
        public bool CanAddItem()
        {
            if (_itemData == null) return true;
            return _count < _itemData.MaxStack;
        }

        // 슬롯 데이터 비우기 및 초기화
        public void ClearSlot()
        {
            _itemData = null;
            _slotName = string.Empty;
            _slotIcon = null;
            _count = 0;
        }

    }
}