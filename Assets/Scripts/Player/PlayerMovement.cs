using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    public InputAction moveAction;
    
    public Animator animator;
    
    public static Transform playerTransform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        rb.linearVelocity = (moveAction.ReadValue<Vector2>()).normalized * moveSpeed;
    }
}
