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
    }

    void OnDestroy()
    {
        GameEvents.OnGrassMowing -= OnGrassMowing;
        GameEvents.OnGrassCashOut -= OnGrassCashOut;
        grassManager.OnDestroy();
    }

    private void OnGrassCashOut()
    {
        inventory.CashOutGrass(GrassConfig.GrassReward);
    }

    private void OnGrassMowing(IGrass grass)
    {
        var grassAmount = GameConfig.MowingLevel;
        inventory.AddGrass(grassAmount);
        grassManager.OnGrassMowing(grass, grassAmount);
    }
}