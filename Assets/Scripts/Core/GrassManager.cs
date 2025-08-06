using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GrassManager
{
    private GrassConfig config;

    private List<GameObject> grassList = new List<GameObject>();
    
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
        var grassColliderSize = grassPrefab.GetComponent<BoxCollider>().size;
        var grassParent = new GameObject("GrassParent");
        var mask = LayerMask.GetMask("Default");
        
        for (int i = 0; i < config.GrassBunchesCount; i++)
        {
            var maxAttempts = 10;
            var currentAttempt = 0;
            var spawnPosition = Vector3.zero;
            var foundValidPosition = false;

            while (currentAttempt < maxAttempts && !foundValidPosition)
            {
                spawnPosition = GetRandomPosition();
                if (CheckSpawnGrassPosition(spawnPosition, grassColliderSize, mask))
                {
                    foundValidPosition = true;
                }
                currentAttempt++;
            }

            if (foundValidPosition)
            {
                var grass = Object.Instantiate(grassPrefab, grassParent.transform);
                grass.transform.position = spawnPosition;
                grass.GetComponent<IGrass>().SetAmount(config.GrassAmountInBrunch);
                grassList.Add(grass);
            }
            else
            {
                Debug.LogWarning("Could not find a valid spawn position after " + maxAttempts + " attempts.");
            }
        }
    }

    private Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(-config.FieldSize.x / 2, config.FieldSize.x / 2), 0, Random.Range(-config.FieldSize.y / 2, config.FieldSize.y / 2));
    }

    private bool CheckSpawnGrassPosition(Vector3 spawnPosition, Vector3 grassColliderSize, LayerMask mask)
    {
        var result = false;
        if (!Physics.CheckBox(spawnPosition, grassColliderSize, Quaternion.identity, mask))
        {
            foreach (var grass in grassList)
            {
                if ((spawnPosition - grass.transform.position).magnitude < grassColliderSize.magnitude)
                {
                    return false;
                }
            }
            result = true;
        }
        return result;
    }

    private void OnGrassDestroyed(IGrass grass)
    {
        grassList.Remove((grass as MonoBehaviour).gameObject);
        Object.Destroy((grass as MonoBehaviour).gameObject);
    }
}