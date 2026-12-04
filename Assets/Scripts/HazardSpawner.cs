using System;
using System.Threading;
using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    [SerializeField] HazardPool blocks, lowBarriers, highBarriers, pickups;
    [SerializeField] float laneWidth = 2f;
    [SerializeField] float spawnZ = 40f;
    [SerializeField] float startGap = 1.6f;
    [SerializeField] float endGap = 0.8f;

    [SerializeField] int testChunk = -1;   // set 0-9 to only spawn that chunk, -1 = random
    CancellationTokenSource cts;
    bool paused;
    public bool Hold;   // BiomeManager stops spawning before the window

    // ResumeGuard pattern (Week 11 Lab A): cancel the spawn loop on pause,
    // start a fresh one on resume, so a wait can never fire twice.
    void OnEnable()
    {
        paused = LifecycleGuard.IsPaused;
        LifecycleGuard.PausedChanged += OnPausedChanged;
        if (!paused) StartLoop(false);
    }

    void OnDisable()
    {
        LifecycleGuard.PausedChanged -= OnPausedChanged;
        StopLoop();
    }

    void OnPausedChanged(bool value)
    {
        if (value == paused) return;   // ignore repeats (Home and focus loss both send true)
        paused = value;
        StopLoop();                    // cancel the current wait
        if (!paused) StartLoop(true);  // resume: fresh loop, wait one gap before spawning
    }

    void StartLoop(bool waitFirst)
    {
        cts = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
        _ = RunAsync(cts.Token, waitFirst);
    }

    void StopLoop()
    {
        if (cts == null) return;
        cts.Cancel();
        cts.Dispose();
        cts = null;
    }

    float CurrentGap() => Mathf.Lerp(startGap, endGap, GameManager.Instance.Progress);

    async Awaitable RunAsync(CancellationToken ct, bool waitFirst)
    {
        try
        {
            if (waitFirst) await Awaitable.WaitForSecondsAsync(CurrentGap(), ct);
            else await Awaitable.NextFrameAsync(ct);   // let GameManager start first

                        while (true)
            {
                if (Hold)
                {
                    await Awaitable.WaitForSecondsAsync(0.25f, ct);
                    continue;
                }
                
                float length = SpawnChunk();
                float wait = CurrentGap() + length / GameManager.Instance.Speed;   // extra time for long chunks
                await Awaitable.WaitForSecondsAsync(wait, ct);
            }
        }
        catch (OperationCanceledException) { }   // expected on pause or quit
    }

    // Spawns one chunk and returns how long it is in meters,
    // so the next chunk doesn't overlap it.
    float SpawnChunk()
    {
        float length = 0f;
        int lane = UnityEngine.Random.Range(0, 3);
        int type = testChunk >= 0 ? testChunk : UnityEngine.Random.Range(0, 10);

        switch (type)
        {
            case 0: // single block
                blocks.Spawn(Lane(lane, 1f));
                break;

            case 1: // double block, one lane free
                for (int i = 0; i < 3; i++)
                    if (i != lane) blocks.Spawn(Lane(i, 1f));
                break;

            case 2: // low barrier: jump
                lowBarriers.Spawn(new Vector3(0f, 0.25f, spawnZ));
                break;

            case 3: // high barrier: slide
                highBarriers.Spawn(new Vector3(0f, 2.6f, spawnZ));
                break;

            case 4: // pickup line
                for (int i = 0; i < 5; i++) pickups.Spawn(Lane(lane, 1f, i * 2f));
                length = 8f;
                break;

            case 5: // knife, then bottles: jump, then get to the free lane
                lowBarriers.Spawn(new Vector3(0f, 0.25f, spawnZ));
                for (int i = 0; i < 3; i++)
                    if (i != lane) blocks.Spawn(Lane(i, 1f, 8f));
                length = 8f;
                break;

            case 6: // dish rack, then a bottle: slide, then dodge
                highBarriers.Spawn(new Vector3(0f, 2.6f, spawnZ));
                blocks.Spawn(Lane(lane, 1f, 8f));
                length = 8f;
                break;

           
            case 7: // staircase: free lane moves one step each row
            {
    int dir = UnityEngine.Random.Range(0, 2) == 0 ? 1 : -1;   // left-to-right or right-to-left
    int start = dir == 1 ? 0 : 2;
    for (int row = 0; row < 3; row++)
    {
        int free = start + dir * row;
        for (int i = 0; i < 3; i++)
            if (i != free) blocks.Spawn(Lane(i, 1f, row * 12f));
    }
    length = 24f;
    break;
            }

            case 8: // coin arc over a knife: jump to collect
                lowBarriers.Spawn(new Vector3(0f, 0.25f, spawnZ));
                for (int i = 0; i < 5; i++)
                {
                    float z = (i - 2) * 2f;            // -4, -2, 0, 2, 4
                    float y = 1f + 1.5f * (1f - (z / 4f) * (z / 4f));
                    pickups.Spawn(Lane(lane, y, z));
                }
                length = 4f;
                break;

            default: // 9: bottle wall with coins in the gap
                for (int i = 0; i < 3; i++)
                    if (i != lane)
                    {
                        blocks.Spawn(Lane(i, 1f));
                        blocks.Spawn(Lane(i, 1f, 3f));
                    }
                for (int i = 0; i < 3; i++) pickups.Spawn(Lane(lane, 1f, i * 2f));
                length = 4f;
                break;
        }

        return length;
    }

    Vector3 Lane(int lane, float y, float extraZ = 0f) =>
        new Vector3((lane - 1) * laneWidth, y, spawnZ + extraZ);
}