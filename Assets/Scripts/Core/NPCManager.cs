using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private Transform waypointsParent;
    [SerializeField] private CashBox cashBox;
    
    private List<NPC> npcs;
    private List<Transform> waypoints;

    private GameConfig gameConfig => ConfigManager.Instance.GetGameConfig();
    
    void Start()
    {
        GameEvents.OnCashBoxCharacterLeaveLine += OnCashBoxCharacterLeaveLine;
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
            npc.Initialize(gameConfig.NpcMoveSpeed, OnNpcTargeted, OnWantCashOut, OnRoamingStart);
            SetNpcRandomState(npc);
        }
    }

    void OnDestroy()
    {
        GameEvents.OnCashBoxCharacterLeaveLine -= OnCashBoxCharacterLeaveLine;
    }

    private void OnNpcTargeted(NPC npc)
    {
        switch (npc.State)
        {
            case NpcStates.Roaming:
                SetNpcRandomState(npc);
                break;
            case NpcStates.WantCashOut:
                npc.SetState(NpcStates.InLine);
                cashBox.EnqueueCharacter(npc);
                npc.SetTarget(cashBox.GetQueuePosition());
                break;
            case NpcStates.InLine:
                break;
        }
    }
    
    private void OnWantCashOut(NPC npc)
    {
        npc.SetTarget(cashBox.GetQueuePosition() + cashBox.QueueDirection);
    }

    private void OnRoamingStart(NPC npc)
    {
        npc.SetTarget(GetRandomPosition());
    }

    private Vector3 GetRandomPosition()
    {
        return waypoints[Random.Range(0, waypoints.Count)].position;
    }

    private void OnCashBoxCharacterLeaveLine(CashBox cashBox, ICharacter character)
    {
        if (character is NPC npcCurrent)
        {
            npcCurrent.SetState(NpcStates.Roaming);
        }

        foreach (var npc in npcs)
        {
            if (npc.State == NpcStates.InLine)
            {
                npc.SetTarget(npc.TargetPoint - cashBox.QueueDirection);
            }
        }
    }

    private void SetNpcRandomState(NPC npc)
    {
        var chance = Random.value;
        if (chance <= gameConfig.ChanceWantToCashOut)
        {
            npc.SetState(NpcStates.WantCashOut);
            return;
        }
        npc.SetTarget(GetRandomPosition());
    }
}