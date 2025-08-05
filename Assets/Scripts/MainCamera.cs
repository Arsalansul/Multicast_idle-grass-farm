using UnityEngine;

public class MainCamera : MonoBehaviour, ICamera
{
    [SerializeField] private Camera camera;

    private Transform target;

    void LateUpdate()
    {
        camera.transform.position = new Vector3(target.position.x, target.position.y, target.position.z) + Vector3.up * 10;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }
}