using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.Rendering.Universal;

// Graceful thermal scaling (CA3 guardrail): when Adaptive Performance warns that
// throttling is near, lower the render scale; if the phone is throttling, also drop
// to 30 fps. Everything goes back to normal when the warning clears.
public class ThermalScaler : MonoBehaviour
{
    [SerializeField, Range(0.5f, 1f)] float imminentScale = 0.8f;   // multiplier on the current scale

    IAdaptivePerformance ap;
    float normalScale = -1f;
    int normalFps;
    WarningLevel current = WarningLevel.NoWarning;

    void Start()
    {
        ap = Holder.Instance;
        if (ap == null || !ap.Active) return;
        ap.ThermalStatus.ThermalEvent += OnThermal;
    }

    void OnDestroy()
    {
        if (ap != null) ap.ThermalStatus.ThermalEvent -= OnThermal;
    }

    void OnThermal(ThermalMetrics m)
    {
        if (m.WarningLevel == current) return;
        var urp = UniversalRenderPipeline.asset;
        if (urp == null) return;

        if (current == WarningLevel.NoWarning)          // leaving normal: remember the settings
        {
            normalScale = urp.renderScale;
            normalFps = Application.targetFrameRate;
        }

        current = m.WarningLevel;
        switch (current)
        {
            case WarningLevel.NoWarning:
                urp.renderScale = normalScale;
                Application.targetFrameRate = normalFps;
                break;
            case WarningLevel.ThrottlingImminent:
                urp.renderScale = normalScale * imminentScale;
                Application.targetFrameRate = normalFps;
                break;
            case WarningLevel.Throttling:
                urp.renderScale = normalScale * imminentScale;
                Application.targetFrameRate = 30;
                break;
        }
        Debug.Log($"[Thermal] {current}: renderScale={urp.renderScale:0.00} fps={Application.targetFrameRate}");
    }
}
