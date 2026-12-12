using System.Collections.Generic;
using UnityEngine;

public class NoiseMaker : MonoBehaviour
{
    [SerializeField] private float noiseRadius = 5f;
    [SerializeField] private ParticleSystem noiseParticleSystemPrefab;
    private Collider2D[] noiseListeners = new Collider2D[16];
    private ContactFilter2D contactFilter;
    private Dictionary<Collider2D, ParticleSystem> noiseEmitters = new();
    private Collider2D collider;

    void Awake()
    {
        bool success = TryGetComponent(out collider);
        if (!success)
        {
            Debug.LogError("NoiseMaker requires a Collider2D component.");
        }
        contactFilter = new ContactFilter2D()
        {
            useLayerMask = true,
            layerMask = LayerMask.GetMask("Enemy")
        };
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!noiseEmitters.ContainsKey(other))
        {
            ParticleSystem noiseParticleSystem = Instantiate(noiseParticleSystemPrefab, other.transform);
            var main = noiseParticleSystem.main;
            main.startSpeed = noiseRadius * 4f;
            noiseEmitters.Add(other, noiseParticleSystem);
        }

        int colCount = Physics2D.OverlapCircle(other.transform.position, noiseRadius, contactFilter, noiseListeners);
        for (int i = 0; i < colCount; i++)
        {
            if (noiseListeners[i].TryGetComponent(out EnemyMovement enemyMovement))
            {
                enemyMovement.OnNoiseHeard(other);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (noiseEmitters.TryGetValue(other, out ParticleSystem noiseParticleSystem))
        {
            Destroy(noiseParticleSystem.gameObject);
            noiseEmitters.Remove(other);
        }
    }
}
