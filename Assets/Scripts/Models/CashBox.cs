using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CashBox : MonoBehaviour
{
    [SerializeField] private Transform queueStartPosition;
    
    private Queue<ICharacter> queue;
    private ICharacter playerInQueue;
    private Collider playerCollider;
    
    public bool IsPlayerInQueue => playerInQueue != null;
    public bool IsNextInQueueIsPlayer => queue.Peek() == playerInQueue;
    
    private void Start()
    {
        queue = new Queue<ICharacter>();
        GameEvents.OnGrassCashOut += OnGrassCashOut;
    }

    private void OnDestroy()
    {
        GameEvents.OnGrassCashOut -= OnGrassCashOut;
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

    public void DequeueCharacter()
    {
        var character = queue.Dequeue();
        if (character == playerInQueue)
        {
            playerInQueue = null;
        }
        GameEvents.InvokeCashBoxCharacterLeaveLine(this, character);
    }

    public void EnqueuePlayer()
    {
        EnqueueCharacter(playerCollider.gameObject.GetComponent<ICharacter>());
    }

    private void OnGrassCashOut()
    {
        DequeueCharacter();
    }
}