using System;
using UnityEngine;

[Flags]
public enum ApexUpgrade
{
    None = 0,
    PulseGun = 1,
    HeavyCannon = 2,
    Shield = 4
}

public static class RunUpgrades
{
    private static ApexUpgrade earned;
    private static float noticeUntil;
    private static string notice;

    public static bool Has(ApexUpgrade upgrade) =>
        upgrade != ApexUpgrade.None && (earned & upgrade) == upgrade;

    public static string CurrentNotice => Time.unscaledTime < noticeUntil ? notice : null;

    // Also resets the run when entering Play Mode with domain reload disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        earned = ApexUpgrade.None;
        notice = null;
        noticeUntil = 0f;
    }

    public static void Grant(ApexUpgrade upgrades, string message)
    {
        if (upgrades == ApexUpgrade.None || Has(upgrades)) return;
        earned |= upgrades;
        notice = message;
        noticeUntil = Time.unscaledTime + 7f;
    }
}
