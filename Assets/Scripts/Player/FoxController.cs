using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles player movement, dash, rotation, score collection, and level progression.
/// Designed for a top-down 2D game with Rigidbody2D physics.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class FoxController : MonoBehaviour
{
    #region Movement Settings
    [Header("Movement Settings")]
    [Tooltip("Walking speed of the player.")]
    public float moveSpeed = 5f;

    [Tooltip("Speed while dashing.")]
    public float dashSpeed = 10f;

    [Tooltip("Duration of dash in seconds.")]
    public float dashDuration = 0.2f;

    [Tooltip("Cooldown between consecutive dashes.")]
    public float dashCooldown = 1f;

    [Tooltip("Optional: rotation speed if smooth rotation is implemented.")]
    public float rotationSpeed = 10f;
    #endregion

    #region References
    [Header("References")]
    public Animator animator;
    public Rigidbody2D rb;
    public Transform modelTransform;
    [SerializeField] private AudioSource dashAudio;

    [Header("UI")]
    public TMP_Text carrotsLeftText;
    public int winScore;

    [Header("Level Bounds")]
    [SerializeField] private float minX, maxX, minY, maxY;
    #endregion

    #region Input Actions
    [Header("Input Actions")]
    public InputActionReference moveActionRef;
    public InputActionReference dashActionRef;

    private InputAction moveAction;
    private InputAction dashAction;
    #endregion

    #region Private Variables
    private Vector2 m_moveAmt;
    private Vector2 moveDir;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float lastDashTime = -10f;
    private int score = 0;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        // Assign input actions if references exist
        if (moveActionRef != null) moveAction = moveActionRef.action;
        if (dashActionRef != null) dashAction = dashActionRef.action;
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        dashAction?.Enable();

        if (dashAction != null)
            dashAction.performed += OnDashPerformed;
    }

    private void OnDisable()
    {
        if (dashAction != null)
            dashAction.performed -= OnDashPerformed;

        moveAction?.Disable();
        dashAction?.Disable();
    }

    private void Update()
    {
        // Read movement input
        m_moveAmt = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        moveDir = m_moveAmt.normalized;

        // Update animator speed parameter
        animator?.SetFloat("Speed", m_moveAmt.sqrMagnitude);

        // Dash input (keyboard/controller)
        if (dashAction != null && dashAction.triggered && Time.time > lastDashTime + dashCooldown && m_moveAmt != Vector2.zero)
        {
            StartDash();
        }
    }

    private void FixedUpdate()
    {
        Vector2 move2D = m_moveAmt.normalized;

        // Rotate the model towards movement direction
        if (move2D.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(move2D.y, move2D.x) * Mathf.Rad2Deg;
            modelTransform.rotation = Quaternion.Euler(0f, -angle + 90f, 0f);
        }

        // Move or dash
        if (isDashing)
        {
            rb.linearVelocity = move2D * dashSpeed;
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
                EndDash();
        }
        else
        {
            rb.linearVelocity = move2D * moveSpeed;
        }
    }

    private void LateUpdate()
    {
        // Clamp player within defined bounds
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Collect carrots
        if (collision.CompareTag("Carrot"))
        {
            score++;
            Destroy(collision.gameObject);
            UpdateCarrotsLeft();

            // Check for win condition
            if (score >= winScore)
            {
                HandleLevelCompletion();
            }
        }
    }
    #endregion

    #region Dash Methods
    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        if (m_moveAmt != Vector2.zero && Time.time > lastDashTime + dashCooldown)
            StartDash();
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        lastDashTime = Time.time;

        if (animator != null)
            animator.speed = 0f;

        if (dashAudio != null)
                dashAudio.Play();
    }

    private void EndDash()
    {
        isDashing = false;

        if (animator != false)
            animator.speed = 1f;
    }
    #endregion

    #region Score & Level Methods
    private void UpdateCarrotsLeft()
    {
        int remaining = Mathf.Max(winScore - score, 0);
        if (carrotsLeftText != null)
            carrotsLeftText.text = "Carrots Left: " + remaining;
    }

    private void HandleLevelCompletion()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName.StartsWith("Level"))
        {
            if (int.TryParse(sceneName.Substring(5), out int currentLevelNumber))
            {
                GameManager.Instance.UnlockNextLevel(currentLevelNumber);
                if (currentLevelNumber < 10)
                {
                    GameOverUI.SetLastScene("Level" + (currentLevelNumber + 1));
                }
                else
                {
                    GameOverUI.SetLastScene("GameCompleted");
                }
            }
        }

        SceneManager.LoadScene("LevelCleared");
    }
    #endregion
}
