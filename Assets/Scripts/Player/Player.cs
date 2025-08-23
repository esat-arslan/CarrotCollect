using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the player movement, dashing, rotation, and carrot collection.
/// Handles win condition and updates UI accordingly.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float dashDuration = 0.2f;

    [Header("Input Settings")]
    public InputActionAsset InputActions;
    private InputAction m_moveAction;
    private InputAction m_dashAction;

    [Header("References")]
    public TMP_Text carrotsLeftText;
    public GameObject winText;

    [Header("Game Settings")]
    public int winScore;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 m_moveAmt;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float lastDashTime = -999f;

    private int score = 0;

    #region Unity Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Find actions from Input System
        m_moveAction = InputActions.FindActionMap("Player").FindAction("Move");
        m_dashAction = InputActions.FindActionMap("Player").FindAction("Dash");
    }

    private void OnEnable()
    {
        m_moveAction.Enable();
        m_dashAction.Enable();
    }

    private void OnDisable()
    {
        m_moveAction.Disable();
        m_dashAction.Disable();
    }

    private void Start()
    {
        UpdateCarrotsLeft();
    }

    private void Update()
    {
        ReadMovementInput();
        HandleRotation();
        HandleDashInput();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }
    #endregion

    #region Movement & Dash
    private void ReadMovementInput()
    {
        m_moveAmt = m_moveAction.ReadValue<Vector2>();
        animator.SetFloat("Speed", m_moveAmt.sqrMagnitude);
    }

    private void HandleRotation()
    {
        // Face left/right based on horizontal input
        if (m_moveAmt.x > 0.01f)
            transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        else if (m_moveAmt.x < -0.01f)
            transform.rotation = Quaternion.Euler(0f, 270f, 0f);

        // Flip local scale for smoother visuals
        if (m_moveAmt.x != 0)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = Mathf.Sign(m_moveAmt.x) * Mathf.Abs(localScale.x);
            transform.localScale = localScale;
        }
    }

    private void HandleDashInput()
    {
        if (m_dashAction.triggered && Time.time > lastDashTime + dashCooldown && m_moveAmt != Vector2.zero)
        {
            StartDash();
        }
    }

    private void MovePlayer()
    {
        if (isDashing)
        {
            rb.linearVelocity = m_moveAmt.normalized * dashSpeed;
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
                EndDash();
        }
        else
        {
            rb.linearVelocity = m_moveAmt * moveSpeed;
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        lastDashTime = Time.time;
    }

    private void EndDash()
    {
        isDashing = false;
        rb.linearVelocity = Vector2.zero;
    }
    #endregion

    #region Carrot Collection & Win
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Carrot"))
        {
            score++;
            Destroy(collision.gameObject);
            UpdateCarrotsLeft();

            if (score >= winScore)
                WinLevel();
        }
    }

    private void UpdateCarrotsLeft()
    {
        int remaining = Mathf.Max(winScore - score, 0);
        carrotsLeftText.text = "Carrots Left: " + remaining;
    }

    private void WinLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName.StartsWith("Level"))
        {
            int currentLevelNumber = int.Parse(sceneName.Substring(5));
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

        if (winText != null) winText.SetActive(true);
        SceneManager.LoadScene("LevelCleared");
    }
    #endregion
}
