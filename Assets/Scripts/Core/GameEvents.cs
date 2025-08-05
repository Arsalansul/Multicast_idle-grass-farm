using System;

public static class GameEvents
{
    public static event Action<IGrass> OnGrassTriggerEntered;
    public static event Action<IGrass> OnGrassTriggerExited;
    public static event Action<IGrass> OnGrassDestroyed;
    public static event Action<IGrass> OnGrassMowing;
    public static event Action<int> OnCoinsChanged;
    public static event Action<int> OnGrassCollectedChanged;
    
    public static void InvokeGrassTriggerEntered(IGrass target)
    {
        OnGrassTriggerEntered?.Invoke(target);
    }
    
    public static void InvokeGrassTriggerExited(IGrass target)
    {
        OnGrassTriggerExited?.Invoke(target);
    }
    
    public static void InvokeGrassDestroyed(IGrass target)
    {
        OnGrassDestroyed?.Invoke(target);
    }
    
    public static void InvokeGrassMowing(IGrass target)
    {
        OnGrassMowing?.Invoke(target);
    }
    
    public static void InvokeCoinsChanged(int count)
    {
        OnCoinsChanged?.Invoke(count);
    }

    public static void InvokeGrassCollectedChanged(int count)
    {
        OnGrassCollectedChanged?.Invoke(count);
    }
}