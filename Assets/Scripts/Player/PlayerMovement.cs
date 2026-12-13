using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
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
            WeaponHolder.instance.DropItem();
            animator.SetTrigger("Dodge");
        }

        if (isDodging)
        {
            dodgeTimer += Time.deltaTime;
            if (dodgeTimer >= slideTime)
            {
                rb.linearVelocity = Vector2.zero;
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
}
