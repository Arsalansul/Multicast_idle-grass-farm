using UnityEngine;

[CreateAssetMenu(fileName = "ForgeConfig", menuName = "Grass Farm/Forge Config")]
public class ForgeConfig :ScriptableObject
{
    [SerializeField] private int baseUpgradeScytheDamageCost;
    [SerializeField] private int baseUpgradeScytheRangeCost;
    [SerializeField] private int baseUpgradeScytheAngeCost;
    
    public int BaseUpgradeScytheDamageCost => baseUpgradeScytheDamageCost;
    public int BaseUpgradeScytheRangeCost => baseUpgradeScytheRangeCost;
    public int BaseUpgradeScytheAngeCost => baseUpgradeScytheAngeCost;
}