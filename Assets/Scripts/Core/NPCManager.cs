using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private Transform waypointsParent;
    
    private List<NPC> npcs;
    private List<Transform> waypoints;

    private GameConfig gameConfig => ConfigManager.Instance.GetGameConfig();
    
    void Start()
    {
        waypoints = waypointsParent.GetComponentsInChildren<Transform>().ToList();
        SpawnNpc();
    }
    
    private void SpawnNpc()
    {
        var prefab = gameConfig.NpcPrefab;
        var mask = LayerMask.GetMask("Default");
        
        npcs = SpawnHandler.SpawnObjectsNotCollided(prefab.gameObject, gameConfig.NpcCount, mask, transform, gameConfig.FieldSize).ConvertAll(go => go.GetComponent<NPC>());

        foreach (var npc in npcs)
        {
            npc.OnTargeted += OnNpcTargeted;
            npc.Initialize(gameConfig.NpcMoveSpeed, GetRandomPosition());
        }
    }

    void OnDestroy()
    {
        foreach (var npc in npcs)
        {
            npc.OnTargeted -= OnNpcTargeted;
        }
    }

    private void OnNpcTargeted(NPC npc)
    {
        npc.SetTarget(GetRandomPosition());
    }

    private Vector3 GetRandomPosition()
    {
        return waypoints[Random.Range(0, waypoints.Count)].position;
    }
}