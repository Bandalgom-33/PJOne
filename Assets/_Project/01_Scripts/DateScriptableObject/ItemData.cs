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

    [SerializeField] private string itemName;
    [SerializeField] private string itemDescription;
    [SerializeField] private Sprite itemIcon;
    [SerializeField] private ItemType itemType;
    [SerializeField] private float value;
    [SerializeField] private int maxStack;
    [SerializeField] private int price;
    
    public string ItemName => itemName;
    public string ItemDescription => itemDescription;
    public ItemType ThisItemType => itemType;
    public Sprite ItemIcon => itemIcon;
    public float Value => value;
    public int MaxStack => maxStack;
    public int Price => price;
}

