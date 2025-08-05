using Core;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private MainCamera camera;
    
    private Inventory inventory;
    private GrassManager grassManager;
    
    private GameConfig gameConfig => ConfigManager.Instance.GetGameConfig();

    void Start()
    {
        camera.SetTarget(player.transform);
        inventory = new Inventory();
        inventory.AddCoins(0);
        inventory.AddGrass(0);
        
        grassManager = new GrassManager();

        GameEvents.OnGrassMowing += OnGrassMowing;
    }

    void OnDestroy()
    {
        GameEvents.OnGrassMowing -= OnGrassMowing;
        grassManager.OnDestroy();
    }

    private void OnGrassMowing(IGrass grass)
    {
        var grassAmount = gameConfig.MowingLevel;
        inventory.AddGrass(grassAmount);
        grassManager.OnGrassMowing(grass, grassAmount);
    }
}