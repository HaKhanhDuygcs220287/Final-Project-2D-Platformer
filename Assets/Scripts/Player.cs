using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 3.5f;
    public float extraJumpForce = 2.5f;
    public float jumpContinuesForce = 0.5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public AudioClip jumpClip;

    private Rigidbody2D rb;
    private PlayerHealth playerHealth;
    private bool isGrounded;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    private Vector2 lastRecordedPos;
    private Collider2D playerCollider;
    private List<Collider2D> ignoredDamageColliders = new List<Collider2D>();

    public int extraJumpsValue = 1;
    private int extraJumps;

    // Giới hạn số lần nhảy thưởng có thể tích lũy
    public int maxBonusJumps = 1;

    // Số lần nhảy thưởng hiện có
    private int bonusJumps = 0;

    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    private bool isDead = false;
    private bool isOnIcy = false;

    // Orange Speed Boost
    private bool isSpeedBoost = false;
    private Coroutine speedBoostCoroutine;

    public float speedMultiplier = 2f;
    public float speedBoostDuration = 3f;
    // Durian - miễn nhiễm Damage
    private bool isInvincible = false;
    public static bool IsInvincible = false;
    public bool IsInvisible { get; private set; }
    private Coroutine invincibleCoroutine;

    public float invincibleDuration = 3f;

    private Vector2 spawnPosition;
    private Collider2D[] ignoredEnemyColliders;
    private float jumpLockTimer = 0f; // short lock to prevent held-jump after respawn

    void Start()
    {
        spawnPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealth>();
        playerCollider = GetComponent<Collider2D>();
        extraJumps = extraJumpsValue;
        lastRecordedPos = rb.position;

        if (Checkpoint.hasCheckpoint && Checkpoint.checkpointScene == SceneManager.GetActiveScene().name)
        {
            Debug.Log($"[START] Checkpoint exists - teleporting to: {Checkpoint.savedPosition}");
            transform.position = Checkpoint.savedPosition;
        }
        else
        {
            Debug.Log("[START] No valid checkpoint saved for this scene - starting from spawn");
        }
    }

    void Update()
    {
        if (isDead) return;

        if (jumpLockTimer > 0f)
            jumpLockTimer -= Time.deltaTime;

        float moveInput = ControlSettings.Instance != null
            ? ControlSettings.Instance.GetHorizontalInput()
            : ControlSettings.GetHorizontalFromPrefs();

        if (rb.linearVelocity.x != 0)
        {
            if (rb.linearVelocity.x > 0)
                spriteRenderer.flipX = false;
            else
                spriteRenderer.flipX = true;
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            extraJumps = extraJumpsValue;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpLockTimer <= 0f)
        {
            bool pressed = ControlSettings.Instance != null
                ? ControlSettings.Instance.JumpPressed()
                : ControlSettings.GetJumpPressedFromPrefs();

            if (pressed)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }
        }
        else
        {
            // while locked, don't accumulate jump buffer
            jumpBufferCounter = 0f;
        }

        if (jumpBufferCounter > 0f)
        {
            if (coyoteTimeCounter > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlaySFX(jumpClip);
                coyoteTimeCounter = 0f;
                jumpBufferCounter = 0f;
            }
            else if (extraJumps > 0)
            {
                // Double Jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                extraJumps--;
                PlaySFX(jumpClip);
                jumpBufferCounter = 0f;
            }
            else if (bonusJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                bonusJumps--;
                PlaySFX(jumpClip);
                jumpBufferCounter = 0f;
                Debug.Log("Use Bonus Jump. Remaining: " + bonusJumps);
            }
        }

        bool held = ControlSettings.Instance != null
            ? ControlSettings.Instance.JumpHeld()
            : ControlSettings.GetJumpHeldFromPrefs();

        if (held && rb.linearVelocity.y > 0)
        {
            rb.AddForce(new Vector2(0f, jumpContinuesForce), ForceMode2D.Force);
        }

        SetAnimation(moveInput);

        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = 3f;
        }
        else
        {
            rb.gravityScale = 2f;
        }

        if (transform.position.y < -20)
        {
            Die();
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        float moveInput = ControlSettings.Instance != null
            ? ControlSettings.Instance.GetHorizontalInput()
            : ControlSettings.GetDefaultHorizontal();

        float currentMoveSpeed = moveSpeed;

    if (isOnIcy)
    {
        currentMoveSpeed *= 0.05f;
    }

    if (isSpeedBoost)
    {
        currentMoveSpeed *= speedMultiplier;
    }

    rb.AddForce(new Vector2(moveInput * currentMoveSpeed * 50, 0f), ForceMode2D.Force);

    if (moveInput != 0f)
    {
           string parentName = transform.parent != null ? transform.parent.name : "null";
           Debug.Log($"[PLAYER] moveInput={moveInput} currentMoveSpeed={currentMoveSpeed} rb.velocity={rb.linearVelocity} rb.bodyType={rb.bodyType} transform.pos={transform.position} rb.position={rb.position} parent={parentName} animator.rootMotion={(animator!=null? animator.applyRootMotion.ToString():"no animator")} rb.constraints={rb.constraints} rb.simulated={rb.simulated}");
    }

    rb.linearVelocity = new Vector2(
        Mathf.Clamp(rb.linearVelocity.x, -currentMoveSpeed, currentMoveSpeed),
        rb.linearVelocity.y);

    // Diagnostic: if Rigidbody has velocity but position hasn't changed since last FixedUpdate, warn.
    if (moveInput != 0f && rb.linearVelocity.sqrMagnitude > 0.01f)
    {
        float dist = Vector2.Distance(rb.position, lastRecordedPos);
        if (dist < 0.01f)
        {
            Debug.LogWarning($"[PLAYER][WARN] Rigidbody has velocity={rb.linearVelocity} but rb.position unchanged (dist={dist}). Check Animator root motion, parent transforms, or Rigidbody constraints.");
        }
    }

    lastRecordedPos = rb.position;
}

    private void SetAnimation(float moveInput)
    {
        string targetState;

        if (isGrounded)
        {
            targetState = (Mathf.Abs(rb.linearVelocity.x) > 0.1f) ? "Player_Run" : "Player_Idle";
        }
        else
        {
            targetState = (rb.linearVelocity.y > 0) ? "Player_Jump" : "Player_Fall";
        }

        // Chỉ gọi Play khi animator CHƯA ở đúng state này.
        // Trước đây code gọi animator.Play(...) mỗi frame trong Update(),
        // khiến animation luôn bị restart về frame 0 -> nhìn như bị "cứng đơ"/không nhúc nhích.
        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
        if (!currentState.IsName(targetState))
        {
            animator.Play(targetState);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Icy"))
        {
            isOnIcy = true;
        }

        if (isDead) return;

        
        if (collision.gameObject.CompareTag("Damage"))
        {
            if (isInvincible)
                return;

            if (playerHealth != null)
                playerHealth.TakeDamage(25);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        else if (collision.gameObject.CompareTag("BouncePad"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 2);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Icy"))
        {
            isOnIcy = false;
        }
    }

    private IEnumerator BlinkRed()
{
    Color oldColor = spriteRenderer.color;

    spriteRenderer.color = new Color(1f, 0f, 0f, oldColor.a);

    yield return new WaitForSeconds(0.1f);

    spriteRenderer.color = oldColor;
}   
    private IEnumerator SpeedBoost()
    {
        isSpeedBoost = true;

        yield return new WaitForSeconds(speedBoostDuration);

        isSpeedBoost = false;
        speedBoostCoroutine = null;
    }

   public void Die()
{
    if (isDead)
        return;

    isDead = true;

    StopAllCoroutines();

    StartCoroutine(Respawn());
}

    private IEnumerator Respawn()
    {
        yield return new WaitForEndOfFrame();

        if (playerHealth != null)
            playerHealth.ResetHealth();
        Debug.Log($"[RESPAWN] hasCheckpoint = {Checkpoint.hasCheckpoint}, checkpointScene = {Checkpoint.checkpointScene}, savedPosition = {Checkpoint.savedPosition}");

        if (Checkpoint.hasCheckpoint && Checkpoint.checkpointScene == SceneManager.GetActiveScene().name)
        {
            Debug.Log($"[RESPAWN] Teleporting to checkpoint: {Checkpoint.savedPosition}");
            transform.position = Checkpoint.savedPosition;
        }
        else
        {
            Debug.Log("[RESPAWN] Respawn at spawn");
            transform.position = spawnPosition;
        }

        // Clear motion and input buffers so jump height stays consistent after respawn
        rb.linearVelocity = Vector2.zero;
        extraJumps = extraJumpsValue;
        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;
        jumpLockTimer = 0.2f;

        Debug.Log("[RESPAWN] Calling FallingPlatform.ResetAll()...");
        FallingPlatform.ResetAll();
        Debug.Log("[RESPAWN] ResetAll() completed");
        spriteRenderer.color = Color.white;
        // Reset trạng thái Durian
        isInvincible = false;
        IsInvincible = false;
        IsInvisible = false;

        Color color = spriteRenderer.color;
        color.a = 1f;
        spriteRenderer.color = color;

        isDead = false;
        Debug.Log("[RESPAWN] Complete!");
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
    }

    public void GrantExtraJump(int amount)
    {
        bonusJumps = Mathf.Min(bonusJumps + amount, maxBonusJumps);

        Debug.Log($"Bonus Jump: {bonusJumps}/{maxBonusJumps}");
    }

    public void ActivateSpeedBoost()
    {
        if (speedBoostCoroutine != null)
            StopCoroutine(speedBoostCoroutine);

        speedBoostCoroutine = StartCoroutine(SpeedBoost());
    }

public void ActivateInvincibility()
{
    if (invincibleCoroutine != null)
        StopCoroutine(invincibleCoroutine);

    invincibleCoroutine = StartCoroutine(Invincible());
}

    private void RestoreIgnoredDamageCollisions()
    {
        if (playerCollider == null)
            return;

        foreach (Collider2D col in ignoredDamageColliders)
        {
            if (col != null)
                Physics2D.IgnoreCollision(playerCollider, col, false);
        }

        ignoredDamageColliders.Clear();
    }

private IEnumerator Invincible()
{
    Debug.Log("Invincible START");

    isInvincible = true;
    IsInvincible = true;
    IsInvisible = true;

    Color color = spriteRenderer.color;
    color.a = 0.4f;
    spriteRenderer.color = color;

    yield return new WaitForSeconds(invincibleDuration);

    Debug.Log("Invincible END");

    isInvincible = false;
    IsInvincible = false;
    IsInvisible = false;

    color = spriteRenderer.color;
    color.a = 1f;
    spriteRenderer.color = color;

    invincibleCoroutine = null;
}
   private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Icy"))
            return;

        if (isDead) return;

        if (collision.gameObject.CompareTag("Damage"))
        {
            if (isInvincible)
                return;

            if (playerHealth != null)
                playerHealth.TakeDamage(25);

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        else if (collision.gameObject.CompareTag("BouncePad"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 2);
        }
    }
    }
