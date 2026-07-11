using UnityEngine;
using UnityEngine.UI;


[CreateAssetMenu(fileName = "New Item Data", menuName = "LooterShooter/Item Data")]
public class ItemData : ScriptableObject

{

    public enum ItemType
    {
        None,
        HealItem,
        Potion,
        AttackItem
    }

    // 아이템 명칭
    [SerializeField] private string itemName;
    
    // 아이템 상세 설명
    [SerializeField] private string itemDescription;
    
    // 아이템 아이콘 스프라이트
    [SerializeField] private Sprite itemIcon;
    
    // 아이템 사용 타입
    [SerializeField] private ItemType itemType;
    
    // 아이템 효과 수치
    [SerializeField] private float value;
    
    // 최대 중첩 가능 개수
    [SerializeField] private int maxStack;
    
    public string ItemName => itemName;
    public string ItemDescription => itemDescription;
    public ItemType ThisItemType => itemType;
    public Sprite ItemIcon => itemIcon;
    public float Value => value;
    public int MaxStack => maxStack;
}
