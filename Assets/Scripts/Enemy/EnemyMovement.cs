using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float chaseTimeout = 5f;
    [SerializeField] private float chaseOvershootDistance = 20f;
    [SerializeField] private float randomMoveRadius = 5f;
    [SerializeField] private LayerMask layerMaskChase;

    private ConeVision coneVision;
    private NavMeshAgent agent;

    private MovementState currentState = MovementState.Random;
    private GameObject player;
    private Coroutine chaseTimeoutCoroutine;

    private Vector2 randomDestination;
    private Vector2 lastKnownPlayerPosition;
    private bool isPlayerInSight;

    [SerializeField] private GameObject targetDebug;
    [SerializeField] private Collider2D attackCone;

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
        coneVision.onPlayerInSightChanged.AddListener(OnPlayerInSightChanged);
        InvokeRepeating(nameof(RandomDestination), 0f, 5f);
    }

    void FixedUpdate()
    {
        if (isPlayerInSight)
        {
            lastKnownPlayerPosition = player.transform.position;
        }

        switch (currentState)
        {
            case MovementState.Random:
                MoveRandomly();
                break;
            case MovementState.Chase:
                MoveChase();
                break;
        }
        if (agent.velocity.magnitude > 0f)
        {
            Vector2 newDirection = Vector2.Lerp(coneVision.transform.right, agent.velocity.normalized, Time.fixedDeltaTime * 5f);
            coneVision.SetDirection(newDirection);
        }
    }

    private void MoveRandomly()
    {
        agent.SetDestination(randomDestination);
    }

    private void MoveChase()
    {
        if (player != null)
        {
            agent.SetDestination(lastKnownPlayerPosition);
        }
    }

    private void OnPlayerInSightChanged(bool isInSight)
    {
        isPlayerInSight = isInSight;
        if (isInSight)
        {
            currentState = MovementState.Chase;
            if (chaseTimeoutCoroutine != null)
            {
                StopCoroutine(chaseTimeoutCoroutine);
                chaseTimeoutCoroutine = null;
            }
        }
        else
        {
            chaseTimeoutCoroutine = StartCoroutine(ChaseTimeoutCoroutine());
            Vector2 lastPlayerPositionExtended = lastKnownPlayerPosition + (lastKnownPlayerPosition - (Vector2)transform.position).normalized * chaseOvershootDistance;
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position, 
                (lastPlayerPositionExtended - (Vector2)transform.position).normalized, 
                Vector2.Distance(transform.position, lastPlayerPositionExtended),
                layerMaskChase);
            if (hit.collider)
            {
                lastPlayerPositionExtended = hit.point;
            }
            agent.SetDestination(lastPlayerPositionExtended);
        }
    }

    private IEnumerator ChaseTimeoutCoroutine()
    {
        yield return new WaitForSeconds(chaseTimeout);
        currentState = MovementState.Random;
    }

    private void RandomDestination()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 newDestination = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius;
        randomDestination = newDestination;
    }

    private enum MovementState
    {
        Random,
        Chase,
        Attack,
        
    }
}
