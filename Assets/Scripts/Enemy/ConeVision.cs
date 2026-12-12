using UnityEngine;
using UnityEngine.Events;

public class ConeVision : MonoBehaviour
{
    [SerializeField] private LayerMask LayerMask;

    public bool IsPlayerInSight { get; private set; } = false;
    
    private Collider2D collider;
    public bool isPlayerInCone = false;
    private GameObject player;
    public bool isAttactCone = false;

    void Awake()
    {
        collider = GetComponent<Collider2D>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void FixedUpdate()
    {
        if (isPlayerInCone)
        {
            if (!isAttactCone)
            {
                RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                player.transform.position - transform.position,
                Mathf.Infinity,
                LayerMask);

                IsPlayerInSight = hit.collider && hit.collider.CompareTag("Player");
            }
        }
    }

    public void SetDirection(Vector2 direction)
    {
        collider.transform.right = direction;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInCone = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInCone = false;
            IsPlayerInSight = false;
        }
    }
}
