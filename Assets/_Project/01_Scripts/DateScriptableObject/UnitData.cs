using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitData", menuName = "LooterShooter/UnitData")]
public class UnitData : ScriptableObject
{
    [SerializeField] private string unitName;
    [SerializeField] private float baseDamage;
    [SerializeField] private float baseSpeed;
    [SerializeField] private float baseHealth;
    [SerializeField] private float baseArmor;
    [SerializeField] private float baseRange;
    [SerializeField] private float baseShied;
    
    public string UnitName => unitName;
    public float BaseDamage => baseDamage;
    public float BaseSpeed => baseSpeed;
    public float BaseHealth => baseHealth;
    public float BaseArmor => baseArmor;
    public float BaseRange => baseRange;
    public float BaseShied => baseShied;
}
