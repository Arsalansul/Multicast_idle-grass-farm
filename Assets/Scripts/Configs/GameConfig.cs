using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Grass Farm/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private int npcCount;
    [SerializeField] private Vector2 fieldSize;
    [SerializeField] private NPC npcPrefab;
    [SerializeField] private float npcMoveSpeed;
    [SerializeField] [Range(0f, 1f)] private float chanceWantToCashOut;
    
    public int NpcCount => npcCount;
    public Vector2 FieldSize => fieldSize;
    public NPC NpcPrefab => npcPrefab;
    public float NpcMoveSpeed => npcMoveSpeed;
    public float ChanceWantToCashOut => chanceWantToCashOut;
} 