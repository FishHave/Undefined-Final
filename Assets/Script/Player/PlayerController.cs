
using Common;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动参数")]
    [Tooltip("移动速度")]
    public float moveSpeed;
    [Tooltip("跳跃力度")]
    public float jumpForce;

    [Header("地面检测")]
    [Tooltip("地面检查点")]
    public Transform groundCheckPoint;
    [Tooltip("表示地面检查的中心点，会检查以本参数为中心的圆")]
    public float groundCheckRadius;
    [Tooltip("地面检查层级")]
    public LayerMask groundLayer;

    private Rigidbody2D _rb;
    private bool _isGrounded;
    private float _moveInput;
    private SpriteRenderer _renderer;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Health health = GetComponent<Health>();
        if (health)
        {
            health.OnDeath += Death;
        }
    }

    private void Death()
    {
        ToastManager.instance.Show("你死了", short.MaxValue);
    }

    private void Update()
    {
        HandleHorizontalInput();
        _isGrounded = GroundCheck();
        HandleJumpInput();
        HandleFlip(_rb.velocity.x);
    }

    private void HandleFlip(float x)
    {
        if (x > 0)
        {
            _renderer.flipX = true;
        }

        if (x < 0)
        {
            _renderer.flipX = false;
        }
    }

    /// <summary>
    /// 处理水平输入
    /// </summary>
    private void HandleHorizontalInput()
    {
        _moveInput = Input.GetAxis("Horizontal");
        
        _rb.velocity = new Vector2(_moveInput * moveSpeed, _rb.velocity.y);
    }

    /// <summary>
    /// 处理跳跃
    /// </summary>
    private void HandleJumpInput()
    {
        if (Input.GetButtonDown("Jump") && _isGrounded)
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
        }
    }
    /// <summary>
    /// 地面检查，防止二段跳
    /// </summary>
    /// <returns>是否在地面上</returns>
    private bool GroundCheck()
    {
        return Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
    }
}
