using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
public partial class PlayerMovement : MonoBehaviour
{
    [SerializeField] private AudioSource footstepSound;
    [SerializeField] private AudioSource dodgeSound;
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    public InputAction moveAction;
    public InputAction dodgeAction;
    
    public Animator animator;
    
    public static PlayerMovement instance;
    public bool isEnabledToMove = true;
    
    public float dodgeDistance = 3.0f;
    public float getUpTime = 1.0f;
    public float slideTime = 0.5f;
    private float dodgeTimer = 0.0f;
    private PlayerHeat heat = null;
    public bool isDodging = false;
    //public InputControl dogeKey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
        dodgeAction = InputSystem.actions.FindAction("Jump");
        dodgeAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isEnabledToMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Movement();
        Dodge();
        HandleAudio();
    }

    void Movement()
    {
        if(isDodging)
        {
            return;
        }
        animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        rb.linearVelocity = (moveAction.ReadValue<Vector2>()).normalized * moveSpeed;
    }

    void Dodge()
    {
        if (dodgeAction.triggered && !isDodging)
        {
            isDodging = true;
            rb.AddForce(LookAtMouse.instance.transform.up * dodgeDistance, ForceMode2D.Impulse);
            animator.SetTrigger("Dodge");
            if (!dodgeSound.isPlaying) dodgeSound.Play();
        }

        if (isDodging)
        {
            dodgeTimer += Time.deltaTime;
            if (dodgeTimer >= slideTime)
            {
                rb.linearVelocity = Vector2.zero;
                WeaponHolder.instance.DropItem(7);
                Debug.Log("Dodged, isHeated: " + PlayerHeat.instance.IsHeated());
                if (!PlayerHeat.instance.IsHeated())
                {
                   PlayerHeat.instance.SetSnowDeltaTemp();
                }
            }
            if (dodgeTimer >= getUpTime)
            {
                PlayerHeat.instance.SetDefaultDeltaTemp();
                animator.SetTrigger("StandUp");
                isDodging = false;
                dodgeTimer = 0.0f;
            }
        }
        
    }

    private void HandleAudio()
    {
        if (!isEnabledToMove) return;
        else if (!isDodging && rb.linearVelocity.magnitude > 0.1f) { if (!footstepSound.isPlaying) footstepSound.Play(); }
        else { if (footstepSound.isPlaying) footstepSound.Stop(); }
    }
}
