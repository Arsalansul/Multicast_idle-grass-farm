using System;
using UnityEngine;

public class NPC : MonoBehaviour, ICharacter
{
    [SerializeField] private Animator animator;
    
    private NpcStates npcState;
    private Vector3 targetPoint;
    private float moveSpeed;
    
    public event Action<NPC> OnTargeted;
    
    void Start()
    {
        SetState(NpcStates.Roaming);
    }

    void Update()
    {
        if ((targetPoint - transform.position).magnitude < 0.1f)
        {
            targetPoint = Vector3.up;
            OnTargeted?.Invoke(this);
        }
        
        if (targetPoint != Vector3.up)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), true);
            Move(targetPoint - transform.position);
            Rotate(targetPoint - transform.position);
            return;
        }

        animator.SetBool(AnimatorParams.walk.ToString(), false);
    }

    public void Initialize(float speed, Vector3 target)
    {
        moveSpeed = speed;
        SetTarget(target);
    }
    
    public void Move(Vector3 moveDirection)
    {
        moveDirection.y = 0;
        transform.position += moveDirection.normalized * moveSpeed * Time.deltaTime;
    }

    public void Rotate(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }

    public void SetTarget(Vector3 target)
    {
        targetPoint = target;
    }

    private void Roaming()
    {
        
    }

    private void SetState(NpcStates state)
    {
        npcState = state;

        switch (npcState)
        {
            case NpcStates.Roaming:
                Roaming();
                break;
            case NpcStates.InLine:
                break;
            case NpcStates.WantCashOut:
                break;
            default:
                Debug.LogError($"Invalid npc state {state}");
                break;
        }
    }
}