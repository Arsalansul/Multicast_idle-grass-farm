public class Inventory
{
    private int coins;
    private int grassCount;

    public void AddCoins(int value)
    {
        coins += value;
        GameEvents.InvokeCoinsChanged(coins);
    }

    public void AddGrass(int value)
    {
        grassCount += value;
        GameEvents.InvokeGrassCollectedChanged(grassCount);
    }

    public void CashOutGrass(int cost)
    {
        AddCoins(grassCount * cost);
        AddGrass(-grassCount);
    }
}