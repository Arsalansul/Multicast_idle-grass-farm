using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    
    [System.Serializable]
    public class GrassParticlesConfig
    {
        public ParticleSystem prefab;
        public int initialSize = 10;
    }
    
    [SerializeField] private GrassParticlesConfig grassParticlesConfig;
    
    private ObjectPool<Grass> grassPool;
    private ObjectPool<ParticleSystem> grassParticlesPool;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializePools();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializePools()
    {
        var grassParticlesPoolParent = new GameObject(grassParticlesConfig.prefab.name + "Pool");
        grassParticlesPoolParent.transform.SetParent(transform);
        grassParticlesPool = new ObjectPool<ParticleSystem>(grassParticlesConfig.prefab, grassParticlesPoolParent.transform, grassParticlesConfig.initialSize);
    }

    public ParticleSystem GetGrassParticlesFromPool()
    {
        return grassParticlesPool.Get();
    }
    
    public void ReturnGrassParticlesToPool(ParticleSystem particle)
    {
        grassParticlesPool.Return(particle);
    }
} 