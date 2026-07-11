using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project._01_Scripts.Item
{
    public class SlotUi : MonoBehaviour
    {
       [SerializeField] private Image slotIcon;      // 아이템 아이콘 UI Image
       [SerializeField] private TMP_Text slotCount;    // 아이템 수량 UI Text
       [SerializeField] private GameObject countPenal; // 수량 텍스트 패널
       
       private InventorySlot _slotData;                 // 슬롯 데이터 참조
       private int _slotIndex;                          // 슬롯 인덱스
       private InventoryUI _parentUI;                   // 부모 UI 관리자 참조
       private Button _slotButton;                      // 슬롯 클릭 버튼

       // 컴포넌트 초기화, 클릭 이벤트 연결
       private void Awake()
       {
           if (TryGetComponent<Button>(out var btn))
           {
               _slotButton = btn;
               _slotButton.onClick.AddListener(OnSlotClicked);
           }
       }

       // 슬롯 데이터 기반 UI 요소 갱신
       public void Configure(InventorySlot slotData, int index, InventoryUI parentUI)
       {
           _slotData = slotData;
           _slotIndex = index;
           _parentUI = parentUI;

           if (_slotData == null || _slotData.ItemData == null)
           {
               if (slotIcon != null)
               {
                   slotIcon.sprite = null;
                   slotIcon.enabled = false;
               }
               
               if (slotCount != null)
               {
                   slotCount.text = "0";
               }

               if (countPenal != null)
               {
                   countPenal.SetActive(true);
               }
               return;
           }

           if (slotIcon != null)
           {
               slotIcon.sprite = _slotData.ItemData.ItemIcon;
               slotIcon.enabled = true;
           }

           if (slotCount != null)
           {
               slotCount.text = $"{_slotData.Count}";
           }

           if (countPenal != null)
           {
               countPenal.SetActive(true);
           }
       }

       // 클릭 이벤트 부모 UI 전달
       private void OnSlotClicked()
       {
           if (_parentUI != null)
           {
               _parentUI.SelectSlot(_slotIndex);
           }
       }

    }
}