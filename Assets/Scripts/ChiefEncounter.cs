using UnityEngine;

[RequireComponent(typeof(BossController))]
public class ChiefEncounter : MonoBehaviour
{
    [SerializeField] private GameObject enemyBulletPrefab;

    private BossController health;
    private Transform hero;
    private SpriteRenderer sprite;
    private Vector2 start;
    private int phase;
    private float nextAttack;
    private float phaseStarted;
    private float ringRotation;

    private void Start()
    {
        health = GetComponent<BossController>();
        sprite = GetComponent<SpriteRenderer>();
        hero = GameObject.FindGameObjectWithTag("Player")?.transform;
        start = transform.position;
        EnterPhase(1);
    }

    private void EnterPhase(int next)
    {
        phase = next;
        phaseStarted = Time.time;
        nextAttack = Time.time + 1.1f;
        if (sprite != null)
            sprite.color = phase == 1 ? new Color(0.66f, 0.72f, 0.96f)
                : phase == 2 ? new Color(1f, 0.39f, 0.29f)
                : new Color(0.99f, 0.28f, 0.67f);
    }

    private void Update()
    {
        if (health.IsDefeated || hero == null || enemyBulletPrefab == null) return;
        float fraction = (float)health.CurrentHealth / health.MaxHealth;
        int next = fraction > 2f / 3f ? 1 : fraction > 1f / 3f ? 2 : 3;
        if (next != phase) EnterPhase(next);

        if (phase > 1)
        {
            float elapsed = Time.time - phaseStarted;
            float y = start.y + Mathf.Sin(elapsed * (phase == 2 ? 2.05f : 1.55f)) * 2.55f;
            transform.position = new Vector3(start.x, y, transform.position.z);
        }

        if (Time.time < nextAttack) return;
        Vector2 aim = (Vector2)hero.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        if (phase == 1)
        {
            Fan(angle, 5, 72f, 3.2f);
            nextAttack = Time.time + 1.8f;
        }
        else if (phase == 2)
        {
            Fan(angle, 3, 24f, 5.4f);
            nextAttack = Time.time + 0.9f;
        }
        else
        {
            for (int i = 0; i < 10; i++) Spawn(ringRotation + i * 36f, 3.45f);
            ringRotation += 17f;
            Fan(angle, 3, 24f, 5.1f);
            nextAttack = Time.time + 1.45f;
        }
    }

    private void Fan(float center, int count, float width, float speed)
    {
        for (int i = 0; i < count; i++)
            Spawn(center - width * 0.5f + width * i / (count - 1), speed);
    }

    private void Spawn(float angle, float speed)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        Vector3 origin = transform.position + rotation * Vector3.right * 0.3f;
        GameObject shot = Instantiate(enemyBulletPrefab, origin, rotation);
        if (shot.TryGetComponent(out Bullet bullet)) bullet.SetSpeed(speed);
    }

    private void OnGUI()
    {
        if (health == null || health.IsDefeated) return;
        string label = phase == 1 ? "Armored" : phase == 2 ? "Enraged" : "Overload";
        GUI.Box(new Rect(Screen.width * 0.5f - 128f, 12f, 256f, 29f),
            $"CHIEF  |  {label}  |  {health.CurrentHealth}/{health.MaxHealth} HP");
    }
}
