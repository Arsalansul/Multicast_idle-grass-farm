using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CashBox : MonoBehaviour
{
    [SerializeField] private Transform queueStartPosition;
    
    private Queue<ICharacter> queue = new Queue<ICharacter>();
    private ICharacter playerInQueue;
    private Collider playerCollider;
    
    private Vector3 queueDirection = new Vector3(0, 0, 1);
    
    public bool IsPlayerInQueue => playerInQueue != null;
    public bool IsNextInQueueIsPlayer => queue?.Count > 0 && queue.Peek() == playerInQueue;
    public bool IsPlayerInRange => playerCollider != null;
    public Vector3 QueueDirection => queueDirection;
    public bool CanDequeue => timer >= timeToDequeue;
    
    private float timer = 0f;
    private float timeToDequeue = 10f;
    
    void Start()
    {
        GameEvents.OnGrassCashOut += OnGrassCashOut;
        GameEvents.OnCashBoxUIWantToQueue += OnCashBoxUIWantToQueue;
    }

    void Update()
    {
        if (queue.Count == 0 || IsNextInQueueIsPlayer) return;
        
        timer += Time.deltaTime;

        if (CanDequeue)
        {
            DequeueCharacter();
            timer = 0f;
        }
    }
    
    private void OnDestroy()
    {
        GameEvents.OnGrassCashOut -= OnGrassCashOut;
        GameEvents.OnCashBoxUIWantToQueue -= OnCashBoxUIWantToQueue;
    }

    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            playerCollider = other;
            GameEvents.InvokeCashBoxEntered(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerCollider = null;
            GameEvents.InvokeCashBoxExited(this);
        }
    }

    public void EnqueueCharacter(ICharacter character)
    {
        if ((character as MonoBehaviour).tag == "Player")
        {
            playerInQueue = character;
        }
        queue.Enqueue(character);
        GameEvents.InvokeCashBoxCharacterInLine(this, character);
    }

    public Vector3 GetQueuePosition()
    {
        return transform.position + queueDirection * queue.Count;
    }

    private void DequeueCharacter()
    {
        var character = queue.Dequeue();
        if (character == playerInQueue)
        {
            playerInQueue = null;
        }
        GameEvents.InvokeCashBoxCharacterLeaveLine(this, character);
    }

    private void OnGrassCashOut()
    {
        DequeueCharacter();
    }

    private void OnCashBoxUIWantToQueue(CashBox cashBox)
    {
        EnqueueCharacter(playerCollider?.gameObject.GetComponent<ICharacter>());
    }
}