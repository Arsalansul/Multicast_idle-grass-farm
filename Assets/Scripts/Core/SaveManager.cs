using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private int moveSpeedLevel;
    private int mowSpeedLevel;
    private int mowLevel;
    private int coins;
    private int grass;
    private int scytheConeAngleLevel;
    private int scytheRadiusLevel;
    
    public int GetMoveSpeedLevel() => moveSpeedLevel;

    public int GetMowSpeedLevel() => mowSpeedLevel;
    public int GetMowLevel() => mowLevel;
    public int GetCoins() => coins;
    public int GetGrass() => grass;
    public int GetScytheConeAngleLevel() => scytheConeAngleLevel;
    public int GetScytheRadiusLevel() => scytheRadiusLevel;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSave();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadSave()
    {
        moveSpeedLevel = PlayerPrefs.GetInt("moveSpeedLevel");
        mowSpeedLevel = PlayerPrefs.GetInt("mowSpeedLevel");
        mowLevel = PlayerPrefs.GetInt("mowLevel");
        coins = PlayerPrefs.GetInt("coins");
        grass = PlayerPrefs.GetInt("grass");
        scytheConeAngleLevel = PlayerPrefs.GetInt("scytheConeAngleLevel");
        scytheRadiusLevel = PlayerPrefs.GetInt("scytheRadiusLevel");
    }

    public void SetMowLevel(int value)
    {
        mowLevel = value;
        PlayerPrefs.SetInt("mowLevel", mowLevel);
    }

    public void SetCoins(int value)
    {
        coins = value;
        PlayerPrefs.SetInt("coins", coins);
    }

    public void SetGrass(int value)
    {
        grass = value;
        PlayerPrefs.SetInt("grass", grass);
    }

    public void SetMoveSpeedLevel(int value)
    {
        moveSpeedLevel = value;
        PlayerPrefs.SetInt("grass", moveSpeedLevel);
    }

    public void SetMowSpeedLevel(int value)
    {
        mowSpeedLevel = value;
        PlayerPrefs.SetInt("mowSpeedLevel", mowSpeedLevel);
    }
    
    public void SetScytheConeAngleLevel(int value)
    {
        scytheConeAngleLevel = value;
        PlayerPrefs.SetInt("scytheConeAngleLevel", value);
    }
    public void SetScytheRadius(int value)
    {
        scytheRadiusLevel = value;
        PlayerPrefs.SetInt("scytheRadiusLevel", value);
    }
}