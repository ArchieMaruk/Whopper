using System.Threading;
using UnityEngine;

// Week 11 Lab A reference pattern. The real use is in HazardSpawner.
public class ResumeGuard : MonoBehaviour
{
    private CancellationTokenSource _cts = new();
    private bool _paused, _done;
    private void Start() => _ = BossTimerAsync(_cts.Token);
    private void OnDestroy() => _cts.Cancel();
    private void OnApplicationPause(bool paused)
    {
        if (paused == _paused) return;   // repeat, or launch (false)
        _paused = paused; _cts.Cancel(); _cts = new(); // stop awaits
        if (paused) { PlayerPrefs.Save(); return; }
        if (!_done) _ = BossTimerAsync(_cts.Token); // if not fired
    }
    private async Awaitable BossTimerAsync(CancellationToken ct)
    {
        try { await Awaitable.WaitForSecondsAsync(5f, ct); Spawn(); }
        catch (System.OperationCanceledException) { }   // on pause
    }
    private void Spawn() { _done = true; Debug.Log("Boss spawned"); }
}
