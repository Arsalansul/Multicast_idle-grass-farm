using System.Collections.Generic;
using UnityEngine;

public class GrassManager
{
    private GrassConfig config;

    private List<GameObject> grassList;
    private Vector2 fieldSize;
    
    public GrassManager(Vector2 fieldSize)
    {
        config = ConfigManager.Instance.GetGrassConfig();
        GameEvents.OnGrassDestroyed += OnGrassDestroyed;
        GameEvents.OnGrassMowing += OnGrassMowing;
        this.fieldSize = fieldSize;
        SpawnGrass();
    }
    
    public void Unsubscribe()
    {
        GameEvents.OnGrassDestroyed -= OnGrassDestroyed;
        GameEvents.OnGrassMowing -= OnGrassMowing;
    }

    private void OnGrassMowing(IGrass grass, int damage)
    {
        var minValue = Mathf.Min(grass.Amount, damage);
        grass.OnMowing(minValue);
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