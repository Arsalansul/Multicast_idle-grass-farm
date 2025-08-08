using UnityEngine;

public class Inventory
{
    private int coins;
    private int grassCount;

    public int Coins => coins;

    public Inventory()
    {
        coins = SaveManager.Instance.GetCoins();
        grassCount = SaveManager.Instance.GetGrass();
        GameEvents.OnGrassMowing += OnGrassMowing;
    }

    public void Unsubscribe()
    {
        GameEvents.OnGrassMowing -= OnGrassMowing;
    }
    
    public void AddCoins(int value)
    {
        coins += value;
        SaveManager.Instance.SetCoins(coins);
        GameEvents.InvokeCoinsChanged(coins);
    }

    public void AddGrass(int value)
    {
        grassCount += value;
        SaveManager.Instance.SetGrass(grassCount);
        GameEvents.InvokeGrassCollectedChanged(grassCount);
    }

    public void CashOutGrass(int cost)
    {
        AddCoins(grassCount * cost);
        AddGrass(-grassCount);
    }

    private void OnGrassMowing(IGrass grass, int damage)
    {
        var minValue = Mathf.Min(grass.Amount, damage);
        AddGrass(minValue);
    }
}