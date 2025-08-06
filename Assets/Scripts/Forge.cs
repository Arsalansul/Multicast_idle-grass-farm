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
    
    public void UpgradeScythe()
    {
        GameEvents.InvokeForgeUpgradeScythe(this);
    }

    public void UpgradeBoots()
    {
        throw new System.NotImplementedException();
    }

    public int GetUpgradeScytheCost()
    {
        var mowingLevel = PlayerPrefs.GetInt("MowingLevel", 1);
        
        return mowingLevel * Config.BaseUpgradeScytheCost;
    }
}