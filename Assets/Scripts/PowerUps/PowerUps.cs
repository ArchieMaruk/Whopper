using UnityEngine;

// Shield and Magnet: each can be used once per run, from its button on the HUD.
// Levels come from the Wallet (0 = not bought yet, max 3).
//   Shield: lasts shieldTime seconds and blocks 1 / 2 / 3 hits (by level).
//   Magnet: lasts magnetTime seconds and pulls coins from your lane (L1),
//           the lanes next to you (L2), or every lane and for longer (L3).
public class PowerUps : MonoBehaviour
{
    public static PowerUps Instance { get; private set; }
    public event System.Action Changed;

    [Header("Shield")]
    public float shieldTime = 5f;
    [SerializeField] GameObject shieldBubble;   // optional: a see-through sphere under Player

    [Header("Magnet")]
    public float magnetTime = 6f;
    public float magnetTimeMax = 8f;            // level 3
    public float magnetReach = 14f;             // metres ahead it pulls from
    public float magnetPull = 25f;              // metres per second towards the player
    [SerializeField] Transform player;
    [SerializeField] GameObject magnetEffect;   // optional

    public bool ShieldUsed { get; private set; }
    public bool MagnetUsed { get; private set; }
    public float ShieldLeft { get; private set; }
    public float MagnetLeft { get; private set; }
    public int HitsLeft { get; private set; }
    public bool ShieldActive => ShieldLeft > 0f && HitsLeft > 0;
    public bool MagnetActive => MagnetLeft > 0f;
    public float MagnetDuration => MagnetLevel >= 3 ? magnetTimeMax : magnetTime;

    public static int ShieldLevel => Wallet.Instance ? Wallet.Instance.ShieldLevel : 0;
    public static int MagnetLevel => Wallet.Instance ? Wallet.Instance.MagnetLevel : 0;

    void Awake()
    {
        Instance = this;
        if (shieldBubble) shieldBubble.SetActive(false);
        if (magnetEffect) magnetEffect.SetActive(false);
    }

    // Only while actually running: not paused, not dead
    static bool CanUse() =>
        !LifecycleGuard.IsPaused &&
        GameManager.Instance != null &&
        GameManager.Instance.Current == GameManager.State.Playing;

    public bool ActivateShield()
    {
        if (ShieldUsed || ShieldLevel == 0 || !CanUse()) return false;
        ShieldUsed = true;
        ShieldLeft = shieldTime;
        HitsLeft = ShieldLevel;
        if (shieldBubble) shieldBubble.SetActive(true);
        Sfx.Play("shield");
        Telemetry.Log("powerup_used", ("id", "shield"), ("level", ShieldLevel));
        Changed?.Invoke();
        return true;
    }

    public bool ActivateMagnet()
    {
        if (MagnetUsed || MagnetLevel == 0 || !CanUse()) return false;
        MagnetUsed = true;
        MagnetLeft = MagnetDuration;
        if (magnetEffect) magnetEffect.SetActive(true);
        Sfx.Play("magnet");
        Telemetry.Log("powerup_used", ("id", "magnet"), ("level", MagnetLevel));
        Changed?.Invoke();
        return true;
    }

    // Called by PlayerHit. True = the shield took the hit.
    public bool TryAbsorbHit()
    {
        if (!ShieldActive) return false;
        HitsLeft--;
        Sfx.Play("shieldhit");
        if (HitsLeft <= 0) EndShield();
        Changed?.Invoke();
        return true;
    }

    void EndShield()
    {
        ShieldLeft = 0f;
        if (shieldBubble) shieldBubble.SetActive(false);
    }

    void Update()
    {
        if (ShieldLeft > 0f)
        {
            ShieldLeft -= Time.deltaTime;
            if (ShieldLeft <= 0f) { EndShield(); Changed?.Invoke(); }
        }

        if (MagnetLeft > 0f)
        {
            MagnetLeft -= Time.deltaTime;
            if (MagnetLeft <= 0f)
            {
                MagnetLeft = 0f;
                if (magnetEffect) magnetEffect.SetActive(false);
                Changed?.Invoke();
            }
        }
    }

    // After Hazard.Update has moved the pickups, pull the close ones in
    void LateUpdate()
    {
        if (!MagnetActive || player == null) return;

        // L1: own lane only, L2: next lanes too, L3: every lane
        float sideReach = MagnetLevel >= 3 ? 10f : MagnetLevel == 2 ? 2.5f : 0.9f;
        Vector3 target = player.position;
        float step = magnetPull * Time.deltaTime;

        var list = Hazard.ActivePickups;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            Transform t = list[i].transform;
            Vector3 d = t.position - target;
            if (d.z < -1f || d.z > magnetReach || Mathf.Abs(d.x) > sideReach) continue;
            t.position = Vector3.MoveTowards(t.position, target, step);
        }
    }
}
