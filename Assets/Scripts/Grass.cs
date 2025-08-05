using UnityEngine;

public class Grass : MonoBehaviour, IGrass
{
    void OnTriggerEnter(Collider other) {
        GameEvents.InvokeGrassTriggerEntered(this);
    }

    void OnTriggerExit(Collider other)
    {
        GameEvents.InvokeGrassTriggerExited(this);
    }
}