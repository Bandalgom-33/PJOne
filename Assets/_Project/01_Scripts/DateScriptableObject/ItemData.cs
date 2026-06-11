using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "LooterShooter/Item Data")]
public class ItemData : ScriptableObject
{
    public enum ItemType
    {
        None,
        HealItem,
        AttackItem
    }
    [SerializeField] private string itemName;
    [SerializeField] private ItemType itemType;
    [SerializeField] private float value;
    
    public string ItemName => itemName;
    public ItemType ThisItemType => itemType;
    public float Value => value;

}
