using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UpgradeScytheButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI text;

    public void SetText(string text)
    {
        this.text.text = text;
    }

    public void AddListener(UnityAction callback)
    {
        button.onClick.AddListener(callback);
    }
}