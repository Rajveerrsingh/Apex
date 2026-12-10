using UnityEngine;

// Shared damage and defeat logic for the three boss encounters.
public class BossController : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField, Min(1)] private int maxHealth = 30;
    [SerializeField, Min(0)] private int defeatScore = 500;

    private int currentHealth;
    private bool defeated;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDefeated => defeated;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (defeated || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);

        if (currentHealth == 0)
        {
            Defeat();
        }
    }

    private void Defeat()
    {
        if (defeated) return;
        defeated = true;
        ScoreManager.Add(defeatScore);
        if (TryGetComponent(out GeneralEncounter general)) general.GrantReward();
        Debug.Log($"{name} defeated!");
        Destroy(gameObject);
    }
}
