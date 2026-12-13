using System.Security.Cryptography;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AI;

[AutoStaticsCleanup]
public partial class EnemyMovement : MonoBehaviour
{
    public enum MovementGoal
    {
        None,
        Random,
        Random_plus_heat,
        Patrol
    }


    [SerializeField] public MovementGoal movement = MovementGoal.None;
    [SerializeField] private HeatingRoom heat = null;
    [SerializeField] private float chaseTimeout = 5f;
    [SerializeField] private float fireChaseTimeout = 1f;  // to kurwa jest przeklęte
    [SerializeField] private float chaseOvershootDistance = 10f;
    [SerializeField] private float randomMoveRadius = 5f;
    [SerializeField] private float coneRotationSpeed = 10f;
    [SerializeField] private LayerMask layerMaskObstacle;
    [SerializeField] private AudioSource notifiedSound;
    [SerializeField] private AudioSource walkingSound;
    [SerializeField] private float radiusOfHearing = 10f;
    private static float walkSoundPlayedTime = 0f;

    private ConeVision coneVision;
    private NavMeshAgent agent;
    private GameObject player;
    private PlayerDie playerDie;
    [SerializeField] private RoadGen road;
    private int road_id;

    private Vector2 randomDestination;
    private Vector2 lastKnownPlayerPosition;
    private Vector2 lastPlayerPositionExtended;
    private float chaseTimer = 0f;

    [SerializeField] private GameObject targetDebug;
    private ConeVision attackCone;
    [SerializeField] private float attackTimer = 0f;
    [SerializeField] private float attackTimeout = 1f;
    [SerializeField] private float attackForce = 15f;
    [SerializeField] private float grabbingTime = 0.5f;
    

    [SerializeField] private float layingTimer = 0f;
    [SerializeField] private float layingTimeout = 1.5f;

    [SerializeField] private Animator anim;
    public bool isGrabbing = false;
    public bool isInSnow = false;
    private bool isForceAdded = false;
    
    private Rigidbody2D rb;
    
    public GameObject enemySprite;

    [SerializeField] private GameObject enemyBodyOnGround;

    [SerializeField] private GameObject enemyBodyFalling;

    [SerializeField] private Transform coneRotation;
    // [SerializeField] private GameObject touchHitbox;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        if (agent == null) { Debug.LogError("NavMeshAgent component not found."); }
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        
        ConeVision[] cones = GetComponentsInChildren<ConeVision>();
        attackCone = null;
        coneVision = null;
        //coneVision = GetComponentsInChildren<ConeVision>();
        foreach (ConeVision cone in cones)
        {
            if (cone.isAttactCone)
            {
                attackCone = cone;
            }
            else
            {
                coneVision = cone;
            }
        }
        if (attackCone == null) { Debug.LogError("AttackCone component not found in children."); }
        if (coneVision == null) { Debug.LogError("ConeVision component not found in children."); }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        // player = PlayerMovement.instance.gameObject;
        playerDie = player.GetComponent<PlayerDie>();

        if(movement == MovementGoal.Random)
        {
            InvokeRepeating(nameof(RandomDestination), 0f, 5f);
        }

