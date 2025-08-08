using System.Collections.Generic;
using UnityEngine;

public class Scythe : MonoBehaviour
{
    [SerializeField] private SphereCollider sphereCollider;

    private int damageLevel;
    private int rangeLevel;
    private int angleLevel;
    
    private HashSet<Collider> grasses;

    public int Damage => damageLevel + 1;
    public float Range => rangeLevel + 1;
    public float Angle => angleLevel + 30;
    
    private void Start()
    {
        grasses = new HashSet<Collider>();
        GameEvents.OnGrassDestroyed += OnGrassDestroyed;
    }

    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Grass")
        {
            grasses.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Grass")
        {
            grasses.Remove(other);
        }
    }
    
    void OnDestroy()
    {
        GameEvents.OnGrassDestroyed -= OnGrassDestroyed;
    }

    public void SetRangeLevel(int rangeLevel)
    {
        this.rangeLevel = rangeLevel;
        sphereCollider.radius = Range;
    }

    public void SetAngleLevel(int angleLevel)
    {
        this.angleLevel = angleLevel;
    }

    public void SetDamageLevel(int damageLevel)
    {
        this.damageLevel = damageLevel;
    }
    
    public HashSet<Collider> SelectInCone()
    {
        var objectsInCone = new HashSet<Collider>();

        var cosAngleThreshold = Mathf.Cos(Angle / 2 * Mathf.Deg2Rad);

        foreach (var grass in grasses)
        {
            var toObj = grass.transform.position - transform.position;
            var distance = toObj.magnitude;
            
            // если, объект под нами
            if (distance < (grass as BoxCollider).size.magnitude / 2)
            {
                objectsInCone.Add(grass);
                continue;
            }
            float dotProduct = Vector3.Dot(transform.forward, toObj.normalized);

            // Проверяем, что объект находится внутри угла конуса
            if (dotProduct > cosAngleThreshold)
            {
                objectsInCone.Add(grass);
            }
        }

        return objectsInCone;
    }

    private void OnGrassDestroyed(IGrass grass)
    {
         grasses.Remove((grass as MonoBehaviour).GetComponent<Collider>());
    }
}