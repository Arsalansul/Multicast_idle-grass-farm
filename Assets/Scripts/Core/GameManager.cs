using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private MainCamera camera;
    
    private Inventory inventory;
    private GrassManager grassManager;
    
    private GameConfig GameConfig => ConfigManager.Instance.GetGameConfig();
    private GrassConfig GrassConfig => ConfigManager.Instance.GetGrassConfig();

    void Start()
    {
        camera.SetTarget(player.transform);
        inventory = new Inventory();
        
        grassManager = new GrassManager(GameConfig.FieldSize);

        GameEvents.OnGrassCashOut += OnGrassCashOut;
        GameEvents.OnForgeUpgradeScytheDamage += OnUpgradeScytheDamage;
        GameEvents.OnForgeUpgradeScytheRange += OnForgeUpgradeScytheRange;
        GameEvents.OnForgeUpgradeScytheConeAngle += OnForgeUpgradeScytheConeAngle;
    }

    void OnDestroy()
    {
        GameEvents.OnGrassCashOut -= OnGrassCashOut;
        GameEvents.OnForgeUpgradeScytheDamage -= OnUpgradeScytheDamage;
        GameEvents.OnForgeUpgradeScytheRange -= OnForgeUpgradeScytheRange;
        GameEvents.OnForgeUpgradeScytheConeAngle -= OnForgeUpgradeScytheConeAngle;
        grassManager.Unsubscribe();
        inventory.Unsubscribe();
    }

    private void OnGrassCashOut()
    {
        inventory.CashOutGrass(GrassConfig.GrassReward);
    }

    private void OnUpgradeScytheDamage(IForge forge)
    {
        var cost = forge.GetUpgradeScytheDamageCost();
        if (inventory.Coins < cost) return;
        
        inventory.AddCoins(-cost);
        var value = SaveManager.Instance.GetMowLevel() + 1;
        player.SetMowLevel(value);
        SaveManager.Instance.SetMowLevel(value);
    }

    private void OnForgeUpgradeScytheConeAngle(IForge forge)
    {
        var cost = forge.GetUpgradeScytheConeAngleCost();
        if (inventory.Coins < cost) return;
        
        inventory.AddCoins(-cost);
        var value = SaveManager.Instance.GetScytheConeAngleLevel() + 1;
        player.SetAngleLevel(value);
        SaveManager.Instance.SetScytheConeAngleLevel(value);
    }

    private void OnForgeUpgradeScytheRange(IForge forge)
    {
        var cost = forge.GetUpgradeScytheRangeCost();
        if (inventory.Coins < cost) return;
        
        inventory.AddCoins(-cost);
        var value = SaveManager.Instance.GetScytheRadiusLevel() + 1;
        player.SetRangeLevel(value);
        SaveManager.Instance.SetScytheRadius(value);
    }
}