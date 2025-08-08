using UnityEngine;

public class Forge : MonoBehaviour, IForge
{
    private ForgeConfig Config => ConfigManager.Instance.GetForgeConfig();
    
    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeForgeEntered(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeForgeExited(this);
        }
    }

    public void UpgradeScytheDamage()
    {
        GameEvents.InvokeForgeUpgradeScytheDamage(this);
    }

    public void UpgradeScytheRange()
    {
        GameEvents.InvokeForgeUpgradeScytheRange(this);
    }

    public void UpgradeScytheConeAngle()
    {
        GameEvents.InvokeForgeUpgradeScytheAngle(this);
    }

    public void UpgradeBoots()
    {
        throw new System.NotImplementedException();
    }

    public int GetUpgradeScytheDamageCost()
    {
        return (SaveManager.Instance.GetMowLevel() + 1) * Config.BaseUpgradeScytheDamageCost;
    }

    public int GetUpgradeScytheRangeCost()
    {
        return (SaveManager.Instance.GetScytheRadiusLevel() + 1) * Config.BaseUpgradeScytheRangeCost;
    }

    public int GetUpgradeScytheConeAngleCost()
    {
        return (SaveManager.Instance.GetScytheConeAngleLevel() + 1) * Config.BaseUpgradeScytheAngeCost;
    }
}