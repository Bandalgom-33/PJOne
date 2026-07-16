using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlotUI : MonoBehaviour
{
    [Header("슬롯 UI 요소")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemPrice;
    [SerializeField] private Button buyButton;

    private ItemData _itemData;

    // 버튼 클릭 이벤트 바인딩
    private void Awake()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(OnBuyButtonClicked);
        }
    }

    // 슬롯 UI 데이터 매핑
    public void Configure(ItemData item)
    {
        _itemData = item;
        if (_itemData == null) return;

        if (itemIcon != null)
        {
            if (_itemData.ItemIcon != null)
            {
                itemIcon.sprite = _itemData.ItemIcon;
                itemIcon.color = Color.white; 
                itemIcon.enabled = true;
                itemIcon.gameObject.SetActive(true);
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
            }
        }

        if (itemName != null)
        {
            itemName.text = _itemData.ItemName;
        }

        if (itemPrice != null)
        {
            itemPrice.text = $"{_itemData.Price} G";
        }
    }

    // 아이템 구매 시도
    private void OnBuyButtonClicked()
    {
        if (_itemData == null || Inventory.Instance == null || ShopUI.Instance == null) return;

        bool success = Inventory.Instance.BuyItem(_itemData, out string failReason);

        if (success)
        {
            ShopUI.Instance.ShowNotice($"[{_itemData.ItemName}] 구매 완료!", Color.green);
            Debug.Log($"[상점 구매] {_itemData.ItemName} 아이템 1개를 정상 구매했습니다.");
        }
        else
        {
            ShopUI.Instance.ShowNotice(failReason, Color.red);
            Debug.LogWarning($"[상점 구매 실패] 사유: {failReason}");
        }
    }
}
