using UnityEngine;

// A bee: flies back and forth around where it was placed, bobbing up and down.
// It ignores gravity, so the player has to jump on it or time a run under it.
[RequireComponent(typeof(Rigidbody2D))]
public class FlyerController : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField] private float range = 3f;        // how far it flies to each side of its start
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float bobHeight = 0.4f;
    [SerializeField] private float bobSpeed = 3f;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 150;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 start;
    private int direction = 1;
    private float bobTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        start = rb.position;
        spriteRenderer.flipX = direction > 0;   // the frames face left
    }

    void FixedUpdate()
    {
        float x = rb.position.x + direction * moveSpeed * Time.fixedDeltaTime;
        if (Mathf.Abs(x - start.x) > range)
        {
            direction *= -1;                     // turn around at the end of its range
            spriteRenderer.flipX = direction > 0;
        }

        bobTime += Time.fixedDeltaTime;
        float y = start.y + Mathf.Sin(bobTime * bobSpeed) * bobHeight;
        rb.MovePosition(new Vector2(x, y));     // kinematic: we place it, physics does not push it
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Feet above our middle: the player came down on top of us.
        if (collision.transform.position.y > transform.position.y + 0.3f)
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
        Vector3 c = Application.isPlaying ? (Vector3)start : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(c + Vector3.left * range, c + Vector3.right * range);
    }
}
