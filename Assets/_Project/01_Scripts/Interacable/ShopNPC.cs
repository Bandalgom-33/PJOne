using UnityEngine;

public class ShopNPC : MonoBehaviour
{
    private bool _isPlayerNear = false;

    // 상호작용 키 감지
    private void Update()
    {
        if (_isPlayerNear && Input.GetKeyDown(KeyCode.F))
        {
            if (ShopUI.Instance != null)
            {
                ShopUI.Instance.ToggleShop();
            }
        }
    }

    // 플레이어 진입 감지
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerNear = true;
            Debug.Log("[상점 NPC] NPC 상호작용 범위 내로 진입했습니다. 'F' 키를 눌러 상점을 열거나 닫을 수 있습니다.");
        }
    }

    // 플레이어 퇴장 감지
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerNear = false;
            Debug.Log("[상점 NPC] 상호작용 범위를 벗어났습니다. 상점 UI가 종료됩니다.");
            
            if (ShopUI.Instance != null && ShopUI.IsOpen)
            {
                ShopUI.Instance.CloseShop();
            }
        }
    }
}
