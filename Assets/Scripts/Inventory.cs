using UnityEngine;

public class Inventory
{
    private int coins;
    private int grassCount;

    public int Coins => coins;

    public Inventory()
    {
        coins = PlayerPrefs.GetInt("Coins", 0);
        grassCount = PlayerPrefs.GetInt("Grass", 0);
    }
    
    public void AddCoins(int value)
    {
        coins += value;
        PlayerPrefs.SetInt("Coins", coins);
        GameEvents.InvokeCoinsChanged(coins);
    }

    public void AddGrass(int value)
    {
        grassCount += value;
        PlayerPrefs.SetInt("Grass", grassCount);
        GameEvents.InvokeGrassCollectedChanged(grassCount);
    }

    public void CashOutGrass(int cost)
    {
        AddCoins(grassCount * cost);
        AddGrass(-grassCount);
    }
}