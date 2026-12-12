using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float chaseTimeout = 5f;
    [SerializeField] private float chaseOvershootDistance = 10f;
    [SerializeField] private float randomMoveRadius = 5f;
    [SerializeField] private float coneRotationSpeed = 10f;
    [SerializeField] private LayerMask layerMaskObstacle;

    private ConeVision coneVision;
    private NavMeshAgent agent;
    private GameObject player;

    private Vector2 randomDestination;
    private Vector2 lastKnownPlayerPosition;
    private Vector2 lastPlayerPositionExtended;
    private float chaseTimer = 0f;


    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null) { Debug.LogError("NavMeshAgent component not found."); }
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        
        coneVision = GetComponentInChildren<ConeVision>();
        if (coneVision == null) { Debug.LogError("ConeVision component not found in children."); }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        InvokeRepeating(nameof(RandomDestination), 0f, 5f);
    }

    void FixedUpdate()
    {
        chaseTimer = Mathf.Max(0f, chaseTimer - Time.fixedDeltaTime);
        Vector2 lookDirection;
        if (coneVision.IsPlayerInSight)
        {
            lookDirection = (player.transform.position - transform.position).normalized;
            chaseTimer = chaseTimeout;
            lastKnownPlayerPosition = player.transform.position;
            agent.SetDestination(lastKnownPlayerPosition);
            lastPlayerPositionExtended = lastKnownPlayerPosition + (lastKnownPlayerPosition - (Vector2)transform.position).normalized * chaseOvershootDistance;
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position, 
                (lastPlayerPositionExtended - (Vector2)transform.position).normalized, 
                Vector2.Distance(transform.position, lastPlayerPositionExtended),
                layerMaskObstacle);
            if (hit.collider)
            {
                lastPlayerPositionExtended = hit.point;
            }
        }
        else if (chaseTimer > 0f)
        {
            agent.SetDestination(lastPlayerPositionExtended);
            lookDirection = (lastPlayerPositionExtended - (Vector2)transform.position).normalized;

        }
        else
        {
            agent.SetDestination(randomDestination);
            lookDirection = agent.velocity.magnitude > 0f ? agent.velocity.normalized : coneVision.transform.right;
        }

        Vector2 newDirection = Vector2.Lerp(coneVision.transform.right, lookDirection, Time.fixedDeltaTime * coneRotationSpeed);
        coneVision.SetDirection(newDirection);
    }

    public void OnNoiseHeard(Collider2D noiseCollider)
    {
        Debug.Log("Noise heard at position: " + noiseCollider.transform.position);
        lastPlayerPositionExtended = noiseCollider.transform.position;
        chaseTimer = chaseTimeout;
    }

    private void RandomDestination()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 newDestination = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius;
        randomDestination = newDestination;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, lastPlayerPositionExtended);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, randomDestination);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, lastKnownPlayerPosition);

        Gizmos.color = chaseTimer > 0f ? Color.red : Color.green;
        Gizmos.DrawCube(transform.position, Vector3.one);
    }
}
