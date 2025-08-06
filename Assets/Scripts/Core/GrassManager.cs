using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GrassManager
{
    private GrassConfig config;

    private List<GameObject> grassList;
    private Vector2 fieldSize;
    
    public GrassManager(Vector2 fieldSize)
    {
        config = ConfigManager.Instance.GetGrassConfig();
        GameEvents.OnGrassDestroyed += OnGrassDestroyed;
        this.fieldSize = fieldSize;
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
        var mask = LayerMask.GetMask("Default");
        
        grassList = SpawnHandler.SpawnObjectsNotCollided(grassPrefab, config.GrassBunchesCount, mask, grassParent.transform, fieldSize);

        foreach (var grass in grassList)
        {
            grass.GetComponent<IGrass>().SetAmount(config.GrassAmountInBrunch);
        }
    }

    private void OnGrassDestroyed(IGrass grass)
    {
        grassList.Remove((grass as MonoBehaviour).gameObject);
        Object.Destroy((grass as MonoBehaviour).gameObject);
    }
}