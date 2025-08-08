using UnityEngine;
using UnityEngine.UI;

public class ForgeUI : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private UpgradeScytheButton upgradeScytheDamageButton;
    [SerializeField] private UpgradeScytheButton upgradeScytheRangeButton;
    [SerializeField] private UpgradeScytheButton upgradeScytheConeAngleButton;

    private IForge forge;
    
    void Start()
    {
        closeButton.onClick.AddListener(Close);
        upgradeScytheDamageButton.AddListener(UpgradeScytheDamage);
        upgradeScytheRangeButton.AddListener(UpgradeScytheRange);
        upgradeScytheConeAngleButton.AddListener(UpgradeScytheConeAngle);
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
        UpdateUpgradeScytheDamageButtonText();
        UpdateUpgradeScytheRangeButtonText();
        UpdateUpgradeScytheConeAngleButtonText();
        gameObject.SetActive(true);
    }

    private void UpgradeScytheDamage()
    {
        forge.UpgradeScytheDamage();
        UpdateUpgradeScytheDamageButtonText();
    }

    private void UpdateUpgradeScytheDamageButtonText()
    {
        upgradeScytheDamageButton.SetText($"Upgrade scythe damage\nCost: {forge.GetUpgradeScytheDamageCost()}");
    }
    private void UpgradeScytheRange()
    {
        forge.UpgradeScytheRange();
        UpdateUpgradeScytheRangeButtonText();
    }

    private void UpdateUpgradeScytheRangeButtonText()
    {
        upgradeScytheRangeButton.SetText($"Upgrade scythe range\nCost: {forge.GetUpgradeScytheRangeCost()}");
    }
    
    private void UpgradeScytheConeAngle()
    {
        forge.UpgradeScytheConeAngle();
        UpdateUpgradeScytheConeAngleButtonText();
    }

    private void UpdateUpgradeScytheConeAngleButtonText()
    {
        upgradeScytheConeAngleButton.SetText($"Upgrade scythe cone angle\nCost: {forge.GetUpgradeScytheConeAngleCost()}");
    }
}