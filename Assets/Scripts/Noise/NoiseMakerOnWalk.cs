using UnityEngine;
using System.Collections.Generic;

public class NoiseMakerOnWalk : NoiseMaker
{
    [SerializeField] private ParticleSystem noiseParticleSystemPrefab;
    private Dictionary<Collider2D, NoiseEmitter> noiseEmitters = new();

    protected override void Awake()
    {
        base.Awake();
        bool success = TryGetComponent(out Collider2D collider);
        collider.excludeLayers = ~collider.includeLayers;
        if (!success)
        {
            Debug.LogError("NoiseMaker requires a Collider2D component.");
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!noiseEmitters.ContainsKey(other))
        {
            ParticleSystem noiseParticleSystem = Instantiate(noiseParticleSystemPrefab, other.transform);
            var main = noiseParticleSystem.main;
            main.startSpeed = noiseRadius * 4f;
            noiseEmitters.Add(other, new NoiseEmitter(noiseParticleSystem, other.transform.position));
        }

        NoiseEmitter emitter = noiseEmitters[other];
        if (emitter.previousPosition != other.transform.position)
        {
            NotifyEnemies(other.transform.position);
            emitter.previousPosition = other.transform.position;
            emitter.particleSystem.Play();
        }
        else
        {
            emitter.particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (noiseEmitters.TryGetValue(other, out NoiseEmitter noiseEmitter))
        {
            Destroy(noiseEmitter.particleSystem.gameObject);
            noiseEmitters.Remove(other);
        }
    }

    private class NoiseEmitter
    {
        public ParticleSystem particleSystem;
        public Vector3 previousPosition;

        public NoiseEmitter(ParticleSystem particleSystem, Vector3 previousPosition)
        {
            this.particleSystem = particleSystem;
            this.previousPosition = previousPosition;
        }
    }
}
