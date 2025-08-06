using UnityEngine;
using UnityEditor;

public static class ConfigCreator
{
    [MenuItem("Grass Farm/Create Configs/Game Config")]
    public static void CreateGameConfig()
    {
        GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
        AssetDatabase.CreateAsset(config, "Assets/Resources/Configs/GameConfig.asset");
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = config;
    }
    
    [MenuItem("Grass Farm/Create Configs/Grass Config")]
    public static void CreateGrassConfig()
    {
        GrassConfig config = ScriptableObject.CreateInstance<GrassConfig>();
        AssetDatabase.CreateAsset(config, "Assets/Resources/Configs/GrassConfig.asset");
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = config;
    }
    
    [MenuItem("Grass Farm/Create Configs/Forge Config")]
    public static void CreateForgeConfig()
    {
        ForgeConfig config = ScriptableObject.CreateInstance<ForgeConfig>();
        AssetDatabase.CreateAsset(config, "Assets/Resources/Configs/ForgeConfig.asset");
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = config;
    }
    
    [MenuItem("Grass Farm/Create Configs/Player Config")]
    public static void CreatePlayerConfig()
    {
        PlayerConfig config = ScriptableObject.CreateInstance<PlayerConfig>();
        AssetDatabase.CreateAsset(config, "Assets/Resources/Configs/PlayerConfig.asset");
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = config;
    }
    
    [MenuItem("Grass Farm/Create All Configs")]
    public static void CreateAllConfigs()
    {
        CreateGameConfig();
        CreateGrassConfig();
        CreateForgeConfig();
        
        Debug.Log("All Tower Defense configs created successfully!");
    }
} 