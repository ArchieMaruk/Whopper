using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Result-screen button that buys the next Shield or Magnet level.
public class UpgradeButton : MonoBehaviour
{
    public enum Kind { Shield, Magnet }
    [SerializeField] Kind kind;
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;
    Wallet wallet;

    void OnEnable()
    {
        wallet = Wallet.Instance;
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(Buy);
        if (wallet != null) wallet.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(Buy);
        if (wallet != null) wallet.Changed -= Refresh;
    }

    void Buy()
    {
        if (wallet == null) return;
        if (kind == Kind.Shield) wallet.TryUpgradeShield(); else wallet.TryUpgradeMagnet();
    }

    void Refresh()
    {
        if (wallet == null) { button.interactable = false; return; }
        string name = kind == Kind.Shield ? "Shield" : "Magnet";
        int level = kind == Kind.Shield ? wallet.ShieldLevel : wallet.MagnetLevel;

        if (level >= Wallet.MaxPowerLevel)
        {
            label.SetText(name + " MAX");
            button.interactable = false;
            return;
        }
        int cost = Wallet.PowerCost(level);
        label.SetText(name + " Lv{0} (${1})", (float)(level + 1), (float)cost);
        button.interactable = wallet.Coins >= cost;
    }
}
