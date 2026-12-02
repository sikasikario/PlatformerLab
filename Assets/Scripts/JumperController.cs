using UnityEngine;

// A frog: sits on the ground, then hops. When the player is close it hops towards them,
// otherwise it hops back and forth. The Animator shows the idle or the jump frame.
[RequireComponent(typeof(Rigidbody2D))]
public class JumperController : MonoBehaviour
{
    [Header("Jumping")]
    [SerializeField] private float jumpUp = 9f;
    [SerializeField] private float jumpForward = 3f;
    [SerializeField] private float restTime = 1.2f;    // seconds on the ground between hops
    [SerializeField] private float noticeDistance = 6f;

    [Header("Ground check")]
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 200;
    [SerializeField] private AudioClip stompClip;

    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Transform player;
    private int direction = -1;
    private float restTimer;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        restTimer = restTime;
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.Raycast(rb.position + Vector2.up * 0.05f, Vector2.down, groundCheckDistance + 0.05f, groundLayer).collider != null
                     && rb.linearVelocity.y <= 0.01f;

        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);   // no sliding after landing
            restTimer -= Time.fixedDeltaTime;
            if (restTimer <= 0f) Hop();
        }
    }

    void Update()
    {
        animator.SetBool(GroundedHash, isGrounded);
    }

    private void Hop()
    {
        if (player != null && Mathf.Abs(player.position.x - transform.position.x) < noticeDistance)
            direction = player.position.x > transform.position.x ? 1 : -1;   // hop at the player
        else
            direction *= -1;                                                  // otherwise wander

        if (!GroundAhead(direction)) direction *= -1;   // never hop into a pit
        float forward = GroundAhead(direction) ? jumpForward : 0f;

        spriteRenderer.flipX = direction > 0;   // the frames face left
        rb.linearVelocity = new Vector2(direction * forward, jumpUp);
        restTimer = restTime;
    }

    // Is there ground where a hop in this direction would land?
    private bool GroundAhead(int dir)
    {
        float hopLength = jumpForward * 2f * jumpUp / (Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale);
        Vector2 landing = rb.position + new Vector2(dir * hopLength, 0.5f);
        return Physics2D.Raycast(landing, Vector2.down, 1.5f, groundLayer).collider != null;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        if (collision.transform.position.y > transform.position.y + 0.4f)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
            AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
