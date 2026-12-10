using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HeroEnergy))]
public class HeroShield : MonoBehaviour
{
    [SerializeField, Min(0f)] private float energyPerSecond = 8f;
    [SerializeField, Min(0f)] private float energyPerBlock = 5f;

    private HeroEnergy energy;
    private SpriteRenderer halo;

    public bool IsRaised { get; private set; }
    private bool IsHeld => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

    private void Awake()
    {
        energy = GetComponent<HeroEnergy>();
        if (!TryGetComponent(out SpriteRenderer heroSprite) || heroSprite.sprite == null) return;
        var visual = new GameObject("Shield glow");
        visual.transform.SetParent(transform, false);
        visual.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
        halo = visual.AddComponent<SpriteRenderer>();
        halo.sprite = heroSprite.sprite;
        halo.sharedMaterial = heroSprite.sharedMaterial;
        halo.sortingLayerID = heroSprite.sortingLayerID;
        halo.sortingOrder = heroSprite.sortingOrder - 1;
        halo.color = new Color(0.26f, 0.88f, 1f, 0.62f);
        halo.enabled = false;
    }

    private void Update()
    {
        bool available = Time.timeScale > 0f && RunUpgrades.Has(ApexUpgrade.Shield) && IsHeld;
        SetRaised(available && energy.Current > 0f && energy.TrySpend(energyPerSecond * Time.deltaTime));
    }

    public bool TryBlockProjectile()
    {
        if (!IsRaised || !IsHeld || !energy.TrySpend(energyPerBlock)) return false;
        if (energy.Current <= 0f) SetRaised(false);
        return true;
    }

    private void OnDisable() => SetRaised(false);

    private void SetRaised(bool value)
    {
        IsRaised = value;
        if (halo != null) halo.enabled = value;
    }
}
