using UnityEngine;

public class ConfigManager : MonoBehaviour
{
    public static ConfigManager Instance { get; private set; }
    
    [Header("Configuration Files")]
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private GrassConfig grassConfig;
    [SerializeField] private ForgeConfig forgeConfig;
    [SerializeField] private PlayerConfig playerConfig;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadDefaultConfigs();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void LoadDefaultConfigs()
    {
        if (gameConfig == null)
            gameConfig = Resources.Load<GameConfig>("Configs/GameConfig");
        if (grassConfig == null)
            grassConfig = Resources.Load<GrassConfig>("Configs/GrassConfig");
        if (forgeConfig == null)
            forgeConfig = Resources.Load<ForgeConfig>("Configs/ForgeConfig");
        if (playerConfig == null)
            playerConfig = Resources.Load<PlayerConfig>("Configs/PlayerConfig");
    }
    
    public GameConfig GetGameConfig() => gameConfig;
    public GrassConfig GetGrassConfig() => grassConfig;
    public ForgeConfig GetForgeConfig() => forgeConfig;
    public PlayerConfig GetPlayerConfig() => playerConfig;
} 