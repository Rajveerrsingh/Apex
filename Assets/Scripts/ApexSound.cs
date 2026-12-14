using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ApexSound : MonoBehaviour
{
    private AudioSource source;
    private AudioClip arrival, damage, reward, guard;
    private HeroHealth hero;
    private HeroShield shield;
    private int health;
    private int score;
    private bool raised;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        var host = new GameObject("Apex Sound");
        DontDestroyOnLoad(host);
        host.AddComponent<ApexSound>();
    }

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 0;
        arrival = Resources.Load<AudioClip>("ApexSounds/Arrival");
        damage = Resources.Load<AudioClip>("ApexSounds/Damage");
        reward = Resources.Load<AudioClip>("ApexSounds/Reward");
        guard = Resources.Load<AudioClip>("ApexSounds/Guard");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hero = Object.FindFirstObjectByType<HeroHealth>();
        if (hero == null) return;
        shield = hero.GetComponent<HeroShield>();
        health = hero.CurrentHealth;
        raised = false;
        score = ScoreManager.Score;
        if (Object.FindFirstObjectByType<AudioListener>() == null)
            new GameObject("Stage Listener").AddComponent<AudioListener>();
        source.PlayOneShot(arrival);
    }

    private void LateUpdate()
    {
        if (hero == null) return;
        bool active = shield != null && shield.IsRaised;
        if (active && !raised) source.PlayOneShot(guard);
        if (hero.CurrentHealth < health) source.PlayOneShot(damage);
        if (ScoreManager.Score > score) source.PlayOneShot(reward);
        health = hero.CurrentHealth;
        score = ScoreManager.Score;
        raised = active;
    }
}
