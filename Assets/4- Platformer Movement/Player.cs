namespace Platformer_Movement
{
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody2D))]
    public class Player : MonoBehaviour
    {
        
        private Rigidbody2D rb;

        [Header("Movement")]
        [SerializeField] private float speed = 5f;
        private float horizontalInput;



        [Header("Ground Detection")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;
        private bool isGrounded;

        [Header("Jump Settings")]
        [SerializeField] private float jumpForce = 15f;
        [SerializeField] private int maxJumps = 2; // 2 = double jump
        private int jumpCount = 0;
        private bool jumpRequested = false;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            HandleInput();
        }

        void FixedUpdate()
        {
            Move();
            CheckGround();
            HandleJump();
        }

        private void Move()
        {
            // Move horizontally
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }

        private void CheckGround()
        {
            // Check if grounded
            isGrounded = Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,groundLayer);

            // Reset jump count when on ground
            if (isGrounded)
            {
                jumpCount = 0;
            }
        }

        private void HandleJump()
        {
            if (jumpRequested)
            {
                if(jumpCount < maxJumps)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    jumpCount++;
                }
                jumpRequested = false;
            } 
        }

        private void HandleInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");

            // Always request a jump if space pressed
            if (Input.GetKeyDown(KeyCode.Space))
            {
               jumpRequested = true;
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}

/*
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 7f;

    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] LayerMask groundLayer;

    private float moveInput;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxis("Horizontal");

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}
*/