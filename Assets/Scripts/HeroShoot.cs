using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class PowerWeapon
{
    public string weaponName = "Pulse Gun";
    public GameObject bulletPrefab;
    public float fireCooldown = 0.08f;
    public float energyPerShot = 2f;
    public ApexUpgrade requiredUpgrade;
}

public class HeroShoot : MonoBehaviour
{
    [Header("Basic gun (always available, free)")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.2f;

    [Header("Power weapons (cost energy)")]
    [SerializeField] private PowerWeapon[] powerWeapons;
    [SerializeField] private HeroEnergy energy;

    private int currentIndex = -1;
    private float nextFireTime;
    public string CurrentWeaponName =>
        currentIndex < 0 ? "Basic Gun" : powerWeapons[currentIndex].weaponName;

    private void Awake()
    {
        if (energy == null) energy = GetComponent<HeroEnergy>();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            SwapWeapon();

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
            Fire();
    }

    private void SwapWeapon()
    {
        for (int i = currentIndex + 1; i < powerWeapons.Length; i++)
        {
            PowerWeapon weapon = powerWeapons[i];
            if (weapon.bulletPrefab != null && RunUpgrades.Has(weapon.requiredUpgrade))
            {
                currentIndex = i;
                return;
            }
        }
        currentIndex = -1;
    }

    private void Fire()
    {
        if (currentIndex >= 0)
        {
            PowerWeapon weapon = powerWeapons[currentIndex];
            if (RunUpgrades.Has(weapon.requiredUpgrade) && energy != null && energy.TrySpend(weapon.energyPerShot))
            {
                Spawn(weapon.bulletPrefab);
                nextFireTime = Time.time + weapon.fireCooldown;
                return;
            }

            currentIndex = -1;
        }

        Spawn(bulletPrefab);
        nextFireTime = Time.time + fireCooldown;
    }

    private void Spawn(GameObject prefab) => Instantiate(prefab, firePoint.position, firePoint.rotation);

    private void OnGUI()
    {
        if (Time.timeScale <= 0f) return;
        float width = Mathf.Min(300f, Screen.width - 32f);
        string hint = RunUpgrades.Has(ApexUpgrade.Shield) ? "Q: Swap  |  Hold Left Shift: Shield"
            : RunUpgrades.Has(ApexUpgrade.PulseGun) ? "Q: Swap weapon"
            : "Defeat General 1 to earn the Pulse Gun";
        GUI.Box(new Rect(16f, Screen.height - 62f, width, 46f), CurrentWeaponName + "\n" + hint);

        string notice = RunUpgrades.CurrentNotice;
        if (!string.IsNullOrEmpty(notice))
        {
            float bannerWidth = Mathf.Min(440f, Screen.width - 32f);
            GUI.Box(new Rect((Screen.width - bannerWidth) * 0.5f, 52f, bannerWidth, 32f), notice);
        }
    }
}
