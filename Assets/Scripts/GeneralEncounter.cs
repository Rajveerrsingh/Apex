using UnityEngine;

[RequireComponent(typeof(BossController))]
public class GeneralEncounter : MonoBehaviour
{
    [SerializeField] private bool armored;
    [SerializeField] private GameObject enemyBulletPrefab;

    private BossController health;
    private Transform hero;
    private SpriteRenderer sprite;
    private Vector3 start;
    private Color restingColor;
    private float started;
    private float nextAction;
    private int shotsRemaining;
    private int patternIndex;

    private string DisplayName => armored ? "GENERAL 2" : "GENERAL 1";

    private void Start()
    {
        health = GetComponent<BossController>();
        hero = GameObject.FindGameObjectWithTag("Player")?.transform;
        sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) restingColor = sprite.color;
        start = transform.position;
        started = Time.time;
        nextAction = Time.time + 1.55f;
    }

    private void Update()
    {
        if (health.IsDefeated || hero == null || enemyBulletPrefab == null) return;
        if (!armored)
        {
            float y = start.y + Mathf.Sin((Time.time - started) * 2.3f) * 2.2f;
            transform.position = new Vector3(start.x, y, start.z);
        }

        // A brief flash gives the player a cue before the next attack.
        if (sprite != null)
            sprite.color = shotsRemaining == 0 && nextAction - Time.time <= 0.35f
                ? Color.Lerp(restingColor, Color.white, 0.72f) : restingColor;
        if (Time.time < nextAction) return;

        if (armored)
        {
            if (patternIndex % 2 == 0)
                FireWall(patternIndex / 2);
            else
                FireFan(5, 52f, 4.05f, 4f);
            patternIndex++;
            nextAction = Time.time + 2.35f;
            return;
        }

        // Three quick aimed volleys, then a recovery window.
        if (shotsRemaining == 0) shotsRemaining = 3;
        FireFan(3, 20f, 6.35f, 2.4f);
        shotsRemaining--;
        nextAction = Time.time + (shotsRemaining > 0 ? 0.19f : 1.55f);
    }

    private void FireFan(int count, float width, float speed, float lifetime)
    {
        Vector2 aim = (Vector2)hero.position - (Vector2)transform.position;
        float center = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++)
            Spawn(transform.position, center - width * 0.5f + width * i / (count - 1), speed, lifetime);
    }

    private void FireWall(int wallIndex)
    {
        // Eight lanes along the arena height; leave two neighboring lanes open.
        int gapStart = 1 + (wallIndex * 3) % 5;
        bool playerIsLeft = hero.position.x <= transform.position.x;
        float angle = playerIsLeft ? 180f : 0f;
        float x = transform.position.x + (playerIsLeft ? -0.45f : 0.45f);
        for (int i = 0; i < 8; i++)
        {
            if (i == gapStart || i == gapStart + 1) continue;
            Spawn(new Vector3(x, -3.7f + i * 1.05f, transform.position.z), angle, 3.25f, 4.2f);
        }
    }

    private void Spawn(Vector3 from, float angle, float speed, float lifetime)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        GameObject shot = Instantiate(enemyBulletPrefab, from + rotation * Vector3.right * 0.25f, rotation);
        if (!shot.TryGetComponent(out Bullet bullet)) return;
        bullet.SetSpeed(speed);
        bullet.SetLifetime(lifetime);
    }

    // Called once by BossController on defeat, not by loading a scene.
    public void GrantReward()
    {
        if (armored)
            RunUpgrades.Grant(ApexUpgrade.HeavyCannon | ApexUpgrade.Shield,
                "Heavy Cannon + Shield unlocked!  Q / Left Shift");
        else
            RunUpgrades.Grant(ApexUpgrade.PulseGun, "Pulse Gun unlocked!  Press Q to equip");
    }

    private void OnGUI()
    {
        if (health == null || health.IsDefeated) return;
        GUI.Box(new Rect(Screen.width * 0.5f - 100f, 12f, 200f, 29f),
            $"{DisplayName}  |  {health.CurrentHealth}/{health.MaxHealth} HP");
    }
}
