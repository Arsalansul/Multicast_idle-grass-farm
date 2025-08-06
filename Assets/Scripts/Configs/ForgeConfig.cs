using UnityEngine;

[CreateAssetMenu(fileName = "ForgeConfig", menuName = "Grass Farm/Forge Config")]
public class ForgeConfig :ScriptableObject
{
    [SerializeField] private int baseUpgradeScytheCost;
    
    public int BaseUpgradeScytheCost => baseUpgradeScytheCost;
}