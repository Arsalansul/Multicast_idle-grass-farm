using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Grass Farm/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private int mowingLevel;
    
    public int MowingLevel => mowingLevel;

    public void SetMowingLevel(int level)
    {
        mowingLevel = level;
    }
} 