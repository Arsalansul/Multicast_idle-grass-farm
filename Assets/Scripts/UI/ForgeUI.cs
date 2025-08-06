using UnityEngine;
using UnityEngine.UI;

public class ForgeUI : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private UpgradeScytheButton upgradeScytheButton;

    private IForge forge;
    
    void Start()
    {
        closeButton.onClick.AddListener(Close);
        upgradeScytheButton.AddListener(UpgradeScythe);
    }
    
    public void Close()
    {
        forge = null;
        gameObject.SetActive(false);
        GameEvents.InvokeForgeUIClosed();
    }

    public void Open(IForge forge)
    {
        this.forge = forge;
        UpdateUpgradeScytheButtonText();
        gameObject.SetActive(true);
    }

    private void UpgradeScythe()
    {
        forge.UpgradeScythe();
        UpdateUpgradeScytheButtonText();
    }

    private void UpdateUpgradeScytheButtonText()
    {
        upgradeScytheButton.SetText($"Upgrade scythe\nCost: {forge.GetUpgradeScytheCost()}");
    }
}