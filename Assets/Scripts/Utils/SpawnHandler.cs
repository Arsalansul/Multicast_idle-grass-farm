using System.Collections.Generic;
using UnityEngine;

public static class SpawnHandler
{
    public static List<GameObject> SpawnObjectsNotCollided(GameObject prefab, int count, LayerMask mask, Transform parent, Vector2 fieldSize)
    {
        var collider = prefab.GetComponent<Collider>();
        var resultList = new List<GameObject>();
        
        for (int i = 0; i < count; i++)
        {
            var maxAttempts = 10;
            var currentAttempt = 0;
            var spawnPosition = Vector3.zero;
            var foundValidPosition = false;

            while (currentAttempt < maxAttempts && !foundValidPosition)
            {
                spawnPosition = GetRandomPosition(fieldSize);
                if (collider is BoxCollider boxCollider && CheckBoxColliderPositionForCollision(spawnPosition, boxCollider.size, resultList, mask) ||
                    collider is CapsuleCollider capsuleCollider && CheckCapsuleColliderPositionForCollision(spawnPosition, capsuleCollider.radius, resultList, mask))
                {
                    foundValidPosition = true;
                }
                currentAttempt++;
            }

            if (foundValidPosition)
            {
                var grass = Object.Instantiate(prefab, parent);
                grass.transform.position = spawnPosition;
                resultList.Add(grass);
            }
            else
            {
                Debug.LogWarning("Could not find a valid spawn position after " + maxAttempts + " attempts.");
            }
        }
        
        return resultList;
    }
    
    private static bool CheckBoxColliderPositionForCollision(Vector3 spawnPosition, Vector3 colliderSize, List<GameObject> existObjects, LayerMask mask)
    {
        var result = false;
        if (!Physics.CheckBox(spawnPosition, colliderSize, Quaternion.identity, mask))
        {
            foreach (var go in existObjects)
            {
                if ((spawnPosition - go.transform.position).magnitude < colliderSize.magnitude)
                {
                    return false;
                }
            }
            result = true;
        }
        return result;
    }
    
    private static bool CheckCapsuleColliderPositionForCollision(Vector3 spawnPosition, float radius, List<GameObject> existObjects, LayerMask mask)
    {
        var result = false;
        if (!Physics.CheckCapsule(spawnPosition, spawnPosition, radius, mask))
        {
            foreach (var go in existObjects)
            {
                if ((spawnPosition - go.transform.position).magnitude < radius)
                {
                    return false;
                }
            }
            result = true;
        }
        return result;
    }

    private static Vector3 GetRandomPosition(Vector2 fieldSize)
    {
        return new Vector3(Random.Range(-fieldSize.x / 2, fieldSize.x / 2), 0, Random.Range(-fieldSize.y / 2, fieldSize.y / 2));
    }
}