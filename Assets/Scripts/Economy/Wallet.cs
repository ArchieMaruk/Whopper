using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    public int Coins { get; private set; }
    public int Level { get; private set; }
    public event System.Action Changed;
    public int NextCost => (int)(100 * Mathf.Pow(1.5f, Level));
    public int CoinValue => 5 + 5 * Level;   // 5, 10, 15... per pickup

    // Power-ups: level 0 = locked, max 3
    public const int MaxPowerLevel = 3;
    public int ShieldLevel { get; private set; }
    public int MagnetLevel { get; private set; }
    public static int PowerCost(int level) => 300 * (1 << level);   // 300, 600, 1200

    void Awake() => Instance = this;

    public void Earn(int n) { Coins += n; Changed?.Invoke(); }

    public void Restore(int c, int l)
    {
        Coins = c; Level = l; Changed?.Invoke();
    }

    public void RestorePowerUps(int shield, int magnet)
    {
        ShieldLevel = Mathf.Clamp(shield, 0, MaxPowerLevel);
        MagnetLevel = Mathf.Clamp(magnet, 0, MaxPowerLevel);
        Changed?.Invoke();
    }

    public bool TryUpgradeShield() => TryPower(true);
    public bool TryUpgradeMagnet() => TryPower(false);

    bool TryPower(bool shield)
    {
        string id = shield ? "shield" : "magnet";
        int level = shield ? ShieldLevel : MagnetLevel;
        if (level >= MaxPowerLevel) return false;
        int cost = PowerCost(level);
        if (Coins < cost) return false;
        Coins -= cost;
        if (shield) ShieldLevel++; else MagnetLevel++;
        Telemetry.Log("upgrade_purchased",
            ("upgrade_id", id), ("level", level + 1),
            ("cost", cost), ("coins_left", Coins));
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgrade()
    {
        int cost = NextCost;              // grab the cost BEFORE Level goes up
        if (Coins < cost) return false;
        Coins -= cost;
        Level++;
        Telemetry.Log("upgrade_purchased",
            ("upgrade_id", "coin_value"), ("level", Level),
            ("cost", cost), ("coins_left", Coins));
        Changed?.Invoke();
        return true;
    }
}