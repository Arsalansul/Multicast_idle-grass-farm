using System.Collections;
using UnityEngine;

public class ParticlesController : MonoBehaviour
{
    void Start()
    {
        GameEvents.OnStartMowing += OnGrassMowing;
    }

    private void OnDestroy()
    {
        GameEvents.OnStartMowing -= OnGrassMowing;
    }

    private void OnGrassMowing(IGrass grass, float time)
    {
        StartCoroutine(PlayGrassParticles((grass as MonoBehaviour).transform.position, time));
    }

    private IEnumerator PlayGrassParticles(Vector3 position, float time)
    {
        yield return new WaitForSeconds(time * 0.75f);
        var particle = PoolManager.Instance.GetGrassParticlesFromPool();
        particle.transform.position = position;
        particle.Play();
        yield return new WaitForSeconds(1);
        PoolManager.Instance.ReturnGrassParticlesToPool(particle);
    }
}