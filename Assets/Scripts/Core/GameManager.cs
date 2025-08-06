using System;
using Core;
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
        inventory.AddCoins(0);
        inventory.AddGrass(0);
        
        grassManager = new GrassManager();

        GameEvents.OnGrassMowing += OnGrassMowing;
        GameEvents.OnGrassCashOut += OnGrassCashOut;
        GameEvents.OnForgeUpgradeScythe += OnUpgradeScythe;
    }

    void OnDestroy()
    {
        GameEvents.OnGrassMowing -= OnGrassMowing;
        GameEvents.OnGrassCashOut -= OnGrassCashOut;
        GameEvents.OnForgeUpgradeScythe -= OnUpgradeScythe;
        grassManager.OnDestroy();
    }

    private void OnGrassCashOut()
    {
        inventory.CashOutGrass(GrassConfig.GrassReward);
    }

    private void OnGrassMowing(IGrass grass)
    {
        var mowingLevel = PlayerPrefs.GetInt("MowingLevel", 1);
        var grassAmount = mowingLevel * 1; //можно придумать какую-нибудь формулу от уровня mowingLevel
        var minValue = Mathf.Min(grass.Amount, grassAmount);
        inventory.AddGrass(minValue);
        grassManager.OnGrassMowing(grass, minValue);
    }

    private void OnUpgradeScythe(IForge forge)
    {
        var cost = forge.GetUpgradeScytheCost();
        if (inventory.Coins < cost) return;
        
        var mowingLevel = PlayerPrefs.GetInt("MowingLevel", 1);
        inventory.AddCoins(-cost);
        PlayerPrefs.SetInt("MowingLevel", mowingLevel + 1);
    }
}