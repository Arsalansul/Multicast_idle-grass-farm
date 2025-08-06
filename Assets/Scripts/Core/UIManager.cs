using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private ForgeUI forgeUI;

        private IForge forge;
        
        void Start()
        {
            GameEvents.OnForgeEntered += OnForgeEntered;
            GameEvents.OnForgeExited += OnForgeExited;
            GameEvents.OnForgeUIClosed += OnForgeUIClosed;
            
            forgeUI.Close();
        }

        private void OnDestroy()
        {
            GameEvents.OnForgeEntered -= OnForgeEntered;
            GameEvents.OnForgeExited -= OnForgeExited;
            GameEvents.OnForgeUIClosed -= OnForgeUIClosed;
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
    }
}