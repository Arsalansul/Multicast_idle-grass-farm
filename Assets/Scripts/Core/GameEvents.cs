using System;

public static class GameEvents
{
    //grass events
    public static event Action<IGrass> OnGrassTriggerEntered;
    public static event Action<IGrass> OnGrassTriggerExited;
    public static event Action<IGrass> OnGrassDestroyed;
    public static event Action<IGrass> OnGrassMowing;
    public static event Action<IGrass, float> OnStartMowing;
    //inventory events
    public static event Action<int> OnCoinsChanged;
    public static event Action<int> OnGrassCollectedChanged;
    public static event Action OnGrassCashOut;
    //cashBox evets
    public static event Action<CashBox> OnCashBoxEntered;
    public static event Action<CashBox> OnCashBoxExited;
    public static event Action<CashBox,ICharacter> OnCashBoxCharacterInLine;
    public static event Action<CashBox, ICharacter> OnCashBoxCharacterLeaveLine;
    //forge events
    public static event Action<IForge> OnForgeEntered;
    public static event Action<IForge> OnForgeExited;
    //ui buttons
    public static event Action OnForgeUIClosed;
    public static event Action<IForge> OnForgeUpgradeScythe;
    public static event Action<CashBox> OnCashBoxUIWantToQueue;
    //
    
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
    
    public static void InvokeGrassStartMowing(IGrass target, float time)
    {
        OnStartMowing?.Invoke(target, time);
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
    
    public static void InvokeCashBoxEntered(CashBox cashBox)
    {
        OnCashBoxEntered?.Invoke(cashBox);
    }
    
    public static void InvokeCashBoxExited(CashBox cashBox)
    {
        OnCashBoxExited?.Invoke(cashBox);
    }
    
    public static void InvokeCashBoxCharacterInLine(CashBox cashBox, ICharacter character)
    {
        OnCashBoxCharacterInLine?.Invoke(cashBox, character);
    }
    
    public static void InvokeCashBoxCharacterLeaveLine(CashBox cashBox, ICharacter character)
    {
        OnCashBoxCharacterLeaveLine?.Invoke(cashBox, character);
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

    public static void InvokeCashBoxUIWantToQueue(CashBox cashBox)
    {
        OnCashBoxUIWantToQueue?.Invoke(cashBox);
    }
}