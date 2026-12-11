using UnityEngine;
using UnityEngine.Events;

public class ConeVision : MonoBehaviour
{
    private Collider2D collider;
    public UnityEvent<GameObject> onPlayerDetected;
    void Awake()
    {
        collider = GetComponent<Collider2D>();
    }

    public void setDirection(Vector2 direction)
    {
        collider.transform.right = direction;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            onPlayerDetected.Invoke(other.gameObject);
        }
    }
}
