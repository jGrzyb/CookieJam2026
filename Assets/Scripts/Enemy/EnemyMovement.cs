using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float chaseTimeout = 5f;
    [SerializeField] private float randomMoveRadius = 5f;

    private ConeVision coneVision;
    private NavMeshAgent agent;

    private MovementState currentState = MovementState.Random;
    private GameObject player;
    private Coroutine chaseTimeoutCoroutine;

    private Vector2 randomDestination;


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
            agent.SetDestination(player.transform.position);
        }
    }

    private void OnPlayerInSightChanged(bool isInSight)
    {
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
        Chase
    }
}
