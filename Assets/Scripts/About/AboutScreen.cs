using TMPro;
using UnityEngine;

// CA3 About / Build Info screen: title, version, build, device, build date.
public class AboutScreen : MonoBehaviour
{
    [SerializeField] private BuildInfo info;
    [SerializeField] private TMP_Text label;

    private void OnEnable() => label.text =
        $"{Application.productName} v{Application.version} ({BuildStamp.BuildId})\n" +
        $"Built {info.buildDate} {info.gitHash}\n" +
        $"{SystemInfo.deviceModel}\n" +
        $"{SystemInfo.operatingSystem}\n" +
        $"Tier {DeviceTier.Current}\n" +
        $"Unity {Application.unityVersion}";
}
