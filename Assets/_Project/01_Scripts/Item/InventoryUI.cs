using System;
using System.Collections.Generic;
using _Project._01_Scripts.Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [Header("아이템 슬롯")]
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private GameObject slotParent;
    
    [Header("UI 컴포넌트 참조")]
    [SerializeField] private Button useItem;
    [SerializeField] private Button sellItem;
    [SerializeField] private Button exitUI;
    [SerializeField] private GameObject selectSlotUI;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private TMP_Text playerGoldText;
    
    private List<InventorySlot> _inventorySlots;
    private List<SlotUi> _slotUIs = new List<SlotUi>();
    private int _slotCount = 12;
    private int _selectedSlotIndex = -1;

    // 슬롯 UI 동적 배치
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

    // 초기 상태 비활성화
    private void Start()
    {
        CloseInventory();
    }

    // 단축키 입력 감지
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

    // 이벤트 구독
    private void OnEnable()
    {
        Inventory.SlotChanged += UpdateSlots;
        Inventory.GoldChanged += UpdateGoldUI; 

        if (Inventory.Instance != null)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
            UpdateGoldUI(Inventory.Instance.Gold);
        }
    }

    // 이벤트 구독 해제
    private void OnDisable()
    {
        Inventory.SlotChanged -= UpdateSlots;
        Inventory.GoldChanged -= UpdateGoldUI;
    }

    // 인벤토리 UI 활성화
    public void OpenInventory()
    {
        if (ShopUI.Instance != null && ShopUI.IsOpen)
        {
            ShopUI.Instance.CloseShop();
        }

        IsOpen = true;
        if (selectSlotUI != null) selectSlotUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _selectedSlotIndex = -1;
        UpdateDescription();
        if (Inventory.Instance != null)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
            UpdateGoldUI(Inventory.Instance.Gold);
        }
    }

    // 소지 골드 UI 업데이트
    private void UpdateGoldUI(int gold)
    {
        if (playerGoldText != null)
        {
            playerGoldText.text = $"{gold} G";
        }
    }

    // 인벤토리 UI 비활성화
    public void CloseInventory()
    {
        IsOpen = false;
        if (selectSlotUI != null) selectSlotUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 슬롯 UI 데이터 매핑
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

    // 슬롯 선택 처리
    public void SelectSlot(int index)
    {
        _selectedSlotIndex = index;
        UpdateDescription();
    }

    // 아이템 상세 설명 및 버튼 제어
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

        itemDescriptionText.text = $"<b>[ {item.ItemName} ]</b>\n\n{item.ItemDescription}\n\n보유량: {selectedSlot.Count} / {item.MaxStack}\n가치: {item.Price} G";
        
        if (useItem != null) useItem.interactable = true;
        if (sellItem != null) sellItem.interactable = true;
    }

    /// <summary>
    /// 선택한 아이템을 소모하는 버튼 이벤트 처리기
    /// </summary>
    private void UseSelectedItem()
    {
        if (_selectedSlotIndex < 0 || Inventory.Instance == null) return;

        bool usedSuccess = Inventory.Instance.UseItem(_selectedSlotIndex);
        if (usedSuccess)
        {
            UpdateSlots(Inventory.Instance.GetSlots());
        }
    }

    /// <summary>
    /// 선택된 아이템을 판매하고 UI를 갱신하는 버튼 이벤트 처리기
    /// </summary>
    private void SellSelectedItem()
    {
        if (_selectedSlotIndex < 0 || Inventory.Instance == null) return;

        bool sellSuccess = Inventory.Instance.SellItem(_selectedSlotIndex);
        if (sellSuccess)
        {
            // 판매 성공 시 슬롯 정보 갱신
            UpdateSlots(Inventory.Instance.GetSlots());
        }
    }
}
