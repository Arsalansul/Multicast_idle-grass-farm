using UnityEngine;

public class Grass : MonoBehaviour, IGrass
{
    private int amount;

    public int Amount => amount;
    
    void OnTriggerEnter(Collider other) 
    {
        GameEvents.InvokeGrassTriggerEntered(this);
    }

    void OnTriggerExit(Collider other)
    {
        GameEvents.InvokeGrassTriggerExited(this);
    }
    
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