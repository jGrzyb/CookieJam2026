using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    public InputAction moveAction;
    
    public Animator animator;
    
    public static Transform playerTransform;

    public float dogeEnergy = 1.0f;
    public float maxDogeEnergy = 1.0f;
    public float dogeDistance = 3.0f;
    public float dogeRefill = 3.0f;
    private PlayerHeat heat = null;
    //public InputControl dogeKey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
        heat = GetComponent<PlayerHeat>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Dodge();
    }

    void Movement()
    {
        animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        rb.linearVelocity = (moveAction.ReadValue<Vector2>()).normalized * moveSpeed;
    }

    void Dodge()
    {
        
        // to doge guard attack
        dogeEnergy = Mathf.Min(dogeEnergy + Time.deltaTime * dogeRefill, maxDogeEnergy);
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()); mousePos.z = 0.0f;
        Vector3 transformPos = transform.position;
        Vector3 direction = (mousePos - transformPos).normalized;
        //wanted  "dogeKey.IsPressed()" but no seting up in editor
        //if (Keyboard.current.qKey.IsPressed())
        if(Mouse.current.leftButton.IsPressed())
        {
            if (dogeEnergy >= 0.9f && heat.currentTemp > 10.0)
            {
                Debug.Log("DOGE!!!!!!!!!!!");
                Debug.Log(transformPos);
                Debug.Log(mousePos);
                Debug.Log(direction);
                dogeEnergy = 0.0f;
                heat.currentTemp -= 6.0f;
                Vector3 newPostion = transformPos + direction * dogeDistance;
                Debug.Log(newPostion);
                transform.position = newPostion;
            }
        }
        
            
    }
}
