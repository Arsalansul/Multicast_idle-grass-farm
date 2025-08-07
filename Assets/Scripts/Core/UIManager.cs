using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private ForgeUI forgeUI;
        [SerializeField] private CashBoxUI cashBoxUI;

        private IForge forge;
        private CashBox cashBox;
        
        void Start()
        {
            GameEvents.OnForgeEntered += OnForgeEntered;
            GameEvents.OnForgeExited += OnForgeExited;
            GameEvents.OnForgeUIClosed += OnForgeUIClosed;
            
            GameEvents.OnCashBoxEntered += OnCashBoxEntered;
            GameEvents.OnCashBoxExited += OnCashBoxExited;
            GameEvents.OnCashBoxUIClosed += OnCashBoxUIClosed;
            GameEvents.OnCashBoxUIWantToQueue += OnCashBoxUIWantToQueue;
            GameEvents.OnGrassCashOut += OnGrassCashOut;
            
            forgeUI.Close();
            cashBoxUI.SetState(CashBoxUIStates.closed);
            inventoryUI.UpdateAll(SaveManager.Instance.GetCoins(), SaveManager.Instance.GetGrass());
        }

        private void OnDestroy()
        {
            GameEvents.OnForgeEntered -= OnForgeEntered;
            GameEvents.OnForgeExited -= OnForgeExited;
            GameEvents.OnForgeUIClosed -= OnForgeUIClosed;
            
            GameEvents.OnCashBoxEntered -= OnCashBoxEntered;
            GameEvents.OnCashBoxExited -= OnCashBoxExited;
            GameEvents.OnCashBoxUIClosed -= OnCashBoxUIClosed;
            GameEvents.OnCashBoxUIWantToQueue -= OnCashBoxUIWantToQueue;
            GameEvents.OnGrassCashOut -= OnGrassCashOut;
        }
        private void OnForgeEntered(IForge forge)
        {
            this.forge = forge;
            forgeUI.Open(forge);
        }
        
        private void OnForgeExited(IForge forge)
        {
            if (forge == null) return;
            
            this.forge = null;
            forgeUI.Close();
        }

        private void OnForgeUIClosed()
        {
            forge = null;
        }

        private void OnCashBoxEntered(CashBox cashBox)
        {
            this.cashBox = cashBox;
            var uiState = cashBox.IsPlayerInQueue ? 
                (cashBox.IsNextInQueueIsPlayer ? CashBoxUIStates.canCashout : CashBoxUIStates.inQueue) : 
                CashBoxUIStates.wantToQueue;
            cashBoxUI.SetState(uiState);
            cashBoxUI.Open(cashBox);
        }

        private void OnCashBoxExited(CashBox cashBox)
        {
            this.cashBox = null;
            
            var uiState = cashBox.IsPlayerInQueue ? CashBoxUIStates.inQueue : CashBoxUIStates.closed;
            cashBoxUI.SetState(uiState);
        }

        private void OnCashBoxUIClosed()
        {
            cashBox = null;
        }

        private void OnCashBoxUIWantToQueue(CashBox cashBox)
        {
            cashBox.EnqueuePlayer();
        }

        private void OnGrassCashOut()
        {
            cashBoxUI.SetState(CashBoxUIStates.closed);
        }
    }
}