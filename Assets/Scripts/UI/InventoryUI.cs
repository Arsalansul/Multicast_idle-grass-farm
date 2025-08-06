using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI grassCollectedText;

    void Start()
    {
        GameEvents.OnCoinsChanged += OnCoinsChanged;
        GameEvents.OnGrassCollectedChanged += OnGrassCollectedChanged;
    }

    private void OnDestroy()
    {
        GameEvents.OnCoinsChanged -= OnCoinsChanged;
        GameEvents.OnGrassCollectedChanged -= OnGrassCollectedChanged;
    }

    private void OnCoinsChanged(int cout)
    {
        coinsText.text = $"coins count: {cout}";
    }

    private void OnGrassCollectedChanged(int count)
    {
        grassCollectedText.text = $"grass collected: {count}";
    }

    public void UpdateAll(int coins, int grass)
    {
        OnCoinsChanged(coins);
        OnGrassCollectedChanged(grass);
    }
}