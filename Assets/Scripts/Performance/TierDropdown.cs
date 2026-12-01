using TMPro;
using UnityEngine;

public class TierDropdown : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;
    const string OverrideKey = "tier_override";

    void Start()
    {
        // Show the saved choice: 0 = Auto, 1..3 = Low..High
        int option = PlayerPrefs.HasKey(OverrideKey) ? PlayerPrefs.GetInt(OverrideKey) + 1 : 0;
        dropdown.SetValueWithoutNotify(option);
        dropdown.onValueChanged.AddListener(SetTierOverride);
    }

    public void SetTierOverride(int option)
    {
        if (option == 0) PlayerPrefs.DeleteKey(OverrideKey);
        else PlayerPrefs.SetInt(OverrideKey, option - 1);
        PlayerPrefs.Save();
    }
}