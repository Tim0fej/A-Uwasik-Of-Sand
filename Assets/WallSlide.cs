using UnityEngine;

public class WallSlide : MonoBehaviour
{
    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheckPoint;
    [SerializeField] private Vector2 wallCheckSize = new Vector2(0.2f, 1f);
    [SerializeField] private LayerMask wallLayer;
    
    [Header("Wall Slide Settings")]
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private float wallStickTime = 0.2f;
    
    [Header("Wall Jump")]
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10f, 14f);
    [SerializeField] private float wallJumpCooldown = 0.3f; // Задержка после прыжка
    
    private Rigidbody2D rb;
    private PlayerMovement2D playerMovement;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    
    private bool isTouchingWallRight;
    private bool isTouchingWallLeft;
    private bool isWallSliding;
    private bool isWallJumping;
    private float wallJumpDirection;
    private float wallStickCounter;
    private float lastWallJumpTime; // Время последнего прыжка от стены
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
        playerMovement = GetComponent<PlayerMovement2D>();
        
        CreateWallCheckPoints();
    }
    
    void CreateWallCheckPoints()
    {
        if (wallCheckPoint == null)
        {
            Transform leftCheck = transform.Find("WallCheckLeft");
            if (leftCheck == null)
            {
                GameObject checkLeft = new GameObject("WallCheckLeft");
                checkLeft.transform.SetParent(transform);
                checkLeft.transform.localPosition = new Vector3(-0.5f, 0, 0);
            }
            
            Transform rightCheck = transform.Find("WallCheckRight");
            if (rightCheck == null)
            {
                GameObject checkRight = new GameObject("WallCheckRight");
                checkRight.transform.SetParent(transform);
                checkRight.transform.localPosition = new Vector3(0.5f, 0, 0);
                wallCheckPoint = checkRight.transform;
            }
        }
    }
    
    void Update()
    {
        CheckWalls();
        HandleWallSlide();
        
        // Прыжок от стены
        if (Input.GetButtonDown("Jump") && CanWallJump())
        {
            PerformWallJump();
        }
    }
    
    void CheckWalls()
    {
        Vector2 rightPos = (Vector2)transform.position + new Vector2(0.5f, 0);
        Vector2 leftPos = (Vector2)transform.position - new Vector2(0.5f, 0);
        
        isTouchingWallRight = Physics2D.OverlapBox(rightPos, wallCheckSize, 0, wallLayer);
        isTouchingWallLeft = Physics2D.OverlapBox(leftPos, wallCheckSize, 0, wallLayer);
        
        Debug.DrawLine(rightPos, rightPos + Vector2.up * 0.5f, isTouchingWallRight ? Color.green : Color.red);
        Debug.DrawLine(leftPos, leftPos + Vector2.up * 0.5f, isTouchingWallLeft ? Color.green : Color.red);
    }
    
    void HandleWallSlide()
    {
        bool isTouchingWall = isTouchingWallRight || isTouchingWallLeft;
        bool isGrounded = CheckGrounded();
        bool movingDown = rb.linearVelocity.y < 0;
        bool pressingDown = Input.GetAxisRaw("Vertical") < 0;
        
        // Определяем направление стены
        if (isTouchingWallRight)
            wallJumpDirection = -1;
        else if (isTouchingWallLeft)
            wallJumpDirection = 1;
        
        // 🔥 ВАЖНО: Проверка кулдауна после прыжка от стены
        bool canStartSliding = Time.time - lastWallJumpTime > wallJumpCooldown;
        
        // Активация скольжения (только если прошло достаточно времени после прыжка)
        if (isTouchingWall && !isGrounded && (movingDown || pressingDown) && !isWallJumping && canStartSliding)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
            wallStickCounter = wallStickTime;
        }
        else
        {
            isWallSliding = false;
        }
        
        if (wallStickCounter > 0)
        {
            wallStickCounter -= Time.deltaTime;
        }
    }
    
    bool CanWallJump()
    {
        // Можно прыгнуть только если скользим и прошло достаточно времени
        return isWallSliding && Time.time - lastWallJumpTime > wallJumpCooldown;
    }
    
    void PerformWallJump()
    {
        if (wallJumpDirection == 0) return;
        
        // Запоминаем время прыжка
        lastWallJumpTime = Time.time;
        
        isWallSliding = false;
        isWallJumping = true;
        
        // Прыжок от стены
        rb.linearVelocity = new Vector2(
            wallJumpDirection * wallJumpForce.x,
            wallJumpForce.y
        );
        
        // Поворот
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = wallJumpDirection > 0;
        }
        
        // Сброс прыжков в основном скрипте
        if (playerMovement != null)
        {
            // Нужно добавить метод ResetJumps в PlayerMovement2D
            // playerMovement.ResetJumps();
        }
        
        Invoke(nameof(EndWallJump), 0.2f);
    }
    
    void EndWallJump()
    {
        isWallJumping = false;
    }
    
    bool CheckGrounded()
    {
        if (playerCollider == null) return false;
        
        Bounds bounds = playerCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y);
        
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f, wallLayer);
        return hit.collider != null;
    }
    
    public bool IsWallSliding => isWallSliding;
    public bool IsWallJumping => isWallJumping;
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 rightPos = transform.position + new Vector3(0.5f, 0, 0);
        Vector3 leftPos = transform.position - new Vector3(0.5f, 0, 0);
        
        Gizmos.DrawWireCube(rightPos, wallCheckSize);
        Gizmos.DrawWireCube(leftPos, wallCheckSize);
    }
}