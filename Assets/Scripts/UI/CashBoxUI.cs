using UnityEngine;
using UnityEngine.UI;

public class CashBoxUI : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private Button cashOutButton;

    private ICashBox cashBox;
    
    void Start()
    {
        closeButton.onClick.AddListener(Close);
        cashOutButton.onClick.AddListener(CashOut);
    }
    
    public void Close()
    {
        cashBox = null;
        gameObject.SetActive(false);
        GameEvents.InvokeCashBoxUIClosed();
    }

    public void Open(ICashBox cashBox)
    {
        this.cashBox = cashBox;
        // UpdateUpgradeScytheButtonText();
        gameObject.SetActive(true);
    }

    private void CashOut()
    {
        GameEvents.InvokeGrassCashOut();
    }
}