using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class WolfAI : MonoBehaviour
{
    public enum WolfType { Red, Gray }

    [Header("Wolf Settings")]
    [SerializeField] private WolfType wolfType = WolfType.Red;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Dash Settings")]
    [SerializeField] private bool canDash = false;
    [SerializeField] private float dashSpeed = 8f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private float dashDuration = 0.2f;

    [Header("References")]
    public Animator animator;
    public Transform modelTransform;
    [SerializeField] private AudioSource dashAudio;

    private Rigidbody2D rb;
    private Transform target;

    private bool isDashing = false;
    private Vector2 dashDirection;
    private float dashTimer = 0f;

    public static string lastSceneName = "";

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (target == null)
            Debug.LogWarning("Player not found in scene. WolfAI will not function correctly.");
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector2 moveDir = Vector2.zero;

        if (isDashing)
        {
            // During dash, move in dashDirection
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            // Determine movement direction based on wolf type
            if (wolfType == WolfType.Red)
            {
                moveDir = ((Vector2)target.position - rb.position).normalized;
            }
            else if (wolfType == WolfType.Gray && HasLineOfSight())
            {
                moveDir = ((Vector2)target.position - rb.position).normalized;
            }

            // Normal movement
            rb.linearVelocity = moveDir * moveSpeed;

            // Dash logic
            if (canDash)
            {
                dashTimer -= Time.fixedDeltaTime;
                if (dashTimer <= 0f)
                    TryDash(moveDir);
            }
        }

        // Rotate model to face movement direction
        if (moveDir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
            modelTransform.rotation = Quaternion.Euler(0f, -angle + 90f, 0f);
        }

        // Update animation speed
        animator.SetFloat("Speed", rb.linearVelocity.sqrMagnitude);
    }

    /// <summary>
    /// Attempt to dash in the dominant movement direction.
    /// </summary>
    /// <param name="moveDir">Current movement direction.</param>
    private void TryDash(Vector2 moveDir)
    {
        if (moveDir.sqrMagnitude < 0.01f) return;

        if (animator != null)
            animator.speed = 0f; 

        // Play dash sound
            dashAudio?.Play();

        // Set dash direction along dominant axis
        dashDirection = Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y)
            ? new Vector2(Mathf.Sign(moveDir.x), 0f)
            : new Vector2(0f, Mathf.Sign(moveDir.y));

        isDashing = true;
        dashTimer = dashCooldown;

        Invoke(nameof(EndDash), dashDuration);
    }

    private void EndDash()
    {
        isDashing = false;
        if (animator != null)
            animator.speed = 1f;
        rb.linearVelocity = Vector2.zero;
    }

    /// <summary>
    /// Check if the wolf has line of sight to the player (Gray wolves only).
    /// </summary>
    private bool HasLineOfSight()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.position);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, obstacleMask);

        // True if nothing blocks the view or only player is hit
        return hit.collider == null || hit.collider.CompareTag("Player");
    }

    /// <summary>
    /// Detect collision with player and trigger Game Over.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            lastSceneName = SceneManager.GetActiveScene().name;
            GameOverUI.SetLastScene(lastSceneName);
            if (AdMobManager.Instance != null && AdMobManager.Instance.HasLoadedAd())
            {
                AdMobManager.Instance.ShowAdWithCallBack(() =>
                {
                    SceneManager.LoadScene("GameOver");
                });
            }
            else
            {
                SceneManager.LoadScene("GameOver");

            }

        }
    }
}
