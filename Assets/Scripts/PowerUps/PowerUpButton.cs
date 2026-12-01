using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Round HUD button for one power-up. Hidden until the power-up is bought.
// Put it on a Button. Optional: a child Image set to Filled / Radial 360
// for the timer ring, and a label for shield hits left.
public class PowerUpButton : MonoBehaviour
{
    public enum Kind { Shield, Magnet }
    [SerializeField] Kind kind;
    [SerializeField] Button button;
    [SerializeField] Image timerRing;      // optional
    [SerializeField] TMP_Text label;       // optional

    void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(Press);
        int level = kind == Kind.Shield ? PowerUps.ShieldLevel : PowerUps.MagnetLevel;
        gameObject.SetActive(level > 0);   // not bought yet: no button
    }

    void Press()
    {
        var p = PowerUps.Instance;
        if (p == null) return;
        if (kind == Kind.Shield) p.ActivateShield(); else p.ActivateMagnet();
    }

    void Update()
    {
        var p = PowerUps.Instance;
        if (p == null) return;

        bool used = kind == Kind.Shield ? p.ShieldUsed : p.MagnetUsed;
        bool active = kind == Kind.Shield ? p.ShieldActive : p.MagnetActive;
        button.interactable = !used;

        if (timerRing)
        {
            float left = kind == Kind.Shield ? p.ShieldLeft / p.shieldTime
                                             : p.MagnetLeft / p.MagnetDuration;
            timerRing.fillAmount = active ? Mathf.Clamp01(left) : (used ? 0f : 1f);
        }

        if (label && kind == Kind.Shield)
        {
            if (active) label.SetText("{0}", (float)p.HitsLeft);
            else label.SetText("");
        }
    }
}
