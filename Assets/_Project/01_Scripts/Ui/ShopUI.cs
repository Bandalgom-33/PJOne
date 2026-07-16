using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    [Header("상점 아이템 목록")]
    [SerializeField] private List<ItemData> shopItems;

    [Header("UI 구성 컴포넌트")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private GameObject slotParent;
    [SerializeField] private TMP_Text shopGoldText;
    [SerializeField] private TMP_Text noticeText;
    [SerializeField] private Button closeButton;

    private Coroutine _noticeCoroutine;

    // 싱글톤 초기화 및 닫기 버튼 이벤트 바인딩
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

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseShop);
        }
    }

    // 슬롯 초기 생성 및 닫기
    private void Start()
    {
        GenerateShopSlots();
        CloseShop();
    }

    // 골드 갱신 이벤트 구독
    private void OnEnable()
    {
        Inventory.GoldChanged += UpdateGoldUI;
    }

    // 골드 갱신 이벤트 구독 해제
    private void OnDisable()
    {
        Inventory.GoldChanged -= UpdateGoldUI;
    }

    // Esc 단축키 입력 감지
    private void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    // 상점 UI 토글
    public void ToggleShop()
    {
        if (IsOpen)
        {
            CloseShop();
        }
        else
        {
            OpenShop();
        }
    }

    // 상점 UI 활성화
    public void OpenShop()
    {
        InventoryUI invUI = FindFirstObjectByType<InventoryUI>();
        if (invUI != null && InventoryUI.IsOpen)
        {
            invUI.CloseInventory();
        }

        IsOpen = true;
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (noticeText != null) noticeText.text = string.Empty;
        if (Inventory.Instance != null)
        {
            UpdateGoldUI(Inventory.Instance.Gold);
        }
    }

    // 상점 UI 비활성화
    public void CloseShop()
    {
        IsOpen = false;
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 골드 UI 갱신
    private void UpdateGoldUI(int gold)
    {
        if (shopGoldText != null)
        {
            shopGoldText.text = $"{gold} G";
        }
    }

    // 상점 슬롯 동적 생성
    private void GenerateShopSlots()
    {
        if (slotPrefab == null || slotParent == null)
        {
            Debug.LogError("[ShopUI] 슬롯 프리팹이나 부모 트랜스폼 설정이 유실되었습니다.");
            return;
        }

        foreach (Transform child in slotParent.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (ItemData item in shopItems)
        {
            if (item == null) continue;

            GameObject slotObj = Instantiate(slotPrefab, slotParent.transform);
            if (slotObj.TryGetComponent<ShopSlotUI>(out var slotUI))
            {
                slotUI.Configure(item);
            }
            else
            {
                Debug.LogError($"[ShopUI] {slotPrefab.name} 프리팹에 ShopSlotUI 컴포넌트가 없습니다.");
            }
        }
    }

    // 알림 메시지 출력
    public void ShowNotice(string message, Color color)
    {
        if (noticeText == null) return;

        if (_noticeCoroutine != null)
        {
            StopCoroutine(_noticeCoroutine);
        }

        _noticeCoroutine = StartCoroutine(CoShowNotice(message, color));
    }

    // 알림 페이드아웃 코루틴
    private IEnumerator CoShowNotice(string message, Color color)
    {
        noticeText.color = color;
        noticeText.text = message;

        yield return new WaitForSeconds(2f);

        float duration = 0.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            Color temp = noticeText.color;
            temp.a = Mathf.Lerp(1f, 0f, elapsed / duration);
            noticeText.color = temp;
            yield return null;
        }

        noticeText.text = string.Empty;
    }
}
