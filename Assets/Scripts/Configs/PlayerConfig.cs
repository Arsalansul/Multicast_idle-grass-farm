using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Grass Farm/Player Config")]
public class PlayerConfig : ScriptableObject
{
    [SerializeField] private float baseMoveSpeed = 1f;
    [SerializeField] private float baseTimeToMow = 1.5f;
    [SerializeField] private bool showScytheAngle;
    
    public float BaseMoveSpeed => baseMoveSpeed;
    public float BaseTimeToMow => baseTimeToMow;
    public bool ShowScytheAngle => showScytheAngle;
}