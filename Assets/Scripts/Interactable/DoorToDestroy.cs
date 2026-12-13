using System.Collections;
using UnityEngine;

public class DoorToDestroy : IInteractable
{
    private Collider2D doorCollider;
    private SpriteRenderer doorSpriteRenderer;
    private NoiseMakerOneShot noiseMaker;

    void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        doorSpriteRenderer = GetComponent<SpriteRenderer>();
        noiseMaker = GetComponentInChildren<NoiseMakerOneShot>();
    }

    protected override void Interact()
    {
        if (WeaponHolder.instance.holdingType == PickableItem.Type.AXE)
        {
            doorCollider.enabled = false;
            doorSpriteRenderer.enabled = false;

            noiseMaker.MakeNoise(transform.position);
            StartCoroutine(DestroyDoorAfterDelay());
        }
    }

    private IEnumerator DestroyDoorAfterDelay()
    {
        yield return new WaitWhile(() => noiseMaker.noiseParticleSystem.IsAlive(true));
        // yield return new WaitForSeconds(0.15f);
            // WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
        
        Destroy(gameObject);
    }
}
