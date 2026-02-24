using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool useRaycast = false;
    [SerializeField] private float rayLength = 0.1f;
    
    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 2;
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Collider2D playerCollider;
    
    private bool isGrounded;
    private bool wasGrounded;
    private float lastGroundedTime;
    private int jumpsRemaining;
    private float lastJumpPressTime;
    private float moveInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();
        
        jumpsRemaining = maxJumps;
        
        ConfigureRigidbody();
    }
    
    void ConfigureRigidbody()
    {
        if (rb != null)
        {
            rb.gravityScale = 3f; 
            rb.freezeRotation = true; 
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 
            rb.interpolation = RigidbodyInterpolation2D.Interpolate; 
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep; 
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
    
    void Update()
    {
        CheckGrounded();
        
        if (isGrounded)
        {
            lastGroundedTime = Time.time;
            jumpsRemaining = maxJumps;
        }
        
        moveInput = Input.GetAxisRaw("Horizontal");
        
        if (Input.GetButtonDown("Jump"))
        {
            lastJumpPressTime = Time.time;
        }
        
        if (CanJump())
        {
            PerformJump();
        }
        
        UpdateAnimations();
        
        FlipSprite();
    }
    
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
    
    void CheckGrounded()
    {
        if (groundCheckPoint == null)
        {
            CreateGroundCheck();
        }
        
        if (groundCheckPoint != null)
        {
            if (useRaycast)
            {
                RaycastHit2D hit = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, rayLength, groundLayer);
                isGrounded = hit.collider != null;
                Debug.DrawRay(groundCheckPoint.position, Vector2.down * rayLength, isGrounded ? Color.green : Color.red);
            }
            else
            {
                isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
            }
        }
        else
        {
            isGrounded = CheckGroundedWithCollider();
        }
    }
    
    void CreateGroundCheck()
    {
        Transform existing = transform.Find("GroundCheck");
        if (existing != null)
        {
            groundCheckPoint = existing;
        }
        else
        {
            GameObject check = new GameObject("GroundCheck");
            check.transform.SetParent(transform);
            check.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheckPoint = check.transform;
            Debug.Log("GroundCheck создан автоматически");
        }
    }
    
    bool CheckGroundedWithCollider()
    {
        if (playerCollider == null) return false;
        
        Bounds bounds = playerCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f, groundLayer);
        return hit.collider != null;
    }
    
    private bool CanJump()
    {
        bool isCoyoteTimeActive = Time.time - lastGroundedTime <= coyoteTime;
        bool isJumpBufferActive = Time.time - lastJumpPressTime <= jumpBufferTime;
        bool hasJumpsLeft = jumpsRemaining > 0;
        
        return (isCoyoteTimeActive || hasJumpsLeft) && isJumpBufferActive;
    }
    
    private void PerformJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        jumpsRemaining--;
        lastJumpPressTime = -jumpBufferTime;
        
        if (animator != null)
            animator.SetTrigger("Jump");
    }
    
    private void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
            animator.SetBool("isGrounded", isGrounded);
            animator.SetFloat("verticalSpeed", rb.linearVelocity.y);
            animator.SetBool("isFalling", rb.linearVelocity.y < 0 && !isGrounded);
        }
    }
    
    private void FlipSprite()
    {
        if (spriteRenderer != null)
        {
            if (moveInput > 0)
                spriteRenderer.flipX = false;
            else if (moveInput < 0)
                spriteRenderer.flipX = true;
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            jumpsRemaining = maxJumps;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            if (useRaycast)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(groundCheckPoint.position, 
                    groundCheckPoint.position + Vector3.down * rayLength);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
            }
        }
    }
}