using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<IGrass> OnGrassTriggerEntered;
    public static event Action<IGrass> OnGrassTriggerExited;
    public static event Action<IGrass> OnGrassDestroyed;
    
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
}