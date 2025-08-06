using UnityEngine;

public class CashBox : MonoBehaviour, ICashBox
{
    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeCashBoxEntered(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeCashBoxExited(this);
        }
    }
}