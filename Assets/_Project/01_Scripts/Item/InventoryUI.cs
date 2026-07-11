using System;
using System.Collections.Generic;
using _Project._01_Scripts.Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    // 인벤토리 활성화 플래그
    public static bool IsOpen { get; private set; }

    [Header("아이템 슬롯")]
    [SerializeField] private GameObject slotPrefab;     // 슬롯 UI 프리팹
    [SerializeField] private GameObject slotParent;     // 슬롯 정렬 부모 그리드
    
    [Header("UI 컴포넌트 참조")]
    [SerializeField] private Button useItem;            // 사용 버튼
    [SerializeField] private Button sellItem;           // 판매 버튼
    [SerializeField] private Button exitUI;             // 닫기 버튼
    [SerializeField] private GameObject selectSlotUI;   // 전체 화면 패널
    [SerializeField] private TMP_Text itemDescriptionText; // 상세 설명 텍스트
    
    private List<InventorySlot> _inventorySlots;        // 인벤토리 데이터 참조
    private List<SlotUi> _slotUIs = new List<SlotUi>(); // 슬롯 UI 목록
    private int _slotCount = 12;                        // 슬롯 최대 개수
    private int _selectedSlotIndex = -1;                // 선택한 슬롯 인덱스

    // 초기 버튼 세팅, 슬롯 생성
    private void Awake()
    {
        if (exitUI != null) exitUI.onClick.AddListener(() => CloseInventory());
        if (useItem != null) useItem.onClick.AddListener(() => UseSelectedItem());
        if (sellItem != null) sellItem.onClick.AddListener(() => SellSelectedItem());

        if (_slotUIs == null) _slotUIs = new List<SlotUi>();
        _slotUIs.Clear();

        for (int i = 0; i < _slotCount; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotParent.transform);
            if (slotObj.TryGetComponent<SlotUi>(out var slotUi))
            {
                _slotUIs.Add(slotUi);
            }
            else
            {
                Debug.LogError($"[InventoryUI] 생성된 프리팹 {slotPrefab.name}에 SlotUi 컴포넌트가 없습니다.");
            }
        }
    }

    // 인벤토리 UI 상태 초기화
    private void Start()
    {
        CloseInventory();
    }

    // 단축키 토글, Esc 닫기 이벤트 감지
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (IsOpen) CloseInventory();
            else OpenInventory();
        }

        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInventory();
        }
    }

    // 인벤토리 데이터 갱신 이벤트 바인딩
    private void OnEnable()
    {
        Inventory.SlotChanged += UpdateSlots;
        
        if (Inventory.Instance != null)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
        }
    }

    // 인벤토리 데이터 갱신 이벤트 바인딩 해제
    private void OnDisable()
    {
        Inventory.SlotChanged -= UpdateSlots;
    }

    // 인벤토리 UI 활성화, 마우스 잠금 해제
    public void OpenInventory()
    {
        IsOpen = true;
        if (selectSlotUI != null) selectSlotUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _selectedSlotIndex = -1;
        UpdateDescription();
        if (Inventory.Instance != null)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
        }
    }

    // 인벤토리 UI 비활성화, 마우스 커서 잠금
    public void CloseInventory()
    {
        IsOpen = false;
        if (selectSlotUI != null) selectSlotUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 슬롯 UI 새로고침
    private void UpdateSlots(List<InventorySlot> data)
    {
        _inventorySlots = data;
        if (_slotUIs == null || _slotUIs.Count == 0) return;

        for (int i = 0; i < _slotCount; i++)
        {
            if (i < _inventorySlots.Count)
            {
                _slotUIs[i].Configure(_inventorySlots[i], i, this);
            }
        }

        UpdateDescription();
    }

    // 지정 인덱스 슬롯 선택 처리
    public void SelectSlot(int index)
    {
        _selectedSlotIndex = index;
        UpdateDescription();
    }

    // 설명 텍스트, 버튼 활성화 상태 갱신
    private void UpdateDescription()
    {
        if (itemDescriptionText == null) return;

        if (_selectedSlotIndex < 0 || _selectedSlotIndex >= _slotCount || _inventorySlots == null || _inventorySlots[_selectedSlotIndex].ItemData == null)
        {
            itemDescriptionText.text = "아이템을 선택해 주세요.";
            if (useItem != null) useItem.interactable = false;
            if (sellItem != null) sellItem.interactable = false;
            return;
        }

        InventorySlot selectedSlot = _inventorySlots[_selectedSlotIndex];
        ItemData item = selectedSlot.ItemData;

        itemDescriptionText.text = $"<b>[ {item.ItemName} ]</b>\n\n{item.ItemDescription}\n\n보유량: {selectedSlot.Count} / {item.MaxStack}";
        
        if (useItem != null) useItem.interactable = true;
        if (sellItem != null) sellItem.interactable = true;
    }

    // 선택 아이템 사용
    private void UseSelectedItem()
    {
        if (_selectedSlotIndex < 0 || Inventory.Instance == null) return;

        bool usedSuccess = Inventory.Instance.UseItem(_selectedSlotIndex);
        if (usedSuccess)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
        }
    }

    // 선택 아이템 판매 시도
    private void SellSelectedItem()
    {
        if (_selectedSlotIndex < 0 || _inventorySlots == null) return;

        InventorySlot selectedSlot = _inventorySlots[_selectedSlotIndex];
        if (selectedSlot.ItemData != null)
        {
            Debug.Log($"[판매 시도 디버그] 아이템 판매 시도: {selectedSlot.ItemData.ItemName} (수량: {selectedSlot.Count})");
        }
    }
}
