using UnityEngine;

public class DoorToOpen : MonoBehaviour
{
    private NoiseMakerOneShot noiseMaker;
    private Rigidbody2D doorRigidbody;

    void Awake()
    {
        doorRigidbody = GetComponent<Rigidbody2D>();
        noiseMaker = GetComponentInChildren<NoiseMakerOneShot>();
    }

    void FixedUpdate()
    {
        if (Mathf.Abs(doorRigidbody.angularVelocity) > 20f)
        {
            noiseMaker.MakeNoise(transform.position);
        }
    }
}
