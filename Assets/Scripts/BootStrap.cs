    using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    void Awake()
    {
        // Frame rate is set by DeviceTier and PerformanceMode
        Telemetry.Log("session_start",
    ("app_version", Application.version),
    ("build", BuildStamp.BuildId),
    ("device_model", SystemInfo.deviceModel),
    ("android", SystemInfo.operatingSystem),
    ("tier", DeviceTier.Current.ToString()));
        DontDestroyOnLoad(gameObject);
    }

    async Awaitable Start() =>
        await SceneLoader.Instance.Load("Menu", Application.exitCancellationToken);
}