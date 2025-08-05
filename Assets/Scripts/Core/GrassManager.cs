using UnityEngine;

public class GrassManager : MonoBehaviour
{
    [SerializeField] private GameObject grassPrefab;
    [SerializeField] private int grassAmount;

    public void SpawnGrass()
    {
        for (int i = 0; i < grassAmount; i++)
        {
            var grass = Instantiate(grassPrefab, transform);
            grass.transform.position = GetRandomPosition();
        }
    }

    private Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));
    }
}