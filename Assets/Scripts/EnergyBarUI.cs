using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class EnergyBarUI : MonoBehaviour
{
    [SerializeField] private HeroEnergy energy;
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        if (energy == null) energy = GetComponentInParent<HeroEnergy>();
    }

    private void Start() => Refresh();
    private void LateUpdate() => Refresh();

    private void Refresh()
    {
        if (energy == null) return;
        float fill = energy.Max > 0f ? Mathf.Clamp01(energy.Current / energy.Max) : 0f;
        slider.SetValueWithoutNotify(fill);
    }
}
