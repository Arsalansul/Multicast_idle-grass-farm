using UnityEngine;

[CreateAssetMenu(fileName = "GrassConfig", menuName = "Grass Farm/Grass Config")]
public class GrassConfig : ScriptableObject
{
    [SerializeField] private int grassBunchesCount;
    [SerializeField] private int grassAmountInBrunch;
    [SerializeField] private int grassReward;
    [SerializeField] private GameObject grassPrefab;
    
    public int GrassBunchesCount => grassBunchesCount;
    public int GrassAmountInBrunch => grassAmountInBrunch;
    public int GrassReward => grassReward;
    public GameObject GrassPrefab => grassPrefab;
}