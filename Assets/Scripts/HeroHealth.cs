using UnityEngine;

public class HeroHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibilityTime = 1f;
    [SerializeField] private GameObject gameOverPanel;

    private int currentHealth;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    private float invincibleUntil;
    private SpriteRenderer sr;
    private HeroShield shield;
    private ApexRunMenu menu;

    private bool IsInvincible => Time.time < invincibleUntil;

    private void Awake()
    {
        // The menu must stay active when Die hides the hero.
        var host = new GameObject("Apex Run Menu");
        menu = host.AddComponent<ApexRunMenu>();
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        shield = GetComponent<HeroShield>();
        Time.timeScale = 1f; // make sure a retry never starts frozen
    }

    private void Update()
    {
        if (sr == null) return;
        // Blink while invincible so the player can see the hit landed.
        bool faded = IsInvincible && Mathf.FloorToInt(Time.time * 10f) % 2 == 0;
        Color c = sr.color;
        c.a = faded ? 0.3f : 1f;
        sr.color = c;
    }

    // Stay in contact with an enemy and this is called every physics step,
    // but the invincibility timer lets only one hit through per window.
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Enemy>() != null)
        {
            TakeDamage(1);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            if (shield != null && shield.TryBlockProjectile())
            {
                Destroy(other.gameObject);
                return;
            }

            int damage = 1;
            if (other.TryGetComponent(out Bullet bullet))
            {
                damage = bullet.Damage;
            }

            TakeDamage(damage); // your invincibility window still applies
            Destroy(other.gameObject);
        }
    }

    // Public, so enemy bullets can call it later too.
    public void TakeDamage(int amount)
    {
        if (IsInvincible) return;

        currentHealth -= amount;
        invincibleUntil = Time.time + invincibilityTime;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (menu != null) menu.ShowDefeat();
        else if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;       // freeze enemies and bullets
        gameObject.SetActive(false); // hide Hero
    }
}