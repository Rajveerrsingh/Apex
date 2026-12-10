using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private int damage = 1;

    public int Damage => damage;

    private void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        else if (!CompareTag("EnemyBullet") && other.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!CompareTag("EnemyBullet") && other.TryGetComponent(out BossController boss))
        {
            boss.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    // Only configured boss shots override the prefab's usual lifetime.
    public void SetLifetime(float seconds)
    {
        lifetime = Mathf.Max(0.05f, seconds);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.right * speed;
        }
    }
}
