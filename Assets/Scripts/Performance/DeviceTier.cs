using UnityEngine;

public class DeviceTier : MonoBehaviour
{
    // Same order as the Quality levels: 0 = Low, 1 = Mid, 2 = High
    public enum Tier { Low = 0, Mid = 1, High = 2 }

    public static Tier Current { get; private set; } = Tier.Mid;
    const string OverrideKey = "tier_override";

    void Awake()
    {
        Tier detected = Detect();
        Current = PlayerPrefs.HasKey(OverrideKey)
            ? (Tier)PlayerPrefs.GetInt(OverrideKey)
            : detected;

        QualitySettings.SetQualityLevel((int)Current, true);
        Application.targetFrameRate = Current == Tier.Low ? 30 : 60;

        Debug.Log($"[Tier] detected={detected} tier={Current} " +
                  $"ram={SystemInfo.systemMemorySize}MB gpu={SystemInfo.graphicsDeviceName}");
    }

    // Under 4 GB RAM = Low, under 8 GB = Mid, otherwise High
    static Tier Detect()
    {
        int ram = SystemInfo.systemMemorySize;
        if (ram < 4000) return Tier.Low;
        if (ram < 8000) return Tier.Mid;
        return Tier.High;
    }
}