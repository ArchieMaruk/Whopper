using UnityEngine;

public static class WalletSave
{
    const string CoinsKey = "wallet.coins", LevelKey = "wallet.level";
    const string ShieldKey = "wallet.shield", MagnetKey = "wallet.magnet";

    public static void Save(Wallet w)
    {
        PlayerPrefs.SetInt(CoinsKey, w.Coins);
        PlayerPrefs.SetInt(LevelKey, w.Level);
        PlayerPrefs.SetInt(ShieldKey, w.ShieldLevel);
        PlayerPrefs.SetInt(MagnetKey, w.MagnetLevel);
        PlayerPrefs.Save();
    }

    public static void Load(Wallet w)
    {
        w.Restore(PlayerPrefs.GetInt(CoinsKey, 0), PlayerPrefs.GetInt(LevelKey, 0));
        w.RestorePowerUps(PlayerPrefs.GetInt(ShieldKey, 0), PlayerPrefs.GetInt(MagnetKey, 0));
    }
}