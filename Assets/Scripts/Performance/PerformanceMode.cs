using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum PerfMode { Balanced, HighFps }

public class PerformanceMode : MonoBehaviour
{
    const string Key = "perf_mode";

    void Start() => Apply((PerfMode)PlayerPrefs.GetInt(Key, 0));

    static float baseScale = -1f;   // the tier's render scale, read once

    public void Apply(PerfMode mode)
    {
        bool high = mode == PerfMode.HighFps;
        bool low = DeviceTier.Current == DeviceTier.Tier.Low;
        Application.targetFrameRate = high ? 120 : (low ? 30 : 60);

        // Keep the quality tier's render scale; High FPS lowers it by 20% on top
        var urp = UniversalRenderPipeline.asset;
        if (urp != null)
        {
            if (baseScale < 0f) baseScale = urp.renderScale;
            urp.renderScale = high ? baseScale * 0.8f : baseScale;
        }

        PlayerPrefs.SetInt(Key, (int)mode);
        PlayerPrefs.Save();
        Debug.Log($"perf_mode={mode} high={high}");
    }

    public void SetHighFps(bool on) =>
        Apply(on ? PerfMode.HighFps : PerfMode.Balanced);
}