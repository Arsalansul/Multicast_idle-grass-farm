using UnityEngine;

public class Grass : MonoBehaviour, IGrass
{
    private int amount;

    public int Amount => amount;
    
    public void OnMowing(int value)
    {
        amount -= value;
        if (amount <= 0)
        {
            OnGrassEnd();
        }
    }

    public void OnGrassEnd()
    {
        GameEvents.InvokeGrassDestroyed(this);
    }

    public void SetAmount(int value)
    {
        amount = value;
    }
}