using System.Collections;
using UnityEngine;

public class NoiseMakerOneShot : NoiseMaker
{
    private ParticleSystem noiseParticleSystem;

    protected override void Awake()
    {
        base.Awake();
        noiseParticleSystem = GetComponent<ParticleSystem>();
        noiseParticleSystem.Stop();
        var main = noiseParticleSystem.main;
        main.startSpeed = noiseRadius * 4f;
        main.loop = false;
    }

    public void MakeNoise(Vector2 position)
    {
        NotifyEnemies(position);
        noiseParticleSystem.Play();
    }
}
