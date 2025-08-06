using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private ForgeUI forgeUI;
        [SerializeField] private CashBoxUI cashBoxUI;

        private IForge forge;
        private ICashBox cashBox;
        
        void Start()
        {
            GameEvents.OnForgeEntered += OnForgeEntered;
            GameEvents.OnForgeExited += OnForgeExited;
            GameEvents.OnForgeUIClosed += OnForgeUIClosed;
            
            GameEvents.OnCashBoxEntered += OnCashBoxEntered;
            GameEvents.OnCashBoxExited += OnCashBoxExited;
            GameEvents.OnCashBoxUIClosed += OnCashBoxUIClosed;
            
            forgeUI.Close();
            cashBoxUI.Close();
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

        private void OnCashBoxEntered(ICashBox cashBox)
        {
            this.cashBox = cashBox;
            cashBoxUI.Open(cashBox);
        }

        private void OnCashBoxExited(ICashBox cashBox)
        {
            this.cashBox = null;
            cashBoxUI.Close();
        }

        private void OnCashBoxUIClosed()
        {
            cashBox = null;
        }
    }
}