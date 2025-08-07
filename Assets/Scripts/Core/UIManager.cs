using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private ForgeUI forgeUI;
        [SerializeField] private CashBoxUI cashBoxUI;
        
        void Start()
        {
            GameEvents.OnForgeEntered += OnForgeEntered;
            GameEvents.OnForgeExited += OnForgeExited;
            
            GameEvents.OnCashBoxEntered += OnCashBoxEntered;
            GameEvents.OnCashBoxExited += OnCashBoxExited;
            GameEvents.OnGrassCashOut += OnGrassCashOut;
            
            forgeUI.Close();
            cashBoxUI.SetState(CashBoxUIStates.closed);
            inventoryUI.UpdateAll(SaveManager.Instance.GetCoins(), SaveManager.Instance.GetGrass());
        }

        private void OnDestroy()
        {
            GameEvents.OnForgeEntered -= OnForgeEntered;
            GameEvents.OnForgeExited -= OnForgeExited;
            
            GameEvents.OnCashBoxEntered -= OnCashBoxEntered;
            GameEvents.OnCashBoxExited -= OnCashBoxExited;
            GameEvents.OnGrassCashOut -= OnGrassCashOut;
        }
        private void OnForgeEntered(IForge forge)
        {
            forgeUI.Open(forge);
        }
        
        private void OnForgeExited(IForge forge)
        {
            if (forge == null) return;
            
            forgeUI.Close();
        }

        private void OnCashBoxEntered(CashBox cashBox)
        {
            var uiState = cashBox.IsPlayerInQueue ? 
                (cashBox.IsNextInQueueIsPlayer ? CashBoxUIStates.canCashout : CashBoxUIStates.inQueue) : 
                CashBoxUIStates.wantToQueue;
            cashBoxUI.SetState(uiState);
            cashBoxUI.Open(cashBox);
        }

        private void OnCashBoxExited(CashBox cashBox)
        {
            var uiState = cashBox.IsPlayerInQueue ? CashBoxUIStates.inQueue : CashBoxUIStates.closed;
            cashBoxUI.SetState(uiState);
        }

        private void OnGrassCashOut()
        {
            cashBoxUI.SetState(CashBoxUIStates.closed);
        }
    }
}