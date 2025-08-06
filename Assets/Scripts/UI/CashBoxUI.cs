using UnityEngine;
using UnityEngine.UI;

public class CashBoxUI : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private Button cashOutButton;

    private CashBox cashBox;
    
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

    public void Open(CashBox cashBox)
    {
        this.cashBox = cashBox;
        gameObject.SetActive(true);
    }

    private void CashOut()
    {
        GameEvents.InvokeGrassCashOut();
        Close();
    }
}