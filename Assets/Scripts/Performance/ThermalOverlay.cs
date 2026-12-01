using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

// Week 7 Lab B: on-screen frame time and Adaptive Performance thermal state.
// Updates twice a second and reuses one StringBuilder, so it adds no per-frame garbage.
public class ThermalOverlay : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshSeconds = 0.5f;

    readonly StringBuilder sb = new StringBuilder(64);
    float timer, msSum;
    int frames;

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        msSum += dt * 1000f;
        frames++;
        timer += dt;
        if (timer < refreshSeconds) return;

        float avgMs = msSum / frames;
        timer = msSum = 0f;
        frames = 0;

        sb.Clear();
        sb.Append(avgMs.ToString("0.0")).Append(" ms  ");

        var ap = Holder.Instance;
        if (ap == null || !ap.Active)
        {
            sb.Append("(AP inactive)");
        }
        else
        {
            var m = ap.ThermalStatus.ThermalMetrics;
            sb.Append(m.WarningLevel.ToString())
              .Append("\ntemp ").Append(m.TemperatureLevel.ToString("0.00"))
              .Append("  trend ").Append(m.TemperatureTrend.ToString("0.00"))
              .Append("  tier ").Append(DeviceTier.Current.ToString());
        }
        label.SetText(sb);
    }
}
