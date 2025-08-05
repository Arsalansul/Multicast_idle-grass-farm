using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private CameraMain camera;
    [SerializeField] private GrassManager grassManager;

    void Start()
    {
        camera.SetTarget(player.transform);
        grassManager.SpawnGrass();
    }
}