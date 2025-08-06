using System;

public static class GameEvents
{
    public static event Action<IGrass> OnGrassTriggerEntered;
    public static event Action<IGrass> OnGrassTriggerExited;
    public static event Action<IGrass> OnGrassDestroyed;
    public static event Action<IGrass> OnGrassMowing;
    public static event Action<int> OnCoinsChanged;
    public static event Action<int> OnGrassCollectedChanged;
    public static event Action OnGrassCashOut;
    public static event Action<ICashBox> OnCashBoxEntered;
    public static event Action<ICashBox> OnCashBoxExited;
    public static event Action<IForge> OnForgeEntered;
    public static event Action<IForge> OnForgeExited;
    public static event Action OnForgeUIClosed;
    public static event Action<IForge> OnForgeUpgradeScythe;
    public static event Action OnCashBoxUIClosed;
    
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
    
    public static void InvokeGrassCashOut()
    {
        OnGrassCashOut?.Invoke();
    }
    
    public static void InvokeCashBoxEntered(ICashBox cashBox)
    {
        OnCashBoxEntered?.Invoke(cashBox);
    }
    
    public static void InvokeCashBoxExited(ICashBox cashBox)
    {
        OnCashBoxExited?.Invoke(cashBox);
    }
    
    public static void InvokeForgeEntered(IForge forge)
    {
        OnForgeEntered?.Invoke(forge);
    }
    
    public static void InvokeForgeExited(IForge forge)
    {
        OnForgeExited?.Invoke(forge);
    }
    
    public static void InvokeForgeUIClosed()
    {
        OnForgeUIClosed?.Invoke();
    }
    
    public static void InvokeForgeUpgradeScythe(IForge forge)
    {
        OnForgeUpgradeScythe?.Invoke(forge);
    }
    
    public static void InvokeCashBoxUIClosed()
    {
        OnCashBoxUIClosed?.Invoke();
    }
}