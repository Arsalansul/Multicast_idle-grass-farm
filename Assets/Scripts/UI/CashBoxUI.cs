using System;
using UnityEngine;
using UnityEngine.UI;

public class CashBoxUI : MonoBehaviour
{
    [SerializeField] private Button cashOutButton;
    [SerializeField] private Button queueButton;

    private CashBox cashBox;
    private CashBoxUIStates state;
    
    void Start()
    {
        cashOutButton.onClick.AddListener(CashOut);
        queueButton.onClick.AddListener(OnWantToQueue);

        GameEvents.OnCashBoxCharacterInLine += OnCashBoxCharacterInLine;
        GameEvents.OnCashBoxCharacterLeaveLine += OnCashBoxCharacterLeaveLine;
    }

    void OnDestroy()
    {
        GameEvents.OnCashBoxCharacterInLine -= OnCashBoxCharacterInLine;
        GameEvents.OnCashBoxCharacterLeaveLine -= OnCashBoxCharacterLeaveLine;
    }

    private void Close()
    {
        cashBox = null;
        gameObject.SetActive(false);
    }

    public void Open(CashBox cashBox)
    {
        this.cashBox = cashBox;
        
        gameObject.SetActive(true);
    }

    public void SetState(CashBoxUIStates state)
    {
        this.state = state;
        UpdateState();
    }

    private void ShowQueueButton()
    {
        queueButton.gameObject.SetActive(true);
    }

    private void HideQueueButton()
    {
        queueButton.gameObject.SetActive(false);
    }

    private void ShowCashOutButton()
    {
        cashOutButton.gameObject.SetActive(true);
    }

    private void HideCashOutButton()
    {
        cashOutButton.gameObject.SetActive(false);
    }

    private void CashOut()
    {
        GameEvents.InvokeGrassCashOut();
    }

    private void OnWantToQueue()
    {
        GameEvents.InvokeCashBoxUIWantToQueue(cashBox);
    }

    private void UpdateState()
    {
        switch (state)
        {
            case CashBoxUIStates.closed:
                Close();
                break;
            case CashBoxUIStates.wantToQueue:
                ShowQueueButton();
                HideCashOutButton();
                break;
            case CashBoxUIStates.inQueue:
                HideQueueButton();
                HideCashOutButton();
                break;
            case CashBoxUIStates.canCashout:
                HideQueueButton();
                ShowCashOutButton();
                break;
        }
    }

    private void OnCashBoxCharacterInLine(CashBox cashBox, ICharacter character)
    {
        if ((character as MonoBehaviour).tag == "Player")
        {
            var uiState = cashBox.IsPlayerInQueue ? 
                (cashBox.IsNextInQueueIsPlayer ? CashBoxUIStates.canCashout : CashBoxUIStates.inQueue) : 
                CashBoxUIStates.wantToQueue;
            SetState(uiState);
        }
    }

    private void OnCashBoxCharacterLeaveLine(CashBox cashBox, ICharacter character)
    {
        if (cashBox.IsNextInQueueIsPlayer && cashBox.IsPlayerInRange)
        {
            SetState(CashBoxUIStates.canCashout);
        }
    }
}