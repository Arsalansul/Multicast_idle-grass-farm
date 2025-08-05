using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GrassManager
{
    private GrassConfig config;

    public GrassManager()
    {
        config = ConfigManager.Instance.GetGrassConfig();
        GameEvents.OnGrassDestroyed += OnGrassDestroyed;
        SpawnGrass();
    }
    
    public void OnDestroy()
    {
        GameEvents.OnGrassDestroyed -= OnGrassDestroyed;
    }

    public void OnGrassMowing(IGrass grass, int value)
    {
        grass.OnMowing(value);
    }

    private void SpawnGrass()
    {
        var grassPrefab = config.GrassPrefab;
        var grassParent = new GameObject("GrassParent");
        for (int i = 0; i < config.GrassBunchesCount; i++)
        {
            var grass = Object.Instantiate(grassPrefab, grassParent.transform);
            grass.transform.position = GetRandomPosition();
            grass.GetComponent<IGrass>().SetAmount(config.GrassAmountInBrunch);
        }
    }

    private Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(-config.FieldSize.x / 2, config.FieldSize.x / 2), 0, Random.Range(-config.FieldSize.y / 2, config.FieldSize.y / 2));
    }

    private void OnGrassDestroyed(IGrass grass)
    {
        Object.Destroy((grass as MonoBehaviour).gameObject);
    }
}