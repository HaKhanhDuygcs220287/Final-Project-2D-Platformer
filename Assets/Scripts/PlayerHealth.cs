using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Image healthBar;

    public AudioClip hurtClip;

    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Player player;

    public bool IsDead { get; private set; }

    void Start()
    {
        currentHealth = maxHealth;

        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<Player>();

        if (healthBar == null)
            healthBar = GameObject.FindWithTag("Health").GetComponent<Image>();

        UpdateHealthBar();
    }

    void Update()
    {
        // Rơi xuống vực được tính là chết
        if (!IsDead && transform.position.y < -20f)
        {
            TakeDamage(maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();

        if (hurtClip != null)
            audioSource.PlayOneShot(hurtClip);

        StartCoroutine(Blink());

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.fillAmount = (float)currentHealth / maxHealth;
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        IsDead = false;
    }

    IEnumerator Blink()
    {
        Color old = spriteRenderer.color;

        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = old;
    }

   void Die()
{
    Debug.Log("===== PlayerHealth.Die() =====");

    if (IsDead)
    {
        Debug.Log("Đã chết rồi -> bỏ qua");
        return;
    }

    IsDead = true;
    player.Die();
}
    public void Kill()
{
    if (IsDead)
        return;

    currentHealth = 0;
    UpdateHealthBar();
    Die();
}
}