        if (movement == MovementGoal.Random_plus_heat)
        {
            InvokeRepeating(nameof(RandomPlusHeatDestination), 0f, 2f);
            heat_happy = Random.Range(0.0f, 10.0f);
        }
        if (movement == MovementGoal.Patrol)
        {
            InvokeRepeating(nameof(PatrolDestination), 0f, 0.5f);
            road_id = road.get_new_id();
            Debug.Log("moje id:" + road_id.ToString());
            road.road_users.Add(this);
        }


    }

    void FixedUpdate()
    {
        anim.SetFloat("Speed", agent.velocity.magnitude);
        bool is_attacking = attackTimer > attackTimeout;
        if (!is_attacking)
        {
            if (movement == MovementGoal.Random_plus_heat)
            {
                if ((heat.transform.position - this.transform.position).magnitude < 3.0)
                {
                    UpdateWhenInHeat();
                }
            }


            chaseTimer = Mathf.Max(0f, chaseTimer - Time.fixedDeltaTime);
            Vector2 lookDirection;
            if (coneVision.IsPlayerInSight)
            {
                lookDirection = (player.transform.position - transform.position).normalized;
                if (chaseTimer <= 0f && !notifiedSound.isPlaying) notifiedSound.Play(); 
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

            Vector2 newConeDirection = Vector2.Lerp(coneVision.transform.right, lookDirection, Time.fixedDeltaTime * coneRotationSpeed);
            coneVision.SetDirection(newConeDirection);

            if (agent.velocity.magnitude > 0f)
            {
                Vector2 newDirection = Vector2.Lerp(coneVision.transform.right, agent.velocity.normalized, Time.fixedDeltaTime * coneRotationSpeed);
                attackCone.SetDirection(newDirection);
            }
            attackCone.gameObject.SetActive(false);
            attackTimer = coneVision.IsPlayerInSight ? attackTimer +Time.deltaTime : 0f;
            layingTimer = 0.0f;
            isForceAdded = false;
            enemySprite.SetActive(true);
            // touchHitbox.SetActive(true);
            
        }
        if (is_attacking)
        {
            Attack();
        }
        HandleWalkAudio(is_attacking);
    }

    void Die()
    {
        if (isInSnow)
        {
            Instantiate(enemyBodyOnGround, transform.position, coneRotation.rotation);
        }
        else
        {
            Instantiate(enemyBodyFalling, transform.position, coneRotation.rotation);
        }
        Destroy(this.gameObject);
    }

    void Attack()
    {
        
        if (layingTimer > grabbingTime)
        {
            isInSnow = true;
            rb.linearVelocity = Vector2.zero;
        }
        if(layingTimer > layingTimeout)
        {
            isGrabbing = false;
            isInSnow = false;
            agent.enabled = true;
            layingTimer = 0.0f;
            attackTimer = 0.0f;
            anim.SetBool("isAttacking", false);
            isForceAdded = false;
            
        }
        else
        {
            agent.enabled = false;
            layingTimer += Time.deltaTime;
            attackCone.gameObject.SetActive(true);
            isGrabbing = true;
            anim.SetBool("isAttacking", true);
            if(isForceAdded == false)
            {
                isForceAdded = true;
                Vector2 rotationTowardsPlayer = (player.transform.position - transform.position).normalized;
                rb.AddForce(rotationTowardsPlayer * attackForce, ForceMode2D.Impulse);
            }
            
        }
        // attackCone.gameObject.GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, layingTimer / attackAni);
        // // touchHitbox.SetActive(true);
        // if (layingTimer > attackAni)
        // {
            // attackCone.gameObject.GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 1.0f, 0.2f);
            //
            // anim.SetBool("isAttacking", true);
            // // Quaternion rotationTowardsPlayer = Quaternion.LookRotation(Vector2.right, player.transform.position - transform.position);
            // rb.AddForce(rotationTowardsPlayer * attackForce, ForceMode2D.Impulse);
            // enemySprite.SetActive(false);
            // if (!isAttackDone)
            // {
            //     isAttackDone = true;
            //
            // }
        // }
        // if (layingTimer > layingTimeout)
        // {
        //     if (coneVision.isPlayerInCone && WeaponHolder.instance.holdingType == PickableItem.Type.AXE)
        //     {
        //         Destroy(gameObject);
        //         WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
        //     }
        //     //playerDie.die();
        //     attackTimer = 0.0f;
        // }
    }
    

    public void OnNoiseHeard(Vector2 noisePosition)
    {
        //Debug.Log("Noise heard at position: " + noisePosition);
        lastPlayerPositionExtended = noisePosition;
        if (chaseTimer <= 0f && !notifiedSound.isPlaying) notifiedSound.Play(); 
        chaseTimer = chaseTimeout;
    }
    public void OnFireSeen(Vector2 noisePosition)
    {
        Debug.Log("FIREEEEEEE " + noisePosition);
        lastPlayerPositionExtended = noisePosition;
        // if (chaseTimer <= 0f && !notifiedSound.isPlaying) notifiedSound.Play(); 
        chaseTimer = 30f;
    }

    private void RandomDestination()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 newDestination = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius;
        randomDestination = newDestination;
    }
    public int road_point = 0;
    float road_diff = 1.0f;
    float road_time = 0.0f;
    bool patrol_free_time = true;
    public bool loop = true;
    private void PatrolDestination() 
    {
        float delta = 0.5f;
        road_time += delta;
        if (road_diff<road_time)
        {
            if(road_point + 1 < road.transform.childCount)
            {
                if (patrol_free_time)
                {
                    randomDestination = road.get_point(road_id, road_point + 1);
                    road_diff = road.distance(road_point) / 3.0f;
                    road_time = 0.0f;
                    road_point += 1;
                    patrol_free_time = false;
                    Debug.Log(road_id.ToString() + " " + road_point.ToString() + " GOING TO " + randomDestination.ToString());
                }
                    
            }
            else
            {
                if (loop) {

                    road_point = 0;
                    randomDestination = road.get_point(road_id, 0);
                    patrol_free_time = false;
                    road_time = 0.0f;
                    road_diff = 45.0f;
                }

                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                randomDestination = road.get_point(road_id, road_point) + 0.5f *new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius;
            }
            
        }
        else
        {
            if (!patrol_free_time)
            {
                randomDestination = road.get_point(road_id, road_point);
                if(((new Vector2(randomDestination.x, randomDestination.y) - randomDestination).magnitude) < 0.1f)
                {
                    patrol_free_time = true;
                }
            }
            else
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                randomDestination = road.get_point(road_id, road_point)+ 0.5f * new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius;
            }

        }
        //randomDestination = road.get_point(road_id, 1); ;
        //Debug.Log(road_id.ToString() + " "+road_point.ToString() + " GOING TO " + randomDestination.ToString());
    }

    public float heat_happy = 10.0f;
    public bool exploring = true;
  
    private void RandomPlusHeatDestination()
    {
        if (exploring)
        {
            heat_happy -= 3.0f;
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            Vector2 newDestination = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * randomMoveRadius *2.0f;
            randomDestination = newDestination;
            if (heat_happy<=0.0)
            {
                exploring = false;
            }
        }
        else
        {
            randomDestination = heat.transform.position;
            if (Random.Range(0, 5) + heat_happy > 10.0f)
            {
                exploring = true;
            }
        }
    }

    private void UpdateWhenInHeat()
    {
        heat_happy += Time.deltaTime;
    }

    private void HandleWalkAudio(bool isAttaking)
    {
        walkingSound.volume = 1 - Mathf.Clamp01(Vector2.Distance(transform.position, player.transform.position) / radiusOfHearing);
        if (!isAttaking && agent.velocity.magnitude > 0.1f)
        {
            if (!walkingSound.isPlaying && Time.time - walkSoundPlayedTime > 0.1f)
            {
                walkingSound.Play();
                walkSoundPlayedTime = Time.time;
            }
        }
        else if (walkingSound.isPlaying)
        {
            walkingSound.Stop();
        }
    }


    void OnDrawGizmosSelected()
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Axe"))
        {
            Die();
            WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
        }
    }
}
